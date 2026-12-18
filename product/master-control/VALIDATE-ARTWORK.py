#!/usr/bin/env python3
"""Fail-closed validator for the current Master Control 165-key artwork set."""
from __future__ import annotations

import argparse
import hashlib
import json
import sys

try:
    from PIL import Image
except ImportError as exc:  # Fail closed: pixel-level duplicate detection requires decoding.
    raise SystemExit("ARTWORK VALIDATION FAILED: Pillow is required; install with python -m pip install pillow") from exc
from pathlib import Path

PREFIX = "masterhub-asset:"
EXPECTED_PROFILES = 11
KEYS_PER_PROFILE = 15
EXPECTED_ASSETS = EXPECTED_PROFILES * KEYS_PER_PROFILE
PNG_SIGNATURE = b"\x89PNG\r\n\x1a\n"


def fail(message: str) -> None:
    raise SystemExit(f"ARTWORK VALIDATION FAILED: {message}")


def read_json(path: Path):
    try:
        return json.loads(path.read_text(encoding="utf-8-sig"))
    except Exception as exc:
        fail(f"cannot read JSON {path}: {exc}")


def inspect_png(path: Path) -> tuple[int, int, str]:
    """Decode the complete PNG and return dimensions plus a pixel-content digest."""
    try:
        with Image.open(path) as image:
            if image.format != "PNG":
                fail(f"file is not encoded as PNG: {path}")
            image.verify()
        with Image.open(path) as image:
            rgba = image.convert("RGBA")
            rgba.load()
            digest = hashlib.sha256(
                rgba.width.to_bytes(4, "big")
                + rgba.height.to_bytes(4, "big")
                + rgba.tobytes()
            ).hexdigest()
            return rgba.width, rgba.height, digest
    except SystemExit:
        raise
    except Exception as exc:
        fail(f"invalid or undecodable PNG {path}: {exc}")


