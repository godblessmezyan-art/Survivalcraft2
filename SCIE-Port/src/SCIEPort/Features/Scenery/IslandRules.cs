using System;

namespace SCIEPort.Features.Scenery
{
    public static partial class SceneryRules
    {
        internal const int RunwayX = 11;
        internal const int GrottoDepth = 9;

        // Reproduce the old PRNG stream for already explored sites, including their
        // exact trophy coordinates. The expanded site retains the same prize seed.
        internal static bool LegacyIsland(int worldSeed, ScenerySite expanded, int terrain, out ScenerySite site)
        {
            var random = new SceneryRandom(Hash(worldSeed, FloorDiv(expanded.X, RegionSize),
                FloorDiv(expanded.Z, RegionSize), 0x6B1F42A7u));
            random.Chance(SkySiteChancePercent);
            random.Next(-RegionInset, RegionInset);
            random.Next(-RegionInset, RegionInset);
            random.Chance(50);
            return TryCreateSkyIsland(random, expanded.X, expanded.Z, terrain, out site);
        }

        private static void ExpandIsland(ref ScenerySite site, int terrain)
        {
            var rng = new SceneryRandom(site.Seed);
            int radius = rng.Next(24, 38);
            site.Variant = 1;
            site.Rotation = 0; // Sleigh approaches on the world Z axis.
            site.Length = site.Width = radius * 2 + 1;
            site.BottomDepth = rng.Next(17, 23);
            site.TopHeight = 5;
            site.Height = site.BottomDepth + site.TopHeight + 14;
            site.Y = Math.Max(terrain + MinAirClearance + 1, rng.Next(143, 164));
            site.TreeHeight = rng.Next(6, 8);
            site.TreeX = -rng.Next(9, 13);
            site.TreeZ = -rng.Next(5, 9);
            site.RewardX = 0;
            site.RewardZ = -5;
            ApplyBounds(ref site);
            LocalToWorld(site, site.RewardX, site.BottomDepth + site.TopHeight + 2, site.RewardZ,
                out site.DisplayX, out site.DisplayY, out site.DisplayZ);
        }

        private static int PaintIsland(ScenerySite site, IScenerySink sink, SceneryBlockSet b,
            int x0, int x1, int z0, int z1)
        {
            int count = 0, radius = site.Width / 2, deck = site.BottomDepth + site.TopHeight;
            int floor = deck - GrottoDepth;
            double phase = (site.Seed & 255) * Math.PI / 128;
            for (int z = z0; z <= z1; z++)
            for (int x = x0; x <= x1; x++)
            {
                // A single radial boundary keeps the cap contiguous. Sample the
                // expensive shape once per column, independent of chunk order.
                double a = Math.Atan2(z, x);
                double rim = radius * (.92 + .055 * Math.Sin(3*a + phase) + .025 * Math.Cos(5*a - phase));
                double d = Math.Sqrt(x*x + z*z) / rim;
                if (d > 1) continue;
                void Emit(int y, int id, int data = 0)
                {
                    int px, py, pz;
                    LocalToWorld(site, x, y, z, out px, out py, out pz);
                    sink.Set(px, py, pz, id, data, false);
                    count++;
                }

                int ax = Math.Abs(x), az = Math.Abs(z);
                bool runway = Math.Abs(x - RunwayX) <= 5;
                bool meadow = runway || (ax <= 6 && z >= -9 && z <= 14);
                int hill = (int)Math.Round(2.1 * Math.Sin(x*.19 + phase) + 1.6 * Math.Cos(z*.23) + .8);
                int top = deck + (meadow ? 0 : hill);
                int baseY = Math.Max(0, (int)(d * d * (deck - 5)) - Noise(site.Seed,x,0,z,37) / 24);
                int arch = 3 + (int)Math.Round(Math.Sin(x*.26 + phase));
                bool cave = az <= arch || (ax <= 1 && z >= 0 && z < 4);
                bool ramp = ax <= 1 && z >= 4 && z <= 13;
                if (ramp) top = floor + z - 4;
                if (cave || ramp) baseY = Math.Min(baseY, floor - 2);
                bool mouth = cave && d > .91;
                if (cave && !mouth && !ramp) top = Math.Max(top, floor + 8);
                if (mouth) top = floor;

                for (int y = baseY; y <= top; y++)
                {
                    int depth = top - y;
                    int roll = Noise(site.Seed,x,y,z,61);
                    if (cave && y > floor && y <= floor + 6 - az / 2) continue;
                    if (cave && y == floor)
                        Emit(y, roll < 16 ? b.Ore : b.Strata);
                    else if (depth == 0)
                        Emit(y, ramp || (!meadow && d > .93) ? b.Strata : b.Turf);
                    else if (depth <= 2 && !mouth && !ramp) Emit(y, b.Dirt);
                    else if (y == baseY && roll < 6) Emit(y, b.Crystal, roll & 1);
                    else if (y < deck - 3 && roll < 4) Emit(y, b.Ore);
                    else Emit(y, (y + (int)(2 * Math.Sin(x*.22 + z*.15))) % 6 < 2 ? b.Strata : b.Cloudstone);
                }
                if (cave && !mouth && !ramp && ax > 1 && az >= 2 && Noise(site.Seed,x,0,z,42) < 32)
                    Emit(floor + 1, b.Mushroom);
                if (ramp || mouth) continue;
                if (x == site.RewardX && z == site.RewardZ)
                {
                    Emit(deck + 1, b.Brass);
                    Emit(deck + 2, b.Display);
                    continue;
                }
                if (runway) continue;
                // Two oaks and their broad, stepped crowns. Trunks are anchored
                // to their own column height even where a crown spans a chunk edge.
                int tx = site.TreeX, tz = z < 0 ? site.TreeZ : 9;
                int r2 = (x-tx)*(x-tx) + (z-tz)*(z-tz);
                if (r2 <= 12)
                {
                    int crown = deck + (int)Math.Round(2.1 * Math.Sin(tx*.19 + phase) + 1.6 * Math.Cos(tz*.23) + .8)
                        + site.TreeHeight;
                    if (r2 == 0) for (int y = top+1; y <= crown; y++) Emit(y,b.Wood);
                    for (int y = crown-2; y <= crown+2; y++)
                        if (r2 + 2*(y-crown)*(y-crown) <= 13 && (r2 != 0 || y > crown) && y > top)
                            Emit(y,b.Leaves);
                    continue;
                }
                if (d < .90 && !meadow)
                {
                    int plant = Noise(site.Seed, x, 0, z, 15);
                    if (plant < 5) Emit(top+1, b.Bell);
                    else if (plant < 14) Emit(top+1, b.Fern);
                }
            }
            return count;
        }
    }
}
