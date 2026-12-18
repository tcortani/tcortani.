#!/usr/bin/env python3
"""Generate original, profile-themed MasterControl key artwork from the approved manifest.

The output is deterministic, self-contained, and intentionally generated during the
release workflow. It uses Pillow only; no downloaded icons, fonts, or external assets.
"""
from __future__ import annotations

import argparse
import json
import math
import re
from pathlib import Path

from PIL import Image, ImageDraw, ImageFilter, ImageFont

PREFIX = "masterhub-asset:"
SCALE = 4
SIZE = 72 * SCALE
BG = (4, 7, 13, 255)
WHITE = (224, 242, 255, 255)


def rgb(value: str) -> tuple[int, int, int]:
    value = value.lstrip("#")
    if not re.fullmatch(r"[0-9a-fA-F]{6}", value):
        raise ValueError(f"Invalid profile accent: {value!r}")
    return tuple(int(value[i:i + 2], 16) for i in (0, 2, 4))


def font(size: int) -> ImageFont.FreeTypeFont | ImageFont.ImageFont:
    for name in ("segoeui.ttf", "arial.ttf", "DejaVuSans.ttf"):
        try:
            return ImageFont.truetype(name, size)
        except OSError:
            pass
    return ImageFont.load_default()


def line(draw: ImageDraw.ImageDraw, points, color, width=5):
    draw.line(points, fill=color, width=width, joint="curve")


def centered_text(draw, text: str, y: int, color, fnt):
    box = draw.textbbox((0, 0), text, font=fnt, stroke_width=0)
    draw.text(((SIZE - (box[2] - box[0])) / 2, y), text, font=fnt, fill=color)


