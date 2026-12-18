#!/usr/bin/env python3
"""Negative tests for the fail-closed Master Control artwork validator."""
from __future__ import annotations

import json
import shutil
import subprocess
import sys
import tempfile
import unittest
import zipfile
from pathlib import Path

from PIL import Image

REPO = Path(__file__).resolve().parents[1]
VALIDATOR = REPO / "VALIDATE-ARTWORK.py"


def make_fixture(root: Path) -> tuple[Path, Path, Path]:
    manifest_path = root / "Artwork" / "ARTWORK-MANIFEST.json"
    profiles_dir = root / "Profiles"
    assets_root = root / "assets"
    manifest_path.parent.mkdir(parents=True)
    profiles_dir.mkdir(parents=True)
    profiles = []
    number = 0
    for profile_index in range(11):
        profile_id = f"profile-{profile_index:02d}"
        keys = []
        profile_keys = []
        for key_index in range(15):
            number += 1
            filename = f"{key_index + 1:02d}_KEY.png"
            token = f"masterhub-asset:StarCitizen/{profile_id}/{filename}"
            keys.append({
                "physicalKey": key_index + 1,
                "label": f"KEY {key_index + 1}",
                "action": "Hotkey",
                "actionParameter": f"F{key_index + 1}",
                "proposedAsset": token,
                "artworkRequired": True,
                "legacyImageFromOriginalBuild": False,
            })
            profile_keys.append({
                "Index": key_index,
                "Action": "Hotkey",
                "ActionParameter": f"F{key_index + 1}",
                "ImagePath": token,
            })
            image_path = assets_root / "StarCitizen" / profile_id / filename
            image_path.parent.mkdir(parents=True, exist_ok=True)
            Image.new("RGBA", (72, 72), (number, 0, 0, 255)).save(image_path, format="PNG")
        profiles.append({"id": profile_id, "keys": keys})
        profile = {
            "Id": profile_id,
            "Keys": profile_keys,
            "Pages": [{"Keys": profile_keys}],
        }
        (profiles_dir / f"{profile_id}.json").write_text(json.dumps(profile), encoding="utf-8")
    manifest = {
        "summary": {
            "profileCount": 11,
            "physicalKeyCount": 165,
            "newArtworkRequired": 165,
            "legacyArtworkReuseApproved": 0,
        },
        "profiles": profiles,
    }
    manifest_path.write_text(json.dumps(manifest), encoding="utf-8")
    return manifest_path, profiles_dir, assets_root


class ArtworkValidatorNegativeTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls) -> None:
        cls.temp = tempfile.TemporaryDirectory()
        cls.base = Path(cls.temp.name) / "baseline"
        cls.base.mkdir()
        make_fixture(cls.base)

    @classmethod
    def tearDownClass(cls) -> None:
        cls.temp.cleanup()

    def run_validator(self, mutate, expected_failure: str | None = None) -> None:
        case = Path(tempfile.mkdtemp(dir=self.temp.name))
        fixture = case / "fixture"
        shutil.copytree(self.base, fixture)
        manifest, profiles, assets = (
            fixture / "Artwork/ARTWORK-MANIFEST.json",
            fixture / "Profiles",
            fixture / "assets",
        )
        mutate(manifest, profiles, assets)
        result = subprocess.run(
            [sys.executable, str(VALIDATOR), "--manifest", str(manifest),
             "--profiles-dir", str(profiles), "--assets-root", str(assets)],
            text=True, capture_output=True,
        )
        if expected_failure is None:
            self.assertEqual(result.returncode, 0, result.stdout + result.stderr)
        else:
            self.assertNotEqual(result.returncode, 0, "validator unexpectedly accepted invalid fixture")
            self.assertIn(expected_failure, result.stdout + result.stderr)

    def test_accepts_complete_unique_fixture(self) -> None:
        self.run_validator(lambda *_: None)

    def test_rejects_missing_asset(self) -> None:
        self.run_validator(lambda m, p, a: next(a.rglob("*.png")).unlink(), "missing production artwork")

    def test_rejects_duplicate_mapping(self) -> None:
        def mutate(m, p, a):
            data = json.loads(m.read_text())
            data["profiles"][0]["keys"][1]["proposedAsset"] = data["profiles"][0]["keys"][0]["proposedAsset"]
            m.write_text(json.dumps(data))
        self.run_validator(mutate, "duplicate proposed asset path")

    def test_rejects_duplicate_decoded_image_content(self) -> None:
        def mutate(m, p, a):
            files = sorted(a.rglob("*.png"))
            shutil.copyfile(files[0], files[1])
        self.run_validator(mutate, "duplicate decoded image content")

    def test_rejects_wrong_dimensions(self) -> None:
        def mutate(m, p, a):
            path = next(a.rglob("*.png"))
            Image.new("RGBA", (64, 72), (1, 2, 3, 255)).save(path)
        self.run_validator(mutate, "dimensions are 64x72")

    def test_rejects_invalid_png(self) -> None:
        def mutate(m, p, a):
            next(a.rglob("*.png")).write_bytes(b"not a png")
        self.run_validator(mutate, "invalid or undecodable PNG")

    def test_rejects_path_traversal(self) -> None:
        def mutate(m, p, a):
            data = json.loads(m.read_text())
            key = data["profiles"][0]["keys"][0]
            key["proposedAsset"] = "masterhub-asset:../escape.png"
            profile = json.loads((p / "profile-00.json").read_text())
            profile["Keys"][0]["ImagePath"] = key["proposedAsset"]
            profile["Pages"][0]["Keys"][0]["ImagePath"] = key["proposedAsset"]
            (p / "profile-00.json").write_text(json.dumps(profile))
            m.write_text(json.dumps(data))
        self.run_validator(mutate, "escapes the production asset root")

    def test_rejects_extra_unreferenced_png(self) -> None:
        self.run_validator(
            lambda m, p, a: Image.new("RGBA", (72, 72), (1, 2, 3, 255)).save(a / "extra.png"),
            "asset tree contains 166 PNG files",
        )

    def test_rejects_legacy_zip(self) -> None:
        def mutate(m, p, a):
            with zipfile.ZipFile(a / "legacy.zip", "w") as archive:
                archive.writestr("old.png", b"legacy")
        self.run_validator(mutate, "legacy artwork archives")

    def test_rejects_invalid_profile_count(self) -> None:
        def mutate(m, p, a):
            data = json.loads(m.read_text())
            data["profiles"].pop()
            m.write_text(json.dumps(data))
            (p / "profile-10.json").unlink()
        self.run_validator(mutate, "manifest has 10 profiles")

    def test_rejects_invalid_physical_key_count(self) -> None:
        def mutate(m, p, a):
            data = json.loads(m.read_text())
            data["profiles"][0]["keys"].pop()
            m.write_text(json.dumps(data))
        self.run_validator(mutate, "manifest has 14 keys")


    def test_accepts_additional_user_created_profile(self) -> None:
        def mutate(m, p, a):
            custom = {"Id": "my-custom-profile", "Keys": [], "Pages": []}
            (p / "my-custom-profile.json").write_text(json.dumps(custom), encoding="utf-8")
        self.run_validator(mutate)

    def test_rejects_custom_profile_shadowing_shipped_identity(self) -> None:
        def mutate(m, p, a):
            custom = {"Id": "profile-00", "Keys": [], "Pages": []}
            (p / "custom-copy.json").write_text(json.dumps(custom), encoding="utf-8")
        self.run_validator(mutate, "shadows a shipped profile identity")

    def test_rejects_legacy_reuse(self) -> None:
        def mutate(m, p, a):
            data = json.loads(m.read_text())
            data["profiles"][0]["keys"][0]["legacyImageFromOriginalBuild"] = True
            m.write_text(json.dumps(data))
        self.run_validator(mutate, "legacy artwork reuse is prohibited")


if __name__ == "__main__":
    unittest.main(verbosity=2)
