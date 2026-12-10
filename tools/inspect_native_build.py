"""Inspect selected native methods of a fingerprinted Spell Brigade build."""
import argparse
import ctypes
import hashlib
from pathlib import Path
import re
import struct


FINGERPRINTS = {
    27031902: (
        "bf596fbc2b6ac13f55e285564bbd5fa5ca2cf5624f656c604208eafee9623b19",
        "eea7bf1417fbe211d39c85157174a4e27e6f0f1ae3e6988f42113eefbab56642",
    ),
    27205166: (
        "9fdc1336297bc86f643b39a2d48886b1e03242397624822638760968cd95a24a",
        "d14a92d183caa76ea40565ef3ba52c3e638307f457eb5ef683198e8c705ff0f1",
    ),
}
CAPSTONE_SHA256 = "f03321188a1615d044314b1183dcd9a7ffda09286c31c369d109165d4892dcbb"


def scalar(blob, offset, kind="I"):
    return struct.unpack_from("<" + kind, blob, offset)[0]


class Image:
    def __init__(self, root, build):
        self.binary = (root / "GameAssembly.dll").read_bytes()
        self.meta = (root / "TheSpellBrigade_Data/il2cpp_data/Metadata/global-metadata.dat").read_bytes()
        if tuple(hashlib.sha256(b).hexdigest() for b in (self.binary, self.meta)) != FINGERPRINTS[build]:
            raise ValueError("unexpected game binary or metadata")
        b = self.binary
        pe = scalar(b, 60)
        if b[pe:pe + 4] != b"PE\0\0" or scalar(b, pe + 4, "H") != 0x8664:
            raise ValueError("expected PE x64")
        self.base = scalar(b, pe + 48, "Q")
        self.sections = []
        for i in range(scalar(b, pe + 6, "H")):
            entry = pe + 24 + scalar(b, pe + 20, "H") + 40 * i
            _, rva, size, offset = struct.unpack_from("<4I", b, entry + 8)
            self.sections.append((rva, offset, size))
        optional = pe + 24
        start = self.offset(self.base + scalar(b, optional + 136))
        self.unwind = {}
        for pos in range(start, start + scalar(b, optional + 140), 12):
            begin, end = struct.unpack_from("<II", b, pos)
            self.unwind[begin] = end - begin

    def offset(self, va):
        rva = va - self.base
        return next(raw + rva - start for start, raw, size in self.sections if start <= rva < start + size)

    def address(self, offset):
        return next(self.base + start + offset - raw for start, raw, size in self.sections if raw <= offset < raw + size)

    def text(self, index):
        start = scalar(self.meta, 24) + index
        return self.meta[start:self.meta.index(0, start)].decode()

    def hits(self, needle):
        p = self.binary.find(needle)
        while p >= 0:
            yield p
            p = self.binary.find(needle, p + 1)

    def methods(self, module):
        b, m = self.binary, self.meta
        candidates = []
        for textpos in self.hits(module.encode() + b"\0"):
            try:
                pointer = struct.pack("<Q", self.address(textpos))
            except StopIteration:
                continue
            for p in self.hits(pointer):
                count = scalar(b, p + 8, "Q")
                if 0 < count < 200000:
                    try:
                        candidates.append((self.offset(scalar(b, p + 16, "Q")), count))
                    except StopIteration:
                        pass
        if len(candidates) != 1:
            raise ValueError(f"ambiguous method table for {module}: {len(candidates)} candidates")
        ptrs, count = candidates[0]
        image, = (r for r in range(scalar(m, 168), scalar(m, 168) + scalar(m, 172), 40)
                  if self.text(scalar(m, r)) == module)
        first = scalar(m, image + 8)
        rows = []
        for i in range(first, first + scalar(m, image + 12)):
            t = scalar(m, 160) + 88 * i
            owner = self.text(scalar(m, t))
            start = scalar(m, t + 36)
            for j in range(start, start + scalar(m, t + 64, "H")):
                row = scalar(m, 48) + 36 * j
                token = scalar(m, row + 24)
                index = token & 0xffffff
                if scalar(m, row + 4) != i or token >> 24 != 6 or not 0 < index <= count:
                    raise ValueError("unexpected metadata row")
                rows.append((owner + "." + self.text(scalar(m, row)), token,
                             scalar(b, ptrs + 8 * (index - 1), "Q")))
        return rows

    def literal(self, va):
        try:
            k = scalar(self.binary, self.offset(va))
            if k >> 29 != 5:
                return None
            length, offset = struct.unpack_from("<II", self.meta, scalar(self.meta, 8) + 8 * ((k & 0x1fffffff) >> 1))
            if length <= 160:
                start = scalar(self.meta, 16) + offset
                value = self.meta[start:start + length].decode()
                return value if value.isprintable() else None
        except (StopIteration, struct.error, UnicodeError):
            pass
        return None


