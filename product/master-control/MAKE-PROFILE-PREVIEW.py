from pathlib import Path
import argparse
import json
from PIL import Image, ImageDraw, ImageFont, ImageFilter, ImageChops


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
    return {p.stem: p for p in path.glob("*.png")}


def hex_rgb(value: str):
    value = value.lstrip("#")
    return tuple(int(value[index:index+2], 16) for index in (0, 2, 4))


def shade_color(accent: str, tier: int):
    # Luminance varies, hue identity never changes.
    factors = (0.58, 0.76, 0.94, 1.12)
    factor = factors[tier % len(factors)]
    return tuple(min(255, round(channel * factor)) for channel in hex_rgb(accent))


def tint_source_art(source: Image.Image, accent: str, tier: int):
    # Mirror the installer colorizer so previews show the same single-hue result
    # users will see after installation, rather than the multicolor source art.
    # The installer draws RGBA source art onto a 24-bit black bitmap before tinting.
    # Composite identically here; convert("RGB") alone would discard alpha and can expose
    # hidden RGB values in transparent PNG pixels, making previews diverge from installation.
    rgba = source.convert("RGBA")
    background = Image.new("RGBA", rgba.size, (0, 0, 0, 255))
    rgb = Image.alpha_composite(background, rgba).convert("RGB")
    pixels = rgb.load()
    target = Image.new("RGB", rgb.size, (5, 6, 9))
    out = target.load()
    red, green, blue = hex_rgb(accent)
    shade_factor = (0.58, 0.76, 0.94, 1.12)[tier % 4]
    for y in range(rgb.height):
        for x in range(rgb.width):
            r, g, b = pixels[x, y]
            peak = max(r, g, b)
            if peak < 25:
                out[x, y] = (5, 6, 9)
                continue
            normalized = (peak - 25) / 230.0
            intensity = (0.08 + 0.92 * (normalized ** 0.72)) * shade_factor
            out[x, y] = (
                min(255, round(red * intensity)),
                min(255, round(green * intensity)),
                min(255, round(blue * intensity)),
            )
    return target.convert("RGBA")


