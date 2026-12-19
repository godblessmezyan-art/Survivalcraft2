#!/usr/bin/env python3
"""Generate the original 512x512 Duat block atlas (16x16 grid, 32px tiles, slots 0-39)."""
import math
import os
import random
from PIL import Image, ImageDraw

SIZE = 512
TILE = 32
ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
OUT = os.path.join(ROOT, "src", "SCIEPort", "Assets", "Textures", "Duat.png")

OBSIDIAN = (20, 16, 31, 255)
OBSIDIAN_D = (11, 8, 20, 255)
OBSIDIAN_L = (38, 32, 56, 255)
LAPIS = (27, 36, 64, 255)
LAPIS_D = (17, 23, 44, 255)
LAPIS_L = (43, 58, 96, 255)
GOLD = (216, 166, 60, 255)
GOLD_D = (140, 100, 30, 255)
GOLD_L = (244, 214, 128, 255)
IVORY = (232, 220, 192, 255)
IVORY_D = (176, 160, 128, 255)
SOUL = (79, 224, 208, 255)
SOUL_D = (32, 118, 124, 255)
EMBER = (200, 70, 46, 255)
EMBER_L = (248, 138, 80, 255)


def tile():
    img = Image.new("RGBA", (TILE, TILE), (0, 0, 0, 0))
    return img, ImageDraw.Draw(img)


def noise(img, rng, amount=10, alpha=(255,)):
    px = img.load()
    for y in range(TILE):
        for x in range(TILE):
            r, g, b, a = px[x, y]
            if a == 0:
                continue
            n = rng.randint(-amount, amount)
            px[x, y] = (max(0, min(255, r + n)), max(0, min(255, g + n)),
                        max(0, min(255, b + n)), a)


def frame(d, color=GOLD, inset=1):
    d.rectangle([inset, inset, TILE - 1 - inset, TILE - 1 - inset], outline=color)


