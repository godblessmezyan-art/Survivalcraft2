"""Export original chef meshes and pixel textures for the target SCNET renderer."""

from random import Random
from runpy import run_path
from pathlib import Path

from PIL import Image, ImageDraw


SCRIPT_DIR = Path(__file__).resolve().parent
TOOLS = run_path(str(SCRIPT_DIR / "New-PyramidGuardianAssets.py"))
ASSETS = TOOLS["ASSETS"]
WHITE, CREAM, PLEAT, SKIN, HAIR, EYE, APRON, POCKET, BUTTON, PANTS, SHOE, CUFF = range(12)
PALETTE = (
    (233, 232, 218), (217, 208, 184), (220, 224, 214), (188, 131, 92),
    (73, 47, 41), (37, 39, 44), (44, 58, 64), (56, 75, 78),
    (161, 122, 73), (66, 63, 64), (38, 37, 35), (194, 195, 181),
)


def chef():
    model = TOOLS["Guardian"]("Chef", .79, 1.36, 1.43, .116, .25)
    piece, band = model.piece, model.band
    piece("Body", .74, 1.43, (.35, .255), (.446, .272), CREAM)
    piece("Body", .58, 1.25, (.413, .038), (.30, .041), APRON, (0, -.132))
    piece("Body", .79, .92, (.205, .025), (.214, .032), POCKET, (.029, -.159))
    band("Body", .921, .939, .213, .031, CUFF, .029, -.16)
    band("Body", .817, .866, .433, .289, POCKET)
    band("Body", .815, .858, .146, .066, APRON, .055, .155)
    band("Body", 1.221, 1.406, .073, .024, WHITE, -.11, -.135)
    band("Body", 1.223, 1.269, .049, .015, BUTTON, -.106, -.153)
    band("Body", 1.369, 1.435, .25, .235, WHITE)
    piece("Head", -.033, .345, (.244, .255), (.331, .316), SKIN)
    band("Head", .228, .366, .333, .319, HAIR, z=.012)
    band("Head", .288, .387, .353, .339, CREAM, z=.006)
    piece("Head", .352, .518, (.348, .323), (.446, .404), PLEAT, (0, .008), .057)
    piece("Head", .495, .558, (.446, .404), (.384, .351), WHITE, (0, .008), .064)
    for sign in (-1, 1):
        band("Head", .145, .171, .041, .023, EYE, .074 * sign, -.14)
        band("Head", .188, .205, .057, .023, HAIR, .075 * sign, -.147)
        band("Head", .105, .174, .062, .081, SKIN, .143 * sign, -.013)
        band("Head", .059, .083, .088, .024, HAIR, .043 * sign, -.135)
    band("Head", .093, .134, .059, .044, SKIN, 0, -.154)
    for side in (1, 2):
        hand, leg = f"Hand{side}", f"Leg{side}"
        piece(hand, -.394, .043, (.15, .173), (.177, .205), CREAM)
        band(hand, -.413, -.347, .157, .183, CUFF)
        piece(hand, -.556, -.39, (.115, .143), (.143, .164), SKIN)
        piece(leg, -.707, .052, (.15, .168), (.202, .227), PANTS)
        piece(leg, -.789, -.653, (.19, .279), (.172, .23), SHOE, (0, -.043))
    return model


