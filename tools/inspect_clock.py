"""Inspect selected IL2CPP method bodies for the verified SI-T003 build."""

import argparse
from pathlib import Path
import ctypes as c
import struct

parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument("--game-root", type=Path, required=True)
parser.add_argument("--capstone", type=Path, required=True, help="Path to the verified bundle's Capstone 4 DLL")
parser.add_argument("methods", nargs="+", help="Methods in TypeName.MethodName form")
args = parser.parse_args()
game = args.game_root
binary = (game / "GameAssembly.dll").read_bytes()
meta = (game / "TheSpellBrigade_Data/il2cpp_data/Metadata/global-metadata.dat").read_bytes()
import hashlib
expected = (
    "bf596fbc2b6ac13f55e285564bbd5fa5ca2cf5624f656c604208eafee9623b19",
    "eea7bf1417fbe211d39c85157174a4e27e6f0f1ae3e6988f42113eefbab56642",
)
if tuple(hashlib.sha256(data).hexdigest() for data in (binary, meta)) != expected:
    raise ValueError("Build fingerprints changed. Revalidate metadata and PE mappings.")
def u(data, pos, fmt="I"):
    return struct.unpack_from("<"+fmt, data, pos)[0]
pe = u(binary, 60)
base = u(binary, pe+48, "Q")
sections = []
for i in range(u(binary, pe+6, "H")):
    p = pe+24+u(binary,pe+20,"H")+40*i
    _, rva, size, raw = struct.unpack_from("<4I",binary,p+8)
    sections.append((base+rva,raw,size))
def filepos(va):
    return next(raw+va-start for start,raw,size in sections if start<=va<start+size)
def va_at(rawpos):
    return next(start+rawpos-raw for start,raw,size in sections if raw<=rawpos<raw+size)
def hits(needle):
    pos=binary.find(needle)
    while pos>=0:
        yield pos
        pos=binary.find(needle,pos+1)
def module_table(name):
    candidates=[]
    for textpos in hits(name.encode()+b"\0"):
        for p in hits(struct.pack("<Q",va_at(textpos))):
            count=u(binary,p+8,"Q")
            if not 0<count<200000: continue
            try: table=filepos(u(binary,p+16,"Q"))
            except StopIteration: continue
            candidates.append((table,count))
    if len(candidates)!=1: raise ValueError((name,candidates))
    return candidates[0]
def name_at(i):
    pos=u(meta,24)+i
    return meta[pos:meta.index(0,pos)].decode()
class Insn(c.Structure):
    _fields_=[("id",c.c_uint),("address",c.c_uint64),("size",c.c_ushort),("bytes",c.c_ubyte*16),("mnemonic",c.c_char*32),("operands",c.c_char*160),("detail",c.c_void_p)]
lib = c.CDLL(str(args.capstone.resolve(strict=True)))
assert lib.cs_version(None,None)>>8==4
handle=c.c_size_t()
assert lib.cs_open(3,8,c.byref(handle))==0
lib.cs_disasm.argtypes=[c.c_size_t,c.c_char_p,c.c_size_t,c.c_uint64,c.c_size_t,c.POINTER(c.POINTER(Insn))]
lib.cs_disasm.restype=c.c_size_t
def decode(addr,length):
    ptr=c.POINTER(Insn)()
    p=filepos(addr)
    count=lib.cs_disasm(handle,binary[p:p+length],length,addr,0,c.byref(ptr))
    try: return [(x.address,x.mnemonic.decode(),x.operands.decode()) for x in ptr[:count]]
    finally: lib.cs_free(ptr,c.c_size_t(count))
table,count=module_table("Runtime.dll")
methods={}
image_rows = range(u(meta,172)//40)
image = next(u(meta,168)+40*i for i in image_rows if name_at(u(meta,u(meta,168)+40*i))=="Runtime.dll")
first = u(meta,image+8)
for i in range(first, first+u(meta,image+12)):
    pos=u(meta,160)+88*i
    cls=name_at(u(meta,pos))
    if cls not in {"RunManager","ObjectiveDeterminer","RunConfiguration","ObjectiveDirector","IRunManager"}: continue
    for j in range(u(meta,pos+64,"H")):
        row=u(meta,48)+36*(u(meta,pos+36)+j)
        token=u(meta,row+24)
        assert u(meta,row+4)==i and token>>24==6 and 0<token%2**24<=count
        addr=u(binary,table+8*((token&0xffffff)-1),"Q")
        if addr: methods[cls+"."+name_at(u(meta,row))]=addr
names={v:k for k,v in methods.items()}
for key in args.methods:
    addr=methods[key]
    end=min(v for v in struct.unpack_from("<"+"Q"*count,binary,table) if v>addr)
    print(key,hex(addr-base),"range",end-addr)
    for ip,op,operands in decode(addr,min(end-addr,8192)):
        if operands.startswith("0x") and (op=="call" or op.startswith("j")):
            operands+=" "+names.get(int(operands,16),"")
        if op=="lea" and "rip + 0x" in operands:
            delta=int(operands.split("rip + ")[1].split("]")[0],16)
            try:
                p=filepos(ip+7+delta)
                label=binary[p:p+96].split(b"\0")[0]
                if label.startswith(b"UnityEngine"): operands+=" "+label.decode()
            except StopIteration: pass
        if op=="int3": continue
        print(hex(ip-base),op,operands)
