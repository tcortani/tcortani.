from pathlib import Path
import argparse
import gzip
import io
import json
import re

import cairosvg
from PIL import Image, ImageDraw, ImageFont


def font(size: int, bold: bool = False):
    candidates = (
        ["C:/Windows/Fonts/arialbd.ttf", "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf"]
        if bold else
        ["C:/Windows/Fonts/arial.ttf", "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf"]
    )
    for candidate in candidates:
        try:
            return ImageFont.truetype(candidate, size)
        except OSError:
            pass
    return ImageFont.load_default()


def centered(draw, box, value, face, fill):
    x1, y1, x2, y2 = box
    bounds = draw.textbbox((0, 0), str(value), font=face)
    draw.text((x1 + (x2-x1-(bounds[2]-bounds[0]))/2,
               y1 + (y2-y1-(bounds[3]-bounds[1]))/2-bounds[1]),
              str(value), font=face, fill=fill)


def load_icons(path: Path):
    raw = gzip.decompress(path.read_bytes()).decode("utf-8")
    icons = {}
    for line in raw.splitlines():
        parts = line.split("|", 2)
        if len(parts) == 3 and re.fullmatch(r"[a-z0-9-]+", parts[0]):
            icons[parts[0]] = parts[2]
    return icons


def icon_bitmap(name: str, body: str, size: int):
    pad = 24.0 * 12 / 100
    view_size = 24 + 2 * pad
    svg = (f'<svg xmlns="http://www.w3.org/2000/svg" width="96" height="96" '
           f'viewBox="{-pad:.2f} {-pad:.2f} {view_size:.2f} {view_size:.2f}" '
           f'fill="none" stroke="#ffffff" stroke-width="2" '
           f'stroke-linecap="round" stroke-linejoin="round">{body}</svg>')
    png = cairosvg.svg2png(bytestring=svg.encode(), output_width=size, output_height=size)
    return Image.open(io.BytesIO(png)).convert("RGBA")


def render_profile(profile, assets_root: Path, icons, output: Path):
    accent = profile["LedColorHex"]
    title = profile["Name"].replace("Star Citizen - ", "")
    scale = 2
    key_size = 72 * scale
    gap = 12
    margin = 28
    header = 104
    footer = 52
    canvas_w = margin * 2 + 5 * key_size + 4 * gap
    canvas_h = header + margin + 3 * key_size + 2 * gap + footer
    image = Image.new("RGB", (canvas_w, canvas_h), "#0B1018")
    draw = ImageDraw.Draw(image)
    draw.rounded_rectangle((12, 12, canvas_w-12, canvas_h-12), radius=18,
                           fill="#111A25", outline=accent, width=3)
    draw.text((margin, 28), title.upper(), font=font(27, True), fill=accent)
    draw.text((margin, 66), f'{profile["Id"]}  |  15 physical keys  |  {accent}',
              font=font(13), fill="#92A3B8")

    for index, key in enumerate(profile["Keys"]):
        row, col = divmod(index, 5)
        x = margin + col * (key_size + gap)
        y = header + row * (key_size + gap)
        image_path = key.get("ImagePath") or ""
        if image_path.startswith("masterhub-asset:"):
            rel = image_path.split(":", 1)[1]
            path = assets_root / rel
            if not path.is_file():
                raise FileNotFoundError(f'{profile["Id"]} key {index+1}: {path}')
            with Image.open(path) as src:
                tile = src.convert("RGBA").resize((key_size, key_size), Image.Resampling.LANCZOS)
            image.paste(tile, (x, y), tile)
        else:
            tile = Image.new("RGBA", (key_size, key_size), key.get("BackgroundColorHex") or "#050609")
            td = ImageDraw.Draw(tile)
            td.rounded_rectangle((1, 1, key_size-2, key_size-2), radius=12,
                                 outline="#22283D", width=3)
            if image_path.startswith("lucide:"):
                name = image_path.split(":", 1)[1]
                if name not in icons:
                    raise KeyError(f'{profile["Id"]} key {index+1}: missing Lucide icon {name}')
                glyph = icon_bitmap(name, icons[name], key_size)
                tile.alpha_composite(glyph, (0, 0))
            # Match the app's default Hotkey title and configured subtitle.
            title_text = "⌨"
            label = (key.get("CustomSubtitle") or "").upper()
            td = ImageDraw.Draw(tile)
            centered(td, (8, 16, key_size-8, 54), title_text, font(22, True), "#EAF1F8")
            if label:
                label_size = 17 if len(label) <= 10 else 14 if len(label) <= 14 else 11
                centered(td, (4, 108, key_size-4, 137), label, font(label_size, True),
                         key.get("TextColorHex") or accent)
            tile = tile.convert("RGBA")
            image.paste(tile, (x, y), tile)

        # Number tabs are preview-only indexing, outside the rendered key surface.
        draw.rounded_rectangle((x+5, y+5, x+29, y+27), radius=6, fill=accent)
        centered(draw, (x+5, y+5, x+29, y+27), index+1, font(12, True), "#071019")

    footer_y = header + 3 * key_size + 2 * gap + 14
    draw.text((margin, footer_y), "FADERS", font=font(12, True), fill=accent)
    faders = "  |  ".join(
        f'{item["Index"]+1}: {item.get("DisplayTarget", "UNASSIGNED")}'
        for item in profile.get("Sliders", [])
    )
    draw.text((margin+70, footer_y), faders, font=font(11), fill="#EAF1F8")
    output.parent.mkdir(parents=True, exist_ok=True)
    image.save(output)


