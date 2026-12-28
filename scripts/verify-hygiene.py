#!/usr/bin/env python3
import argparse
import re
import subprocess
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
CLIENT = ROOT / "VictorHaven.TP.Client"
ASSETS = CLIENT / "Assets"

PROJECT_ASSET_ROOTS = [
    ASSETS / "Scenes",
    ASSETS / "Addressables",
    ASSETS / "Audio",
    ASSETS / "UI",
    ASSETS / "Scripts",
    ASSETS / "Settings",
    ASSETS / "Tests",
]

VENDOR_ROOTS = (
    "VictorHaven.TP.Client/Assets/Layer Lab/",
    "VictorHaven.TP.Client/Assets/Plugins/",
)

TEXT_SCAN_ROOTS = [
    ROOT / "docs",
    ROOT / "scripts",
    ROOT / ".agents",
    ASSETS / "Scripts",
    ASSETS / "Tests",
    ASSETS / "UI",
]
TEXT_EXTENSIONS = {".cs", ".uxml", ".uss", ".md", ".asmdef", ".py"}
UNITY_YAML_WHITESPACE_EXCLUDES = (
    ":(exclude)*.meta",
    ":(exclude)*.unity",
    ":(exclude)*.prefab",
    ":(exclude)*.asset",
    ":(exclude)*.spriteatlasv2",
    ":(exclude)*.mat",
    ":(exclude)*.controller",
    ":(exclude)*.anim",
    ":(exclude)*.overrideController",
)

GUID_PATTERN = re.compile(r"^guid:\s*([0-9a-fA-F]{32})\s*$", re.MULTILINE)
TODO_COMMENT_PATTERN = re.compile(r"(?://|/\*)\s*TODO\b", re.IGNORECASE)
CORE_UNITY_PATTERN = re.compile(
    r"^\s*using\s+(?:UnityEngine|UnityEditor)\b|\bUnityEngine\.Debug\.|\bDebug\.Log(?:Warning|Error|Exception|Assertion)?\b",
    re.MULTILINE,
)
MD_HEADING_PATTERN = re.compile(r"^(#{1,6})\s+")
MD_LINK_PATTERN = re.compile(r"\[[^\]]*\]\(([^)#\s]+)(?:#[^)]*)?\)")


def rel(path: Path) -> str:
    return path.relative_to(ROOT).as_posix()


def read_guid(meta_path: Path) -> str | None:
    content = meta_path.read_text(encoding="utf-8", errors="replace")
    match = GUID_PATTERN.search(content)
    return match.group(1).lower() if match else None


def check_git_whitespace(errors: list[str]) -> None:
    result = subprocess.run(
        ["git", "diff", "HEAD", "--check", "--", ".", *UNITY_YAML_WHITESPACE_EXCLUDES],
        cwd=ROOT,
        capture_output=True,
        text=True,
        check=False,
    )
    if result.returncode != 0 or result.stdout.strip():
        output = (result.stdout + result.stderr).strip()
        errors.append(f"[whitespace] git diff HEAD --check failed:\n{output}")


def check_text_files(errors: list[str], include_ko: bool) -> None:
    ko_root = ROOT / "docs" / "ko"
    targets: list[Path] = [ROOT / "AGENTS.md", ROOT / "README.md"]
    for scan_root in TEXT_SCAN_ROOTS:
        if not scan_root.exists():
            continue
        for path in sorted(scan_root.rglob("*")):
            if path.is_file() and path.suffix in TEXT_EXTENSIONS:
                if not include_ko and ko_root in path.parents:
                    continue
                targets.append(path)

    for path in targets:
        if not path.exists():
            continue
        raw = path.read_bytes()
        if b"\r\n" in raw:
            errors.append(f"[line-ending] CRLF found in {rel(path)}")
        if raw and not raw.endswith(b"\n"):
            errors.append(f"[eof-newline] Missing trailing newline in {rel(path)}")


def check_meta_and_guids(errors: list[str]) -> None:
    vendor_guids: dict[str, str] = {}
    layer_lab = ASSETS / "Layer Lab"
    if layer_lab.exists():
        for meta_path in sorted(layer_lab.rglob("*.meta")):
            guid = read_guid(meta_path)
            if guid:
                vendor_guids[guid] = rel(meta_path)

    project_guids: dict[str, str] = {}
    for asset_root in PROJECT_ASSET_ROOTS:
        if not asset_root.exists():
            continue
        for path in sorted(asset_root.rglob("*")):
            if path.name.startswith("."):
                continue
            if path.suffix == ".meta":
                target = path.with_name(path.name[:-5])
                if not target.exists():
                    errors.append(f"[meta-orphan] Orphaned meta file: {rel(path)}")
                    continue
                guid = read_guid(path)
                if not guid:
                    errors.append(f"[meta-guid] Missing or invalid guid in {rel(path)}")
                    continue
                if guid in project_guids:
                    errors.append(
                        f"[meta-guid] Duplicate guid {guid}: {project_guids[guid]} and {rel(path)}"
                    )
                else:
                    project_guids[guid] = rel(path)
                if guid in vendor_guids:
                    errors.append(
                        f"[meta-guid] Project guid {guid} collides with vendor {vendor_guids[guid]}: {rel(path)}"
                    )
            else:
                expected_meta = path.with_name(path.name + ".meta")
                if not expected_meta.exists():
                    errors.append(f"[meta-missing] Missing meta file for {rel(path)}")

    for stray_scene in sorted(ASSETS.rglob("InitTestScene*.unity")):
        errors.append(f"[stray-scene] Stray TestRunner scene found: {rel(stray_scene)}")


