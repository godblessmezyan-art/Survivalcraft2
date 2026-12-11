"""Build the castle patrol character and its SCNET runtime atlas."""
import sys
from pathlib import Path

sys.dont_write_bytecode = True
sys.path.insert(0, str(Path(__file__).parent))
import importlib

royal = importlib.import_module("New-RoyalGuardAssets")
geometry = royal.geometry
BLACK, DARK, EDGE, STEEL, LIGHT, WHITE, NAVY, BLUE, AZURE, GOLD, GILT, SHADOW, SKIN, SKIN_LIGHT, HAIR, LINING = range(16)

PALETTE = (
    (22, 28, 37), (47, 57, 68), (100, 120, 141), (158, 177, 195),
    (216, 227, 231), (238, 238, 221), (22, 38, 77), (28, 57, 120),
    (42, 85, 168), (185, 137, 67), (227, 188, 113), (76, 50, 31),
    (172, 119, 94), (218, 165, 129), (45, 33, 30), (36, 61, 119),
)


def rectangle(guard, bone, x0, y0, x1, y1, z, color, depth=.008):
    royal.plate(guard, bone, [(x0, y0, z), (x1, y0, z), (x1, y1, z), (x0, y1, z)], color, depth)


def castle(guard, bone, x, y, z, size, back=False):
    face = 1 if back else -1
    def piece(x0, y0, x1, y1, color, layer=0):
        rectangle(guard, bone, x + x0*size, y + y0*size, x + x1*size, y + y1*size,
                  z + layer * .009 * face, color, -.007 * face)
    piece(-.74, -.5, .74, .08, LIGHT)
    for center, height, half in ((-.54, .47, .246), (0., .77, .29), (.54, .47, .246)):
        piece(center-half, -.06, center+half, height, LIGHT, 1)
        for offset in (-.18, 0., .18):
            piece(center+offset-.066, height-.015, center+offset+.066, height+.15, WHITE, 2)
        piece(center-.042, height-.26, center+.042, height-.12, NAVY, 2)
    royal.plate(guard, bone, [(x+px*size, y+py*size, z+.009*face)
                             for px, py in [(-.14,-.50),(.14,-.50),(.14,-.27),(.09,-.18),
                                            (0.,-.14),(-.09,-.18),(-.14,-.27)]], NAVY, -.007*face)


def build():
    guard = royal.build(castle_guard=True)
    guard.name = "CastleGuard"
    # The over-tunic, shield, pennant and heraldry are unique to the patrol uniform.
    royal.plate(guard, "Torso", [(-.12,1.58,-.259),(.12,1.58,-.259),(.156,1.30,-.259),
                                 (.118,1.14,-.242),(-.118,1.14,-.242),(-.156,1.30,-.259)], GOLD, .016)
    royal.plate(guard, "Torso", [(-.105,1.56,-.269),(.105,1.56,-.269),(.137,1.31,-.269),
                                 (.103,1.16,-.252),(-.103,1.16,-.252),(-.137,1.31,-.269)], BLUE, .013)
    castle(guard, "Torso", 0, 1.404, -.284, .118)
    for side in (-1, 1):
        x = side * .101
        royal.plate(guard, "Torso", [(x-.081,1.12,-.153),(x+.081,1.12,-.153),
                                     (x+.101,.64,-.218),(x-.085,.58,-.214)], GOLD, .014)
        royal.plate(guard, "Torso", [(x-.067,1.10,-.163),(x+.067,1.10,-.163),
                                     (x+.088,.655,-.229),(x-.071,.61,-.224)], BLUE, .009)
        arm = "ArmL" if side < 0 else "ArmR"
        for row in range(2):
            y = 1.548 - .085 * row
            royal.armor(guard, arm, [(y, side*.335,.006,.108,.116,.64),
                                    (y+.07,side*.329,0,.099,.108,.65)],
                         (DARK, STEEL, LIGHT, DARK))
    castle(guard, "Cape", 0, .970, .391, .137, back=True)

    shield = [(-.78,1.535),(-.50,1.682),(-.197,1.53),(-.20,1.115),
              (-.312,.90),(-.503,.73),(-.688,.901),(-.781,1.12)]
    for scale, z, color, thick in ((1.,-.321,EDGE,.084),(.952,-.358,GILT,.04),(.866,-.374,BLUE,.03)):
        royal.plate(guard, "ArmL", [(-.50+(x+.50)*scale,1.206+(y-1.206)*scale,z) for x,y in shield],
                    color, thick)
    castle(guard, "ArmL", -.50, 1.22, -.390, .224)
    for x,y in shield:
        royal.diamond(guard, "ArmL", -.50+(x+.50)*.92, 1.206+(y-1.206)*.92, -.372, .013, .013, GILT)
    rectangle(guard, "ArmL", -.63, 1.19, -.38, 1.24, -.249, SHADOW, .056)

    hand = (.351, 1.018, -.115)
    guard.bone("Spear", "ForearmR", hand)
    x, _, z = hand
    guard.limb("Spear", [(x,.27,z),(x,.81,z),(x,1.24,z),(x,2.36,z)], [.026,.026,.026,.020], SHADOW, 8)
    for y, radius, color in ((.30,.035,STEEL),(1.02,.040,DARK),(2.24,.040,GOLD),(2.35,.052,GILT)):
        guard.limb("Spear", [(x,y-.055,z),(x,y+.055,z)], [radius*.80,radius], color, 8)
    # Four faceted blade faces, with a ridge on the near and far side.
    vertices = [(x,2.32,z),(x-.086,2.45,z),(x,2.91,z),(x+.086,2.45,z),
                (x,2.49,z-.034),(x,2.49,z+.034)]
    for index, color in enumerate((LIGHT, STEEL, LIGHT, EDGE)):
        end = (index + 1) % 4
        guard.mesh("Spear", vertices, [(index, end, 4), (end, index, 5)], color)
    return guard


if __name__ == "__main__":
    geometry.make_atlas(geometry.ASSETS / "Textures/CastleGuard.png", PALETTE)
    geometry.export(build())
    model = geometry.ASSETS / "Models/CastleGuard.dae"
    model.write_bytes(model.read_bytes().replace(b"\r\n", b"\n"))
    if "--preview" in sys.argv:
        royal.preview(Path(sys.argv[sys.argv.index("--preview") + 1]).resolve(), "CastleGuard")