def icon_bitmap(name: str, icons, size: int, accent: str, tier: int):
    path = icons.get(name)
    if path is None:
        raise KeyError(f"Missing production-rendered Lucide icon: {name}")
    with Image.open(path) as source:
        glyph = source.convert("RGBA").resize((size, size), Image.Resampling.LANCZOS)
    # Treat the production-rendered white glyph as a mask, then apply the
    # profile's hue and a controlled luminance tier.
    alpha = glyph.getchannel("A")
    luminance = glyph.convert("L")
    mask = ImageChops.multiply(alpha, luminance)
    color = shade_color(accent, tier)
    halo = mask.filter(ImageFilter.GaussianBlur(max(3, size // 28)))
    glow_layer = Image.new("RGBA", glyph.size, color + (0,))
    glow_layer.putalpha(halo.point(lambda value: int(value * (0.16 + 0.05 * (tier % 4)))))
    foreground = Image.new("RGBA", glyph.size, color + (0,))
    foreground.putalpha(mask)
    result = Image.new("RGBA", glyph.size, (0, 0, 0, 0))
    result.alpha_composite(glow_layer)
    result.alpha_composite(foreground)
    return result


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
        tier = (index * 3 + int(profile.get("BaseBrightness", 65)) // 10) % 4
        key_color = shade_color(accent, tier)
        if image_path.startswith("masterhub-asset:"):
            rel = image_path.split(":", 1)[1]
            path = assets_root / rel
            if not path.is_file():
                raise FileNotFoundError(f'{profile["Id"]} key {index+1}: {path}')
            with Image.open(path) as src:
                source = src.convert("RGBA")
                # Match the install-time single-hue colorizer for source artwork.
                tinted = tint_source_art(source, accent, tier)
                tile = tinted.resize((key_size, key_size), Image.Resampling.LANCZOS)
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
                # Reserve the lower portion of the physical key for its readable label.
                # The production preview previously drew a full-tile glyph underneath the
                # subtitle, causing the icon and action name to collide on 72x72 keys.
                icon_size = int(key_size * 0.68)
                glyph = icon_bitmap(name, icons, icon_size, accent, tier)
                tile.alpha_composite(glyph, ((key_size - icon_size) // 2, 3))
            # Empty CustomTitle is intentional: the production renderer suppresses
            # its action-icon fallback when the configured value is an empty string.
            # Only the configured subtitle is shown on these vector-icon keys.
            label = (key.get("CustomSubtitle") or "").upper()
            td = ImageDraw.Draw(tile)
            if label:
                label_size = 17 if len(label) <= 10 else 14 if len(label) <= 14 else 11
                centered(td, (4, 108, key_size-4, 137), label, font(label_size, True),
                         key_color)
            tile = tile.convert("RGBA")
            image.paste(tile, (x, y), tile)

    footer_y = header + 3 * key_size + 2 * gap + 14
    draw.text((margin, footer_y), "FADERS", font=font(12, True), fill=accent)
    faders = "  |  ".join(
        f'{item["Index"]+1}: {item.get("DisplayTarget", "UNASSIGNED")}'
        for item in profile.get("Sliders", [])
    )
    draw.text((margin+70, footer_y), faders, font=font(11), fill="#EAF1F8")
    output.parent.mkdir(parents=True, exist_ok=True)
    image.save(output)


def profile_key_label(key):
    subtitle = (key.get("CustomSubtitle") or "").strip()
    if subtitle:
        return subtitle.upper()
    image_path = (key.get("ImagePath") or "").strip()
    if image_path.startswith("masterhub-asset:"):
        filename = Path(image_path.split(":", 1)[1]).stem
        # Artwork-backed controls carry their human-readable label in both the
        # embedded image and its stable filename (for example 05_LANDING).
        return filename.split("_", 1)[-1].replace("_", " ").upper()
    parameter = (key.get("ActionParameter") or "").strip()
    return parameter.upper() or "UNLABELLED"


def render_gallery(profiles, output: Path):
    w, h = 1500, 1080
    image = Image.new("RGB", (w, h), "#0B1018")
    draw = ImageDraw.Draw(image)
    draw.text((55, 42), "MASTER CONTROL — PROFILE SYSTEM",
              font=font(38, True), fill="#EAF1F8")
    draw.text((58, 100), "11 profiles  |  165 physical keys  |  common 72×72 rendering basis",
              font=font(19), fill="#92A3B8")
    for i, profile in enumerate(profiles):
        col, row = i % 3, i // 3
        x, y = 55 + col*475, 160 + row*225
        accent = profile["LedColorHex"]
        draw.rounded_rectangle((x, y, x+440, y+195), radius=18,
                               fill="#111A25", outline=accent, width=3)
        draw.text((x+22, y+18), profile["Name"], font=font(18, True), fill=accent)
        draw.text((x+22, y+49), f'15 keys  |  5 faders  |  {accent}',
                  font=font(14), fill="#EAF1F8")
        keys = profile["Keys"]
        for line in range(3):
            first = line * 5
            labels = "  /  ".join(profile_key_label(k) for k in keys[first:first+5])
            draw.text((x+22, y+91+line*27), labels[:58],
                      font=font(12), fill="#92A3B8")
    output.parent.mkdir(parents=True, exist_ok=True)
    image.save(output)


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("profiles_dir", type=Path)
    parser.add_argument("assets_root", type=Path)
    parser.add_argument("output_dir", type=Path)
    parser.add_argument("icon_cache_dir", type=Path)
    args = parser.parse_args()

    files = sorted(args.profiles_dir.glob("*.json"))
    if len(files) != 11:
        raise SystemExit(f"Expected 11 profiles, found {len(files)}")
    profiles = [json.loads(path.read_text(encoding="utf-8")) for path in files]
    profiles.sort(key=lambda p: p["Name"])
    icons = load_icons(args.icon_cache_dir)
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
