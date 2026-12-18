from pathlib import Path
from PIL import Image, ImageDraw, ImageFont
import sys

root = Path(sys.argv[1])
out = Path(sys.argv[2])
out.mkdir(parents=True, exist_ok=True)

groups = {
    "Ship-Controls": root / "Ship_Controls",
    "Personal-Controls": root / "Personal_Controls",
}
font = ImageFont.load_default()
for label, folder in groups.items():
    files = sorted(folder.glob("*.png"))
    if len(files) != 15:
        raise SystemExit(f"{folder}: expected 15 PNGs, found {len(files)}")
    cell_w, cell_h = 132, 112
    sheet = Image.new("RGB", (cell_w * 5, cell_h * 3), "#10151d")
    draw = ImageDraw.Draw(sheet)
    for i, path in enumerate(files):
        with Image.open(path) as src:
            icon = src.convert("RGBA").resize((72, 72), Image.Resampling.LANCZOS)
        x = (i % 5) * cell_w
        y = (i // 5) * cell_h
        sheet.paste(icon, (x + (cell_w - 72) // 2, y + 5), icon)
        name = path.stem
        draw.text((x + 4, y + 82), name[:20], fill="#e8edf5", font=font)
    sheet.save(out / f"{label}-Contact-Sheet.png")
    print(f"Created {label}: {len(files)} actual artwork files")
