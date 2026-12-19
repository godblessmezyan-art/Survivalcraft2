using System;
using System.Collections.Generic;
using Engine;
using Game;
using SCIEPort.Features.Shrines;

namespace SCIEPort.Features.Pyramid
{
    internal sealed partial class PyramidGuardians
    {
        private sealed class Furnishing
        {
            internal Point3 Point;
            internal int Value;
            internal string Creature;
            internal double Due;
        }

        private readonly Dictionary<Point2, List<Furnishing>> decor = new Dictionary<Point2, List<Furnishing>>();
        private readonly Game.Random random = new Game.Random();
        private Point2 planOrigin;
        private PyramidLayout plan;

        // Native OnBlockGenerated visits both freshly generated and reloaded blocks.
        // Match the original layout, so a player-built collection never starts spawning mobs.
        internal void RegisterDecor(Point3 point, int value)
        {
            int data = Terrain.ExtractData(value), kind = PyramidDecorRules.Kind(data);
            if (kind != PyramidDecorRules.Shabti && kind != PyramidMonuments.Guardian &&
                kind != PyramidDecorRules.Brazier && kind != PyramidMonuments.Brazier) return;
            if (PyramidMonuments.Part(data) != 0) return;
            Point2 origin = new Point2(point.X & ~15, point.Z & ~15);
            if (kind == PyramidMonuments.Brazier && PyramidMonuments.IsMonument(data))
            {
                Track(origin, point, Terrain.ReplaceLight(value, 0), null);
                return;
            }
            PyramidState state = find(origin);
            if (state == null || !state.Site.Monumental || !state.Generated(point)) return;
            int y = point.Y - state.Site.BaseY;
            if (y < PyramidLayout.LowY || y > PyramidLayout.HighY) return;
            string creature = null;
            int seed = state.Site.Maze.Seed;
            if (kind == PyramidMonuments.Guardian)
            {
                // One jackal in the upper gallery. Keep this boss out of the royal coffin wave.
                if (!state.Site.Haunted || point != state.Coffin(PyramidLayout.Gallery) +
                    new Point3(-2, 0, (seed & 1) == 0 ? -2 : 4)) return;
                creature = "SCIEPortAnubis";
            }
            else if (kind == PyramidDecorRules.Shabti)
            {
                int hash = unchecked(seed ^ point.X * 73428767 ^ point.Z * 19349663 ^ y * 912931);
                if (((hash ^ (hash >> 16)) & 1) != 0) return;
                creature = Mummy;
            }
            if (plan == null || planOrigin != origin)
            {
                planOrigin = origin;
                plan = new PyramidLayout(state.Site, origin);
            }
            int expected = plan.At(point.X & 15, y, point.Z & 15);
            int actual = Terrain.ReplaceLight(value, 0);
            if (actual != expected && (creature != null ||
                Terrain.ReplaceData(actual, data ^ PyramidDecorRules.StateBit) != expected)) return;
            Track(origin, point, actual, creature);
        }

        private void Track(Point2 origin, Point3 point, int actual, string creature)
        {
            if (!decor.TryGetValue(origin, out var list)) decor.Add(origin, list = new List<Furnishing>());
            foreach (var item in list)
                if (item.Point == point) return;
            list.Add(new Furnishing { Point = point, Value = actual, Creature = creature });
        }

        internal void ForgetDecor(Point2 origin)
        {
            decor.Remove(origin);
            patrols.Remove(origin);
            if (planOrigin == origin) plan = null;
        }

        private bool UpdateDecor(PyramidState state, ComponentPlayer player, ref bool changedFire)
        {
            Furnishing due = null;
            int nextValue = 0;
            Vector3 position = player.ComponentBody.Position;
            int x = Terrain.ToCell(position.X) & ~15, z = Terrain.ToCell(position.Z) & ~15;
            for (int dx = -16; dx <= 16; dx += 16)
            for (int dz = -16; dz <= 16; dz += 16)
            {
                if (!decor.TryGetValue(new Point2(x + dx, z + dz), out var list)) continue;
                for (int i = list.Count - 1; i >= 0; i--)
                {
                    Furnishing item = list[i];
                    Point3 p = item.Point;
                    bool fire = item.Creature == null;
                    if (time.GameTime < item.Due || (fire ? changedFire || Math.Abs(position.Y - p.Y) > 4f :
                        state == null || !state.Generated(p))) continue;
                    float radius = fire ? 15f : 4.5f;
                    Vector3 center = new Vector3(p) + new Vector3(.5f);
                    if (Vector3.DistanceSquared(position, center) > radius * radius ||
                        !ShrineWorld.Ready(terrain, p) || !ShrineWorld.AllowsChange(p)) continue;
                    int value = Terrain.ReplaceLight(terrain.Terrain.GetCellValue(p.X, p.Y, p.Z), 0);
                    int toggled = Terrain.ReplaceData(value, Terrain.ExtractData(value) ^ PyramidDecorRules.StateBit);
                    if (value != item.Value && (!fire || toggled != item.Value))
                    {
                        list.RemoveAt(i);
                        continue;
                    }
                    if (fire)
                    {
                        // Service the oldest deadline first. A busy gallery must not
                        // starve the last fire in a neighbouring chunk.
                        if (item.Due == 0) item.Due = time.GameTime + random.Float(1f, 4f);
                        else if (due == null || item.Due < due.Due)
                        {
                            due = item;
                            nextValue = toggled;
                        }
                    }
                    else if (terrain.Project.FindSubsystem<SubsystemGameInfo>(true).WorldSettings.GameMode != GameMode.Harmless &&
                        Math.Abs(position.Y - p.Y) <= 2f && ShrineWorld.CanReach(terrain, player, p) &&
                        Wake(item, player))
                    {
                        list.RemoveAt(i);
                        return true;
                    }
                }
            }
            if (due != null)
            {
                terrain.ChangeCell(due.Point.X, due.Point.Y, due.Point.Z, nextValue);
                due.Due = time.GameTime + random.Float(3f, 9f);
                changedFire = true;
            }
            return false;
        }

        private bool Wake(Furnishing item, ComponentPlayer player)
        {
            Point3 p = item.Point;
            var spawn = new Vector3(p) + new Vector3(.5f, .01f, .5f);
            if (!StoneFloor(p) || IsOccupied(spawn)) return false;
            bool statue = item.Creature != Mummy;
            int[] before = { item.Value, 0, 0 };
            for (int i = 1; i < 3; i++)
            {
                if (statue) before[i] = PyramidMonuments.Value(PyramidMonuments.Guardian, i);
                if (Terrain.ReplaceLight(terrain.Terrain.GetCellValue(p.X, p.Y + i, p.Z), 0) != before[i]) return false;
            }
            // The existing removal hook dismantles the matched upper sections. If a hook
            // vetoes a change or entity creation fails, restore only our own empty cells.
            bool added = false;
            try
            {
                terrain.ChangeCell(p.X, p.Y, p.Z, 0);
                if (HasHeadroom(terrain.Terrain, p)) added = TrySpawn(item.Creature, spawn, player);
                return added;
            }
            finally
            {
                if (!added)
                {
                    item.Due = time.GameTime + 10;
                    for (int i = 0; i < before.Length; i++)
                        if (before[i] != 0 && terrain.Terrain.GetCellContents(p.X, p.Y + i, p.Z) == 0)
                            terrain.ChangeCell(p.X, p.Y + i, p.Z, before[i]);
                }
            }
        }
    }
}
