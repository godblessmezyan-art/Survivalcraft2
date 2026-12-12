using System;
using Engine;
using Game;

namespace SCIEPort.Features.Architecture
{
    internal static class FountainLayout
    {
        internal const float Surface = .78f;
        internal const float Lip = .605f;
        internal const float Crown = .88f;
        internal const float Outlet = .98f;
        internal static readonly ArchitectureGeometry.Shape[] Quarters = {
            ArchitectureGeometry.FountainQuarter(0), ArchitectureGeometry.FountainQuarter(1),
            ArchitectureGeometry.FountainQuarter(2), ArchitectureGeometry.FountainQuarter(3)
        };

        internal static bool IsNozzle(int value) => IsPart(value, AzureArchitecture.FountainNozzle);
        internal static bool IsPool(int value) => IsPart(value, AzureArchitecture.FountainWater);
        private static bool IsPart(int value, int form) => Terrain.ExtractContents(value) == AzureArchitecture.Botanical
            && ArchitectureRules.Form(AzureArchitecture.Botanical, Terrain.ExtractData(value)) == form;

        // Only isolated 2x2 squares join. Every member checks the same perimeter so
        // a row, L or larger cluster can never acquire a partial bowl.
        internal static int Quarter(Terrain terrain, int x, int y, int z)
        {
            bool At(int i, int j) => IsNozzle(terrain.GetCellValue(i, y, j));
            int left = At(x - 1, z) ? x - 1 : x;
            int near = At(x, z - 1) ? z - 1 : z;
            if (!At(left, near) || !At(left + 1, near) || !At(left, near + 1) || !At(left + 1, near + 1))
                return -1;
            for (int i = 0; i < 2; i++)
                if (At(left - 1, near + i) || At(left + 2, near + i) ||
                    At(left + i, near - 1) || At(left + i, near + 2)) return -1;
            return z == near ? (x == left ? 2 : 1) : (x == left ? 3 : 0);
        }
    }

    internal static partial class ArchitectureGeometry
    {
        internal static Shape FountainQuarter(int rotation)
        {
            var builder = new Builder(AzureArchitecture.Botanical, (AzureArchitecture.FountainNozzle << 3) | rotation);
            builder.Fountain(true);
            return builder.Finish();
        }

        private sealed partial class Builder
        {
            // Turn a continuous profile, including the inner faces of the two
            // basins. The 4 quarters share exact endpoints on the cell borders.
            internal void Fountain(bool joined)
            {
                int slices = joined ? 16 : 24;
                float scale = joined ? 1f : .5f;
                Vector3 center = joined ? Vector3.Zero : P(.5f, 0, .5f);
                Color wet = new Color(62, 164, 181), recess = new Color(106, 126, 143);
                for (int i = 0; i < slices; i++)
                {
                    float step = (joined ? .5f : 2f) * MathUtils.PI / slices;
                    Vector3 u = i == 0 ? Vector3.UnitX : P(MathUtils.Cos(i * step), 0, MathUtils.Sin(i * step));
                    Vector3 v = i + 1 == slices ? (joined ? Vector3.UnitZ : Vector3.UnitX)
                        : P(MathUtils.Cos((i + 1) * step), 0, MathUtils.Sin((i + 1) * step));
                    float flute0 = .5f + .5f * MathUtils.Cos(i * step * 8);
                    float flute1 = .5f + .5f * MathUtils.Cos((i + 1) * step * 8);
                    Vector3 p = center + u * (.72f * scale), q = center + v * (.72f * scale);
                    Triangle(center, p, q, -Vector3.UnitY, Pearl);
                    // For an ascending outside wall the cross section normal is
                    // radial; an inward step forms an upward-facing ledge.
                    void Band(float r, float y, Color tint, float relief = 0, float lift = 0)
                    {
                        Vector3 axis = center + Vector3.UnitY * y;
                        Vector3 a = axis + u * ((r + flute0 * relief) * scale) + Vector3.UnitY * (lift * flute0);
                        Vector3 b = axis + v * ((r + flute1 * relief) * scale) + Vector3.UnitY * (lift * flute1);
                        Vector3 normal = Vector3.Cross(q - p, a - p);
                        Quad(p, q, b, a, -normal, tint, false, false);
                        p = a;
                        q = b;
                    }

                    Band(.72f, .062f, Pearl);
                    Band(.66f, .10f, Ivory);
                    Band(.54f, .12f, Gold);
                    Band(.46f, .155f, BrightGold);
                    Band(.30f, .205f, Pearl, .034f);
                    Band(.235f, .31f, flute0 + flute1 > 1 ? Ivory : Pearl, .04f);
                    Band(.35f, .34f, ShadowGold);
                    Band(.35f, .37f, Gold);
                    Band(.60f, .409f, Pearl, .07f);
                    Band(.80f, .49f, flute0 + flute1 > 1 ? Ivory : Pearl, .11f);
                    Band(.865f, .52f, BrightGold, .095f);
                    Band(.88f, .57f, i % (joined ? 8 : 3) == 0 ? Gold : AzureBlue, .09f);
                    Band(.906f, .588f, Gold, .084f);
                    Band(.906f, .618f, BrightGold, .084f);
                    Band(.83f, .618f, Ivory, .08f);
                    Band(.813f, FountainLayout.Lip, recess, .075f);
                    Band(.705f, FountainLayout.Lip, wet);
                    Band(.683f, .608f, Gold, lift: .035f);
                    Band(.62f, .608f, BrightGold, lift: .035f);
                    Band(.595f, FountainLayout.Lip, ShadowGold);
                    Band(.19f, FountainLayout.Lip, wet);
                    Band(.14f, .68f, Ivory);
                    Band(.14f, .737f, Gold);
                    Band(.305f, .782f, Pearl, .03f);
                    Band(.395f, .84f, Ivory, .027f);
                    Band(.42f, .89f, Gold, .022f);
                    Band(.36f, .89f, BrightGold, .02f);
                    Band(.35f, FountainLayout.Crown, recess, .02f);
                    Band(.118f, FountainLayout.Crown, wet);
                    Band(.084f, .95f, ShadowGold);
                    Band(.114f, FountainLayout.Outlet, Gold);
                    Band(.061f, FountainLayout.Outlet, BrightGold);
                    Triangle(p, q, center + Vector3.UnitY * FountainLayout.Outlet, Vector3.UnitY, Navy);
                }
                boxes.Add(new BoundingBox(P(.013f, 0, .013f), P(.987f, .618f, .987f)));
                boxes.Add(new BoundingBox(P(.28f, .618f, .28f), P(.72f, .89f, .72f)));
            }

            internal void FountainPool()
            {
                // Keep the old walkable floor. A submerged mosaic and a separate
                // transparent surface provide parallax without generating fluid.
                Box(0, 0, 0, 1, .15f, 1, new Color(33, 102, 130));
                for (int x = 0; x < 4; x++)
                for (int z = 0; z < 4; z++)
                {
                    float a = x * .25f + .004f, b = z * .25f + .004f;
                    int t = (x * 3 + z * 5 + x * z) % 7;
                    Quad(P(a,.154f,b), P(a+.242f,.154f,b), P(a+.242f,.154f,b+.242f), P(a,.154f,b+.242f),
                        Vector3.UnitY, new Color(41 + 4*t, 135 + 5*t, 152 + 4*t), false, false);
                }
                const float top = FountainLayout.Surface;
                Quad(P(0,top,0), P(1,top,0), P(1,top,1), P(0,top,1),
                    Vector3.UnitY, new Color(101, 204, 220, 124), true, false);
            }
        }
    }
}
