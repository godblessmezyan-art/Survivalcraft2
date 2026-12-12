"""Original SCNET snow beast. Run from the project with Python 3 and Pillow."""
import importlib.util
from pathlib import Path
from random import Random

from PIL import Image

spec = importlib.util.spec_from_file_location("wildlife", Path(__file__).with_name("New-WildArthropodAssets.py"))
geo = importlib.util.module_from_spec(spec)
spec.loader.exec_module(geo)

SNOW, SILVER, ICE, SHADE, BLUE, SLATE, MASK, BLACK, HORN, TIP, GOLD, LIGHT, IVORY, GUM, CLAW, LIP = range(16)
COLORS = (
    (243, 250, 250), (213, 232, 244), (174, 204, 226), (126, 164, 196),
    (78, 117, 154), (51, 76, 108), (31, 46, 70), (14, 20, 35),
    (86, 168, 203), (157, 233, 245), (255, 137, 35), (255, 232, 116),
    (255, 241, 203), (114, 44, 50), (155, 180, 201), (71, 94, 123)
)


def atlas():
    rng = Random(91731)
    image = Image.new("RGB", (128, 128))
    for tile, color in enumerate(COLORS):
        # Short staggered clumps run down the coat. Smooth ice, skin and eyes have milder grain.
        grain = [[rng.choice((-1, 0, 0, 0, 1)) for _ in range(16)] for _ in range(8)]
        for x in range(32):
            for y in range(32):
                tuft = grain[((y + x // 3) // 4) % 8][x // 2]
                shade = rng.randrange(-3, 4)
                if tile <= BLUE:
                    shade += 9 * tuft - (12 if tuft < 0 and (y + x // 3) % 4 == 0 else 0)
                elif tile in (HORN, TIP):
                    shade += (x + y // 3) % 11 - 5
                image.putpixel((x + tile % 4 * 32, y + tile // 4 * 32),
                               tuple(min(255, max(0, c + shade)) for c in color))
    image.save(geo.ASSETS / "Textures/Yeti.png")


class Yeti(geo.Creature):
    def coat(self, bone, color, *rings):
        """Joined chamfered sections, specified from soles to crown as (x, y, z, width, depth)."""
        verts = []
        for x, y, z, w, d in rings:
            verts.extend((x + a * w, y, z + b * d) for a, b in (
                (-.32, -.5), (.32, -.5), (.5, -.32), (.5, .32),
                (.32, .5), (-.32, .5), (-.5, .32), (-.5, -.32)))
        faces = [tuple(range(8)), tuple(range(len(verts) - 1, len(verts) - 9, -1))]
        for row in range(0, len(verts) - 8, 8):
            for i in range(8):
                a, b = row + i, row + (i + 1) % 8
                faces.append((a, a + 8, b + 8, b))
        self.mesh(bone, verts, faces, color)

    def triangles(self, bone):
        # SCNET's HumanModel animates around local Z (up) and X (limb swing).
        # Author in Y-up, rotate to bone space and compensate once on the Body root.
        for vertices, faces, tile in self.bones[bone][2]:
            for face in faces:
                pts = [geo.Vector(vertices[i]) for i in face]
                for i in range(1, len(pts) - 1):
                    a, b, c = pts[0], pts[i], pts[i + 1]
                    n = (b - a).cross(c - a).normalized()
                    axes = ((2, 1), (0, 2), (0, 1))[max(range(3), key=lambda k: abs(n[k]))]
                    center = [sum(p[k] for p in pts) / len(pts) for k in axes]
                    scale = .42 / max(.58, max(abs(p[k] - center[j]) for p in pts for j, k in enumerate(axes)))
                    for p in (a, b, c):
                        x, y, z = p
                        u, v = [(p[k] - center[j]) * scale for j, k in enumerate(axes)]
                        yield (geo.Vector((x, -z, y)) - self.bones[bone][1], (n[0], -n[2], n[1]),
                               ((tile % 4 + .5 + u) / 4, (tile // 4 + .5 - v) / 4))


def build():
    a = Yeti("Yeti")
    a.bone("Head", "Body", (0, .25, 2.09))
    a.coat("Body", ICE, (0, .79, .08, .74, .52), (0, 1.08, .08, .98, .76),
           (0, 1.52, .03, 1.05, .85), (0, 1.95, .02, 1.35, .87), (0, 2.17, .01, .82, .7))
    a.coat("Body", SILVER, (0, 1.32, -.03, .90, .78), (0, 1.86, -.02, 1.49, 1.01),
           (0, 2.14, .02, 1.39, .97), (0, 2.32, .06, .80, .68))
    a.coat("Body", SNOW, (0, 1.31, -.445, .06, .08), (0, 1.68, -.452, .72, .24),
           (0, 2.04, -.36, 1.10, .38))
    a.coat("Head", SNOW, (0, 1.98, -.35, .52, .53), (0, 2.35, -.31, .84, .76),
           (0, 2.57, -.28, .68, .56), (0, 2.65, -.22, .34, .36))
    a.coat("Head", SLATE, (0, 1.91, -.54, .36, .30), (0, 2.18, -.53, .67, .44),
           (0, 2.41, -.51, .65, .40))
    a.coat("Head", MASK, (0, 2.14, -.68, .46, .16), (0, 2.33, -.67, .61, .19))
    a.coat("Head", BLACK, (0, 1.98, -.64, .40, .25), (0, 2.13, -.64, .51, .30))
    a.coat("Head", GUM, (0, 1.995, -.767, .28, .035), (0, 2.04, -.774, .39, .035))
    a.coat("Head", LIP, (0, 1.89, -.64, .33, .24), (0, 2.005, -.64, .47, .32))
    a.coat("Head", LIP, (0, 2.10, -.68, .51, .25), (0, 2.19, -.66, .34, .25))
    a.coat("Head", BLACK, (0, 2.13, -.79, .18, .08), (0, 2.215, -.76, .26, .16))
    for s, i in ((-1, "1"), (1, "2")):
        arm, leg = "Hand" + i, "Leg" + i
        a.bone(arm, "Body", (s * .67, .015, 1.93))
        a.bone(leg, "Body", (s * .263, -.05, .94))
        # Paired ice horns sweep back and then inwards. The brows leave the amber eyes exposed.
        a.limb("Head", [(s*.29, 2.39, -.32), (s*.51, 2.45, -.26), (s*.59, 2.57, -.20)],
               [.145, .107, .071], BLUE, 7)
        a.limb("Head", [(s*.54, 2.49, -.24), (s*.61, 2.62, -.17), (s*.56, 2.8, -.12)],
               [.09, .069, 0], TIP, 7)
        a.limb("Head", [(s*.073, 2.244, -.762), (s*.211, 2.278, -.762)], [.034, .046], GOLD, 5)
        a.limb("Head", [(s*.112, 2.256, -.804), (s*.165, 2.265, -.804)], [.023, .027], LIGHT, 5)
        a.limb("Head", [(s*.006, 2.295, -.75), (s*.28, 2.39, -.696), (s*.39, 2.405, -.576)],
               [.059, .087, .06], SILVER, 5)
        a.limb("Head", [(s*.182, 1.966, -.77), (s*.195, 2.071, -.811), (s*.17, 2.163, -.84)],
               [.055, .040, 0], IVORY, 6)
        for j in range(3):
            x = s * (.29 + .046 * j)
            z = -.58 + j * .14
            a.limb("Head", [(x, 2.34, z), (x*1.14, 2.13, z), (x*1.33, 1.93 + .053*j, z-.052)],
                   [.086, .123, 0], (SNOW, SILVER, ICE)[j])
        for j in range(2):
            a.limb("Body", [(s*(.32+j*.14), 1.96, -.34), (s*(.33+j*.14), 1.73, -.434),
                            (s*(.26+j*.19), 1.39+.08*j, -.50)], [.17, .154, 0], (SILVER, SNOW)[j])
            a.limb("Body", [(s*(.14+j*.16), 2.18, .36), (s*(.17+j*.17), 1.94, .465),
                            (s*(.16+j*.22), 1.49+.14*j, .46)], [.135, .14, 0], (SNOW, SILVER)[j])
        a.coat(arm, SILVER, (s*.805, 1.19, -.04, .38, .46), (s*.74, 1.87, .005, .56, .68),
               (s*.65, 2.11, .025, .39, .51))
        a.coat(arm, SNOW, (s*.77, 1.70, .015, .6, .74), (s*.724, 2.036, .005, .62, .74),
               (s*.58, 2.225, .014, .4, .51))
        for j in range(3):
            z = (j - 1) * .233
            a.limb(arm, [(s*.875, 1.93, z), (s*.959, 1.715, z), (s*1.03, 1.38+.09*(j%2), z)],
                   [.132, .144, 0], (SNOW, SILVER, SILVER)[j])
        a.coat(arm, ICE, (s*.8, .78, -.254, .43, .48), (s*.864, 1.19, -.136, .58, .65),
               (s*.81, 1.45, -.042, .43, .47))
        a.coat(arm, SHADE, (s*.79, .71, -.27, .42, .5), (s*.833, .95, -.207, .57, .6))
        a.coat(arm, SLATE, (s*.783, .49, -.335, .445, .432), (s*.82, .702, -.315, .52, .51),
               (s*.804, .91, -.245, .421, .42))
        a.shell(arm, (s*.605, .681, -.46), (.135, .16, .15), LIP, 5)
        a.coat(leg, ICE, (s*.30, .20, .044, .41, .48), (s*.292, .63, -.018, .53, .61),
               (s*.26, 1.06, .05, .49, .57))
        a.coat(leg, SILVER, (s*.299, .28, .014, .52, .57), (s*.3, .49, -.017, .485, .54))
        a.coat(leg, SLATE, (s*.305, .006, -.129, .534, .735), (s*.3, .16, -.105, .53, .665),
               (s*.302, .32, .005, .41, .423))
        for j in (-1, 0, 1):
            x = s*(.80+j*.133)
            a.coat(arm, MASK, (x, .45, -.46, .11, .17), (x, .642, -.51, .125, .167))
            x = s*(.302+j*.145)
            a.limb(leg, [(x, .112, -.39), (x, .079, -.511), (x, .024, -.569)], [.083, .06, 0], CLAW)
    geo.export(a, root_matrix="1 0 0 0 0 0 1 0 0 -1 0 0 0 0 0 1")


if __name__ == "__main__":
    atlas()
    build()
