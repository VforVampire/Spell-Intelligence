"""Package, install, update, roll back and uninstall Spell Intelligence.

The package holds only our plugin, this script and the guides. Loader, interop and game files are
never packaged: the installer takes them as local inputs and checks them against the manifest.
Rollback is `update` with an older package.
"""
import argparse
import hashlib
import json
import re
import shutil
import subprocess
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
PLUGIN = "BepInEx/plugins/SpellIntelligence/"
BINARIES = ("SpellIntelligence.Probe.dll", "SpellIntelligence.Probe.pdb")
LOADER_CONFIG = "BepInEx/config/BepInEx.cfg"
PLUGIN_CONFIG = "BepInEx/config/spellintelligence.clock.probe.cfg"
# Written by the loader or the game at run time, so uninstall removes them whatever their content.
GENERATED = re.compile(r"BepInEx/(cache/.*|config/BepInEx\.cfg|config/spellintelligence\.clock\.probe\.cfg"
                       r"|LogOutput(\.\d+)?\.log|ErrorLog\.log)")


class Refused(Exception):
    pass


def require(condition, message):
    if not condition:
        raise Refused(message)


def sha(data):
    return hashlib.sha256(data).hexdigest()


def file_sha(path):
    return sha(path.read_bytes())


def tree(folder):
    require(folder.is_dir(), f"Missing folder: {folder}")
    return {p.relative_to(folder).as_posix(): p for p in sorted(folder.rglob("*")) if p.is_file()}


def input_files(loader, interop):
    """Game-relative path to local source file, for everything that is not ours."""
    files = tree(loader)
    for name in ("interop", "unity-libs"):
        files.update({f"BepInEx/{name}/{rel}": p for rel, p in tree(interop / name).items()})
    return files


def game_is_running():
    tasks = subprocess.run(["tasklist"], capture_output=True, text=True, errors="replace", check=True).stdout
    return "thespellbrigade" in tasks.lower()


def read_json(path):
    require(path.is_file(), f"Missing file: {path}")
    return json.loads(path.read_text(encoding="utf-8-sig"))


def write_json(path, value):
    path.write_text(json.dumps(value, indent=1), encoding="utf-8")


def load_package(package):
    manifest = read_json(package / "manifest.json")
    for name, expected in manifest["files"].items():
        require((package / name).is_file() and file_sha(package / name) == expected,
                f"Package file is missing or changed: {name}")
    return manifest


def check_game(game, manifest):
    require(not game_is_running(), "Close the game first.")
    assembly = game / "GameAssembly.dll"
    require(assembly.is_file() and file_sha(assembly) == manifest["game_assembly_sha256"],
            f"This package is for Steam build {manifest['steam_build']}. The installed game differs.")


def make_package(build, loader, interop, out, source=ROOT):
    version = re.search(r"<Version>([^<]+)</Version>",
                        (source / "src/SpellIntelligence.Probe/SpellIntelligence.Probe.csproj").read_text("utf-8-sig"))
    gate = (source / "src/SpellIntelligence.Probe/ProbePlugin.cs").read_text("utf-8-sig")
    steam_build = re.search(r'buildid\W+s\+\W+(\d+)', gate)
    assembly = re.search(r'"GameAssembly\.dll"\),\s*"([0-9a-f]{64})"', gate)
    require(version and steam_build and assembly, "Could not read the version or build gate from the source.")
    dll = (build / BINARIES[0]).read_bytes()
    require(version[1].encode("utf-16-le") in dll, f"The built DLL is not version {version[1]}.")
    revision = subprocess.run(["git", "-C", str(source), "rev-parse", "HEAD"], capture_output=True, text=True)
    dirty = subprocess.run(["git", "-C", str(source), "status", "--porcelain", "--", "src"],
                           capture_output=True, text=True)

    require(not out.exists(), f"Package folder already exists: {out}")
    payload = {name: build / name for name in BINARIES}
    payload["spell_intelligence_release.py"] = source / "tools/spell_intelligence_release.py"
    payload["Set-SpellIntelligenceView.ps1"] = source / "tools/Set-SpellIntelligenceView.ps1"
    payload["RELEASE_GUIDE.md"] = source / "docs/RELEASE_GUIDE.md"
    inputs = input_files(loader, interop)
    out.mkdir(parents=True)
    for name, path in payload.items():
        shutil.copyfile(path, out / name)
    write_json(out / "manifest.json", {
        "version": version[1],
        "steam_build": int(steam_build[1]),
        "game_assembly_sha256": assembly[1],
        "source_revision": revision.stdout.strip() or None,
        "source_has_uncommitted_changes": bool(dirty.stdout.strip()),
        "files": {name: file_sha(out / name) for name in payload},
        "inputs": {rel: file_sha(path) for rel, path in inputs.items()},
    })
    return out


def check_inputs(inputs, manifest):
    require(set(inputs) == set(manifest["inputs"]), "Loader or interop file list differs from the package.")
    changed = [rel for rel, path in inputs.items() if file_sha(path) != manifest["inputs"][rel]]
    require(not changed, f"Loader or interop files differ from the package: {changed[:5]}")


def patched_loader_config(data):
    """Keep the loader offline: no interop regeneration, no library download, no console window."""
    for old, new in ((b"UpdateInteropAssemblies = true", b"UpdateInteropAssemblies = false"),
                     (b"UnityBaseLibrariesSource = https://unity.bepinex.dev/libraries/{VERSION}.zip",
                      b"UnityBaseLibrariesSource = 6000.0.74.zip")):
        require(data.count(old) == 1, f"Unexpected BepInEx.cfg, missing: {old.decode()}")
        data = data.replace(old, new)
    parts = data.split(b"[Logging.Console]")
    require(len(parts) == 2 and b"\nEnabled = true" in parts[1], "Unexpected BepInEx.cfg console section.")
    return parts[0] + b"[Logging.Console]" + parts[1].replace(b"\nEnabled = true", b"\nEnabled = false", 1)


