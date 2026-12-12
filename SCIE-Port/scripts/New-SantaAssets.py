"""Build original rigid Santa and one-bone sleigh assets for Net_x25.01.17."""

from math import exp, hypot, pi, sin
from pathlib import Path
from random import Random
from runpy import run_path
from struct import pack
import wave

from PIL import Image, ImageDraw


pipeline = run_path(str(Path(__file__).with_name('New-PyramidGuardianAssets.py')))
Guardian, export, assets = (pipeline[name] for name in ('Guardian', 'export', 'ASSETS'))
COAT, DARK_RED, FUR, BEARD, SKIN, NOSE, BLACK, GOLD, WOOD, DARK_WOOD, IRON, GREEN, RIBBON, PAPER, EYES, IVORY = range(16)
COLORS = (
    (157, 35, 44), (102, 27, 39), (223, 217, 191), (239, 232, 211),
    (197, 141, 107), (195, 104, 88), (40, 36, 39), (201, 155, 75),
    (118, 70, 45), (71, 42, 31), (52, 58, 65), (44, 92, 75),
    (221, 171, 105), (66, 117, 126), (41, 43, 47), (208, 192, 157),
)


def atlas():
    image = Image.new('RGB', (256, 256))
    random = Random(1819)
    for material, color in enumerate(COLORS):
        tile = Image.new('RGB', (32, 32))
        for y in range(32):
            for x in range(32):
                shade = random.randrange(-3, 4)
                if material in (FUR, BEARD):
                    shade += (1, -9, 7, 0, -3)[(x + y // 5) % 5]
                elif material in (WOOD, DARK_WOOD, COAT, DARK_RED):
                    shade += (4, 2, 0, -8, -3, 3)[(x + y // 11) % 6]
                elif material in (GREEN, PAPER):
                    shade += ((x // 4 ^ y // 4) & 1) * 4
                elif material == GOLD:
                    shade += 10 - (x + y) % 17
                tile.putpixel((x, y), tuple(max(0, min(255, c + shade)) for c in color))
        image.paste(tile.resize((64, 64), Image.Resampling.NEAREST),
                    ((material % 4) * 64, (3 - material // 4) * 64))
    image.save(assets / 'Textures/SantaVisit.png')


def santa():
    model = Guardian('WinterSanta', .76, 1.37, 1.44, .132, .339)
    band, piece = model.band, model.piece
    piece('Body', .67, 1.435, (.535, .414), (.582, .337), COAT, (0, -.022), .05)
    piece('Body', .71, 1.12, (.525, .409), (.60, .465), COAT, (0, -.032), .06)
    band('Body', .67, .735, .535, .417, FUR, z=-.023)
    band('Body', .825, .914, .575, .455, BLACK, z=-.034)
    band('Body', .827, .919, .119, .029, GOLD, .014, -.267)
    band('Body', .851, .898, .073, .027, DARK_WOOD, .014, -.285)
    piece('Body', .914, 1.406, (.066, .034), (.061, .03), DARK_RED, (.014, -.232))
    for y in (.967, 1.077, 1.177):
        band('Body', y, y + .034, .032, .025, GOLD, .028, -.258)
    piece('Head', -.052, .322, (.268, .254), (.339, .294), SKIN, bevel=.04)
    band('Head', .056, .265, .352, .17, BEARD, z=.111)
    piece('Head', -.248, .101, (.103, .094), (.298, .167), BEARD, (0, -.194), .028)
    piece('Head', -.157, .025, (.2, .08), (.287, .137), FUR, (.006, -.205), .025)
    for sign in (-1, 1):
        band('Head', .116, .184, .059, .083, SKIN, .165 * sign, -.009)
        band('Head', .167, .195, .043, .021, EYES, .075 * sign, -.144)
        band('Head', .206, .226, .072, .023, FUR, .077 * sign, -.145)
        band('Head', .055, .099, .114, .052, BEARD, .055 * sign, -.184)
    band('Head', .101, .158, .066, .09, NOSE, 0, -.166)
    band('Head', .272, .348, .394, .338, FUR, z=.002)
    piece('Head', .339, .465, (.366, .319), (.281, .254), COAT, (.012, .009), .046)
    piece('Head', .434, .528, (.222, .229), (.125, .163), DARK_RED, (.078, .041), .04)
    piece('Head', .468, .563, (.084, .091), (.069, .079), FUR, (.144, .083), .022)
    for i in (1, 2):
        hand, leg = f'Hand{i}', f'Leg{i}'
        piece(hand, -.425, .035, (.167, .181), (.209, .22), COAT, bevel=.029)
        band(hand, -.462, -.394, .184, .207, FUR)
        piece(hand, -.576, -.438, (.137, .161), (.161, .177), BLACK)
        piece(leg, -.645, .018, (.193, .212), (.237, .275), DARK_RED)
        band(leg, -.61, -.557, .208, .231, FUR)
        piece(leg, -.756, -.583, (.205, .327), (.191, .265), BLACK, (0, -.05), .03)
        band(leg, -.755, -.719, .212, .331, IRON, z=-.05)
    return model


def rail(model, x, y, z, points, width, material):
    """Closed bent beam with a constant width and hand-placed runner profile."""
    low = [(x - width / 2, y + height, z + depth) for depth, height in points]
    high = [(x + width / 2, y + height, z + depth) for depth, height in points]
    # Use convex cross-section strips to keep the curly toe visible from either side.
    half = len(points) // 2
    for i in range(half - 1):
        indices = i, i + 1, len(points) - 2 - i, len(points) - 1 - i
        model.face('Body', [low[j] for j in reversed(indices)], material)
        model.face('Body', [high[j] for j in indices], material)
    for i in range(len(points)):
        j = (i + 1) % len(points)
        model.face('Body', [low[j], high[j], high[i], low[i]], material)


def antler(model, start, end, width):
    x, y, z = start
    nx, ny, nz = end
    length = hypot(nx - x, ny - y)
    dx, dy = -(ny - y) * width / (2 * length), (nx - x) * width / (2 * length)
    a = [(x-dx, y-dy, z-width/2), (x+dx, y+dy, z-width/2),
         (x+dx, y+dy, z+width/2), (x-dx, y-dy, z+width/2)]
    b = [(nx + (px-x)*.65, ny + (py-y)*.65, nz + (pz-z)*.65) for px, py, pz in a]
    model.face('Body', a[::-1], WOOD)
    model.face('Body', b, WOOD)
    for i in range(4):
        j = (i + 1) % 4
        model.face('Body', [a[j], b[j], b[i], a[i]], WOOD)


def sleigh():
    model = Guardian('WinterSleigh', 0, 0, 0, 0, 0)
    model.pivots = {'Body': (0, 0, 0)}
    model.meshes = {'Body': []}

    def box(y0, y1, width, depth, material, x=0, z=0):
        model.band('Body', y0, y1, width, depth, material, x, z)

    runner = [(1.75, .018), (-1.28, .018), (-1.65, .137), (-1.92, .378),
              (-1.92, .483), (-1.61, .265), (-1.23, .135), (1.75, .132)]
    for x in (-.676, .676):
        rail(model, x, 0, 0, runner, .115, IRON)
        box(.15, .41, .129, .16, DARK_WOOD, x, -.93)
        box(.15, .41, .129, .16, DARK_WOOD, x, 1.13)
        box(.412, .923, .112, 2.61, DARK_RED, x, .374)
        box(.905, 1.007, .152, 2.70, WOOD, x, .371)
        box(.553, .606, .122, 2.52, GOLD, x, .381)
        for z in (-.83, .34, 1.52):
            box(.589, .693, .142, .079, GOLD, x, z)
    model.piece('Body', .324, .498, (1.23, 2.61), (1.43, 2.86), COAT, (0, .292), .12)
    box(.472, .569, 1.218, 2.607, DARK_WOOD, z=.295)
    box(.50, .896, 1.35, .115, DARK_RED, z=1.661)
    box(.884, .988, 1.38, .145, WOOD, z=1.67)
    box(.527, .637, .143, .14, GOLD, z=1.715)
    box(.573, .701, 1.11, .51, WOOD, z=-.383)
    box(.691, .775, 1.104, .509, GREEN, z=-.405)
    box(.702, 1.041, 1.12, .108, DARK_WOOD, z=-.158)
    box(.803, 1.028, 1.06, .145, GREEN, z=-.147)
    box(.573, .701, 1.11, .47, WOOD, z=.667)
    box(.691, .775, 1.104, .47, GREEN, z=.68)
    box(.702, 1.041, 1.12, .108, DARK_WOOD, z=.90)
    box(.803, 1.028, 1.06, .145, GREEN, z=.91)
    model.piece('Body', .48, .995, (.92, .21), (.79, .37), DARK_RED, (0, -1.047), .09)
    model.piece('Body', .874, 1.416, (.276, .304), (.386, .399), WOOD, (0, -1.276), .04)
    model.piece('Body', 1.114, 1.433, (.30, .44), (.348, .298), IVORY, (0, -1.49), .052)
    box(1.182, 1.294, .146, .097, DARK_WOOD, z=-1.694)
    box(.941, 1.014, .314, .369, GREEN, z=-1.264)
    box(.898, 1.003, .098, .077, GOLD, z=-1.454)
    for sign in (-1, 1):
        box(1.324, 1.381, .026, .055, EYES, sign * .178, -1.512)
        model.piece('Body', 1.347, 1.481, (.096, .121), (.142, .145), DARK_WOOD, (sign*.212, -1.259), .026)
        a, b = (sign*.13, 1.411, -1.229), (sign*.254, 1.606, -1.179)
        c, d = (sign*.418, 1.758, -1.140), (sign*.476, 1.938, -1.174)
        for start, end, width in ((a, b, .091), (b, c, .081), (c, d, .073),
                                  (b, (sign*.245, 1.822, -1.227), .076),
                                  (c, (sign*.552, 1.846, -1.191), .066)):
            antler(model, start, end, width)

    for x, z, y, size, color in ((-.38, 1.31, .569, .40, PAPER), (.14, 1.31, .569, .48, COAT),
                                  (.46, 1.38, .569, .23, GREEN), (-.38, 1.31, .969, .27, IVORY),
                                  (.13, 1.32, 1.049, .27, DARK_RED)):
        box(y, y + size, size, size, color, x, z)
        box(y, y + size + .009, .068, size + .016, RIBBON, x, z)
        box(y, y + size + .011, size + .017, .064, RIBBON, x, z)
        for bow_x in (x - .034, x + .034):
            box(y + size, y + size + .046, .055, .075, GOLD, bow_x, z)
    return model


def egg():
    icon = Image.new('RGBA', (64, 64))
    draw = ImageDraw.Draw(icon)
    draw.polygon([(13, 41), (18, 22), (30, 9), (40, 12), (50, 26), (54, 43),
                  (47, 53), (31, 57), (18, 52)], fill='#552530')
    draw.polygon([(17, 41), (21, 24), (31, 13), (40, 16), (46, 28), (50, 42),
                  (44, 49), (32, 52), (22, 48)], fill='#ac3541')
    draw.polygon([(17, 39), (43, 31), (49, 38), (49, 45), (24, 51), (18, 47)], fill='#e0dac0')
    draw.rectangle((29, 16, 32, 22), fill='#ebba78')
    draw.rectangle((23, 25, 25, 34), fill='#d25956')
    icon.save(assets / 'Textures/SantaEgg.png')


def bell():
    audio = assets / 'Audio/SCIESantaBell.wav'
    audio.parent.mkdir(parents=True, exist_ok=True)
    rate = 22050
    overtones = ((1164, .32, 4.8), (1798, .17, 8.6), (2476, .09, 11), (3381, .07, 20))
    with wave.open(str(audio), 'wb') as stream:
        stream.setparams((1, 2, rate, 0, 'NONE', 'not compressed'))
        samples = bytearray()
        for i in range(int(1.55 * rate)):
            t = i / rate
            value = 0
            for strike, volume in ((0, 1), (.19, .72), (.37, .44)):
                age = t - strike
                if age < 0:
                    continue
                value += min(1, age * 550) * volume * sum(
                    strength * sin(2 * pi * hz * age) * exp(-damping * age)
                    for hz, strength, damping in overtones)
            samples.extend(pack('<h', int(value * 28000)))
        stream.writeframes(samples)


if __name__ == '__main__':
    atlas()
    export(santa())
    export(sleigh())
    egg()
    bell()
