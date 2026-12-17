#!/usr/bin/env python3
"""Draw the loot sprites (treasure bags, expert accessories, trophies, relics and masks) as pixel grids.

Every shape here is placed by hand as rows of pixels in the mod's existing palette (dark purple outline,
pale sclera, orange or violet iris) and saved at native size. Run from anywhere: python3 scripts/make_sprites.py
"""
from pathlib import Path

from PIL import Image

ROOT = Path(__file__).resolve().parent.parent
CONTENT = ROOT / "EyeballBosses" / "Content"

PAL = {
    ".": None,
    "O": (29, 16, 40),      # outline
    "s": (204, 183, 207),   # sclera
    "S": (186, 161, 194),   # sclera shade
    "h": (222, 205, 220),   # sclera light
    "r": (192, 57, 43),     # vein red
    "R": (97, 22, 40),      # dark red
    "a": (179, 83, 20),     # orange iris dark
    "A": (240, 138, 36),    # orange iris
    "b": (245, 163, 59),    # orange iris light
    "p": (108, 43, 217),    # violet
    "P": (65, 28, 120),     # violet dark
    "q": (181, 107, 255),   # violet light
    "k": (20, 10, 32),      # pupil
    "w": (255, 255, 255),   # glint
    "n": (99, 48, 34),      # brown dark
    "m": (146, 78, 48),     # brown
    "l": (190, 120, 74),    # brown light
    "N": (60, 28, 22),      # brown shadow
    "g": (214, 170, 60),    # gold
    "G": (150, 108, 34),    # gold shade
    "y": (246, 214, 112),   # gold light
    "v": (90, 30, 158),     # sack violet
    "V": (56, 22, 93),      # sack violet shade
    "t": (150, 68, 52),     # sack red
    "T": (112, 44, 40),     # sack red shade
    "u": (190, 96, 72),     # sack red light
    "e": (120, 124, 140),   # steel
    "E": (78, 82, 100),     # steel shade
    "f": (190, 194, 206),   # steel light
}


def new(w, h):
    return Image.new("RGBA", (w, h), (0, 0, 0, 0))


def put(img, x, y, key):
    color = PAL[key]
    if color is not None and 0 <= x < img.width and 0 <= y < img.height:
        img.putpixel((x, y), color + (255,))


def stamp(img, x0, y0, rows):
    """Place rows of palette characters with the top-left at (x0, y0)."""
    for dy, row in enumerate(rows):
        for dx, key in enumerate(row):
            if key != ".":
                put(img, x0 + dx, y0 + dy, key)


def disc(img, cx, cy, r, key):
    """Fill the pixels whose centres lie inside radius r around (cx, cy); cx, cy may be half pixels."""
    for y in range(int(cy - r - 1), int(cy + r + 2)):
        for x in range(int(cx - r - 1), int(cx + r + 2)):
            if (x + 0.5 - cx) ** 2 + (y + 0.5 - cy) ** 2 <= r * r:
                put(img, x, y, key)


def outline(img, key="O"):
    """Add a one pixel dark outline around every opaque pixel, like vanilla sprites."""
    src = img.copy()
    for y in range(img.height):
        for x in range(img.width):
            if src.getpixel((x, y))[3]:
                continue
            for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                nx, ny = x + dx, y + dy
                if 0 <= nx < img.width and 0 <= ny < img.height and src.getpixel((nx, ny))[3]:
                    put(img, x, y, key)
                    break


