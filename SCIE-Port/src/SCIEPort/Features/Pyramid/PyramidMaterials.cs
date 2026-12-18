using System;
using Engine;
using Engine.Graphics;
using Engine.Media;
using Game;
using SCIEPort.Features.Inventory;
using Stone = SCIEPort.Features.Pyramid.PyramidMechanismBlock;

namespace SCIEPort.Features.Pyramid
{
    internal static class PyramidMaterials
    {
        // Authored tile order in New-PyramidDecorAssets. Preserve the etched details,
        // grain and shadows, but separate gilt, glazed blue, copper and red granite.
        private static readonly Color[] Pigment =
        {
            new Color(206,171,123), new Color(252,186,69), new Color(45,94,174), new Color(40,185,161),
            new Color(180,68,41), new Color(218,191,146), new Color(57,67,92), new Color(38,22,43),
            new Color(245,227,184), new Color(233,192,114), new Color(255,105,32), new Color(146,48,47),
            new Color(24,91,117), new Color(43,118,119), new Color(136,34,17), new Color(149,43,43)
        };
        private static readonly int[] BaseRed = { 147,133,61,86,130,156,75,52,182,182,199,102,97,121,64,121 };
        private static Texture2D decor;
        private static bool painted;

        internal static Texture2D Decor()
        {
            if (decor != null) return decor;
            decor = BlockTextureAtlas.Load("Textures/PyramidDecor");
            if (decor.Tag is Image image && image.Width == 512 && image.Height == 512)
            {
                for (int y = 0; y < 512; y++)
                for (int x = 0; x < 512; x++)
                {
                    int tile = (3 - y / 128) * 4 + x / 128;
                    int i = y * 512 + x;
                    int grain = image.Pixels[i].R - BaseRed[tile];
                    Color color = Pigment[tile];
                    if (tile >= 12 && tile != 14 && grain < -22)
                        color = new Color(237, 178, 77);
                    else if (tile == 9 && grain < -36)
                        color = new Color(117, 27, 24);
                    else color = Shade(color, grain);
                    image.Pixels[i] = color;
                }
                decor.SetData(0, image.Pixels);
            }
            return decor;
        }

        // Only the unused atlas tiles are written. BlockTextureAtlas also restores the
        // same decoded image after device reset. Other loaders fall back to legible old glyphs.
        internal static Texture2D Mechanism()
        {
            Texture2D atlas = BlockTextureAtlas.Load("Textures/PyramidMechanism");
            if (atlas.Tag is Image image && image.Width == 512 && image.Height == 512)
            {
                for (int tile = Stone.Cracked; tile <= Stone.Spent; tile++)
                for (int y = 0; y < 32; y++)
                for (int x = 0; x < 32; x++)
                {
                    int grain = image.Pixels[y * 512 + 12 * 32 + x].G - 111;
                    int index = (tile / 16 * 32 + y) * 512 + tile % 16 * 32 + x;
                    image.Pixels[index] = Glyph(tile, x, y, Math.Max(-13, Math.Min(13, grain)));
                }
                atlas.SetData(0, image.Pixels);
                painted = true;
            }
            return atlas;
        }

        internal static int Slot(int data)
        {
            if (data < 0 || data > Stone.Spent) return Stone.Trim;
            if (data <= Stone.Trim || painted) return data;
            if (data == Stone.Cracked) return Stone.Gate;
            if (data == Stone.Eye) return Stone.Lit;
            if (data == Stone.Fang) return Stone.Clue + 1;
            return data == Stone.Soul ? Stone.Lamp : Stone.Trim;
        }

        private static Color Shade(Color c, int delta) =>
            new Color(Clamp(c.R + delta), Clamp(c.G + delta), Clamp(c.B + delta));

        private static int Clamp(int n) => Math.Max(0, Math.Min(255, n));

        private static Color Glyph(int tile, int x, int y, int grain)
        {
            int u = Math.Abs(x - 16), v = Math.Abs(y - 16);
            Color ink = new Color(30, 20, 37), bone = new Color(246, 209, 136);
            if (tile == Stone.Cracked)
            {
                int seam = 9 + y / 3 + (y / 4 % 2) * 3;
                if (Math.Abs(x - seam) <= 1 || (x < seam && Math.Abs(y - 23 + x / 2 + x % 3) < 2) ||
                    (x > seam && Math.Abs(y - 20 + x / 2 - x % 4) < 2))
                    return ink;
                return Shade(new Color(165, 123, 79), grain + (x == seam - 2 ? 45 : 0));
            }
            int edge = Math.Max(u, v);
            if (edge >= 14) return edge == 14 ? new Color(189, 122, 56) : ink;
            if (tile == Stone.Fang || tile == Stone.Spent)
            {
                bool active = tile == Stone.Fang;
                if (u >= 3 && u <= 9 && y >= 10 && y <= 25 && u <= 9 - (y - 10) / 3)
                    return active ? bone : Shade(new Color(91, 83, 77), grain);
                if (v + u < 4 || y == 7 && u <= 9) return ink;
                return Shade(active ? new Color(173, 33, 32) : new Color(65, 56, 61), grain);
            }
            if (tile == Stone.Eye)
            {
                int lid = 7 - u * u / 22;
                if (v == lid + 1 || y == 6 && u < 10) return bone;
                if (v <= lid) return u < 2 ? ink : u <= 5 ? new Color(250, 42, 18) : new Color(255, 155, 60);
                if ((x == 11 || x == 21) && y > 22) return new Color(167, 29, 23);
            }
            if (tile == Stone.Soul)
            {
                int flame = 9 - Math.Abs(y - 19) / 2;
                int offset = Math.Abs(x - 16 + (y < 14 ? (14 - y) / 4 : 0));
                if (offset < flame && y < 26)
                    return offset < flame - 4 && y > 13 ? new Color(199, 255, 217) : new Color(33, 214, 192);
            }
            return Shade(ink, grain);
        }
    }
}
