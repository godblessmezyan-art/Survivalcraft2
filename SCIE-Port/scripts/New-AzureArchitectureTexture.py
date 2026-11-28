"""Generate the original 64x16 neutral material atlas used by Azure Architecture."""
from pathlib import Path
from random import Random

from PIL import Image

rng = Random(869)
atlas = Image.new("RGBA", (64, 16), (255, 255, 255, 255))
for y in range(16):
    for x in range(16):
        tile = 249 - (2 if y in (1, 14) else 0) - rng.randrange(0, 13)
        # Each UV island samples texels 1..14. A scalloped lip and its narrow
        # reflected edge read as overlapping glazed scales across adjoining tiles.
        u = min(13, max(0, x - 1))
        v = min(13, max(0, y - 1))
        lip = 2 + min(u, 13 - u) // 2
        if v == lip:
            tile -= 42
        elif v == lip + 1:
            tile = 255
        elif v < lip or u in (0, 13):
            tile -= 17
        elif u in (3, 4) and 7 <= v <= 11:
            tile = 255
        limestone = 252 - rng.randrange(0, 14) - (5 if (x + 2 * y) % 13 == 0 else 0)
        satin = 250 - (x % 4 in (0, 3)) * 9 - (y % 3 == 0) * 6
        for swatch, value in enumerate((tile, limestone, satin), 1):
            atlas.putpixel((swatch * 16 + x, y), (value, value, value, 255))
target = Path(__file__).resolve().parents[1] / "src/SCIEPort/Assets/Textures/AzureArchitecture.png"
atlas.save(target, optimize=True)
