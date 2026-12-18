from pathlib import Path
import argparse
import json

from PIL import Image, ImageDraw, ImageFont


def load_font(size: int, bold: bool = False):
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


def centered(draw, box, value, font, fill):
    x1, y1, x2, y2 = box
    text = str(value)
    bounds = draw.textbbox((0, 0), text, font=font)
    draw.text((x1 + (x2 - x1 - (bounds[2] - bounds[0])) / 2,
               y1 + (y2 - y1 - (bounds[3] - bounds[1])) / 2 - bounds[1]),
              text, font=font, fill=fill)


def render_profile(profile, assets_root: Path, output: Path):
    accent = profile["LedColorHex"]
    name = profile["Name"].replace("Star Citizen - ", "")
    width, height = 1240, 790
    image = Image.new("RGB", (width, height), "#0B1018")
    draw = ImageDraw.Draw(image)
    draw.rounded_rectangle((24, 24, width - 24, height - 24), radius=22,
                           fill="#111A25", outline=accent, width=3)
    draw.rectangle((24, 24, width - 24, 112), fill="#0E1722")
    draw.text((54, 43), name.upper(), font=load_font(34, True), fill=accent)
    draw.text((56, 86), f'{profile["Id"]}  |  15-key layout  |  accent {accent}',
              font=load_font(17), fill="#92A3B8")

    margin_x, top, gap_x, gap_y = 50, 145, 14, 16
    card_width = (width - 2 * margin_x - 4 * gap_x) // 5
    card_height = 185
    for index, key in enumerate(profile["Keys"]):
        row, column = divmod(index, 5)
        x = margin_x + column * (card_width + gap_x)
        y = top + row * (card_height + gap_y)
        background = key.get("BackgroundColorHex") or "#070C13"
        text_color = key.get("TextColorHex") or "#EAF1F8"
        draw.rounded_rectangle((x, y, x + card_width, y + card_height),
                               radius=13, fill=background, outline=accent, width=2)
        draw.rounded_rectangle((x + 10, y + 10, x + 43, y + 35),
                               radius=7, fill=accent)
        centered(draw, (x + 10, y + 10, x + 43, y + 35),
                 index + 1, load_font(14), "#071019")

        image_path = key.get("ImagePath") or ""
        if image_path.startswith("masterhub-asset:"):
            relative = image_path.split(":", 1)[1]
            icon_path = assets_root / relative
            if icon_path.is_file():
                with Image.open(icon_path) as source:
                    icon = source.convert("RGBA")
                    icon.thumbnail((68, 68), Image.Resampling.LANCZOS)
                image.paste(icon, (x + (card_width - icon.width) // 2, y + 40), icon)
        elif image_path.startswith("lucide:"):
            # Show the exact bundled Lucide identifier in the audit preview.
            # The application itself renders this resource as a vector icon.
            icon_name = image_path.split(":", 1)[1]
            draw.rounded_rectangle((x + card_width // 2 - 42, y + 47,
                                    x + card_width // 2 + 42, y + 101),
                                   radius=11, fill="#152334", outline=accent, width=1)
            centered(draw, (x + card_width // 2 - 42, y + 47,
                            x + card_width // 2 + 42, y + 101),
                     icon_name[:12], load_font(12), accent)

        label = (key.get("CustomSubtitle") or "").upper()
        words = label.split()
        if len(label) > 13 and len(words) > 1:
            split = (len(words) + 1) // 2
            lines = [" ".join(words[:split]), " ".join(words[split:])]
        else:
            lines = [label]
        for line_index, line in enumerate(lines[:2]):
            centered(draw, (x + 4, y + 108 + line_index * 23,
                            x + card_width - 4, y + 133 + line_index * 23),
                     line, load_font(19, True), text_color)

        binding = key.get("ActionParameter") or ""
        if key.get("Action") == "None":
            binding = "UNASSIGNED"
        if not binding:
            binding = "—"
        centered(draw, (x + 4, y + 151, x + card_width - 4, y + 180),
                 binding, load_font(14), "#92A3B8")

    footer_y = top + 3 * (card_height + gap_y) + 2
    draw.text((52, footer_y), "FADERS", font=load_font(14, True), fill=accent)
    faders = "  |  ".join(
        f'{item["Index"] + 1}: {item.get("DisplayTarget", "UNASSIGNED")}'
        for item in profile.get("Sliders", [])
    )
    draw.text((145, footer_y), faders, font=load_font(13), fill="#EAF1F8")
    output.parent.mkdir(parents=True, exist_ok=True)
    image.save(output)


def render_gallery(profiles, output: Path):
    image = Image.new("RGB", (1500, 980), "#0B1018")
    draw = ImageDraw.Draw(image)
    draw.text((55, 42), "MASTER CONTROL — PROFILE THEME AUDIT",
              font=load_font(38, True), fill="#EAF1F8")
    draw.text((58, 100), "11 packaged profiles  |  15 keys each  |  accents from profile JSON",
              font=load_font(19), fill="#92A3B8")
    for index, profile in enumerate(profiles):
        column, row = index % 3, index // 3
        x, y = 55 + column * 475, 160 + row * 205
        accent = profile["LedColorHex"]
        draw.rounded_rectangle((x, y, x + 440, y + 170), radius=18,
                               fill="#111A25", outline=accent, width=3)
        draw.rounded_rectangle((x + 20, y + 20, x + 78, y + 78),
                               radius=12, fill=accent)
        initials = "".join(word[0] for word in
                           profile["Name"].replace("Star Citizen - ", "").split()[:3]).upper()
        centered(draw, (x + 20, y + 20, x + 78, y + 78),
                 initials[:3], load_font(22, True), "#071019")
        draw.text((x + 98, y + 24), profile["Name"],
                  font=load_font(19, True), fill=accent)
        draw.text((x + 98, y + 59),
                  f'{len(profile["Keys"])} keys  |  {len(profile.get("Sliders", []))} faders  |  {accent}',
                  font=load_font(15), fill="#EAF1F8")
        first = " / ".join(key["CustomSubtitle"] for key in profile["Keys"][:5])
        second = " / ".join(key["CustomSubtitle"] for key in profile["Keys"][5:10])
        draw.text((x + 22, y + 105), first, font=load_font(13), fill="#92A3B8")
        draw.text((x + 22, y + 132), second, font=load_font(13), fill="#92A3B8")
    output.parent.mkdir(parents=True, exist_ok=True)
    image.save(output)


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("profiles_dir", type=Path)
    parser.add_argument("assets_root", type=Path)
    parser.add_argument("output_dir", type=Path)
    args = parser.parse_args()

    profile_files = sorted(args.profiles_dir.glob("*.json"))
    if len(profile_files) != 11:
        raise SystemExit(f"Expected 11 profiles, found {len(profile_files)}")

    profiles = [json.loads(path.read_text(encoding="utf-8")) for path in profile_files]
    profiles.sort(key=lambda item: item["Name"])
    for profile in profiles:
        if len(profile.get("Keys", [])) != 15:
            raise SystemExit(f'{profile["Name"]}: expected 15 keys')
        if len(profile.get("Pages", [])) != 1 or len(profile["Pages"][0].get("Keys", [])) != 15:
            raise SystemExit(f'{profile["Name"]}: expected one complete 15-key page')
        if profile["Keys"] != profile["Pages"][0]["Keys"]:
            raise SystemExit(f'{profile["Name"]}: top-level keys and page keys differ')
        render_profile(profile, args.assets_root, args.output_dir / f'{profile["Id"]}.png')

    render_gallery(profiles, args.output_dir / "Profile-Theme-Gallery.png")
    print(f"Created {len(profiles)} profile previews and one theme gallery.")


if __name__ == "__main__":
    main()