def eyeball(img, cx, cy, r, iris="aAb", pupil=None, veins=True):
    """A bloodshot eyeball: sclera disc with a lower right shade, iris ring, pupil and a glint."""
    disc(img, cx, cy, r, "s")
    for y in range(img.height):
        for x in range(img.width):
            if img.getpixel((x, y)) == PAL["s"] + (255,) and (x + 0.5 - cx) + (y + 0.5 - cy) > r * 0.55:
                put(img, x, y, "S")
    disc(img, cx - r * 0.35, cy - r * 0.4, r * 0.28, "h")
    ir = r * 0.62
    disc(img, cx, cy, ir, iris[0])
    disc(img, cx, cy, ir - 1, iris[1])
    disc(img, cx - 0.5, cy - 0.5, ir * 0.55, iris[2])
    pr = max(1.2, ir * 0.45) if pupil is None else pupil
    disc(img, cx, cy, pr, "k")
    put(img, int(cx - pr * 0.8), int(cy - pr * 0.8), "w")
    if veins and r >= 8:
        for sx, sy, ln in ((-1, -1, 3), (1, -1, 3), (-1, 1, 3), (1, 1, 2)):
            x, y = int(cx + sx * (ir + 1)), int(cy + sy * (ir + 1))
            for i in range(ln):
                put(img, x + sx * i, y + sy * (i // 2 * 1 + i % 2), "r")


def sheet_pad(tile48):
    """Put a 48x48 wall tile image onto the 54x54 sheet tModLoader reads: 16 px tiles with 2 px padding."""
    sheet = new(54, 54)
    for ty in range(3):
        for tx in range(3):
            part = tile48.crop((tx * 16, ty * 16, tx * 16 + 16, ty * 16 + 16))
            sheet.paste(part, (tx * 18, ty * 18))
    return sheet


# ---- treasure bags -------------------------------------------------------------------------------

BAG_SPANS = [
    (12, 14), (17, 19),            # knot ears
    (11, 20), (12, 19),
    (13, 18), (13, 18), (12, 19),  # neck and tie
    (10, 21), (8, 23), (6, 25), (5, 26),
    (4, 27), (4, 27), (4, 27), (4, 27), (4, 27), (4, 27), (4, 27), (4, 27), (4, 27), (4, 27), (4, 27),
    (5, 26), (5, 26), (6, 25), (7, 24), (9, 22), (11, 20),
]


def bag(base, shade, light, iris):
    img = new(32, 32)
    for i, (left, right) in enumerate(BAG_SPANS):
        y = 2 + i
        for x in range(left, right + 1):
            key = base
            if x >= right - 2 or (i > 22 and x >= right - 4):
                key = shade
            if x <= left + 1 and 8 <= i <= 20:
                key = light
            put(img, x, y, key)
    for x in range(12, 20):
        put(img, x, 9, "g")
        put(img, x, 10, "G" if x > 15 else "g")
    put(img, 12, 8, "y")
    eyeball(img, 15.5, 20, 6, iris=iris, veins=False)
    outline(img)
    return img


# ---- expert accessories --------------------------------------------------------------------------

def blink_charm():
    img = new(28, 28)
    # gold chain loop
    stamp(img, 9, 2, [
        ".gggggggg.",
        "g........g",
        "g........g",
        "G........G",
    ])
    # pendant: an eye with a half lowered lid
    disc(img, 14, 17, 8.5, "G")
    disc(img, 14, 17, 7.5, "g")
    stamp(img, 7, 12, [
        "..ssssssss..",
        ".shhssssssSS",
        "sshhAAAAsSSS",
    ])
    stamp(img, 6, 15, [
        "ssaAAAAAAasS",
        "sSaAbkkkAasS",
        "SSaAbkkkAaSS",
    ])
    stamp(img, 6, 18, [
        "SSaAAkkAAaSS",
        ".SSaaaaaaSS.",
    ])
    # the lid, drawn over the top of the iris
    stamp(img, 6, 12, [
        "tttttttttttt",
        "TTTTTTTTTTTT",
    ])
    put(img, 9, 17, "w")
    outline(img)
    return img


def tyrant_gaze():
    img = new(28, 28)
    stamp(img, 8, 1, [
        ".gggggggggg.",
        "g..........g",
        "g..........g",
        "G..........G",
    ])
    disc(img, 14, 17, 9.5, "G")
    disc(img, 14, 17, 8.5, "g")
    disc(img, 14, 17, 7, "O")
    disc(img, 14, 17, 6, "P")
    disc(img, 14, 17, 5, "p")
    disc(img, 13.5, 16.5, 3, "q")
    stamp(img, 12, 12, [
        ".kk.",
        "kkkk",
        "kkkk",
        "kkkk",
        "kkkk",
        "kkkk",
        "kkkk",
        ".kk.",
    ])
    put(img, 11, 13, "w")
    # small eyes on the frame at three points
    for ex, ey in ((14, 8), (6, 21), (22, 21)):
        put(img, ex, ey, "k")
        put(img, ex - 1, ey, "q")
        put(img, ex + 1, ey, "q")
    outline(img)
    return img


# ---- trophies -------------------------------------------------------------------------------------

def trophy_face(size, back, backdrop_dark, iris, eye_r):
    """A wooden wall plaque with a boss eye on a dark backdrop. size is 48 for the tile, 32 for the item."""
    img = new(size, size)
    for y in range(size):
        for x in range(size):
            edge = min(x, y, size - 1 - x, size - 1 - y)
            if edge == 0:
                continue
            # clipped corners like a shield
            corner = (x < 3 and y < 3 and x + y < 3) or (x > size - 4 and y < 3 and (size - 1 - x) + y < 3)
            corner = corner or (x < 3 and y > size - 4 and x + (size - 1 - y) < 3)
            corner = corner or (x > size - 4 and y > size - 4 and (size - 1 - x) + (size - 1 - y) < 3)
            if corner:
                continue
            border = max(2, size // 12)
            if edge <= border:
                put(img, x, y, "l" if (x + y) % 7 == 0 else ("m" if edge < border else "n"))
            else:
                put(img, x, y, backdrop_dark if (x - y) % 11 == 0 else back)
    # lower right bevel
    for i in range(1, size - 1):
        put(img, size - 2, i, "N")
        put(img, i, size - 2, "N")
    eyeball(img, size / 2, size / 2, eye_r, iris=iris)
    outline(img)
    return img


# ---- relics ---------------------------------------------------------------------------------------

def relic_float_watchful():
    img = new(50, 50)
    eyeball(img, 25, 25, 19, iris="aAb")
    # gold rim so the relic reads as an idol, with studs at the four compass points
    for ang_x, ang_y in ((25, 4), (25, 45), (4, 25), (45, 25)):
        disc(img, ang_x, ang_y, 2.2, "g")
    outline(img)
    return img


def relic_float_tyrant():
    img = new(50, 50)
    eyeball(img, 25, 25, 15, iris="Ppq", pupil=None)
    # side eyes and a lower eye, as on the Eye Tyrant
    for ex, ey in ((8, 14), (42, 14), (25, 43)):
        disc(img, ex, ey, 6, "O")
        disc(img, ex, ey, 5, "S")
        disc(img, ex, ey, 3.2, "p")
        disc(img, ex, ey, 1.4, "k")
    outline(img)
    return img


def relic_item(float_img):
    """The 30x40 inventory icon: a small pedestal with the relic image on top."""
    img = new(30, 40)
    stamp(img, 3, 28, [
        "OOOOOOOOOOOOOOOOOOOOOOOOOOO",
        "OffffffffffffffffffffffffeO",
        "OfeeeeeeeeeeeeeeeeeeeeeeeEO",
        "OEEEEEEEEEEEEEEEEEEEEEEEEEO",
        ".OOOOOOOOOOOOOOOOOOOOOOOOO.",
    ])
    stamp(img, 6, 33, [
        "OOOOOOOOOOOOOOOOOOOOO",
        "OfeeeeeeeeeeeeeeeeeEO",
        "OEEEEEEEEEEEEEEEEEEEO",
        ".OOOOOOOOOOOOOOOOOOO.",
    ])
    small = new(26, 26)
    # nearest-neighbour halving: keep every second pixel of the 50x50 relic image
    for y in range(25):
        for x in range(25):
            px = float_img.getpixel((x * 2, y * 2))
            if px[3]:
                small.putpixel((x, y), px)
    img.alpha_composite(small, (2, 1))
    return img


# ---- masks ---------------------------------------------------------------------------------------

def mask_icon(iris, tyrant):
    img = new(28, 22)
    eyeball(img, 14, 11, 9, iris=iris)
    # elastic strap tabs at both sides
    for y in (9, 10, 11, 12):
        put(img, 3, y, "n")
        put(img, 24, y, "n")
    if tyrant:
        for ex in (3, 24):
            put(img, ex, 7, "p")
    outline(img)
    return img


def mask_head(iris, tyrant):
    """The 40x1120 head equip sheet: 20 frames of 40x56, the mask over the face of a right-facing player."""
    face = new(40, 56)
    eyeball(face, 20, 18, 9, iris=iris)
    for y in (16, 17, 18, 19):
        put(face, 10, y, "n")
    if tyrant:
        for ex, ey in ((11, 11), (29, 11)):
            disc(face, ex, ey, 2.2, "p")
            put(face, ex, ey, "k")
    outline(face)
    sheet = new(40, 56 * 20)
    bob = {7, 8, 9, 14, 15, 16}
    for frame in range(20):
        sheet.alpha_composite(face, (0, frame * 56 - (2 if frame in bob else 0)))
    return sheet


def save(img, path):
    path.parent.mkdir(parents=True, exist_ok=True)
    img.save(path)
    print(f"wrote {path.relative_to(ROOT)} {img.size}")


def main():
    items = CONTENT / "Items"
    tiles = CONTENT / "Tiles"
    save(bag("t", "T", "u", "aAb"), items / "WatchfulEyeBag.png")
    save(bag("v", "V", "q", "Ppq"), items / "EyeTyrantBag.png")
    save(blink_charm(), items / "BlinkCharm.png")
    save(tyrant_gaze(), items / "TyrantsGaze.png")

    save(trophy_face(32, "N", "R", "aAb", 8), items / "WatchfulEyeTrophy.png")
    save(trophy_face(32, "V", "P", "Ppq", 8), items / "EyeTyrantTrophy.png")
    save(sheet_pad(trophy_face(48, "N", "R", "aAb", 14)), tiles / "WatchfulEyeTrophyTile.png")
    save(sheet_pad(trophy_face(48, "V", "P", "Ppq", 14)), tiles / "EyeTyrantTrophyTile.png")

    watchful_relic = relic_float_watchful()
    tyrant_relic = relic_float_tyrant()
    save(watchful_relic, tiles / "WatchfulEyeRelicTile.png")
    save(tyrant_relic, tiles / "EyeTyrantRelicTile.png")
    save(relic_item(watchful_relic), items / "WatchfulEyeRelic.png")
    save(relic_item(tyrant_relic), items / "EyeTyrantRelic.png")

    save(mask_icon("aAb", False), items / "WatchfulEyeMask.png")
    save(mask_icon("Ppq", True), items / "EyeTyrantMask.png")
    save(mask_head("aAb", False), items / "WatchfulEyeMask_Head.png")
    save(mask_head("Ppq", True), items / "EyeTyrantMask_Head.png")


if __name__ == "__main__":
    main()
