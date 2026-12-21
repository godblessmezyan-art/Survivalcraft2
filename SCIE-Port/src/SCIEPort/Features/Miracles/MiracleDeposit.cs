using System;
using System.Collections.Generic;
using Engine;
using Game;
using SCIEPort.Features.Chef;
using SCIEPort.Features.Geology;
using SCIEPort.Features.Scenery;

namespace SCIEPort.Features.Miracles
{
    internal readonly struct MiracleDeposit
    {
        internal readonly Point3 Start;
        internal readonly bool AlongZ;
        internal readonly int Count;

        internal MiracleDeposit(Point3 start, bool alongZ, int count)
        {
            Start = start;
            AlongZ = alongZ;
            Count = count;
        }

        internal static bool Registered => BlocksManager.Blocks[MiracleBlock.Index] is MiracleBlock;
        internal static int Value => Terrain.MakeBlockValue(MiracleBlock.Index);
        internal Point3 Cell(int offset) => Start + Direction(AlongZ) * offset;
        internal Point2 Origin => new Point2(Start.X & ~15, Start.Z & ~15);
        private static Point3 Direction(bool alongZ) => alongZ ? new Point3(0, 0, 1) : new Point3(1, 0, 0);

        internal static int Yield(GeologyKind kind)
            => GeologySites.IsVolcano(kind) || kind == GeologyKind.KarstBridges || kind == GeologyKind.CloudfallPeaks ? 3 : 1;

        // Locations are relative to the chunk for planning; only owned construction cells
        // or free space directly supported by the construction are eligible.
        internal static MiracleDeposit? Choose(TerrainChunk chunk, Dictionary<Point3, int> plan, int count,
            bool wet, Point3 focus)
        {
            int bestScore = int.MaxValue;
            Point3 best = default;
            bool bestAxis = false;
            if (plan.Count == 0) return null;

            foreach (Point3 point in plan.Keys)
            {
                Consider(point, 0);
                Consider(new Point3(point.X, point.Y + 1, point.Z), 32);
            }
            if (bestScore == int.MaxValue) return null;
            return new MiracleDeposit(new Point3(best.X + chunk.Origin.X, best.Y, best.Z + chunk.Origin.Y), bestAxis, count);

            void Consider(Point3 point, int surfacePenalty)
            {
                if (!InInterior(point)) return;
                int dx = point.X - focus.X, dz = point.Z - focus.Z;
                int score = dx * dx + dz * dz + Math.Abs(point.Y - focus.Y) * 2 + surfacePenalty;
                if (score > bestScore || score == bestScore && !Before(point, best)) return;
                if (CanPlace(chunk, plan, point, count, false, wet)) bestAxis = false;
                else if (count > 1 && CanPlace(chunk, plan, point, count, true, wet)) bestAxis = true;
                else return;
                best = point;
                bestScore = score;
            }
        }

        internal bool TryAdd(TerrainChunk chunk, Dictionary<Point3, int> plan, bool wet)
        {
            if (chunk.Origin != Origin) return false;
            var start = new Point3(Start.X & 15, Start.Y, Start.Z & 15);
            if (!CanPlace(chunk, plan, start, Count, AlongZ, wet)) return false;
            for (int i = 0; i < Count; i++) plan[start + Direction(AlongZ) * i] = Value;
            return true;
        }

        // Used by structures whose complete floor and clearance were preflighted
        // against their authored plan before the first slice was admitted.
        internal void Stamp(TerrainChunk chunk)
        {
            if (chunk.Origin != Origin || !Registered) return;
            for (int i = 0; i < Count; i++)
            {
                Point3 p = Cell(i);
                chunk.SetCellValueFast(p.X & 15, p.Y, p.Z & 15, Value);
            }
        }

        internal static MiracleDeposit? Read(TemplatesDatabase.ValuesDictionary row)
        {
            int count = row.GetValue("MiracleCount", 0);
            if (count != 1 && count != 3) return null;
            var deposit = new MiracleDeposit(row.GetValue("MiracleStart", new Point3()), row.GetValue("MiracleAlongZ", false), count);
            Point3 last = deposit.Cell(count - 1);
            return last.Y >= 3 && last.Y <= 250 && (last.X & ~15) == deposit.Origin.X &&
                (last.Z & ~15) == deposit.Origin.Y ? deposit : (MiracleDeposit?)null;
        }

        internal void Save(TemplatesDatabase.ValuesDictionary row)
        {
            row.SetValue("MiracleCount", Count);
            row.SetValue("MiracleStart", Start);
            row.SetValue("MiracleAlongZ", AlongZ);
        }

        private static bool Before(Point3 a, Point3 b)
            => a.Y != b.Y ? a.Y < b.Y : a.Z != b.Z ? a.Z < b.Z : a.X < b.X;

        private static bool InInterior(Point3 p) => p.X >= 1 && p.X <= 14 && p.Z >= 1 && p.Z <= 14 && p.Y >= 3 && p.Y <= 250;

        private static readonly Point3 Up = new Point3(0, 1, 0);
        private static readonly Point3[] Sides =
        {
            new Point3(1, 0, 0), new Point3(-1, 0, 0), new Point3(0, 0, 1), new Point3(0, 0, -1)
        };

        private static int Contents(TerrainChunk chunk, Dictionary<Point3, int> plan, Point3 p)
            => plan.TryGetValue(p, out int value) ? Terrain.ExtractContents(value) : chunk.GetCellContentsFast(p.X, p.Y, p.Z);

        private static bool CanPlace(TerrainChunk chunk, Dictionary<Point3, int> plan, Point3 start, int count, bool alongZ, bool wet)
        {
            for (int i = 0; i < count; i++)
            {
                Point3 p = start + Direction(alongZ) * i;
                if (!InInterior(p)) return false;
                int target = Contents(chunk, plan, p);
                int below = Contents(chunk, plan, p - Up);
                if (below == MagmaBlock.Index || Contents(chunk, plan, p + Up) == MagmaBlock.Index) return false;
                bool inMaterial = plan.ContainsKey(p) && OwnedMaterial(target);
                bool onMaterial = Open(target, wet) && plan.ContainsKey(p - Up) && Solid(below);
                if (!inMaterial && !onMaterial) return false;
                bool exposed = Passage(p + Up, true);
                foreach (Point3 side in Sides)
                {
                    Point3 neighbor = p + side;
                    if (Contents(chunk, plan, neighbor) == MagmaBlock.Index) return false;
                    if (InGroup(neighbor, start, count, alongZ)) continue;
                    if (!exposed && Passage(neighbor, false)) exposed = true;
                }
                if (!exposed) return false;
            }
            return true;

            bool Passage(Point3 p, bool canStandOnDeposit)
            {
                int feet = Contents(chunk, plan, p), head = Contents(chunk, plan, p + Up);
                return Open(feet, wet) && Open(head, wet) &&
                    (canStandOnDeposit || Water(feet) || Solid(Contents(chunk, plan, p - Up)));
            }
        }

        private static bool InGroup(Point3 p, Point3 start, int count, bool alongZ)
            => p.Y == start.Y && (alongZ ? p.X == start.X && p.Z >= start.Z && p.Z < start.Z + count :
                p.Z == start.Z && p.X >= start.X && p.X < start.X + count);

        private static bool Solid(int contents) => contents > 0 && BlocksManager.Blocks[contents]?.IsCollidable == true;
        private static bool Water(int contents) => contents > 0 && BlocksManager.Blocks[contents] is WaterBlock;
        private static bool Open(int contents, bool wet) => contents == 0 || wet && Water(contents);

        private static bool OwnedMaterial(int id)
            => id == GraniteBlock.Index || id == BasaltBlock.Index || id == SandstoneBlock.Index ||
                id == LimestoneBlock.Index || id == MarbleBlock.Index || id == DirtBlock.Index ||
                id == GrassBlock.Index || id == SandBlock.Index || id == GravelBlock.Index || id == ClayBlock.Index ||
                id == IceBlock.Index || id == SnowBlock.Index || id == PlanksBlock.Index ||
                BlocksManager.Blocks[id] is GeologyCube || id == SceneryHullBlock.Index ||
                id == SceneryCloudstoneBlock.Index || id == WindRockBlock.Index || id == SkyOreBlock.Index;
    }
}