def stone_tile(data):
    img, d = tile()
    d.rectangle([0, 0, 31, 31], fill=OBSIDIAN)
    for row in range(0, 32, 8):
        offset = 8 if (row // 8) % 2 else 0
        d.line([(0, row), (31, row)], fill=OBSIDIAN_D)
        for col in range(offset, 32, 16):
            d.line([(col, row), (col, row + 7)], fill=OBSIDIAN_D)
        for col in range(offset + 2, 32, 16):
            d.line([(col, row + 2), (col + 8, row + 2)], fill=OBSIDIAN_L)
    if data == 1:
        d.line([(5, 4), (11, 11), (8, 17), (15, 23), (13, 29)], fill=(6, 4, 12, 255))
        d.line([(22, 3), (19, 9), (24, 14)], fill=(6, 4, 12, 255))
        d.line([(6, 5), (10, 10), (9, 14)], fill=OBSIDIAN_L)
    elif data == 2:
        d.rectangle([8, 8, 23, 23], outline=OBSIDIAN_L)
        d.polygon([(16, 6), (25, 16), (16, 26), (7, 16)], outline=(70, 60, 96, 255))
        d.line([(16, 10), (16, 22)], fill=OBSIDIAN_L)
        d.line([(10, 16), (22, 16)], fill=OBSIDIAN_L)
    elif data == 3:
        d.rectangle([3, 3, 28, 28], outline=GOLD_D)
        marks = [(8, 6, 8, 12), (8, 6, 13, 6), (12, 12, 19, 12), (16, 12, 16, 19),
                 (16, 19, 23, 19), (20, 9, 24, 9), (22, 9, 22, 16), (6, 20, 11, 20),
                 (9, 20, 9, 25), (15, 23, 20, 25)]
        for x1, y1, x2, y2 in marks:
            d.line([(x1, y1), (x2, y2)], fill=GOLD_L)
        for x, y in [(7, 7), (24, 7), (7, 24), (24, 24), (16, 16)]:
            d.point((x, y), fill=(255, 240, 176, 255))
    noise(img, random.Random(100 + data))
    return img


def brick_tile(data):
    img, d = tile()
    d.rectangle([0, 0, 31, 31], fill=LAPIS)
    if data == 0:
        for row in range(0, 32, 8):
            d.line([(0, row), (31, row)], fill=GOLD_D)
            d.line([(0, row + 1), (31, row + 1)], fill=LAPIS_L)
        for col in (0, 15, 31):
            d.line([(col, 0), (col, 31)], fill=GOLD)
        d.line([(4, 4), (11, 4)], fill=GOLD_L)
        d.line([(18, 12), (27, 12)], fill=GOLD)
        d.line([(3, 28), (12, 28)], fill=GOLD_D)
    elif data == 1:
        d.rectangle([0, 0, 31, 31], fill=LAPIS_D)
        d.rectangle([2, 0, 7, 31], fill=GOLD)
        d.rectangle([3, 0, 4, 31], fill=GOLD_L)
        d.rectangle([24, 0, 29, 31], fill=GOLD)
        d.rectangle([26, 0, 27, 31], fill=GOLD_L)
        for y in (4, 12, 20, 28):
            d.line([(10, y), (21, y)], fill=LAPIS_L)
    else:
        d.rectangle([0, 0, 31, 31], fill=LAPIS_D)
        d.ellipse([5, 5, 26, 26], fill=GOLD_D)
        d.ellipse([7, 7, 24, 24], fill=GOLD)
        d.ellipse([11, 11, 20, 20], fill=GOLD_L)
        for i in range(8):
            a = i * math.pi / 4
            x1 = 16 + int(round(11 * math.cos(a)))
            y1 = 16 + int(round(11 * math.sin(a)))
            x2 = 16 + int(round(15 * math.cos(a)))
            y2 = 16 + int(round(15 * math.sin(a)))
            d.line([(x1, y1), (x2, y2)], fill=GOLD_L)
    noise(img, random.Random(120 + data), 8)
    return img


def light_tile(data):
    img, d = tile()
    d.rectangle([0, 0, 31, 31], fill=OBSIDIAN_D)
    frame(d, GOLD_D, 2)
    if data == 0:  # soul flame
        d.polygon([(16, 3), (23, 14), (21, 25), (11, 25), (9, 14)], fill=SOUL_D)
        d.polygon([(16, 6), (21, 15), (19, 23), (13, 23), (11, 15)], fill=SOUL)
        d.polygon([(16, 11), (19, 18), (17, 23), (14, 23), (13, 18)], fill=(196, 252, 244, 255))
        d.point((14, 12), fill=(126, 96, 208, 255))
        d.point((19, 14), fill=(126, 96, 208, 255))
    elif data == 1:  # sun disc
        d.ellipse([5, 5, 26, 26], fill=GOLD_D)
        d.ellipse([7, 7, 24, 24], fill=GOLD)
        d.ellipse([10, 10, 21, 21], fill=GOLD_L)
        d.ellipse([13, 13, 18, 18], fill=(255, 252, 228, 255))
        for i in range(8):
            a = i * math.pi / 4
            x1 = 16 + int(round(12 * math.cos(a)))
            y1 = 16 + int(round(12 * math.sin(a)))
            x2 = 16 + int(round(15 * math.cos(a)))
            y2 = 16 + int(round(15 * math.sin(a)))
            d.line([(x1, y1), (x2, y2)], fill=GOLD_L)
    elif data == 2:  # soul crystal
        d.polygon([(16, 3), (25, 14), (20, 28), (12, 28), (7, 14)], fill=SOUL_D)
        d.polygon([(16, 6), (22, 14), (18, 25), (13, 25), (10, 14)], fill=SOUL)
        d.polygon([(16, 7), (19, 14), (16, 22), (12, 14)], fill=(206, 252, 246, 255))
        d.line([(16, 7), (16, 22)], fill=(236, 255, 252, 255))
    else:  # soul lamp
        d.rectangle([9, 4, 22, 27], fill=GOLD_D, outline=GOLD)
        d.rectangle([11, 7, 20, 24], fill=(60, 20, 18, 255))
        d.ellipse([12, 10, 19, 22], fill=EMBER)
        d.ellipse([14, 13, 17, 20], fill=EMBER_L)
        d.rectangle([7, 2, 24, 5], fill=GOLD)
        d.rectangle([8, 26, 23, 29], fill=GOLD)
        d.line([(16, 8), (16, 11)], fill=GOLD_L)
    noise(img, random.Random(140 + data), 6)
    return img


def river_tile(data):
    alpha = 190 if data < 2 else 205
    base = (13, 39, 51, alpha) if data < 2 else (8, 27, 40, alpha)
    img = Image.new("RGBA", (TILE, TILE), base)
    d = ImageDraw.Draw(img)
    rng = random.Random(160 + data)
    for i in range(3 if data == 0 else 5):
        y = 5 + i * 6 + rng.randint(-1, 1)
        x0 = rng.randint(0, 8)
        d.line([(x0, y), (min(31, x0 + rng.randint(10, 20)), y)], fill=(42, 102, 112, alpha))
        if data == 1:
            d.line([(x0 + 4, y + 1), (min(31, x0 + 16), y + 1)], fill=(79, 224, 208, 150))
        if data == 2:
            d.line([(x0, y + 2), (min(31, x0 + 12), y + 2)], fill=(4, 16, 28, 190))
    px = img.load()
    for y in range(TILE):
        for x in range(TILE):
            r, g, b, a = px[x, y]
            n = rng.randint(-4, 4)
            px[x, y] = (max(0, r + n), max(0, g + n), max(0, b + n), a)
    return img


def reed_tile(data):
    img, d = tile()
    rng = random.Random(180 + data)
    stalks = [(9, 24), (15, 27), (22, 24)] if data == 0 else [(6, 27), (11, 28), (16, 29), (21, 27), (26, 28)]
    for x, top in stalks:
        bottom = 31
        for y in range(top, bottom):
            if rng.random() < 0.12:
                continue
            color = SOUL_D if y > top + 4 else SOUL
            d.point((x, y), fill=color)
        # leaves
        d.line([(x, top + 4), (x - 2, top + 2)], fill=SOUL_D)
        d.line([(x, top + 7), (x + 2, top + 5)], fill=SOUL_D)
        # glowing tip
        d.point((x, top), fill=(206, 252, 246, 255))
        if data == 1:
            d.point((x, top - 1), fill=(79, 224, 208, 255))
            d.line([(x, top + 2), (x + 3, top)], fill=SOUL)
    # keep corner pixels transparent for cross geometry
    px = img.load()
    px[0, 0] = (0, 0, 0, 0)
    px[31, 0] = (0, 0, 0, 0)
    px[0, 31] = (0, 0, 0, 0)
    px[31, 31] = (0, 0, 0, 0)
    return img


def draw_scale_emblem(d, cx, cy, size, color, glow=None):
    d.line([(cx, cy - size), (cx, cy + size)], fill=color, width=2 if size > 6 else 1)
    d.line([(cx - size, cy - size + 2), (cx + size, cy - size + 2)], fill=color)
    d.arc([cx - size - 2, cy - 1, cx - size + 4, cy + 5], 0, 180, fill=color)
    d.arc([cx + size - 4, cy - 1, cx + size + 2, cy + 5], 0, 180, fill=color)
    d.line([(cx - size - 2, cy + 3), (cx - size + 4, cy + 3)], fill=color)
    d.line([(cx + size - 4, cy + 3), (cx + size + 2, cy + 3)], fill=color)
    d.ellipse([cx - 2, cy + size - 2, cx + 2, cy + size + 2], fill=color)
    if glow:
        for dx, dy in [(-size - 1, -size + 1), (size + 1, -size + 1), (0, cy + size + 3)]:
            d.point((cx + dx, cy + dy), fill=glow)


def altar_tile(data):
    img, d = tile()
    d.rectangle([0, 0, 31, 31], fill=OBSIDIAN)
    frame(d, GOLD_D if data == 0 else GOLD, 1)
    d.rectangle([3, 3, 28, 28], outline=LAPIS_L if data == 0 else GOLD_L)
    if data >= 1:
        aura = (84, 58, 20, 255) if data == 1 else (128, 96, 40, 255)
        d.rectangle([5, 5, 26, 26], outline=aura)
    draw_scale_emblem(d, 16, 16, 7, IVORY if data == 0 else GOLD_L, GOLD_L if data else None)
    if data == 2:
        for x, y in [(6, 6), (25, 6), (6, 25), (25, 25), (16, 4), (16, 27)]:
            d.point((x, y), fill=(255, 248, 214, 255))
    noise(img, random.Random(200 + data), 6)
    return img


def glyph_tile(hour):
    img, d = tile()
    d.rectangle([0, 0, 31, 31], fill=LAPIS_D)
    frame(d, GOLD_D, 1)
    for x, y in [(2, 2), (29, 2), (2, 29), (29, 29)]:
        d.point((x, y), fill=GOLD)
    col = GOLD if hour % 2 == 0 else SOUL
    hi = GOLD_L if hour % 2 == 0 else (206, 252, 246, 255)
    cx, cy = 16, 16
    kind = hour % 6
    if kind == 0:
        d.ellipse([8, 8, 23, 23], outline=col)
        d.ellipse([13, 13, 18, 18], fill=hi)
    elif kind == 1:
        d.line([(16, 5), (16, 26)], fill=col)
        d.line([(7, 12), (25, 12)], fill=col)
        d.line([(10, 23), (22, 23)], fill=hi)
    elif kind == 2:
        d.polygon([(16, 6), (25, 25), (7, 25)], outline=col)
        d.line([(16, 12), (16, 21)], fill=hi)
    elif kind == 3:
        d.line([(7, 8), (16, 16), (25, 8)], fill=col)
        d.line([(7, 15), (16, 23), (25, 15)], fill=hi)
    elif kind == 4:
        d.rectangle([8, 8, 23, 23], outline=col)
        d.line([(8, 8), (23, 23)], fill=col)
        d.line([(23, 8), (8, 23)], fill=hi)
    else:
        for i in range(3):
            d.line([(8, 9 + i * 6), (23, 9 + i * 6)], fill=col if i % 2 == 0 else hi)
        d.line([(16, 6), (16, 9)], fill=col)
        d.line([(16, 22), (16, 25)], fill=col)
    # hour dots along the top edge
    dots = (hour % 12) + 1
    for i in range(dots):
        x = 4 + (i % 12) * 2
        if x <= 27:
            d.point((x, 3), fill=hi)
    noise(img, random.Random(220 + hour), 5)
    return img


def scale_tile(data):
    img, d = tile()
    if data == 0:  # base
        d.rectangle([0, 0, 31, 31], fill=OBSIDIAN)
        for row in (0, 15):
            d.line([(0, row), (31, row)], fill=OBSIDIAN_D)
        d.line([(0, 7), (31, 7)], fill=OBSIDIAN_L)
        d.rectangle([0, 1, 31, 3], fill=GOLD_D)
        d.rectangle([0, 28, 31, 30], fill=GOLD_D)
        for x in range(3, 31, 8):
            d.line([(x, 10), (x, 26)], fill=LAPIS_L)
        d.line([(2, 2), (29, 2)], fill=GOLD)
    elif data == 1:  # pillar
        d.rectangle([0, 0, 31, 31], fill=OBSIDIAN)
        d.rectangle([3, 0, 9, 31], fill=GOLD_D)
        d.rectangle([5, 0, 7, 31], fill=GOLD)
        d.rectangle([10, 0, 11, 31], fill=GOLD_L)
        d.rectangle([22, 0, 28, 31], fill=GOLD_D)
        d.rectangle([24, 0, 26, 31], fill=GOLD)
        for y in (4, 16, 28):
            d.line([(13, y), (21, y)], fill=LAPIS_L)
    elif data == 2:  # beam
        d.rectangle([0, 0, 31, 31], fill=GOLD_D)
        d.rectangle([0, 4, 31, 27], fill=GOLD)
        d.rectangle([0, 7, 31, 12], fill=GOLD_L)
        d.rectangle([0, 21, 31, 24], fill=GOLD_D)
        for x in range(2, 32, 8):
            d.line([(x, 5), (x + 4, 26)], fill=(188, 140, 44, 255))
        d.line([(0, 15), (31, 15)], fill=(255, 238, 176, 255))
    elif data == 3:  # chain
        d.rectangle([0, 0, 31, 31], fill=(16, 13, 28, 255))
        for y in range(2, 30, 9):
            d.ellipse([10, y, 21, y + 6], outline=GOLD)
            d.ellipse([12, y + 1, 19, y + 5], outline=GOLD_L)
            d.line([(15, y + 6), (16, y + 9)], fill=GOLD_D)
    elif data in (4, 5):  # pans
        d.rectangle([0, 0, 31, 31], fill=OBSIDIAN)
        d.ellipse([2, 5, 29, 29], fill=GOLD_D)
        d.ellipse([4, 7, 27, 27], fill=(44, 34, 26, 255))
        d.ellipse([5, 8, 26, 26], outline=GOLD)
        if data == 4:
            # heart emblem
            d.ellipse([9, 12, 16, 19], fill=EMBER)
            d.ellipse([15, 12, 22, 19], fill=EMBER)
            d.polygon([(9, 17), (22, 17), (16, 24)], fill=EMBER)
            d.point((14, 15), fill=EMBER_L)
        else:
            # feather emblem
            d.line([(11, 23), (21, 11)], fill=GOLD_L)
            d.polygon([(21, 11), (17, 19), (12, 24), (14, 17)], fill=IVORY)
            for i in range(3):
                d.line([(15 + i * 2, 19 - i * 3), (19 + i, 17 - i * 2)], fill=IVORY_D)
    elif data == 6:  # heart
        d.rectangle([0, 0, 31, 31], fill=(24, 12, 18, 255))
        frame(d, GOLD_D, 2)
        d.ellipse([6, 7, 16, 17], fill=EMBER)
        d.ellipse([14, 7, 24, 17], fill=EMBER)
        d.polygon([(6, 15), (24, 15), (15, 27)], fill=EMBER)
        d.ellipse([8, 9, 13, 14], fill=EMBER_L)
        d.line([(9, 10), (11, 12)], fill=(255, 244, 214, 255))
        d.line([(15, 17), (15, 24)], fill=IVORY)
    elif data == 7:  # feather
        d.rectangle([0, 0, 31, 31], fill=(20, 20, 28, 255))
        frame(d, GOLD_D, 2)
        d.polygon([(24, 5), (18, 18), (9, 27), (12, 16), (18, 8)], fill=IVORY)
        d.line([(25, 5), (8, 27)], fill=GOLD)
        for i in range(4):
            d.line([(20 - i * 3, 10 + i * 4), (14 - i * 2, 12 + i * 4)], fill=IVORY_D)
            d.line([(21 - i * 3, 9 + i * 4), (25 - i * 2, 11 + i * 4)], fill=IVORY_D)
    else:  # fulcrum sun disc
        d.rectangle([0, 0, 31, 31], fill=OBSIDIAN)
        d.ellipse([4, 4, 27, 27], fill=GOLD_D)
        d.ellipse([6, 6, 25, 25], fill=GOLD)
        d.ellipse([10, 10, 21, 21], fill=GOLD_L)
        d.ellipse([13, 13, 18, 18], fill=(255, 246, 198, 255))
        for i in range(8):
            a = i * math.pi / 4
            d.point((16 + int(round(13 * math.cos(a))), 16 + int(round(13 * math.sin(a)))),
                    fill=(255, 246, 198, 255))
    noise(img, random.Random(240 + data), 6)
    return img


def build():
    atlas = Image.new("RGBA", (SIZE, SIZE), (0, 0, 0, 0))
    slots = []
    for data in range(4):
        slots.append(stone_tile(data))
    for data in range(3):
        slots.append(brick_tile(data))
    for data in range(4):
        slots.append(light_tile(data))
    for data in range(3):
        slots.append(river_tile(data))
    for data in range(2):
        slots.append(reed_tile(data))
    for data in range(3):
        slots.append(altar_tile(data))
    for hour in range(12):
        slots.append(glyph_tile(hour))
    for data in range(9):
        slots.append(scale_tile(data))
    assert len(slots) == 40, len(slots)
    for index, img in enumerate(slots):
        atlas.paste(img, ((index % 16) * TILE, (index // 16) * TILE))
    os.makedirs(os.path.dirname(OUT), exist_ok=True)
    atlas.save(OUT)
    return atlas, slots


def verify(atlas, slots):
    assert atlas.size == (512, 512) and atlas.mode == "RGBA"
    assert len(slots) == 40
    for index, img in enumerate(slots):
        colors = img.getcolors(maxcolors=4096)
        assert colors and len(colors) > 3, f"slot {index} too plain"
        if index in (11, 12, 13):
            assert 150 <= colors[0][1][3] <= 220 or any(150 <= c[1][3] <= 220 for c in colors), f"river slot {index} alpha"
        if index in (14, 15):
            assert img.getpixel((0, 0))[3] == 0, f"reed slot {index} corner alpha"
    print("Duat atlas verified: 512x512 RGBA, 40 painted slots (0-39).")


if __name__ == "__main__":
    atlas, slots = build()
    verify(atlas, slots)
    print("Wrote", OUT)
