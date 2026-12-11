using System;
using Engine;
using Game;
using SCIEPort.Features.Geology;
using SCIEPort.Features.Pyramid;
using SCIEPort.Features.TidePalace;

namespace SCIEPort.Features.Miracles
{
    internal static class TempleMiracles
    {
        // Pyramid: entrance hall after the north passage, above the maze and seals.
        internal static MiracleDeposit? Pyramid(PyramidSite site)
        {
            Point2 origin = site.Origin + new Point2(32, 16);
            var layout = new PyramidLayout(site, origin);
            return Choose(layout.At, origin, site.BaseY, 0, new Point2(4, 4));
        }

        // Palace: dry antechamber before the tide gate and its preserved prize.
        internal static MiracleDeposit? Palace(PalaceSite site)
        {
            Point2 origin = site.Origin + new Point2(16, 16);
            var layout = new PalaceLayout(site, origin);
            return Choose(layout.At, origin, site.BaseY, 5, new Point2(10, 11));
        }

        private static MiracleDeposit? Choose(Func<int, int, int, int> at, Point2 origin, int baseY, int dy, Point2 focus)
        {
            for (int distance = 0; distance <= 3; distance++)
            for (int z = focus.Y - distance; z <= focus.Y + distance; z++)
            for (int x = focus.X - distance; x <= focus.X + distance; x++)
            {
                if (Math.Abs(x - focus.X) + Math.Abs(z - focus.Y) != distance ||
                    x < 1 || x > 12 || z < 1 || z > 14) continue;
                if (!Usable(x) || !Usable(x + 1) || !Usable(x + 2)) continue;
                return new MiracleDeposit(new Point3(origin.X + x, baseY + dy, origin.Y + z), false, 3);

                bool Usable(int column)
                {
                    int floor = Terrain.ExtractContents(at(column, dy, z));
                    return (floor == SandstoneBlock.Index || floor == LimestoneBlock.Index ||
                        floor == BasaltBlock.Index || floor == TravertineBlock.Index) &&
                        at(column, dy + 1, z) == 0 && at(column, dy + 2, z) == 0;
                }
            }
            return null;
        }
    }
}
