from __future__ import annotations

import json
import sys
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont

if len(sys.argv) != 4:
    raise SystemExit("usage: MAKE-ARTWORK-CONTACT-SHEET.py MANIFEST.json ASSETS_ROOT OUTPUT_DIR")

manifest_path, assets_root, output_dir = map(Path, sys.argv[1:])
manifest = json.loads(manifest_path.read_text(encoding="utf-8-sig"))
assets_root = assets_root.resolve()
output_dir.mkdir(parents=True, exist_ok=True)
font = ImageFont.load_default()
created = 0

for profile in manifest.get("profiles", []):
    keys = profile.get("keys", [])
    if len(keys) != 15:
        raise SystemExit(f"{profile.get('id')}: expected 15 manifest keys, got {len(keys)}")
    sheet = Image.new("RGB", (5 * 144, 3 * 132), "#090d14")
    draw = ImageDraw.Draw(sheet)
    accent = profile.get("accent", "#00a8ff")
    draw.rectangle((0, 0, sheet.width - 1, 3), fill=accent)
    for i, key in enumerate(keys):
        token = key["proposedAsset"]
        prefix = "masterhub-asset:"
        if not token.startswith(prefix):
            raise SystemExit(f"Invalid asset token: {token}")
        path = (assets_root / token[len(prefix):]).resolve()
        if assets_root not in path.parents or not path.is_file():
            raise SystemExit(f"Missing or escaping artwork path: {path}")
        with Image.open(path) as source:
            if source.format != "PNG" or source.size != (72, 72):
                raise SystemExit(f"Artwork must be 72x72 PNG: {path}")
            icon = source.convert("RGBA")
        x, y = (i % 5) * 144, (i // 5) * 132
        sheet.paste(icon, (x + 36, y + 5), icon)
        label = str(key.get("label", ""))[:20]
        draw.text((x + 5, y + 83), f"{i + 1:02d} {label}", fill="#edf3fa", font=font)
    name = profile["id"]
    sheet.save(output_dir / f"{name}-Contact-Sheet.png")
    created += 1
    print(f"Created {name}: 15 verified individual artwork files")

if created != 11:
    raise SystemExit(f"Created {created} contact sheets; expected 11")
print("PASS: 11 profile contact sheets generated from 165 individual production assets.")