def main() -> None:
    parser = argparse.ArgumentParser()
    parser.add_argument("--manifest", type=Path, required=True)
    parser.add_argument("--profiles-dir", type=Path, required=True)
    parser.add_argument("--assets-root", type=Path, required=True,
                        help="Directory that contains the StarCitizen/ asset path segment.")
    args = parser.parse_args()

    manifest = read_json(args.manifest)
    profiles = manifest.get("profiles", [])
    summary = manifest.get("summary", {})
    if len(profiles) != EXPECTED_PROFILES:
        fail(f"manifest has {len(profiles)} profiles; expected {EXPECTED_PROFILES}")
    if summary.get("profileCount") != EXPECTED_PROFILES:
        fail("summary.profileCount must be 11")
    if summary.get("physicalKeyCount") != EXPECTED_ASSETS:
        fail("summary.physicalKeyCount must be 165")
    if summary.get("newArtworkRequired") != EXPECTED_ASSETS:
        fail("summary.newArtworkRequired must be 165")
    if summary.get("legacyArtworkReuseApproved") != 0:
        fail("legacyArtworkReuseApproved must remain zero")

    seen_ids: set[str] = set()
    seen_assets: set[str] = set()
    seen_pixels: dict[str, str] = {}
    completed = 0

    # Validate the shipped set by manifest identity, while allowing unrelated user-created profiles.
    shipped_names = {f"{item.get('id', '')}.json" for item in profiles}
    profile_files = sorted(args.profiles_dir.glob("*.json"))
    for candidate in profile_files:
        if candidate.name in shipped_names:
            continue
        custom = read_json(candidate)
        custom_id = custom.get("Id")
        if custom_id in {item.get("id") for item in profiles}:
            fail(f"custom profile {candidate.name} shadows a shipped profile identity: {custom_id}")

    for spec in profiles:
        profile_id = spec.get("id", "")
        if (not profile_id or profile_id in seen_ids or Path(profile_id).name != profile_id
                or "/" in profile_id or "\\" in profile_id):
            fail(f"missing, unsafe, or duplicate profile id: {profile_id!r}")
        seen_ids.add(profile_id)

        key_specs = spec.get("keys", [])
        if len(key_specs) != KEYS_PER_PROFILE:
            fail(f"{profile_id}: manifest has {len(key_specs)} keys, expected 15")

        profile_path = args.profiles_dir / f"{profile_id}.json"
        if not profile_path.is_file():
            fail(f"missing profile definition: {profile_path}")
        profile = read_json(profile_path)
        if profile.get("Id") != profile_id:
            fail(f"{profile_path}: profile Id does not match manifest")
        actual_keys = profile.get("Keys", [])
        if len(actual_keys) != KEYS_PER_PROFILE:
            fail(f"{profile_id}: profile has {len(actual_keys)} keys, expected 15")
        pages = profile.get("Pages", [])
        if len(pages) != 1 or len(pages[0].get("Keys", [])) != KEYS_PER_PROFILE:
            fail(f"{profile_id}: expected one page containing all 15 keys")
        if actual_keys != pages[0]["Keys"]:
            fail(f"{profile_id}: top-level Keys and Pages[0].Keys differ")

        for index, (key_spec, key) in enumerate(zip(key_specs, actual_keys), start=1):
            if key_spec.get("physicalKey") != index or key.get("Index") != index - 1:
                fail(f"{profile_id} key {index}: physical key/index mismatch")
            if key_spec.get("artworkRequired") is not True:
                fail(f"{profile_id} key {index}: artworkRequired must be true")
            if key_spec.get("legacyImageFromOriginalBuild") is True:
                fail(f"{profile_id} key {index}: legacy artwork reuse is prohibited")
            if key.get("Action") != key_spec.get("action"):
                fail(f"{profile_id} key {index}: action differs from manifest")
            if key.get("ActionParameter", "") != key_spec.get("actionParameter", ""):
                fail(f"{profile_id} key {index}: action parameter differs from manifest")

            asset_ref = key_spec.get("proposedAsset", "")
            if not asset_ref.startswith(PREFIX):
                fail(f"{profile_id} key {index}: proposedAsset must use {PREFIX}")
            if asset_ref in seen_assets:
                fail(f"duplicate proposed asset path: {asset_ref}")
            seen_assets.add(asset_ref)

            if key.get("ImagePath") != asset_ref:
                fail(f"{profile_id} key {index}: ImagePath is not mapped to its new manifest asset")
            if key.get("ImagePath", "").startswith("lucide:"):
                fail(f"{profile_id} key {index}: generic Lucide placeholder remains")

            relative = asset_ref[len(PREFIX):]
            asset_root = args.assets_root.resolve()
            asset_path = (asset_root / Path(relative)).resolve()
            if asset_root not in asset_path.parents:
                fail(f"asset path escapes the production asset root: {asset_ref}")
            if not asset_path.is_file():
                fail(f"missing production artwork: {asset_path}")
            width, height, pixel_digest = inspect_png(asset_path)
            if (width, height) != (72, 72):
                fail(f"{asset_path}: dimensions are {width}x{height}, expected 72x72")
            if pixel_digest in seen_pixels:
                fail(f"duplicate decoded image content: {asset_path} duplicates {seen_pixels[pixel_digest]}")
            seen_pixels[pixel_digest] = str(asset_path)
            completed += 1

    if len(seen_ids) != EXPECTED_PROFILES:
        fail("manifest shipped profile identity count is not 11")
    if len(seen_assets) != EXPECTED_ASSETS or completed != EXPECTED_ASSETS:
        fail(f"validated {completed} assets; expected exactly 165")

    asset_root = args.assets_root.resolve()
    all_pngs = {path.resolve() for path in asset_root.rglob("*") if path.is_file() and path.suffix.lower() == ".png"}
    if len(all_pngs) != EXPECTED_ASSETS:
        fail(f"asset tree contains {len(all_pngs)} PNG files; expected exactly 165")
    expected_paths = {
        (asset_root / Path(token[len(PREFIX):])).resolve()
        for token in seen_assets
    }
    if all_pngs != expected_paths:
        fail("asset tree contains unreferenced PNGs or is missing manifest-mapped files")
    if any(path.is_file() and path.suffix.lower() == ".zip" for path in asset_root.rglob("*")):
        fail("legacy artwork archives are not allowed in the production asset tree")

    print("PASS: 11 profiles, 165 unique manifest mappings, 165 present 72x72 PNGs, zero legacy reuse or extra assets.")


if __name__ == "__main__":
    main()
