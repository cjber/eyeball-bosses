#!/usr/bin/env python3
"""Rebuild the mod icons from the Watchful Eye sprite with whole-number nearest-neighbour scaling.

The sprite is halved by keeping every second pixel, centred on a 40 px square, then scaled x2 for the
80 px icon and x10 for the 400 px store icon. The 30 px icon is the same crop halved again and padded.
"""
from pathlib import Path

from PIL import Image

ROOT = Path(__file__).resolve().parent.parent
SPRITE = ROOT / "EyeballBosses" / "Content" / "NPCs" / "WatchfulEye.png"
BACKGROUND = (41, 30, 62, 255)
# The 92 px sprite has a 5 px empty margin; this 80 px window keeps the whole eye.
CROP = (6, 6, 86, 86)


def halve(img: Image.Image) -> Image.Image:
    """Keep every second pixel in both directions."""
    out = Image.new("RGBA", (img.width // 2, img.height // 2))
    for y in range(out.height):
        for x in range(out.width):
            out.putpixel((x, y), img.getpixel((x * 2, y * 2)))
    return out


def on_background(sprite: Image.Image, size: int) -> Image.Image:
    canvas = Image.new("RGBA", (size, size), BACKGROUND)
    canvas.alpha_composite(sprite, ((size - sprite.width) // 2, (size - sprite.height) // 2))
    return canvas


def main() -> None:
    eye = Image.open(SPRITE).convert("RGBA").crop(CROP)
    sprite = halve(eye)
    icon = on_background(sprite, 40)
    icon.resize((80, 80), Image.NEAREST).save(ROOT / "EyeballBosses" / "icon.png")
    on_background(halve(sprite), 30).save(ROOT / "EyeballBosses" / "icon_small.png")
    (ROOT / "media").mkdir(exist_ok=True)
    icon.resize((400, 400), Image.NEAREST).save(ROOT / "media" / "icon-400.png")


if __name__ == "__main__":
    main()