def glyph(draw: ImageDraw.ImageDraw, label: str, accent, white):
    """Small hand-drawn line symbols; all coordinates are 288px artwork space."""
    s = label.upper()
    c = accent
    w = 7
    cx, cy = SIZE // 2, 122
    # Eye / scanner / visor
    if any(x in s for x in ("MOBIGLAS", "VISOR", "SCAN", "FREELOOK", "EYE")):
        draw.arc((70, 66, 218, 176), 195, 345, fill=c, width=w)
        draw.arc((70, 66, 218, 176), 15, 165, fill=c, width=w)
        draw.ellipse((116, 82, 172, 138), outline=white, width=w)
        draw.ellipse((132, 98, 156, 122), fill=c)
        for x in (80, 208):
            line(draw, [(x, 122), (x + (12 if x < 144 else -12), 122)], c, 4)
    elif "STARMAP" in s or "MAP" in s:
        line(draw, [(70, 75), (112, 58), (176, 78), (218, 58), (218, 170), (176, 190), (112, 170), (70, 190), (70, 75)], c, w)
        line(draw, [(112, 58), (112, 170), (176, 190), (176, 78)], white, 4)
        for x, y in ((90, 112), (144, 92), (195, 133)):
            draw.ellipse((x-7, y-7, x+7, y+7), fill=c)
    elif "CURSOR" in s or "POINTER" in s:
        draw.polygon([(95, 55), (195, 143), (148, 150), (170, 204), (145, 215), (121, 160), (90, 195)], outline=c, fill=(8, 18, 30, 255))
        line(draw, [(95, 55), (121, 160), (145, 215)], white, 4)
    elif "CAMERA" in s:
        draw.rounded_rectangle((65, 80, 223, 176), radius=16, outline=c, width=w)
        draw.rounded_rectangle((94, 62, 142, 84), radius=6, outline=c, width=5)
        draw.ellipse((116, 99, 174, 157), outline=white, width=w)
        draw.ellipse((133, 116, 157, 140), fill=c)
    elif any(x in s for x in ("DRIVE FWD", "JUMP", "VTOL", "UP")):
        line(draw, [(144, 190), (144, 70)], c, 12)
        line(draw, [(88, 126), (144, 70), (200, 126)], white, 10)
        line(draw, [(100, 190), (188, 190)], c, 5)
    elif "REVERSE" in s or "DOWN" in s:
        line(draw, [(144, 70), (144, 190)], c, 12)
        line(draw, [(88, 134), (144, 190), (200, 134)], white, 10)
        line(draw, [(100, 70), (188, 70)], c, 5)
    elif "LEFT" in s:
        line(draw, [(205, 122), (80, 122)], c, 12)
        line(draw, [(136, 66), (80, 122), (136, 178)], white, 10)
    elif "RIGHT" in s:
        line(draw, [(82, 122), (207, 122)], c, 12)
        line(draw, [(151, 66), (207, 122), (151, 178)], white, 10)
    elif any(x in s for x in ("BRAKE", "STOP")):
        draw.ellipse((76, 54, 212, 190), outline=c, width=10)
        draw.rounded_rectangle((112, 90, 176, 154), radius=8, fill=white)
    elif any(x in s for x in ("BOOST", "POWER", "ENGINE", "LIGHTNING")):
        draw.polygon([(157, 48), (88, 139), (132, 139), (116, 202), (199, 105), (153, 105)], fill=c)
        line(draw, [(157, 48), (88, 139), (132, 139)], white, 3)
    elif any(x in s for x in ("LOCK", "SECURE")):
        draw.rounded_rectangle((82, 112, 206, 195), radius=14, outline=c, width=w)
        draw.arc((105, 56, 183, 145), 180, 360, fill=white, width=w)
        draw.ellipse((135, 137, 153, 155), fill=c)
        line(draw, [(144, 152), (144, 173)], c, 6)
    elif any(x in s for x in ("EXIT", "LOG OUT", "SEAT")):
        draw.rectangle((78, 65, 168, 190), outline=c, width=w)
        line(draw, [(133, 126), (218, 126)], white, 10)
        line(draw, [(182, 90), (218, 126), (182, 162)], c, 10)
    elif any(x in s for x in ("INVENTORY", "PACKAGE", "GADGET", "MODULE")):
        draw.polygon([(78, 90), (144, 54), (210, 90), (210, 164), (144, 202), (78, 164)], outline=c, fill=(8, 18, 30, 255))
        line(draw, [(78, 90), (144, 128), (210, 90)], white, 5)
        line(draw, [(144, 128), (144, 202)], c, 6)
    elif any(x in s for x in ("HAND", "INTERACT", "USE")):
        draw.rounded_rectangle((100, 106, 190, 194), radius=28, outline=c, width=w)
        for x in (108, 132, 156, 180):
            line(draw, [(x, 112), (x, 65)], white, 7)
        line(draw, [(100, 145), (75, 130), (65, 150), (105, 184)], c, 7)
    elif any(x in s for x in ("GIMBAL", "CROSSHAIR", "AIM", "WEAPON", "SIDEARM", "PRIMARY", "SECONDARY")):
        draw.ellipse((76, 54, 212, 190), outline=c, width=6)
        draw.ellipse((112, 90, 176, 154), outline=white, width=5)
        line(draw, [(144, 38), (144, 206)], c, 4)
        line(draw, [(60, 122), (228, 122)], c, 4)
        draw.ellipse((135, 113, 153, 131), fill=c)
    elif any(x in s for x in ("SHIELD", "DEFENSE")):
        draw.polygon([(144, 48), (204, 76), (195, 148), (144, 204), (93, 148), (84, 76)], outline=c, fill=(8, 18, 30, 255))
        line(draw, [(111, 122), (136, 148), (180, 98)], white, 9)
    elif any(x in s for x in ("LANDING", "GEAR")):
        line(draw, [(144, 60), (144, 137), (108, 176), (108, 194)], c, 9)
        line(draw, [(144, 137), (180, 176), (180, 194)], white, 7)
        line(draw, [(88, 194), (128, 194)], c, 6)
        line(draw, [(160, 194), (200, 194)], c, 6)
    elif any(x in s for x in ("DECOUPLE", "NAV", "FLIGHT")):
        draw.ellipse((80, 58, 208, 186), outline=c, width=6)
        line(draw, [(144, 122), (144, 78)], white, 7)
        line(draw, [(144, 122), (186, 145)], c, 7)
        draw.ellipse((132, 110, 156, 134), fill=c)
    elif any(x in s for x in ("CHAFF", "DECOY", "GRENADE", "BOMB")):
        draw.ellipse((102, 78, 186, 162), outline=c, width=8)
        line(draw, [(125, 76), (125, 56), (163, 56), (163, 76)], white, 6)
        for angle in range(0, 360, 45):
            x1 = 144 + math.cos(math.radians(angle)) * 60
            y1 = 120 + math.sin(math.radians(angle)) * 60
            x2 = 144 + math.cos(math.radians(angle)) * 82
            y2 = 120 + math.sin(math.radians(angle)) * 82
            line(draw, [(x1, y1), (x2, y2)], c, 4)
    elif any(x in s for x in ("CHAT", "COMMS", "CONTACT", "MESSAGE", "MAIL")):
        draw.rounded_rectangle((66, 68, 222, 164), radius=20, outline=c, width=7)
        line(draw, [(98, 164), (86, 194), (132, 164)], c, 7)
        for x in (108, 144, 180):
            draw.ellipse((x-6, 108, x+6, 120), fill=white)
    elif any(x in s for x in ("HORN", "VOLUME", "AUDIO")):
        draw.polygon([(70, 104), (112, 104), (166, 65), (166, 179), (112, 140), (70, 140)], outline=c, fill=(8, 18, 30, 255))
        draw.arc((144, 76, 220, 168), -65, 65, fill=white, width=7)
    elif any(x in s for x in ("MINING", "PICKAXE", "SALVAGE")):
        line(draw, [(106, 188), (178, 70)], c, 12)
        line(draw, [(78, 83), (126, 56), (204, 80)], white, 10)
        line(draw, [(78, 83), (105, 119)], c, 8)
    elif any(x in s for x in ("CPU", "CIRCUIT", "SYSTEM")):
        draw.rounded_rectangle((94, 72, 194, 172), radius=12, outline=c, width=8)
        draw.rectangle((120, 98, 168, 146), outline=white, width=5)
        for p in range(0, 4):
            x = 108 + p * 24
            line(draw, [(x, 52), (x, 72)], c, 5)
            line(draw, [(x, 172), (x, 192)], c, 5)
            line(draw, [(74, 88 + p*24), (94, 88 + p*24)], c, 5)
            line(draw, [(194, 88 + p*24), (214, 88 + p*24)], c, 5)
    elif any(x in s for x in ("CAMERA", "SCREENSHOT", "SCREEN")):
        draw.rounded_rectangle((66, 78, 222, 174), radius=12, outline=c, width=7)
        draw.ellipse((120, 94, 168, 142), outline=white, width=7)
    elif any(x in s for x in ("FOLDER", "FILES")):
        draw.rounded_rectangle((65, 82, 223, 184), radius=12, outline=c, width=7)
        line(draw, [(70, 98), (125, 98), (143, 115), (218, 115)], white, 6)
    elif any(x in s for x in ("SEARCH", "GLOBE", "RSI", "BROWSER")):
        draw.ellipse((72, 55, 190, 173), outline=c, width=7)
        line(draw, [(162, 160), (218, 216)], white, 12)
        draw.arc((100, 55, 162, 173), 90, 270, fill=white, width=4)
        draw.arc((100, 55, 162, 173), -90, 90, fill=white, width=4)
    elif any(x in s for x in ("MONITOR", "WINDOW", "DESKTOP", "APP")):
        draw.rounded_rectangle((62, 62, 226, 170), radius=10, outline=c, width=7)
        line(draw, [(144, 170), (144, 198)], white, 7)
        line(draw, [(104, 198), (184, 198)], c, 7)
        line(draw, [(64, 92), (224, 92)], c, 5)
    elif any(x in s for x in ("RELOAD", "REFRESH")):
        draw.arc((75, 58, 213, 196), 40, 315, fill=c, width=10)
        line(draw, [(185, 60), (213, 64), (205, 94)], white, 8)
    elif any(x in s for x in ("PRONE", "CROUCH")):
        line(draw, [(78, 174), (196, 174)], c, 9)
        draw.ellipse((86, 84, 126, 124), outline=white, width=7)
        line(draw, [(120, 130), (170, 160), (206, 150)], c, 10)
    else:
        # A bespoke tactical sigil based on the semantic key name, not a generic glyph.
        seed = sum((i + 1) * ord(ch) for i, ch in enumerate(s))
        sides = 5 + seed % 4
        pts = []
        for i in range(sides):
            a = -math.pi / 2 + (2 * math.pi * i / sides)
            radius = 62 + ((seed >> (i % 8)) & 15)
            pts.append((cx + math.cos(a) * radius, cy + math.sin(a) * radius))
        draw.polygon(pts, outline=c, fill=(8, 18, 30, 255))
        draw.ellipse((cx-24, cy-24, cx+24, cy+24), outline=white, width=6)
        for i in range(sides):
            p = pts[i]
            line(draw, [(cx, cy), p], c, 3)