def render_gallery(profiles, output: Path):
    w, h = 1500, 980
    image = Image.new("RGB", (w, h), "#0B1018")
    draw = ImageDraw.Draw(image)
    draw.text((55, 42), "MASTER CONTROL — PROFILE SYSTEM",
              font=font(38, True), fill="#EAF1F8")
    draw.text((58, 100), "11 profiles  |  165 physical keys  |  common 72×72 rendering basis",
              font=font(19), fill="#92A3B8")
    for i, profile in enumerate(profiles):
        col, row = i % 3, i // 3
        x, y = 55 + col*475, 160 + row*205
        accent = profile["LedColorHex"]
        draw.rounded_rectangle((x, y, x+440, y+170), radius=18,
                               fill="#111A25", outline=accent, width=3)
        draw.text((x+22, y+22), profile["Name"], font=font(19, True), fill=accent)
        draw.text((x+22, y+58), f'15 keys  |  5 faders  |  {accent}',
                  font=font(15), fill="#EAF1F8")
        labels = "  /  ".join((k.get("CustomSubtitle") or k.get("Action") or "ARTWORK")
                             for k in profile["Keys"][:5])
        draw.text((x+22, y+105), labels[:54], font=font(13), fill="#92A3B8")
        labels2 = "  /  ".join((k.get("CustomSubtitle") or k.get("Action") or "ARTWORK")
                              for k in profile["Keys"][5:10])
        draw.text((x+22, y+132), labels2[:54], font=font(13), fill="#92A3B8")
    output.parent.mkdir(parents=True, exist_ok=True)
    image.save(output)


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("profiles_dir", type=Path)
    parser.add_argument("assets_root", type=Path)
    parser.add_argument("output_dir", type=Path)
    parser.add_argument("icon_library", type=Path)
    args = parser.parse_args()

    files = sorted(args.profiles_dir.glob("*.json"))
    if len(files) != 11:
        raise SystemExit(f"Expected 11 profiles, found {len(files)}")
    profiles = [json.loads(path.read_text(encoding="utf-8")) for path in files]
    profiles.sort(key=lambda p: p["Name"])
    icons = load_icons(args.icon_library)
    for profile in profiles:
        if len(profile.get("Keys", [])) != 15:
            raise SystemExit(f'{profile["Name"]}: expected 15 keys')
        if len(profile.get("Pages", [])) != 1 or len(profile["Pages"][0].get("Keys", [])) != 15:
            raise SystemExit(f'{profile["Name"]}: expected one complete 15-key page')
        if profile["Keys"] != profile["Pages"][0]["Keys"]:
            raise SystemExit(f'{profile["Name"]}: top-level keys and page keys differ')
        render_profile(profile, args.assets_root, icons, args.output_dir / f'{profile["Id"]}.png')
    render_gallery(profiles, args.output_dir / "Profile-Theme-Gallery.png")
    print(f"Created {len(profiles)} application-rendered profile previews and one theme gallery.")


if __name__ == "__main__":
    main()
