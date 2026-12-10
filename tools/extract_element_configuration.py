"""Read the pinned build's serialized element configuration without loading Unity."""
import argparse
import hashlib
import json
import mmap
from pathlib import Path
import re
import struct


SHA256 = {
    "globalgamemanagers": "4ca3bc5c068fb63f86e116c8bf21774ae42d034cc267a90eed19cdc7459d2645",
    "globalgamemanagers.assets": "dec366d0bdf0849822907a864bdd942e8a95259f595654d6b382edd1b7c8f068",
    "resources.assets": "8a4b256e789f6b437aad86516fda409f22079b919b4b957883fa76e8ad90a69c",
}
BUILD_ASSETS = {
    27031902: SHA256,
    27205166: {
        "globalgamemanagers": "087566195e2e54e78c72199bcadd7c60cda74206251453a62d464a91090d62fe",
        "globalgamemanagers.assets": SHA256["globalgamemanagers.assets"],
        "resources.assets": "3b52d976574120180e76bed4b0a13e5f8f530fd97ed705bd70f4879dce78e0b8",
    },
}
KEY = "elementeffectconfigurations/elementeffectconfiguration"

# Serialized field order from the original MonoScript and Runtime declarations.
# A PPtr is 12 bytes here, independent of the in-process object field size.
BURN = "BurnDamageFactor NumberOfBurns:i SecondsBetweenBurns"
ACID = "AcidDuration ResistanceReduction"
BOLT = "LightningDamageFactor NumberOfLightningRicochets:i"
CHILL = "ChillDuration ChillDamageFactor"
DARK = "CorruptionDamageFactor CorruptionElementBehaviour:i"
SCHEMA = (
    (1, "Fire", BURN), (2, "FireDouble", BURN), (6, "Acid", ACID),
    (7, "AcidDouble", ACID + " DamageReduction"),
    (8, "AcidFire", BURN + " " + ACID + " AcidFireSplashPrefab:p AcidFireSplashDamageFactor AcidFireSplashRadius"),
    (13, "AcidIce", ACID + " ChillDamageFactor ChillDuration KnockbackForce KnockbackRadius KnockbackDuration AcidIceKnockbackPrefab:p"),
    (3, "Lightning", BOLT), (4, "LightningDouble", BOLT + " ExtraLightningStrikePrefab:p ExtraLightningStrikeDamageFactor"),
    (10, "Ice", CHILL), (15, "Dark", DARK), (16, "DarkDouble", DARK + " CorruptedEnemyCorruptionDamageFactor"),
    (12, "FireIce", BURN + " ChillDamageFactor ChillDuration KnockbackForce KnockbackDuration"),
    (5, "FireLightning", BOLT + " " + BURN + " RicochetBurnDamageFactor"),
    (9, "AcidLightning", ACID + " " + BOLT + " RicochetResistanceReduction"),
    (14, "IceLightning", BOLT + " " + CHILL + " RicochetChillFactor"),
    (17, "DarkFire", "CorruptionDamageFactor " + BURN + " CorruptionElementBehaviour:i"),
    (18, "DarkLightning", "CorruptionDamageFactor " + BOLT + " CorruptionElementBehaviour:i RicochetCorruptionFactor"),
    (19, "AcidDark", "CorruptionDamageFactor " + ACID + " CorruptionElementBehaviour:i"),
    (20, "DarkIce", DARK + " ChillDamageFactor ChillDuration"),
    (11, "IceDouble", CHILL + " FreezeChanceBase FreezeDuration FreezeImmunityDuration"),
)


def aligned(position):
    return (position + 3) & ~3


def text(data, pos):
    length, = struct.unpack_from("<I", data, pos)
    if length > 1024 or pos + 4 + length > len(data):
        raise ValueError("invalid serialized text")
    return data[pos + 4:pos + 4 + length].decode(), aligned(pos + 4 + length)


def object_table(data, *, max_objects=50_000):
    version, = struct.unpack_from(">I", data, 8)
    metadata_size, size, start = struct.unpack_from(">IQQ", data, 20)
    if (version != 22 or data[16] != 0 or size != len(data) or not 48 + metadata_size <= start < size):
        raise ValueError("unexpected serialized file header")
    i = data.find(b"\0", 48, 72) + 1
    if data[48:i - 1] != b"6000.0.74f1":
        raise ValueError("unexpected Unity version")
    _, tree, count = struct.unpack_from("<iBi", data, i)
    if tree or not 0 < count < 2000:
        raise ValueError("unexpected type table")
    i += 9
    types = []
    for _ in range(count):
        class_id, _, script = struct.unpack_from("<iBh", data, i)
        types.append((class_id, script))
        i += 23 + (16 if class_id == 114 else 0)
    count, = struct.unpack_from("<I", data, i)
    i += 4
    if count > max_objects:
        raise ValueError("unexpected object count")
    objects = {}
    for _ in range(count):
        i = aligned(i)
        path, offset, length, type_index = struct.unpack_from("<qQIi", data, i)
        i += 24
        if path in objects or start + offset + length > size or not 0 <= type_index < len(types):
            raise ValueError("invalid object entry")
        objects[path] = (start + offset, length, *types[type_index])
    count, = struct.unpack_from("<I", data, i)
    i += 4
    if count > 2000:
        raise ValueError("unexpected script count")
    scripts = [struct.unpack_from("<iq", data, i + 12 * j) for j in range(count)]
    i += 12 * count
    count, = struct.unpack_from("<I", data, i)
    i += 4
    externals = []
    if count > 128:
        raise ValueError("unexpected external reference count")
    for _ in range(count):
        first = data.find(b"\0", i, start)
        end = data.find(b"\0", first + 21, start)
        if first < 0 or end < 0:
            raise ValueError("unterminated external reference")
        i = first + 21
        externals.append(data[i:end].decode())
        i = end + 1
    return objects, scripts, externals


