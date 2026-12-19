"""Rigid human rig and jewelled amulet. Run with Python 3 and Pillow."""
import importlib.util
from math import sin, cos, pi
from pathlib import Path
from random import Random
from PIL import Image

spec = importlib.util.spec_from_file_location("rig", Path(__file__).with_name("New-YetiAssets.py"))
rig = importlib.util.module_from_spec(spec)
spec.loader.exec_module(rig)
INK, FUR, BLUE, SHADE, BRONZE, GOLD, SUN, LIGHT, LAPIS, JADE, ICE, FLAX, WINE, RED, ROSE, WHITE = range(16)
colors = ("0c0c19", "1b2033", "343b53", "513145", "8a481f", "ce8835", "ffce50", "ffe9b2",
          "123c65", "07a6ab", "5bffef", "f6e3b4", "780e39", "ff2418", "ff6070", "f6ffff")
root = "1 0 0 0 0 0 1 0 0 -1 0 0 0 0 0 1"


def atlas():
    rng = Random(8637)
    image = Image.new("RGB", (128, 128))
    for i, code in enumerate(colors):
        base = bytes.fromhex(code)
        for x in range(32):
            for y in range(32):
                n = rng.randrange(-5, 6)
                if BRONZE <= i <= LIGHT:
                    n += 17 if (x + y // 2) % 19 < 4 else -5
                if i in (FUR, BLUE, LAPIS):
                    n += 6 if (y + abs(x % 12 - 6)) % 9 < 2 else -2
                image.putpixel((i % 4 * 32 + x, i // 4 * 32 + y),
                               tuple(min(255, max(0, v + n)) for v in base))
    image.save(rig.geo.ASSETS / "Textures/Anubis.png")


def amulet():
    a = rig.Yeti("AnubisHeart")
    for s in (-1, 1):
        x = s * .19
        a.coat("Body", GOLD, (0, -.44, 0, .085, .10), (x, .12, 0, .54, .31), (x, .30, 0, .40, .22),
               (x, .36, 0, .19, .12))
        a.coat("Body", RED, (0, -.36, 0, .03, .15), (x, .12, 0, .45, .40), (x, .28, 0, .29, .33),
               (x, .317, 0, .15, .21))
        for side in (-1, 1):
            a.limb("Body", [(x * 1.44, .16, side * .194), (x, .225, side * .198)], [.026, .041], ROSE)
            a.limb("Body", [(0, -.21, side * .15), (x * 1.18, .01, side * .21), (x * 2.15, .03, side * .085)],
                   [.035, .038, .021], SUN)
    for side in (-1, 1):
        a.shell("Body", (0, -.077, side * .213), (.115, .123, .057), SUN, 6)
        a.shell("Body", (0, -.077, side * .255), (.068, .08, .055), ICE, 5)
    rig.geo.export(a, root_matrix=root)


def build():
    # HumanMale bind landmarks at 150%. The wolf ears, snout, claws and regalia extend past the human silhouette.
    class Jackal(rig.Yeti):
        # Keep the teeth and metal edges sharp, with four facets per thin shaft.
        def limb(self, bone, points, radii, color, sides=4):
            super().limb(bone, points, radii, color, min(sides, 4))

    a = Jackal("Anubis")
    body, head = "Body", "Head"
    a.bone(head, body, (0, -.035, 2.071))
    a.coat(body, FUR, (0, 1.02, 0, .485, .295), (0, 1.327, 0, .324, .25), (0, 1.714, 0, .538, .363),
           (0, 1.89, 0, .545, .324), (0, 2.09, -.015, .243, .252))
    # Tattered funerary linen, a ribbed cuirass and an exposed ember under the sternum.
    a.coat(body, INK, (0, .935, .01, .566, .351), (0, 1.16, 0, .482, .33))
    a.coat(body, BRONZE, (0, 1.086, 0, .535, .369), (0, 1.21, 0, .465, .33))
    a.coat(body, LAPIS, (0, 1.123, 0, .536, .379), (0, 1.18, 0, .502, .368))
    a.coat(body, GOLD, (0, .601, -.235, .024, .025), (0, .778, -.21, .175, .027), (0, 1.155, -.167, .147, .053))
    a.coat(body, INK, (0, .665, -.248, .013, .013), (0, .79, -.23, .132, .018), (0, 1.15, -.203, .105, .032))
    a.shell(body, (0, 1.149, -.206), (.088, .085, .051), GOLD, 6)
    a.shell(body, (0, 1.149, -.251), (.042, .055, .027), RED, 5)
    a.coat(body, WINE, (0, 1.34, -.135, .025, .02), (0, 1.653, -.18, .223, .067),
           (0, 1.83, -.159, .11, .045))
    a.coat(body, RED, (0, 1.495, -.201, .015, .039), (0, 1.689, -.224, .072, .037),
           (0, 1.817, -.189, .015, .038))
    a.coat(body, GOLD, (0, 1.787, 0, .599, .413), (0, 1.852, 0, .674, .439))
    a.coat(body, LAPIS, (0, 1.852, 0, .689, .447), (0, 1.951, 0, .477, .365))
    a.coat(body, GOLD, (0, 1.95, 0, .5, .389), (0, 1.984, 0, .425, .347))
    # Jackal cranium with a gaping jaw and a mouth cavity. Upper muzzle pitches up, lower jaw drops.
    a.coat(head, INK, (0, 1.985, -.089, .254, .276), (0, 2.251, -.061, .458, .429),
           (0, 2.44, -.022, .423, .407), (0, 2.536, .013, .269, .309))
    a.coat(head, BLUE, (0, 2.099, -.213, .311, .211), (0, 2.266, -.188, .427, .265),
           (0, 2.376, -.128, .402, .268))
    a.coat(head, INK, (0, 2.083, -.339, .215, .222), (0, 2.205, -.328, .236, .307))
    a.coat(head, WINE, (0, 2.027, -.405, .135, .243), (0, 2.112, -.31, .22, .192))
    a.coat(head, FUR, (0, 1.963, -.447, .105, .147), (0, 2.018, -.392, .207, .312),
           (0, 2.103, -.222, .298, .205))
    a.coat(head, BLUE, (0, 2.162, -.38, .255, .359), (0, 2.234, -.416, .195, .348),
           (0, 2.313, -.277, .118, .202))
    a.shell(head, (0, 2.234, -.568), (.106, .071, .072), INK, 5)
    a.coat(head, GOLD, (0, 2.398, -.041, .448, .438), (0, 2.433, -.034, .444, .427))
    a.coat(head, BRONZE, (0, 2.306, -.317, .015, .018), (0, 2.413, -.277, .146, .059),
           (0, 2.581, -.159, .012, .053))
    a.limb(head, [(0,2.355,-.321),(0,2.431,-.303),(0,2.526,-.23)],[0.009,.025,0], RED)
    for s, i in ((-1, "1"), (1, "2")):
        # Flayed ears, fractured cheek guards, low swept brows and a hot slit in a deep socket.
        x = s * .162
        a.coat(head, INK, (x, 2.403, 0, .147, .182), (x*1.3, 2.63, .019, .186, .162),
               (x*1.99, 2.984, .084, .017, .021))
        a.coat(head, WINE, (x*1.19, 2.494, -.081, .062, .032), (x*1.33, 2.621, -.066, .112, .027),
               (x*1.91, 2.917, .043, .008, .019))
        a.coat(head, BRONZE, (x*1.18, 2.511, -.003, .186, .209), (x*1.23, 2.552, 0, .195, .192))
        a.limb(head, [(s*.039,2.26,-.337),(s*.145,2.315,-.31),(s*.238,2.36,-.201)],
               [.048,.071,.029], INK)
        a.limb(head, [(s*.034,2.258,-.381),(s*.133,2.296,-.374),(s*.218,2.349,-.267)],
               [.008,.037,0], RED)
        a.limb(head, [(s*.067,2.272,-.398),(s*.147,2.298,-.396)], [.009,.014], LIGHT)
        a.limb(head, [(s*.022,2.308,-.356),(s*.141,2.371,-.332),(s*.28,2.453,-.211)],
               [.03,.048,0], GOLD)
        a.limb(head, [(s*.192,2.269,-.285),(s*.146,2.199,-.352),(s*.26,2.055,-.222)],
               [.022,.035,0], FLAX)
        a.limb(head, [(s*.194,2.285,-.172),(s*.228,2.176,-.102),(s*.32,1.827,.025)],
               [.062,.098,0], LAPIS, 6)
        a.limb(head, [(s*.189,2.308,-.203),(s*.253,2.17,-.15),(s*.309,1.94,-.122)],
               [.02,.032,0], GOLD)
        for j in range(4):
            z = -.529 + .053*j
            u = s*(.081+j*.012)
            a.limb(head, [(u,2.19,z),(u*1.13,2.124,z-.012),(u*1.25,2.042+.025*j,z+.011)],
                   [.029,.021,0], LIGHT, 4)
            a.limb(head, [(u,2.006+.017*j,z+.018),(u,2.094+.012*j,z+.003)], [.023,0], FLAX, 4)
        for j in range(3):
            y = 1.461+.113*j
            a.limb(body, [(s*(.17+.035*j),y+.083,.022),(s*(.166+.029*j),y,-.124),
                          (s*.015,y-.076,-.19-.018*j)], [.042,.044,0], BRONZE if j==0 else GOLD)
            u = s*(.092+.08*j)
            a.limb(body, [(u,1.112,.141),(u*1.15,.919,.209),(u*1.52,.482+.095*((j+int(i))%3),.284)],
                   [.073,.084,0], (WINE, LAPIS, INK)[j], 4)
        arm, leg = "Hand"+i, "Leg"+i
        a.bone(arm, body, (s*.271, .005, 1.863))
        a.bone(leg, body, (s*.030, .012, 1.068))
        a.coat(arm, FUR, (s*.391, 1.11, -.058, .132, .168), (s*.376, 1.518, .008, .157, .183),
               (s*.355, 1.871, 0, .174, .227))
        a.coat(arm, BRONZE, (s*.359,1.754,0,.252,.325), (s*.379,1.896,0,.318,.389),
               (s*.355,1.969,0,.185,.232))
        a.coat(arm, INK, (s*.366,1.791,0,.299,.366), (s*.379,1.899,0,.335,.41),
               (s*.355,1.991,0,.181,.227))
        for j in range(3):
            z = (j-1)*.108
            a.limb(arm, [(s*.423,1.896,z),(s*.498,1.967,z),(s*(.612-.067*j),2.134-.052*j,z+.079)],
                   [.065,.052,0], BRONZE if j==1 else BLUE, 5)
        a.coat(arm, GOLD, (s*.39,1.184,-.054,.162,.195), (s*.384,1.437,-.013,.221,.242))
        a.coat(arm, LAPIS, (s*.39,1.225,-.048,.188,.217), (s*.385,1.398,-.02,.233,.254))
        a.shell(arm, (s*.398,1.112,-.083), (.084,.104,.103), INK, 4)
        for j in range(3):
            u = s*(.351+.049*j)
            a.limb(arm, [(u,1.11,-.133),(u,1.014,-.128),(u-s*.025,.948,-.191)], [.026,.023,0], FLAX, 4)
        x = s*.127
        a.coat(leg, FUR, (x,.104,0,.146,.14), (x,.52,-.017,.191,.244), (x,1.101,0,.212,.236))
        a.coat(leg, BRONZE, (x,.109,0,.168,.204), (x,.45,-.013,.21,.265))
        a.coat(leg, LAPIS, (x,.164,0,.181,.218), (x,.412,-.008,.215,.269))
        a.limb(leg, [(x,.18,-.113),(x,.391,-.147),(x,.551,-.163)], [.011,.051,0], GOLD)
        a.coat(leg, INK, (x,.005,-.047,.226,.342), (x,.101,-.032,.206,.295), (x,.135,0,.161,.206))
        for j in (-1,0,1):
            u = x+j*.065
            a.limb(leg, [(u,.052,-.169),(u,.013,-.257)], [.042,0], FLAX, 4)
    arm = "Hand1"
    x,z = -.411,-.155
    a.limb(arm, [(x,.207,z),(x,1.565,z)], [.021,.025], GOLD, 6)
    a.limb(arm, [(x,.067,z),(x,.232,z),(x,.322,z)], [0,.051,.022], BRONZE, 5)
    a.limb(arm, [(x-.151,1.505,z),(x+.151,1.505,z)], [.023,.026], GOLD, 5)
    loop = [(x+.078*sin(j*pi/5),1.669-.156*cos(j*pi/5),z) for j in range(11)]
    a.limb(arm, loop, [.023]*11, GOLD, 5)
    a.shell(arm,(x,1.506,z-.029),(.046,.062,.033), RED, 4)
    rig.geo.export(a, root_matrix=root)


if __name__ == "__main__":
    atlas()
    build()
    amulet()