class Instruction(ctypes.Structure):
    _fields_ = [
        ("id", ctypes.c_uint), ("address", ctypes.c_uint64), ("size", ctypes.c_ushort),
        ("bytes", ctypes.c_ubyte * 16), ("mnemonic", ctypes.c_char * 32), ("operands", ctypes.c_char * 160),
        ("detail", ctypes.c_void_p),
    ]


def disassembler(path):
    if hashlib.sha256(path.read_bytes()).hexdigest() != CAPSTONE_SHA256:
        raise ValueError("unexpected Capstone DLL")
    lib = ctypes.CDLL(str(path.resolve(strict=True)))
    ctx = ctypes.c_size_t()
    if lib.cs_version(None, None) >> 8 != 4 or lib.cs_open(3, 8, ctypes.byref(ctx)) != 0:
        raise RuntimeError("expected Capstone 4 x64")
    lib.cs_disasm.argtypes = [ctypes.c_size_t, ctypes.c_char_p, ctypes.c_size_t, ctypes.c_uint64,
                              ctypes.c_size_t, ctypes.POINTER(ctypes.POINTER(Instruction))]
    lib.cs_disasm.restype = ctypes.c_size_t

    def decode(image, addr, length):
        start = image.offset(addr)
        ptr = ctypes.POINTER(Instruction)()
        count = lib.cs_disasm(ctx, image.binary[start:start + length], length, addr, 0, ctypes.byref(ptr))
        try:
            return [(p.address, p.size, p.mnemonic.decode(), p.operands.decode()) for p in ptr[:count]]
        finally:
            lib.cs_free(ptr, ctypes.c_size_t(count))

    return decode


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--game-root", type=Path, required=True)
    parser.add_argument("--build", type=int, choices=FINGERPRINTS, required=True)
    parser.add_argument("--capstone", type=Path, required=True)
    parser.add_argument("--module", action="append", required=True)
    parser.add_argument("--body-span", type=int, default=None, metavar="BYTES",
                        help="Inspect beyond the first unwind entry when a method has multiple regions.")
    parser.add_argument("methods", nargs="+")
    args = parser.parse_args()
    if args.body_span is not None and not 1 <= args.body_span <= 2048:
        parser.error("--body-span must be between 1 and 2048")
    image = Image(args.game_root, args.build)
    decode = disassembler(args.capstone)
    rows = [r for module in args.module for r in image.methods(module)]
    targets = {}
    for name, _, addr in rows:
        if addr:
            targets.setdefault(addr, set()).add(name)
    requested = set(args.methods)
    missing = requested - {name for name, _, addr in rows if addr}
    if missing:
        raise ValueError(f"unresolved method names: {sorted(missing)}")
    for name, token, addr in rows:
        if name not in requested or not addr:
            continue
        rva = addr - image.base
        next_start = min((v for v in targets if v > addr), default=addr + 64)
        limit = min(args.body_span or image.unwind.get(rva, next_start - addr), next_start - addr, 2048)
        print(f"{name} 0x{token:08x} RVA 0x{rva:08x} span={limit}")
        for ip, length, op, operands in decode(image, addr, limit):
            if op == "int3":
                break
            if op in ("call", "jmp") and operands.startswith("0x"):
                names = sorted(targets.get(int(operands, 16), ()))
                if names:
                    operands += " [" + ", ".join(names[:4]) + "]"
            field = re.search(r"\[rip ([+-]) (0x[0-9a-f]+)\]", operands)
            if field:
                offset = int(field[2],16) * (1 if field[1] == "+" else -1)
                literal = image.literal(ip + length + offset)
                if literal:
                    operands += f" [{literal}]"
            print(f"  {ip-image.base:08x} {op} {operands}".rstrip())


if __name__ == "__main__":
    main()