def extract(game):
    steam = game.parent.parent / "appmanifest_2904000.acf"
    manifest = steam.read_text(encoding="utf-8-sig")
    builds = re.findall(r'"buildid"\s+"([0-9]+)"', manifest)
    if re.findall(r'"appid"\s+"([^"]*)"', manifest) != ["2904000"] or len(builds) != 1:
        raise ValueError("ambiguous Steam manifest")
    build = int(builds[0])
    if build not in BUILD_ASSETS:
        raise ValueError("unexpected Steam build")
    hashes = BUILD_ASSETS[build]
    data_dir = game / "TheSpellBrigade_Data"

    def mapped(name):
        with (data_dir / name).open("rb") as file:
            result = mmap.mmap(file.fileno(), 0, access=mmap.ACCESS_READ)
        if hashlib.sha256(result).hexdigest() != hashes[name]:
            result.close()
            raise ValueError(f"asset fingerprint mismatch: {name}")
        return result

    with mapped("globalgamemanagers") as mgr, mapped("resources.assets") as resources, mapped("globalgamemanagers.assets") as scripts:
        mgr_objects, _, external = object_table(mgr)
        start, length, class_id, _ = mgr_objects[13]
        if class_id != 147:
            raise ValueError("expected ResourceManager")
        index = mgr.find(KEY.encode(), start, start + length)
        if index < start + 4 or mgr.find(KEY.encode(), index + 1, start + length) >= 0:
            raise ValueError("missing or ambiguous resource entry")
        label, cursor = text(mgr, index - 4)
        file_id, object_id = struct.unpack_from("<iq", mgr, cursor)
        if label != KEY or (file_id, object_id) != (7, 13796) or external[file_id - 1] != "resources.assets":
            raise ValueError("unexpected resource route")
        objects, script_ids, external = object_table(resources)
        start, length, kind, index = objects[object_id]
        file_id, script_id = struct.unpack_from("<iq", resources, start + 16)
        if (kind != 114 or not 0 <= index < len(script_ids) or
                script_ids[index] != (file_id, script_id) or (file_id, script_id) != (1, 4846)):
            raise ValueError("unexpected script identity")
        if external[0] != "globalgamemanagers.assets":
            raise ValueError("unexpected script archive")
        registered, _, _ = object_table(scripts)
        script_start, _, script_type, _ = registered[script_id]
        name, pos = text(scripts, script_start)
        class_name, pos = text(scripts, pos + 20)
        ns, pos = text(scripts, pos)
        asm, _ = text(scripts, pos)
        key, cursor = text(resources, start + 28)
        if (script_type, name, class_name, ns, asm, key) != (
            115, "ElementEffectConfiguration", "ElementEffectConfiguration", "", "Runtime", "ElementEffectConfiguration"
        ):
            raise ValueError("unexpected MonoScript declaration")
        values = []
        for element, variant, fields in SCHEMA:
            row = {}
            for field in fields.split():
                label, _, kind = field.partition(":")
                if kind == "p":
                    file, ref = struct.unpack_from("<iq", resources, cursor)
                    if file != 0 or ref not in objects:
                        raise ValueError(f"unresolved prefab reference for {label}")
                    row[label] = {"asset_path_id": ref}
                    cursor += 12
                else:
                    row[label], = struct.unpack_from("<i" if kind == "i" else "<f", resources, cursor)
                    cursor += 4
            values.append({"id": element, "element": variant, "configuration": row})
        if cursor != start + length:
            raise ValueError("schema does not consume the exact object")
        return {"steam_build": build, "asset_sha256": hashes, "resource_key": KEY,
                "object_path_id": object_id, "object_size": length, "mono_script_path_id": script_id,
                "elements": sorted(values, key=lambda row: row["id"])}


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("game_root", type=Path)
    args = parser.parse_args()
    print(json.dumps(extract(args.game_root), indent=2))