def check_vendor_immutability(errors: list[str]) -> None:
    result = subprocess.run(
        ["git", "status", "--porcelain", "-uall"],
        cwd=ROOT,
        capture_output=True,
        text=True,
        check=True,
    )
    for line in result.stdout.splitlines():
        if len(line) < 4:
            continue
        path_part = line[3:].strip()
        if " -> " in path_part:
            candidates = [part.strip().strip('"') for part in path_part.split(" -> ")]
        else:
            candidates = [path_part.strip('"')]
        for candidate in candidates:
            normalized = candidate.replace("\\", "/")
            if any(normalized.startswith(prefix) for prefix in VENDOR_ROOTS):
                errors.append(f"[vendor-immutable] Vendor path modified: {normalized}")


def check_forbidden_code_patterns(errors: list[str]) -> None:
    scripts_root = ASSETS / "Scripts"
    if not scripts_root.exists():
        return
    core_root = scripts_root / "Core"
    for cs_file in sorted(scripts_root.rglob("*.cs")):
        text = cs_file.read_text(encoding="utf-8")
        if "StartCoroutine(" in text:
            errors.append(f"[forbidden-api] StartCoroutine found in {rel(cs_file)}")
        if "Task.Run(" in text:
            errors.append(f"[forbidden-api] Task.Run found in {rel(cs_file)}")
        if TODO_COMMENT_PATTERN.search(text):
            errors.append(f"[forbidden-comment] TODO comment found in {rel(cs_file)}")
        if core_root in cs_file.parents and CORE_UNITY_PATTERN.search(text):
            errors.append(f"[core-boundary] Unity/Debug reference found in Core: {rel(cs_file)}")


def heading_levels(path: Path) -> list[int]:
    levels: list[int] = []
    in_fence = False
    for line in path.read_text(encoding="utf-8").splitlines():
        if line.strip().startswith("```"):
            in_fence = not in_fence
            continue
        if not in_fence:
            match = MD_HEADING_PATTERN.match(line)
            if match:
                levels.append(len(match.group(1)))
    return levels


def check_ko_parity(errors: list[str]) -> None:
    docs_root = ROOT / "docs"
    ko_root = docs_root / "ko"
    primaries: list[Path] = [ROOT / "AGENTS.md", ROOT / "README.md"]
    if docs_root.exists():
        for md_file in sorted(docs_root.rglob("*.md")):
            if "ko" not in md_file.relative_to(docs_root).parts:
                primaries.append(md_file)

    expected_ko: set[Path] = set()
    for primary in primaries:
        if not primary.exists():
            continue
        rel_path = primary.relative_to(ROOT)
        ko_rel = rel_path.relative_to("docs") if rel_path.parts[0] == "docs" else rel_path
        ko_path = ko_root / ko_rel
        expected_ko.add(ko_path)
        if not ko_path.exists():
            errors.append(f"[docs-parity] Missing Korean translation: {rel(ko_path)} for {rel(primary)}")
            continue
        p_levels = heading_levels(primary)
        k_levels = heading_levels(ko_path)
        if p_levels != k_levels:
            errors.append(
                f"[docs-parity] Heading mismatch between {rel(primary)} {p_levels} and {rel(ko_path)} {k_levels}"
            )

    if ko_root.exists():
        for ko_file in sorted(ko_root.rglob("*.md")):
            if ko_file not in expected_ko:
                errors.append(f"[docs-parity] Orphaned Korean translation: {rel(ko_file)}")


def check_readme_links(errors: list[str]) -> None:
    docs_root = ROOT / "docs"
    readme = ROOT / "README.md"
    if readme.exists():
        readme_text = readme.read_text(encoding="utf-8")
        linked_paths: set[Path] = set()
        for match in MD_LINK_PATTERN.finditer(readme_text):
            target = match.group(1)
            if "://" in target or target.startswith("mailto:"):
                continue
            resolved = (readme.parent / target).resolve()
            linked_paths.add(resolved)
            if not resolved.exists():
                errors.append(f"[readme-link] Broken link in README.md: {target}")

        specs_dir = docs_root / "specs"
        if specs_dir.exists():
            for spec_file in sorted(specs_dir.glob("*.md")):
                if spec_file.resolve() not in linked_paths:
                    errors.append(f"[readme-link] Unindexed spec in README.md: {rel(spec_file)}")

        scripts_dir = ROOT / "scripts"
        if scripts_dir.exists():
            for script_file in sorted(scripts_dir.iterdir()):
                if script_file.is_file() and not script_file.name.startswith("."):
                    if script_file.resolve() not in linked_paths:
                        errors.append(f"[readme-link] Unindexed script in README.md: {rel(script_file)}")


def parse_args() -> argparse.Namespace:
    parser = argparse.ArgumentParser(
        description="Verify repository hygiene, Unity .meta/GUID integrity, vendor isolation, and README links."
    )
    parser.add_argument(
        "--check-ko-parity",
        action="store_true",
        help="Also verify LF/EOF newlines in docs/ko/** and 1:1 file/heading parity against English primary docs.",
    )
    return parser.parse_args()


def main() -> int:
    args = parse_args()
    errors: list[str] = []
    check_git_whitespace(errors)
    check_text_files(errors, include_ko=args.check_ko_parity)
    check_meta_and_guids(errors)
    check_vendor_immutability(errors)
    check_forbidden_code_patterns(errors)
    check_readme_links(errors)
    if args.check_ko_parity:
        check_ko_parity(errors)

    if errors:
        for error in errors:
            print(error, file=sys.stderr)
        print(f"Hygiene verification FAILED ({len(errors)} violation(s)).", file=sys.stderr)
        return 1

    print("Hygiene verification PASSED (0 violations).")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
