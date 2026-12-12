using System.Collections.Generic;
using SCIEPort.Features.Blueprints.Core.Blueprints;
using SCIEPort.Features.Blueprints.Core.BuildEngine;
using SCIEPort.Features.Blueprints.Core.Transactions;

namespace SCIEPort.Features.Blueprints.Core.Workbench
{
    /// <summary>A read-only placement inspection. Rendering is capped; planning is always complete.</summary>
    internal sealed class BlueprintPlacementPreview
    {
        public const int MaxMarkers = 128;
        public readonly BuildPlan Plan;
        public readonly Dictionary<CellPos, int> Snapshot = new Dictionary<CellPos, int>();
        public readonly List<CellPos> Markers = new List<CellPos>();
        public int OccupiedCount { get; private set; }
        public int UnreadableCount { get; private set; }
        public int EnvelopeHeight { get; private set; }
        private BlueprintPlacementPreview(BuildPlan plan) { Plan = plan; }
        public bool Ready { get { return Plan.Success && UnreadableCount == 0; } }

        private Blueprint source;
        private CellPos offset;
        private BuildPlanner.ClearScan envelope;
        public static BlueprintPlacementPreview Inspect(Blueprint bp, CellPos origin,
            IBlockValueResolver resolver, ITerrainGateway terrain, bool clear, BuildPlanner.ClearScan scan = null)
        {
            if (clear && scan == null && bp != null) scan = BuildPlanner.ClearScan.Complete(bp, origin, terrain);
            var p = new BlueprintPlacementPreview(BuildPlanner.Plan(bp, origin, resolver, terrain, clear, false, scan))
                { source = bp, offset = origin, envelope = scan };
            if (bp == null) return p;
            p.EnvelopeHeight = HeightOf(bp);
            foreach (BlueprintCell cell in bp.Cells)
            {
                p.Read(origin.Add(cell.Relative), terrain, true);
                if (cell.Family == BlockFamily.Door) p.Read(origin.Add(cell.Relative).Add(new CellPos(0, 1, 0)), terrain, true);
            }
            foreach (CellPos relative in bp.FurnitureFootprint)
            {
                CellPos pos = origin.Add(relative);
                if (!p.Snapshot.ContainsKey(pos)) p.Read(pos, terrain, false);
            }
            if (scan != null)
            {
                foreach (var pair in scan.Originals)
                {
                    if (!p.Snapshot.ContainsKey(pair.Key)) p.Mark(pair.Key);
                    p.Snapshot[pair.Key] = pair.Value;
                }
            }
            return p;
        }

        public static int HeightOf(Blueprint bp)
        {
            int height = bp.SizeY;
            foreach (BlueprintCell c in bp.Cells)
                if (c.Family == BlockFamily.Door) height = System.Math.Max(height, c.Relative.Y + 2);
            return height;
        }

        private void Read(CellPos pos, ITerrainGateway terrain, bool writeTarget)
        {
            int value = 0;
            bool readable = terrain.TryGetCellValue(pos, out value);
            if (!readable) { UnreadableCount++; Mark(pos); return; }
            Snapshot[pos] = value;
            if (!terrain.IsCellAir(pos))
            {
                if (writeTarget) OccupiedCount++;
                Mark(pos);
            }
        }
        private void Mark(CellPos pos) { if (Markers.Count < MaxMarkers) Markers.Add(pos); }

        internal bool SameTargets(BlueprintPlacementPreview next, System.Func<int,int,bool> equivalent)
        {
            if (!Ready || !next.Ready || Plan.ClearedCount != next.Plan.ClearedCount ||
                Snapshot.Count != next.Snapshot.Count) return false;
            foreach (var pos in Plan.ClearedCells)
                if (!next.Plan.ClearedCells.Contains(pos)) return false;
            foreach (var pair in Snapshot)
            {
                int now;
                if (!next.Snapshot.TryGetValue(pair.Key, out now) || !equivalent(pair.Value, now)) return false;
            }
            return true;
        }

        internal System.Func<CellPos,int,bool> WriteGuard(System.Func<int,int,bool> equivalent)
        {
            var remaining = new HashSet<CellPos>(Plan.ClearedCells);
            return (pos, value) =>
            {
                if (Plan.ClearedCells.Contains(pos) && !remaining.Remove(pos)) return equivalent(0, value);
                int old;
                return Snapshot.TryGetValue(pos, out old) && equivalent(old, value);
            };
        }
        public bool StillMatches(ITerrainGateway terrain, System.Func<int, int, bool> equivalent)
        {
            if (!Ready) return false;
            if (envelope != null)
            {
                var scan = BuildPlanner.ClearScan.Complete(source, offset, terrain);
                if (scan.Error != null || scan.Failures.Count != 0 || Plan.ClearedCount != scan.Order.Count) return false;
                foreach (var pos in scan.Order) if (!Plan.ClearedCells.Contains(pos)) return false;
            }
            foreach (var pair in Snapshot)
            {
                int now;
                if (!terrain.TryGetCellValue(pair.Key, out now) ||
                    !equivalent(pair.Value, now)) return false;
            }
            return true;
        }
    }
}