def snapshot(game):
    return {rel: [p.stat().st_size, p.stat().st_mtime_ns] for rel, p in tree(game).items()}


def install(package, game, loader, interop, record):
    manifest = load_package(package)
    check_game(game, manifest)
    require(not record.exists(), f"Record already exists: {record}")
    inputs = input_files(loader, interop)
    check_inputs(inputs, manifest)
    files = {rel: path.read_bytes() for rel, path in inputs.items()}
    files[LOADER_CONFIG] = patched_loader_config(files[LOADER_CONFIG])
    files.update({PLUGIN + name: (package / name).read_bytes() for name in BINARIES})
    roots = sorted({rel.split("/")[0] for rel in files})
    present = [name for name in roots if (game / name).exists()]
    require(not present, f"Loader files already exist and are not overwritten: {present}")
    before = snapshot(game)
    record.parent.mkdir(parents=True, exist_ok=True)
    # The record is written first, so a failed copy can still be uninstalled.
    write_json(record, {"game": str(game), "version": manifest["version"], "roots": roots, "before": before,
                        "files": {rel: sha(data) for rel, data in files.items()}})
    for rel, data in files.items():
        target = game / rel
        target.parent.mkdir(parents=True, exist_ok=True)
        with target.open("xb") as stream:
            stream.write(data)
    (game / "BepInEx/patchers").mkdir(exist_ok=True)
    require(all(file_sha(game / rel) == sha(data) for rel, data in files.items()), "Verification failed.")
    after = snapshot(game)
    require({k: v for k, v in after.items() if k not in files} == before, "Original game files changed.")
    return f"Installed {manifest['version']}: {len(files)} files added, {len(before)} original files unchanged."


def update(package, record, backup):
    manifest = load_package(package)
    state = read_json(record)
    game = Path(state["game"])
    check_game(game, manifest)
    for rel, expected in manifest["inputs"].items():
        require(rel == LOADER_CONFIG or state["files"].get(rel, "").lower() == expected,
                f"This package needs other loader or interop files ({rel}). Uninstall, then install.")
    for name in BINARIES:
        installed = game / (PLUGIN + name)
        require(installed.is_file() and file_sha(installed) == state["files"][PLUGIN + name].lower(),
                f"Installed file was changed by someone else, nothing replaced: {name}")
    require(not backup.exists(), f"Backup folder already exists: {backup}")
    backup.mkdir(parents=True)
    for name in BINARIES:
        shutil.copyfile(game / (PLUGIN + name), backup / name)
    shutil.copyfile(record, backup / "install-record.json")
    if (game / PLUGIN_CONFIG).is_file():
        shutil.copyfile(game / PLUGIN_CONFIG, backup / Path(PLUGIN_CONFIG).name)
    for name in BINARIES:
        shutil.copyfile(package / name, game / (PLUGIN + name))
        state["files"][PLUGIN + name] = manifest["files"][name]
    previous, state["version"] = state.get("version", "unknown"), manifest["version"]
    write_json(record, state)
    require(all(file_sha(game / (PLUGIN + n)) == manifest["files"][n] for n in BINARIES), "Verification failed.")
    return f"Replaced {previous} with {manifest['version']}. Settings kept. Previous files are in {backup}."


def uninstall(record):
    state = read_json(record)
    game = Path(state["game"])
    require(not game_is_running(), "Close the game first.")
    known = {rel: digest.lower() for rel, digest in state["files"].items()}
    saved = record.with_name(Path(PLUGIN_CONFIG).name + ".saved")
    if (game / PLUGIN_CONFIG).is_file():
        shutil.copyfile(game / PLUGIN_CONFIG, saved)
    kept = []
    for root in state["roots"]:
        require(root not in ("", ".", "..") and "/" not in root and "\\" not in root, f"Bad record root: {root}")
        top = game / root
        if top.is_file():
            found = [top]
        elif top.is_dir():
            found = [p for p in top.rglob("*") if p.is_file()]
        else:
            continue
        for path in found:
            rel = path.relative_to(game).as_posix()
            if GENERATED.fullmatch(rel) or known.get(rel) == file_sha(path):
                path.unlink()
            else:
                kept.append(rel)
        if top.is_dir():
            for folder in sorted((p for p in top.rglob("*") if p.is_dir()), key=lambda p: -len(p.parts)):
                if not any(folder.iterdir()):
                    folder.rmdir()
            if not any(top.iterdir()):
                top.rmdir()
    if kept:
        return "Kept, not ours or changed:\n" + "\n".join(sorted(kept))
    return "Removed. No loader files remain."


def main(argv=None):
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    commands = parser.add_subparsers(dest="command", required=True)
    for name, options in (("package", ("build", "loader", "interop", "out")),
                          ("install", ("package", "game", "loader", "interop", "record")),
                          ("update", ("package", "record", "backup")),
                          ("uninstall", ("record",))):
        command = commands.add_parser(name)
        for option in options:
            command.add_argument("--" + option, type=Path, required=True)
    arguments = vars(parser.parse_args(argv))
    command = arguments.pop("command")
    try:
        result = {"package": make_package, "install": install, "update": update,
                  "uninstall": uninstall}[command](**arguments)
    except Refused as error:
        print(f"Refused: {error}", file=sys.stderr)
        return 1
    print(f"Package written to {result}" if command == "package" else result)
    return 0


if __name__ == "__main__":
    sys.exit(main())
