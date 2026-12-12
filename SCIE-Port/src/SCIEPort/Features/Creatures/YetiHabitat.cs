using Engine;
using Game;

namespace SCIEPort.Features.Creatures
{
    internal static class YetiHabitat
    {
        // SCNET snow is non-collidable. Its own cell is the surface spawn point.
        internal static Vector3 Position(Point3 point)
            => new Vector3(point.X + .5f, point.Y + .06f, point.Z + .5f);

        private static bool MountainGround(int id)
            => id == GraniteBlock.Index || id == BasaltBlock.Index || id == LimestoneBlock.Index
                || id == SandstoneBlock.Index || id == GravelBlock.Index || id == GrassBlock.Index
                || id == DirtBlock.Index;

        internal static bool Suitable(Terrain terrain, Point3 point)
        {
            int x = point.X, y = point.Y, z = point.Z;
            if (y < 90 || y > 252 || !LargeWildlifeHabitat.Ready(terrain, x, z)
                || terrain.GetTopHeight(x, z) != y || terrain.GetCellContents(x, y, z) != SnowBlock.Index
                || !MountainGround(terrain.GetCellContents(x, y - 1, z))
                || !SubsystemWeather.IsPlaceFrozen(terrain.GetSeasonalTemperature(x, z), y)
                || !HasRoom(terrain, point)) return false;

            // Measure relief on exposed ground only. Treetops and roofs cannot turn a plain into a ridge.
            int low = y, high = y, snowy = 0;
            foreach (Point2 direction in ArthropodHabitat.Directions)
            {
                int sx = x + 7 * direction.X, sz = z + 7 * direction.Y;
                if (!LargeWildlifeHabitat.Ready(terrain, sx, sz)) continue;
                int top = terrain.GetTopHeight(sx, sz);
                bool covered = terrain.GetCellContents(sx, top, sz) == SnowBlock.Index;
                int height = covered ? top : top + 1;
                if (height < 2 || !MountainGround(terrain.GetCellContents(sx, height - 1, sz))) continue;
                if (covered) snowy++;
                low = System.Math.Min(low, height);
                high = System.Math.Max(high, height);
                if (snowy >= 2 && high - low >= 5) return true;
            }
            return false;
        }

        internal static bool HasRoom(Terrain terrain, Point3 p)
        {
            if (p.Y < 2 || p.Y > 252 || !LargeWildlifeHabitat.Ready(terrain, p.X, p.Z)
                || !ArthropodHabitat.At(terrain, p.X, p.Y - 1, p.Z).IsCollidable) return false;
            for (int x = p.X - 1; x <= p.X + 1; x++)
            for (int z = p.Z - 1; z <= p.Z + 1; z++)
            {
                if (!LargeWildlifeHabitat.Ready(terrain, x, z)) return false;
                int feet = terrain.GetCellContents(x, p.Y, z);
                if ((feet != AirBlock.Index && feet != SnowBlock.Index)
                    || terrain.GetCellContents(x, p.Y + 1, z) != AirBlock.Index
                    || terrain.GetCellContents(x, p.Y + 2, z) != AirBlock.Index) return false;
            }
            return true;
        }
    }
}