def character_atlas():
    image = Image.new("RGB", (256, 256), PALETTE[SHOE])
    random = Random(1700)
    for index, color in enumerate(PALETTE):
        tile = Image.new("RGB", (64, 64), color)
        for y in range(64):
            for x in range(64):
                shade = random.choice((-3, -2, -1, 0, 0, 1, 2, 3))
                if index == PLEAT:
                    shade += (-11, -6, 3, 6, 6, 4, 0, -7)[(x + y // 16) % 8]
                if index in (WHITE, CREAM, APRON, POCKET, PANTS, CUFF):
                    shade += ((x + y) % 3 == 0) * 3
                tile.putpixel((x, y), tuple(max(0, min(255, c + shade)) for c in color))
        image.paste(tile, (index % 4 * 64, (3 - index // 4) * 64))
    image.save(ASSETS / "Textures/Chef.png")


def draw_item(atlas, slot, draw_shape):
    tile = Image.new("RGBA", (32, 32))
    draw_shape(ImageDraw.Draw(tile))
    atlas.paste(tile, (slot * 32, 0))


def contract(draw):
    draw.polygon([(5, 7), (24, 5), (27, 10), (26, 24), (8, 27), (4, 23)], fill="#654d37")
    draw.polygon([(6, 8), (23, 6), (25, 10), (24, 22), (9, 25), (6, 22)], fill="#ead9a6")
    draw.polygon([(5, 22), (8, 21), (24, 19), (26, 22), (26, 25), (8, 27)], fill="#b98b58")
    for y, width in [(11, 12), (14, 10), (17, 7)]:
        draw.line((9, y, 9+width, y-1), fill="#8d704a")
    draw.polygon([(20, 18), (25, 17), (27, 20), (26, 24), (22, 25), (19, 22)], fill="#8c3450")
    draw.point((22, 20), fill="#f7bc80")


def plate(draw, edge="#8d8880"):
    draw.ellipse((2, 9, 29, 25), fill=edge)
    draw.ellipse((2, 7, 29, 23), fill="#ded6be")
    draw.ellipse((5, 9, 26, 20), fill="#aaa783")


def mushroom_chicken(draw):
    plate(draw)
    draw.ellipse((5, 10, 27, 21), fill="#89583b")
    for x, y in [(7, 12), (15, 10), (20, 15)]:
        draw.polygon([(x, y+2), (x+2, y), (x+7, y), (x+7, y+4), (x+4, y+6), (x+1, y+5)], fill="#d99051")
        draw.line((x+2, y+1, x+5, y+1), fill="#efba70")
    for x, y in [(7, 16), (19, 11), (15, 16)]:
        draw.rectangle((x+2, y, x+3, y+3), fill="#ede0ab")
        draw.polygon([(x,y), (x+1,y-2), (x+4,y-2), (x+5,y)], fill="#b28760")
    draw.line((11, 19, 14, 18), fill="#627c42", width=2)


def salt_fish(draw):
    plate(draw, "#78888a")
    draw.polygon([(5, 17), (8, 12), (14, 9), (22, 11), (27, 8), (26, 16), (22, 15), (15, 20), (9, 20)],
                 fill="#854b38")
    draw.polygon([(6, 15), (10, 10), (16, 9), (22, 12), (26, 9), (24, 15), (20, 15), (14, 18), (9, 18)],
                 fill="#c98752")
    draw.line((10, 12, 19, 13), fill="#e4b16d", width=2)
    draw.point((9, 14), fill="#382d31")
    for x, y in [(13, 12), (16, 11), (19, 13), (14, 16), (22, 15)]:
        draw.point((x, y), fill="#f5eabd")
    draw.line((17, 20, 21, 19), fill="#66834a", width=2)


def apple_pie(draw):
    plate(draw, "#8d7b88")
    draw.polygon([(6, 16), (12, 7), (24, 11), (26, 16), (25, 22), (8, 22)], fill="#784236")
    draw.polygon([(7, 15), (12, 7), (24, 10), (26, 15), (17, 19), (8, 19)], fill="#d98d41")
    draw.polygon([(9, 15), (13, 9), (23, 11), (24, 14), (16, 17)], fill="#a7513e")
    for start, end in [((10, 13), (19, 16)), ((12, 10), (23, 14)), ((11, 16), (16, 10)), ((17, 16), (21, 11))]:
        draw.line((*start, *end), fill="#f1b75d", width=2)
    draw.line((9, 20, 23, 19), fill="#edab50")


def miracle(draw):
    draw.rectangle((0, 0, 31, 31), fill="#272346")
    draw.rectangle((1, 1, 30, 30), outline="#80617b", width=2)
    draw.rectangle((4, 4, 27, 27), outline="#413a69", width=2)
    draw.polygon([(15, 5), (18, 12), (26, 15), (18, 19), (15, 26), (12, 19), (5, 15), (12, 12)], fill="#b37a68")
    draw.polygon([(15, 9), (17, 13), (22, 15), (17, 17), (15, 22), (13, 17), (9, 15), (13, 13)], fill="#edb76d")
    draw.rectangle((14, 14, 16, 16), fill="#fff1bb")
    for x, y in [(6, 5), (24, 5), (6, 25), (24, 25)]:
        draw.point((x, y), fill="#c9a2a3")


if __name__ == "__main__":
    TOOLS["export"](chef())
    character_atlas()
    items = Image.new("RGBA", (512, 512))
    for i, icon in enumerate((contract, mushroom_chicken, salt_fish, apple_pie, miracle)):
        draw_item(items, i, icon)
    items.save(ASSETS / "Textures/ChefItems.png")