def make_image(profile: dict, key: dict, index: int) -> Image.Image:
    accent = rgb(profile["accent"])
    label = str(key.get("label") or f"KEY {index + 1}").strip().upper()
    canvas = Image.new("RGBA", (SIZE, SIZE), BG)
    draw = ImageDraw.Draw(canvas)

    # Subtle technical grid and corner registration marks.
    for x in range(24, SIZE, 48):
        line(draw, [(x, 20), (x, 208)], (accent[0], accent[1], accent[2], 26), 1)
    for y in range(24, 208, 48):
        line(draw, [(20, y), (268, y)], (accent[0], accent[1], accent[2], 22), 1)
    draw.rounded_rectangle((12, 12, 276, 276), radius=26, outline=(accent[0], accent[1], accent[2], 120), width=3)
    draw.rounded_rectangle((20, 20, 268, 268), radius=20, outline=(accent[0], accent[1], accent[2], 55), width=2)

    # Glow pass for the symbol.
    glow = Image.new("RGBA", (SIZE, SIZE), (0, 0, 0, 0))
    gd = ImageDraw.Draw(glow)
    glyph(gd, label, (*accent, 255), WHITE)
    blurred = glow.filter(ImageFilter.GaussianBlur(9))
    canvas = Image.alpha_composite(canvas, blurred)
    draw = ImageDraw.Draw(canvas)
    glyph(draw, label, (*accent, 255), WHITE)

    # Label panel is physically separated from the icon to prevent overlap.
    line(draw, [(44, 218), (244, 218)], (*accent, 190), 3)
    fnt = font(19 if len(label) <= 12 else 15)
    if len(label) > 18 and " " in label:
        words = label.split()
        first, second = [], []
        for word in words:
            target = first if not second and len(" ".join(first + [word])) <= 12 else second
            target.append(word)
        centered_text(draw, " ".join(first)[:18], 226, WHITE, font(15))
        centered_text(draw, " ".join(second)[:18], 249, (*accent, 255), font(15))
    else:
        centered_text(draw, label[:20], 232, WHITE, fnt)

    # Position marker and profile-colored lower edge make each theme identifiable.
    draw.ellipse((34, 34, 48, 48), fill=(*accent, 255))
    draw.text((230, 31), f"{index + 1:02d}", font=font(13), fill=(*accent, 220))
    line(draw, [(30, 270), (258, 270)], (*accent, 180), 3)
    return canvas.resize((72, 72), Image.Resampling.LANCZOS)


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--manifest", type=Path, required=True)
    parser.add_argument("--output-dir", type=Path, required=True)
    args = parser.parse_args()

    manifest = json.loads(args.manifest.read_text(encoding="utf-8-sig"))
    profiles = manifest.get("profiles", [])
    if len(profiles) != 11:
        raise SystemExit(f"Expected 11 profile specs; found {len(profiles)}")

    output_root = args.output_dir.resolve()
    output_root.mkdir(parents=True, exist_ok=True)
    written = 0
    for profile in profiles:
        profile_id = profile["id"]
        for index, key in enumerate(profile.get("keys", [])):
            token = key.get("proposedAsset", "")
            if not token.startswith(PREFIX):
                raise SystemExit(f"{profile_id} key {index + 1}: invalid asset token {token!r}")
            relative = Path(token[len(PREFIX):])
            if relative.is_absolute() or ".." in relative.parts:
                raise SystemExit(f"Unsafe artwork path: {token}")
            destination = (output_root / relative).resolve()
            if output_root not in destination.parents:
                raise SystemExit(f"Artwork path escapes output directory: {token}")
            destination.parent.mkdir(parents=True, exist_ok=True)
            image = make_image(profile, key, index)
            image.save(destination, format="PNG", optimize=True)
            written += 1

    if written != 165:
        raise SystemExit(f"Expected exactly 165 generated assets; wrote {written}")
    print(f"Generated {written} original 72x72 profile-themed PNG assets at {output_root}")


if __name__ == "__main__":
    main()
