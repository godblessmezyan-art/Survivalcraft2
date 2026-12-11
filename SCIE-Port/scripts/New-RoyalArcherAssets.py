"""Build the Royal Archer and its original SCNET palette atlas."""
import importlib
import sys
from pathlib import Path

sys.dont_write_bytecode = True
sys.path.insert(0, str(Path(__file__).parent))
patrol = importlib.import_module("New-CastleGuardAssets")
royal = patrol.royal
geometry = royal.geometry
BLACK, DARK, EDGE, STEEL, LIGHT, WHITE, NAVY, BLUE, AZURE, GOLD, GILT, SHADOW, SKIN, SKIN_LIGHT, HAIR, LINING = range(16)

PALETTE = list(patrol.PALETTE)
PALETTE[BLUE] = (34, 67, 131)
PALETTE[SHADOW] = (86, 52, 28)
PALETTE[GILT] = (216, 175, 101)


def build():
    guard = royal.build(castle_guard=True)
    guard.name = "RoyalArcher"
    # A cropped blue mantle leaves both arms free and makes room for the back quiver.
    guard.bones["Cape"][2].clear()
    for side in (-1, 1):
        royal.plate(guard, "Cape", [(0.,1.64,.159),(side*.204,1.64,.147),(side*.244,1.43,.192),
                                     (side*.202,1.267,.226),(0.,1.326,.226)], NAVY, -.018)
        royal.plate(guard, "Cape", [(0.,1.621,.163),(side*.188,1.622,.152),(side*.222,1.419,.201),
                                     (side*.184,1.293,.232),(0.,1.344,.231)], BLUE, -.014)
    royal.plate(guard, "Torso", [(-.213,1.585,-.184),(-.170,1.645,-.149),(.207,1.288,-.187),
                                 (.169,1.234,-.201)], SHADOW, .017)
    royal.plate(guard, "Torso", [(-.133,1.55,-.284),(.133,1.55,-.284),(.113,1.32,-.284),
                                 (0.,1.23,-.284),(-.113,1.32,-.284)], GOLD, .018)
    royal.plate(guard, "Torso", [(-.118,1.532,-.296),(.117,1.532,-.296),(.098,1.331,-.296),
                                 (0.,1.252,-.296),(-.098,1.331,-.296)], BLUE, .012)
    patrol.castle(guard, "Torso", 0., 1.393, -.305, .113)
    for side, arm in ((-1,"ArmL"), (1,"ForearmR")):
        x = side * .326
        for y, band in ((1.115, GOLD), (1.159, SHADOW), (1.207, GOLD)):
            royal.armor(guard, arm, [(y,x,0.,.080,.082,.65),(y+.022,x,0.,.081,.083,.65)],
                         (band, band, DARK))

    base = (.085, 1.025, .210)
    rim = (.277, 1.795, .211)
    guard.limb("Torso", [base,(.116,1.135,.230),(.258,1.73,.225),rim], [.056,.079,.087,.089], SHADOW, 10)
    for a,b in (((.116,1.135,.230),(.125,1.175,.229)), ((.258,1.725,.224),rim)):
        guard.limb("Torso", [a,b], [.086,.094], GOLD, 10)
    for x,y,z in ((.238,2.02,.187),(.293,2.05,.225),(.333,1.992,.257),(.304,1.943,.178)):
        guard.limb("Torso", [(x-.044,1.718,z),(x,y,z)], [.010,.010], SHADOW, 5)
        guard.limb("Torso", [(x-.009,y-.074,z),(x,y-.043,z),(x,y,z)], [.011,.020,0], WHITE, 4)

    x, y, z = -.351, 1.032, -.055
    guard.bone("Bow", "ArmL", (x,y,z))
    for side in (-1, 1):
        guard.limb("Bow", [(x,y,z-.08),(x,y+side*.23,z-.10),(x,y+side*.40,z-.086),
                            (x,y+side*.505,z-.030),(x,y+side*.53,z+.007)],
                   [.035,.032,.024,.018,.012], SHADOW, 8)
        guard.limb("Bow", [(x,y+side*.515,z-.009),(x,y+side*.537,z+.009)], [.020,.013], GILT, 6)
    guard.limb("Bow", [(x,y-.072,z-.071),(x,y+.069,z-.071)], [.043,.043], DARK, 10)
    for name, side in (("StringUpper", 1), ("StringLower", -1)):
        tip = (x,y+side*.53,z+.008)
        guard.bone(name, "Bow", tip)
        guard.limb(name, [tip,(x,y,z+.008)], [.007,.007], WHITE, 5)
    return guard


if __name__ == "__main__":
    geometry.make_atlas(geometry.ASSETS / "Textures/RoyalArcher.png", PALETTE)
    geometry.export(build())
    model = geometry.ASSETS / "Models/RoyalArcher.dae"
    model.write_bytes(model.read_bytes().replace(b"\r\n", b"\n"))
    if "--preview" in sys.argv:
        royal.preview(Path(sys.argv[sys.argv.index("--preview") + 1]).resolve(), "RoyalArcher")
