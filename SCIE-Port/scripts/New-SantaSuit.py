"""Rebuild the wearable winter set. Local axes are in metres, front is -Z."""
from math import cos, sin, pi
from pathlib import Path
from random import Random
from runpy import run_path

from PIL import Image, ImageDraw

pipeline = run_path(str(Path(__file__).with_name("New-PyramidGuardianAssets.py")))
Guardian, export, assets = (pipeline[k] for k in ("Guardian", "export", "ASSETS"))
RED, PLEAT, FUR, WHITE, SHADOW, WOOL, BOOT, INK, GOLD, BRASS, PINE, LEAF, BERRY, SEAM, RIM, LINING = range(16)
palette = (
    "ae1225", "87152a", "f4e9d4", "fff9ea", "d6d5cf", "9d182d", "2e2526", "181720",
    "f5bf54", "bc7027", "0b624c", "259159", "e73738", "73142a", "6b4833", "d4333d",
)


def atlas():
    pixels = Image.new("RGB", (128, 128))
    rng = Random(1225)
    for i, color in enumerate(palette):
        rgb = bytes.fromhex(color)
        for y in range(32):
            for x in range(32):
                n = rng.randint(-4, 4)
                if i in (FUR, WHITE, SHADOW):
                    n += ((x + y // 5) * 7 % 11) - 6
                elif i in (RED, PLEAT, WOOL, SEAM):
                    n += 3 if (x ^ (y // 2)) & 1 else -4
                elif i in (GOLD, BRASS):
                    n += 18 - (x + y) % 27
                pixels.putpixel((i % 4 * 32 + x, (3 - i // 4) * 32 + y),
                                tuple(max(0, min(c + n, 255)) for c in rgb))
    pixels.save(assets / "Textures/SantaSuit.png")


def clothing():
    # Native 64 x 64 outer clothing UVs. Leave the face and hat-brim disk open.
    for name, panels in {
        "Hat": [(6, 15), (29, 38), (45, 52), (54, 61)],
        "Coat": [(4, 17), (27, 40), (46, 51), (55, 60)],
        "Pants": [(5, 16), (28, 39), (46, 52), (54, 60)],
        "Boots": [(5, 16), (28, 39), (46, 52), (54, 60)]
    }.items():
        image = Image.new("RGBA", (64, 64))
        draw = ImageDraw.Draw(image)
        for x0, x1 in panels:
            def band(y0, y1, color):
                draw.rectangle((x0, y0, x1, y1), "#" + palette[color])
            if name == "Hat":
                band(0, 2, RED)
                band(3, 3, FUR)
            elif name == "Coat":
                band(13, 32, RED)
                band(13, 15, FUR)
                band(26, 28, INK)
                band(32, 33, FUR)
            elif name == "Pants":
                band(38, 54, WOOL)
                band(55, 56, PLEAT)
            else:
                band(55, 56, FUR)
                band(57, 62, BOOT)
                band(63, 63, INK)
        if name == "Coat":
            draw.rectangle((10, 16, 11, 25), "#" + palette[FUR])
            draw.rectangle((9, 26, 12, 28), "#" + palette[GOLD])
            draw.rectangle((10, 27, 11, 27), "#" + palette[INK])
        image.save(assets / f"Textures/Clothing/Santa{name}.png")


def suit():
    model = Guardian("SantaSuit", .712, 1.242, 1.381, .020, .1805)
    model.pivots["Head"] = (0, 1.381, .0235)
    for i in (1, 2):
        model.pivots[f"Boot{i}"] = model.pivots[f"Leg{i}"]
        model.meshes[f"Boot{i}"] = []
    band, piece = model.band, model.piece

    def drape(bone, sections, material):
        # Closed octagonal loft. Each ring can shift and turn as the fabric folds.
        rings = []
        for x, y, z, w, d, tilt in sections:
            rings.append([(x + u*w*cos(tilt), y - u*w*sin(tilt), z + v*d)
                          for u, v in ((-.31,-.5),(.31,-.5),(.5,-.31),(.5,.31),
                                       (.31,.5),(-.31,.5),(-.5,.31),(-.5,-.31))])
        model.face(bone, rings[0], material)
        model.face(bone, rings[-1][::-1], material)
        for a, b in zip(rings, rings[1:]):
            for i in range(8):
                j = (i + 1) % 8
                model.face(bone, [a[i], b[i], b[j]], material)
                model.face(bone, [a[i], b[j], a[j]], material)

    def tuft(bone, x, y, z, w, h, d, material):
        drape(bone, [(x,y-h*.5,z,w*.51,d*.56,0), (x,y-h*.16,z,w,d,0),
                     (x,y+h*.21,z,w*.96,d*.96,0), (x,y+h*.5,z,w*.58,d*.6,0)], material)

    # A folded stocking cap with a rounded tassel and a sprig of holly.
    head = "Head"
    drape(head, [(0,.231,-.026,.389,.372,0), (0,.353,-.022,.355,.33,.04),
                 (.051,.429,-.016,.229,.24,.42), (.165,.45,-.012,.127,.158,1.51),
                 (.24,.378,-.023,.09,.103,2.43), (.26,.299,-.038,.053,.064,2.98)], RED)
    band(head,.207,.287,.416,.398,FUR,0,-.026)
    band(head,.28,.295,.403,.378,WHITE,0,-.026)
    tuft(head,.264,.269,-.049,.13,.135,.13,WHITE)
    for x, tilt in ((-.148,-.83),(-.105,.54)):
        drape(head, [(-.125,.245,-.227,.021,.016,tilt),(x,.278,-.229,.039,.019,tilt),
                     (2*x+.125,.304,-.227,.006,.007,tilt)], LEAF if x < -.13 else PINE)
    for x, y in ((-.143,.249),(-.113,.241),(-.123,.265)):
        band(head,y-.014,y+.014,.028,.029,BERRY,x,-.244)
    # The sideburns follow the head. Leave the centre of the face open above the moustache.
    band(head,-.019,.219,.332,.129,SHADOW,0,.076)
    for s in (-1,1):
        drape(head, [(s*.114,-.05,-.15,.07,.075,0), (s*.154,.075,-.103,.057,.16,0),
                     (s*.155,.221,-.084,.059,.17,0)], FUR)
        drape(head, [(s*.082,-.137,-.211,.039,.057,0),(s*.09,.019,-.203,.128,.109,0),
                     (s*.123,.078,-.18,.062,.059,0)], SHADOW)
    drape(head, [(0,-.206,-.248,.061,.055,0), (0,-.118,-.227,.188,.117,0),
                 (0,.043,-.201,.266,.132,0)], FUR)
    for s in (-1,1):
        drape(head, [(s*.093,.012,-.266,.046,.032,0),(s*.061,.052,-.26,.111,.062,0),
                     (s*.032,.079,-.242,.059,.047,0)], WHITE)
    piece(head,-.175,-.013,(.043,.035),(.092,.051),WHITE,(0,-.269))

    body = "Body"
    drape(body, [(0,.743,-.015,.461,.388,0),(0,.92,-.025,.446,.39,0),
                 (0,1.14,-.017,.484,.421,0),(0,1.296,-.01,.472,.357,0),
                 (0,1.348,-.009,.315,.294,0)], RED)
    band(body,.726,.795,.473,.407,FUR,0,-.016)
    band(body,1.274,1.357,.425,.374,FUR,0,-.017)
    band(body,.791,1.289,.059,.044,FUR,0,-.212)
    for y in (.834,1.015,1.102,1.224):
        band(body,y-.019,y+.019,.04,.022,BRASS,0,-.238)
        band(body,y-.014,y+.014,.031,.02,GOLD,0,-.244)
    band(body,.871,.967,.478,.448,INK,0,-.023)
    for y in (.879,.951):
        band(body,y,y+.006,.48,.451,RIM,0,-.023)
    band(body,.863,.975,.154,.036,BRASS,0,-.25)
    band(body,.871,.971,.145,.033,GOLD,0,-.258)
    band(body,.888,.953,.103,.029,INK,0,-.264)
    band(body,.912,.928,.074,.024,GOLD,.03,-.274)
    # Eight-point embroidered snowflake at the back.
    for i in range(8):
        a = i*pi/4
        for r, width in ((.033,.018),(.052,.015),(.07,.02),(.092,.012)):
            x, y = r*sin(a), 1.122+r*cos(a)
            band(body,y-width/2,y+width/2,width,.039,GOLD if r < .09 else WHITE,x,.19)
    band(body,1.102,1.142,.04,.036,WHITE,0,.192)

    for i, s in ((1,-1),(2,1)):
        hand, leg, boot = f"Hand{i}", f"Leg{i}", f"Boot{i}"
        x = s*.066
        piece(hand,-.415,.077,(.173,.209),(.207,.245),RED,(x,0),.037)
        band(hand,-.408,-.374,.185,.221,PLEAT,x)
        band(hand,-.447,-.383,.194,.229,FUR,x)
        piece(hand,-.538,-.419,(.142,.163),(.169,.182),BOOT,(x,-.006),.026)
        piece(hand,-.567,-.526,(.103,.121),(.148,.168),INK,(x,-.01))
        band(hand,-.526,-.471,.054,.056,BOOT,x-s*.038,-.095)
        # Native leg pivots are near the midline. Keep L/R local X asymmetric.
        x = s*.086
        piece(leg,-.523,.1,(.17,.212),(.191,.231),WOOL,(x,-.004),.029)
        band(leg,-.53,-.49,.175,.218,PLEAT,x,-.004)
        band(leg,-.385,-.251,.122,.036,PLEAT,x,-.105)
        band(leg,-.444,.047,.012,.038,SEAM,s*.176,-.008)
        band(leg,-.162,-.042,.031,.122,RED,s*.177,-.006)
        band(leg,-.088,-.055,.038,.13,PLEAT,s*.178,-.006)
        band(boot,-.687,-.465,.189,.246,BOOT,x,-.016)
        band(boot,-.511,-.44,.196,.257,FUR,x,-.015)
        band(boot,-.596,-.549,.195,.255,INK,x,-.017)
        band(boot,-.601,-.544,.067,.022,GOLD,s*.126,-.145)
        band(boot,-.589,-.555,.04,.02,INK,s*.126,-.15)
        piece(boot,-.69,-.611,(.194,.337),(.19,.312),BOOT,(x,-.061),.029)
        band(boot,-.699,-.676,.198,.342,RIM,x,-.061)
        band(boot,-.716,-.695,.199,.344,INK,x,-.061)
    return model


if __name__ == "__main__":
    atlas()
    clothing()
    export(suit())
