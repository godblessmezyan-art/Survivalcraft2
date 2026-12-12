using System;
using System.Collections.Generic;
using Engine;
using Game;
using SCIEPort.Features.Miracles;
using SCIEPort.Features.Suspension;

namespace SCIEPort.Features.Scenery
{
    /// <summary>
    /// Writes fantasy landmarks into the current chunk. The rule layer decides the
    /// permanent world-space layout; this adapter only clips it to the chunk and
    /// refuses to disturb existing solid terrain.
    /// </summary>
    internal static class SceneryGenerator
    {
        [ThreadStatic]
        private static List<ScenerySite> s_sites;

        public static int Generate(TerrainChunk chunk, ITerrainContentsGenerator source, int worldSeed)
            => Generate(chunk, source, worldSeed, null);

        public static int Generate(TerrainChunk chunk, ITerrainContentsGenerator source, int worldSeed, SubsystemScenery rewards)
            => GenerateWithMiracles(chunk, source, worldSeed, rewards, null);

        internal static int GenerateWithMiracles(TerrainChunk chunk, ITerrainContentsGenerator source, int worldSeed,
            SubsystemScenery rewards, SubsystemMiracleSites miracles)
        {
            if (chunk == null || source == null || chunk.IsLoaded) return 0;
            if (!(BlocksManager.Blocks[SceneryHullBlock.Index] is SceneryHullBlock)) return 0;
            if (s_sites == null) s_sites = new List<ScenerySite>(SceneryRules.MaxSitesPerChunk);

            SceneryRules.VisitSites(
                worldSeed,
                chunk.Coords.X,
                chunk.Coords.Y,
                source.OceanLevel,
                (x, z) => source.CalculateHeight(x, z),
                s_sites);
            if (s_sites.Count == 0) return 0;

            SceneryBlockSet blocks = CreateBlockSet();
            int written = 0;
            for (int i = 0; i < s_sites.Count; i++)
            {
                ScenerySite site = s_sites[i];
                var key = new Point3((int)site.Kind, site.X, site.Z);
                MiracleDeposit? deposit = null;
                if (miracles != null && !miracles.Admit(key, new Point2(site.MinX, site.MinZ), new Point2(site.MaxX, site.MaxZ),
                    () => FindDeposit(source, site, blocks), out deposit)) continue;

                bool anchor = deposit.HasValue && deposit.Value.Origin == chunk.Origin;
                var sink = new ChunkScenerySink(chunk, anchor);
                SceneryRules.Paint(site, sink, blocks, chunk.Origin.X, chunk.Origin.Y);
                if (anchor)
                {
                    bool wet = site.Kind == SceneryKind.Shipwreck;
                    if (!deposit.Value.TryAdd(chunk, sink.Plan, wet))
                    {
                        MiracleDeposit? fallback = ChooseDeposit(chunk, site, sink.Plan);
                        if (!fallback.HasValue || !fallback.Value.TryAdd(chunk, sink.Plan, wet))
                        {
                            miracles.Reject(key);
                            continue;
                        }
                        miracles.UpdateDeposit(key, fallback.Value);
                    }
                    sink.Commit();
                }
                if (deposit.HasValue && sink.Written > 0) chunk.ModificationCounter++;
                written += sink.Written;
                if ((site.DisplayX & ~15) == chunk.Origin.X && (site.DisplayZ & ~15) == chunk.Origin.Y)
                    rewards?.Note(site);
            }
            return written;
        }

        private static MiracleDeposit? FindDeposit(ITerrainContentsGenerator source, ScenerySite site, SceneryBlockSet blocks)
        {
            var origin = new Point2(site.X & ~15, site.Z & ~15);
            Point2[] offsets = { new Point2(), new Point2(0, 16), new Point2(16, 0), new Point2(0, -16), new Point2(-16, 0),
                new Point2(16, 16), new Point2(16, -16), new Point2(-16, 16), new Point2(-16, -16) };
            foreach (Point2 offset in offsets)
            {
                Point2 at = origin + offset;
                if (!site.Intersects(at.X, at.Y, at.X + 15, at.Y + 15)) continue;
                MiracleDeposit? deposit = SubsystemMiracleSites.Preview(source, at, true, chunk =>
                {
                    var sink = new ChunkScenerySink(chunk, true);
                    SceneryRules.Paint(site, sink, blocks, chunk.Origin.X, chunk.Origin.Y);
                    return ChooseDeposit(chunk, site, sink.Plan);
                });
                if (deposit.HasValue) return deposit;
            }
            return null;
        }

        private static MiracleDeposit? ChooseDeposit(TerrainChunk chunk, ScenerySite site, Dictionary<Point3, int> plan)
        {
            var focus = new Point3(site.X - chunk.Origin.X, site.Y + 3, site.Z - chunk.Origin.Y);
            return MiracleDeposit.Choose(chunk, plan, 1, site.Kind == SceneryKind.Shipwreck, focus);
        }

        private static SceneryBlockSet CreateBlockSet()
        {
            return new SceneryBlockSet
            {
                Hull = SceneryHullBlock.Index,
                Envelope = SceneryEnvelopeBlock.Index,
                Cloudstone = SceneryCloudstoneBlock.Index,
                Crystal = SceneryCrystalBlock.Index,
                Brass = SceneryBrassBlock.Index,
                Sail = ScenerySailBlock.Index,
                Wood = OakWoodBlock.Index,
                Planks = PlanksBlock.Index,
                Glass = GlassBlock.Index,
                Treasure = TreasureGeneratorBlock.Index,
                Leaves = OakLeavesBlock.Index,
                Dirt = DirtBlock.Index,
                Grass = GrassBlock.Index,
                Display = SuspendedItemBlock.Index
            };
        }

        private sealed class ChunkScenerySink : IScenerySink
        {
            private readonly TerrainChunk m_chunk;
            private readonly int m_originX;
            private readonly int m_originZ;

            public int Written { get; private set; }

            internal Dictionary<Point3, int> Plan { get; }

            public ChunkScenerySink(TerrainChunk chunk, bool staged)
            {
                m_chunk = chunk;
                m_originX = chunk.Origin.X;
                m_originZ = chunk.Origin.Y;
                if (staged) Plan = new Dictionary<Point3, int>();
            }

            public void Set(int x, int y, int z, int blockIndex, int data, bool replaceFluid)
            {
                int localX = x - m_originX;
                int localZ = z - m_originZ;
                if ((uint)localX > 15u || (uint)localZ > 15u || y < 1 || y > 254) return;
                int existing = Terrain.ExtractContents(m_chunk.GetCellValueFast(localX, y, localZ));
                if (existing != 0 && !(replaceFluid && existing == WaterBlock.Index)) return;
                int value = Terrain.MakeBlockValue(blockIndex, 0, data);
                if (Plan != null) Plan[new Point3(localX, y, localZ)] = value;
                else m_chunk.SetCellValueFast(localX, y, localZ, value);
                Written++;
            }

            internal void Commit()
            {
                foreach (var edit in Plan)
                    m_chunk.SetCellValueFast(edit.Key.X, edit.Key.Y, edit.Key.Z, edit.Value);
                Written = Plan.Count;
            }
        }
    }
}
