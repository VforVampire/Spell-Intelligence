"""Verify the bounded enemy prefab chains in the pinned Steam build's serialized assets."""
import argparse
import hashlib
import json
import mmap
from contextlib import ExitStack
from pathlib import Path
import re
import struct

from extract_element_configuration import BUILD_ASSETS, object_table, text


BUILD = 27205166
HASHES = BUILD_ASSETS[BUILD] | {
    "sharedassets0.assets": "b82ab65f0938e34aa4c7da94411238387f28959866da65968cf1c7ee28f7d15c",
}
# Only these entries are inspected. No prefab or game bytes are written.
EXPECTED = {
    0: "Enemy_Crabling", 1: "Enemy_FleshCrab", 2: "Enemy_Tripod", 3: "Enemy_Snipjaw",
    4: "Enemy_TeethyWorm", 13: "Enemy_BabyWorm", 16: "Enemy_LineEvent", 42: "Enemy_MindFlayer",
}
NETWORK_OBJECT = ("NetworkObject", "Unity.Netcode", "Unity.Netcode.Runtime")


def require(condition, message):
    if not condition:
        raise ValueError(message)


def pointer(data, cursor=0):
    file, path = struct.unpack_from("<iq", data, cursor)
    require(file == 0 and path > 0, "expected a same-file object reference")
    return path


def extract(game):
    manifest = (game.parent.parent / "appmanifest_2904000.acf").read_text(encoding="utf-8-sig")
    require(re.findall(r'"appid"\s+"([^"]*)"', manifest) == ["2904000"] and
            re.findall(r'"buildid"\s+"([^"]*)"', manifest) == [str(BUILD)], "wrong Steam manifest")
    with ExitStack() as stack:
        maps = {}
        for filename, sha256 in HASHES.items():
            path = game / "TheSpellBrigade_Data" / filename
            stream = stack.enter_context(path.open("rb"))
            data = stack.enter_context(mmap.mmap(stream.fileno(), 0, access=mmap.ACCESS_READ))
            require(hashlib.sha256(data).hexdigest() == sha256, "fingerprint mismatch: " + filename)
            maps[filename] = data

        data = maps["sharedassets0.assets"]
        script_data = maps["globalgamemanagers.assets"]
        objects, refs, externals = object_table(data, max_objects=200_000)
        scripts, _, _ = object_table(script_data)

        def script_name(file, path):
            require(0 < file <= len(externals) and externals[file - 1] == "globalgamemanagers.assets",
                    "unexpected MonoScript reference")
            start, _, kind, _ = scripts[path]
            require(kind == 115, "expected a MonoScript")
            _, cursor = text(script_data, start)
            klass, cursor = text(script_data, cursor + 20)
            namespace, cursor = text(script_data, cursor)
            assembly, _ = text(script_data, cursor)
            return klass, namespace, assembly

        def behaviour(path):
            start, size, kind, script_index = objects[path]
            require(kind == 114 and 0 <= script_index < len(refs), "expected a MonoBehaviour")
            record = data[start:start + size]
            # Unity MonoBehaviour header has a GameObject PPtr, aligned enabled flag,
            # MonoScript PPtr and serialized name before the script fields.
            script = struct.unpack_from("<iq", record, 16)
            require(script == refs[script_index], "MonoScript and serialized type disagree")
            _, cursor = text(record, 28)
            return record, cursor, script_name(*script)

        registry_path = 149213
        registry, cursor, klass = behaviour(registry_path)
        require(klass == ("EnemyPrefabRegistry", "", "Runtime") and
                text(registry, 28)[0] == "EnemyPrefabRegistry", "wrong registry object")
        count, = struct.unpack_from("<i", registry, cursor)
        cursor += 4
        entry = struct.Struct("<iiq")
        require(0 < count <= 44 and len(registry) == cursor + count * entry.size, "unexpected registry layout")
        entries = list(entry.iter_unpack(registry[cursor:]))
        require(len({archetype for archetype, _, _ in entries}) == count, "duplicate registry archetype")
        result = {}
        for archetype, file, network in entries:
            if archetype not in EXPECTED:
                continue
            require(file == 0 and network > 0, "unexpected network prefab reference")
            root_component, _, network_type = behaviour(network)
            require(network_type == NETWORK_OBJECT, "unexpected network prefab class")
            root = pointer(root_component)
            start, size, kind, _ = objects[root]
            require(kind == 1, "expected a GameObject")
            game_object = data[start:start + size]
            components, = struct.unpack_from("<i", game_object)
            require(0 < components <= 32, "unexpected root component count")
            cursor = 4
            component_paths = []
            for _ in range(components):
                component_paths.append(pointer(game_object, cursor))
                cursor += 12
            name, _ = text(game_object, cursor + 4)  # Skip the serialized layer.
            require(name == EXPECTED[archetype] and network in component_paths, "unexpected root name or network link")
            component_scripts = {
                component: behaviour(component)[2]
                for component in component_paths if objects[component][2] == 114
            }
            enemy, = (component for component, script in component_scripts.items() if script == ("Enemy", "", "Runtime"))
            record, cursor, _ = behaviour(enemy)
            # Enemy stores enum, visuals PPtr, Hitbox PPtr, and configured contact.
            enemy_type, = struct.unpack_from("<i", record, cursor)
            hitbox = pointer(record, cursor + 4 + 12)
            contact, = struct.unpack_from("<f", record, cursor + 4 + 12 + 12)
            require(enemy_type == archetype and pointer(record) == root, "enemy identity mismatch")
            record, cursor, hitbox_type = behaviour(hitbox)
            # After HitboxType, read Hitbox.HealthContainer.
            health = pointer(record, cursor + 4)
            require(hitbox_type == ("Hitbox", "", "Runtime") and pointer(record) == root and
                    hitbox in component_paths and health in component_paths, "hitbox links do not share network root")
            record, _, health_type = behaviour(health)
            require(pointer(record) == root, "health is on a different network root")
            result[str(archetype)] = {
                "prefab": name, "network_object": network, "root": root, "enemy": enemy,
                "hitbox": hitbox, "health": health, "health_class": health_type[0],
                "configured_contact": contact,
                "root_mono_behaviours": [script[0] for script in component_scripts.values()],
            }

    require(set(result) == {str(archetype) for archetype in EXPECTED}, "missing expected registry archetype")
    for archetype in (1, 2, 3):
        row = result[str(archetype)]
        require(row["health_class"] == "EnemyHealthContainer" and
                row["root_mono_behaviours"] == result["0"]["root_mono_behaviours"],
                "admitted enemy differs from the exact ordinary receiver family")
    require(result["42"]["health_class"] == "MindFlayerHealthContainer", "expected derived receiver exclusion")
    return {"steam_build": BUILD, "assets_sha256": HASHES, "registry": registry_path, "prefabs": result}


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("game", type=Path, help="Installed The Spell Brigade directory")
    args = parser.parse_args()
    print(json.dumps(extract(args.game), indent=2))
