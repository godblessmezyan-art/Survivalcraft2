using System;
using System.Collections.Generic;
using Engine;
using Game;
using SCIEPort.Features.Miracles;

namespace SCIEPort.Features.Geology
{
    internal static class GeologyTerrain
    {
        private const int MaxHeightRange = 58;
        private const int SkinDepth = 5;
        private const int MagmaBasinRadius = 7;

        internal static void Generate(TerrainChunk chunk, ITerrainContentsGenerator generator, int seed, TerrainGenerationMode mode)
            => GenerateWithMiracles(chunk, generator, seed, mode, null);

        internal static MiraclePlacement GenerateWithMiracles(TerrainChunk chunk, ITerrainContentsGenerator generator, int seed,
            TerrainGenerationMode mode, SubsystemMiracleSites miracles)
        {
            if (chunk.IsLoaded || !GeologySites.Enabled(mode) || !GeologyCube.Registered) return null;
            GeologySite site = GeologySites.Choose(generator, seed, chunk.Origin);
            if (site == null || !site.Touches(chunk)) return null;
            var key = new Point3(0, site.X, site.Z);
            MiracleDeposit? deposit = null;
            int extent = site.Extent;
            if (miracles != null && !miracles.Admit(key, new Point2(site.X - extent, site.Z - extent),
                new Point2(site.X + extent, site.Z + extent), () => FindDeposit(generator, site), out deposit)) return null;

            List<CellEdit> writes = Plan(chunk, site);
            if (writes.Count == 0)
            {
                if (deposit.HasValue && deposit.Value.Origin == chunk.Origin) miracles.Reject(key);
                return null;
            }
            foreach (CellEdit edit in writes) chunk.SetCellValueFast(edit.Index, edit.Value);
            // The native serializer normally skips untouched generated chunks. Persist geology
            // once encountered so a later world generator revision cannot reshape it on reload.
            chunk.ModificationCounter++;
            return deposit.HasValue && deposit.Value.Origin == chunk.Origin
                ? new MiraclePlacement(key, site, ToPlan(writes), deposit.Value) : null;
        }

        internal sealed class MiraclePlacement
        {
            private readonly Point3 key;
            private readonly GeologySite site;
            private readonly Dictionary<Point3, int> plan;
            private readonly MiracleDeposit deposit;

            internal MiraclePlacement(Point3 key, GeologySite site, Dictionary<Point3, int> plan, MiracleDeposit deposit)
            {
                this.key = key;
                this.site = site;
                this.plan = plan;
                this.deposit = deposit;
            }

            internal void Finish(TerrainChunk chunk, SubsystemMiracleSites miracles)
            {
                if (chunk.IsLoaded) return;
                RetainOwned(chunk, plan);
                MiracleDeposit group = deposit;
                if (!group.TryAdd(chunk, plan, Wet(site)))
                {
                    MiracleDeposit? fallback = ChooseDeposit(chunk, site, plan);
                    if (!fallback.HasValue || !fallback.Value.TryAdd(chunk, plan, Wet(site)))
                    {
                        miracles.Reject(key);
                        return;
                    }
                    group = fallback.Value;
                    miracles.UpdateDeposit(key, group);
                }
                group.Stamp(chunk);
                chunk.ModificationCounter++;
            }

            internal void Reject(SubsystemMiracleSites miracles) => miracles.Reject(key);
        }

        private static List<CellEdit> Plan(TerrainChunk chunk, GeologySite site)
        {
            var writes = new List<CellEdit>();
            bool cloudfallCore = site.Kind == GeologyKind.CloudfallPeaks && chunk.Origin.X == (site.X & ~15) &&
                chunk.Origin.Y == (site.Z & ~15);
            if (cloudfallCore && !PlanCloudfallCore(chunk, site, writes)) return new List<CellEdit>();
            bool hasBasin = site.Kind == GeologyKind.MagmaCrater && (site.X & ~15) == chunk.Origin.X &&
                (site.Z & ~15) == chunk.Origin.Y;
            if (hasBasin && !PlanMagmaBasin(chunk, site, writes)) writes.Clear();
            if (site.Kind == GeologyKind.DuneLagoons && !PlanLagoons(chunk, site, writes)) writes.Clear();
            for (int z = 0; z < 16; z++)
            for (int x = 0; x < 16; x++)
            {
                if (cloudfallCore && CloudfallProfiles.InCore(x - (site.X & 15), z - (site.Z & 15))) continue;
                if (hasBasin && Math.Abs(x - (site.X & 15)) <= MagmaBasinRadius &&
                    Math.Abs(z - (site.Z & 15)) <= MagmaBasinRadius) continue;
                if (site.Kind == GeologyKind.DuneLagoons && GeologyProfiles.IsLagoonPatch(site, chunk.Origin.X + x, chunk.Origin.Y + z))
                    continue;
                GeologyColumn profile = GeologyProfiles.At(site, chunk.Origin.X + x, chunk.Origin.Y + z);
                if (profile.Weight > .02f) PlanColumn(chunk, x, z, profile, site.Kind, writes);
            }

            return writes;
        }

        private static MiracleDeposit? FindDeposit(ITerrainContentsGenerator generator, GeologySite site)
        {
            var origin = new Point2(site.X & ~15, site.Z & ~15);
            var facing = site.Facing;
            Point2 left = new Point2(-facing.Y, facing.X);
            Point2[] offsets = { new Point2(), facing * 16, left * 16, left * -16, facing * -16 };
            // The center may be a lake, lava pool or void. Test the adjoining chunks in
            // seed-defined order instead of favoring whichever chunk the player enters first.
            for (int i = 0; i < offsets.Length; i++)
            {
                Point2 at = origin + offsets[i];
                if (GeologySites.FloorDiv(at.X, GeologySites.RegionWidth) != GeologySites.FloorDiv(site.X, GeologySites.RegionWidth) ||
                    GeologySites.FloorDiv(at.Y, GeologySites.RegionWidth) != GeologySites.FloorDiv(site.Z, GeologySites.RegionWidth))
                    continue;
                bool hasTerrain = false;
                MiracleDeposit? deposit = SubsystemMiracleSites.Preview(generator, at, false, chunk =>
                {
                    if (!site.Touches(chunk)) return null;
                    List<CellEdit> edits = Plan(chunk, site);
                    hasTerrain = edits.Count > 0;
                    if (!hasTerrain) return null;
                    foreach (CellEdit edit in edits) chunk.SetCellValueFast(edit.Index, edit.Value);
                    generator.GenerateChunkContentsPass4(chunk);
                    FinishCloudfall(chunk, site);
                    var plan = ToPlan(edits);
                    RetainOwned(chunk, plan);
                    return ChooseDeposit(chunk, site, plan);
                });
                if (deposit.HasValue) return deposit;
                if (i == 0 && site.Kind == GeologyKind.CloudfallPeaks && !hasTerrain) return null;
            }
            return null;
        }

        private static MiracleDeposit? ChooseDeposit(TerrainChunk chunk, GeologySite site, Dictionary<Point3, int> plan)
        {
            int preferredY = site.Kind == GeologyKind.CloudfallPeaks ? site.CloudfallSpringY : site.Base;
            var focus = new Point3(site.X - chunk.Origin.X, preferredY, site.Z - chunk.Origin.Y);
            return MiracleDeposit.Choose(chunk, plan, MiracleDeposit.Yield(site.Kind), Wet(site), focus);
        }

        private static bool Wet(GeologySite site) => !GeologySites.IsVolcano(site.Kind) &&
            site.Kind != GeologyKind.CloudfallPeaks && site.Kind != GeologyKind.KarstBridges;

        private static Dictionary<Point3, int> ToPlan(List<CellEdit> writes)
        {
            var plan = new Dictionary<Point3, int>();
            foreach (CellEdit edit in writes)
                plan[new Point3((edit.Index >> 8) & 15, edit.Index & 255, edit.Index >> 12)] = edit.Value;
            return plan;
        }

        private static void RetainOwned(TerrainChunk chunk, Dictionary<Point3, int> plan)
        {
            var replaced = new List<Point3>();
            foreach (var pair in plan)
            {
                Point3 p = pair.Key;
                if (Terrain.ReplaceLight(chunk.GetCellValueFast(p.X, p.Y, p.Z), 0) != Terrain.ReplaceLight(pair.Value, 0))
                    replaced.Add(p);
            }
            foreach (Point3 p in replaced) plan.Remove(p);
        }

        // Native pass four plants trees after the geology pass. A trunk beside the trail can
        // paint its canopy over the stone path, so clear that growth and restore the paving.
        internal static void Finish(TerrainChunk chunk, ITerrainContentsGenerator generator, int seed, TerrainGenerationMode mode)
        {
            if (chunk.IsLoaded || !GeologySites.Enabled(mode) || !GeologyCube.Registered) return;
            GeologySite site = GeologySites.Choose(generator, seed, chunk.Origin);
            if (site != null) FinishCloudfall(chunk, site);
        }

        private static void FinishCloudfall(TerrainChunk chunk, GeologySite site)
        {
            if (site.Kind != GeologyKind.CloudfallPeaks || !site.Touches(chunk)) return;

            bool changed = false;
            for (int z = 0; z < 16; z++)
            for (int x = 0; x < 16; x++)
            {
                int dx = chunk.Origin.X + x - site.X;
                int dz = chunk.Origin.Y + z - site.Z;
                int u = dz * site.Facing.X - dx * site.Facing.Y;
                int v = dx * site.Facing.X + dz * site.Facing.Y;
                if (!CloudfallProfiles.IsTrail(u, v)) continue;

                GeologyColumn shape = CloudfallProfiles.At(site, dx, dz);
                int surface = shape.Surface;
                if (surface < 5 || surface > 245) continue;
                int cap = Terrain.ExtractContents(shape.Cap);
                if (chunk.GetCellContentsFast(x, surface, z) != cap && chunk.GetCellContentsFast(x, surface - 1, z) != cap)
                    continue;
                if (Vegetation(chunk.GetCellValueFast(x, surface, z)))
                {
                    chunk.SetCellValueFast(x, surface, z, shape.Cap);
                    changed = true;
                }
                for (int y = surface + 1; y <= surface + 7 && y < 250; y++)
                {
                    if (!Vegetation(chunk.GetCellValueFast(x, y, z))) continue;
                    chunk.SetCellValueFast(x, y, z, 0);
                    changed = true;
                }
            }
            if (changed) chunk.ModificationCounter++;
        }

        private static bool Vegetation(int value)
        {
            Block block = BlocksManager.Blocks[Terrain.ExtractContents(value)];
            return block is LeavesBlock || block is LeavesBlock24 || block is WoodBlock ||
                block is CrossBlock || block is FlowerBlock || block is IvyBlock;
        }

        private static bool PlanCloudfallCore(TerrainChunk chunk, GeologySite site, List<CellEdit> writes)
        {
            int cx = site.X & 15, cz = site.Z & 15;
            for (int z = -CloudfallProfiles.CoreRadius; z <= CloudfallProfiles.CoreRadius; z++)
            for (int x = -CloudfallProfiles.CoreRadius; x <= CloudfallProfiles.CoreRadius; x++)
            {
                GeologyColumn shape = CloudfallProfiles.At(site, x, z);
                if (shape.Weight > .02f && !PlanColumn(chunk, cx + x, cz + z, shape, site.Kind, writes)) return false;
            }
            return true;
        }

        private static bool PlanMagmaBasin(TerrainChunk chunk, GeologySite site, List<CellEdit> writes)
        {
            // Preflight the whole pool, its bed and at least one solid neighbor on all sides.
            // If a column is occupied, leave this entire part of the center chunk alone.
            int centerX = site.X & 15, centerZ = site.Z & 15;
            for (int z = centerZ - MagmaBasinRadius; z <= centerZ + MagmaBasinRadius; z++)
            for (int x = centerX - MagmaBasinRadius; x <= centerX + MagmaBasinRadius; x++)
            {
                GeologyColumn profile = GeologyProfiles.At(site, chunk.Origin.X + x, chunk.Origin.Y + z);
                if (!PlanColumn(chunk, x, z, profile, site.Kind, writes)) return false;
            }
            return true;
        }

        private static bool PlanLagoons(TerrainChunk chunk, GeologySite site, List<CellEdit> writes)
        {
            // Each lagoon and its complete rim fit inside a single chunk.
            if (!GeologyProfiles.IsLagoonPatch(site, chunk.Origin.X + 8, chunk.Origin.Y + 8)) return true;
            int radius = GeologyProfiles.LagoonPatchRadius;
            for (int z = 8 - radius; z <= 8 + radius; z++)
            for (int x = 8 - radius; x <= 8 + radius; x++)
            {
                GeologyColumn profile = GeologyProfiles.At(site, chunk.Origin.X + x, chunk.Origin.Y + z);
                if (profile.Weight < 1 || !PlanColumn(chunk, x, z, profile, site.Kind, writes)) return false;
            }
            return true;
        }

        private static bool PlanColumn(TerrainChunk chunk, int x, int z, GeologyColumn shape, GeologyKind kind, List<CellEdit> writes)
        {
            bool volcano = GeologySites.IsVolcano(kind);
            int top = chunk.CalculateTopmostCellHeight(x, z);
            int ground = top;
            bool dry = kind == GeologyKind.DryCanyon || kind == GeologyKind.ColumnarBasalt ||
                kind == GeologyKind.GraniteDomes || kind == GeologyKind.ErodedBadlands || kind == GeologyKind.GlacialCirque ||
                kind == GeologyKind.KarstBridges || kind == GeologyKind.DuneLagoons || kind == GeologyKind.AlpineGlacier ||
                kind == GeologyKind.TableMountain || kind == GeologyKind.FrostSteps || kind == GeologyKind.CloudfallPeaks;
            if ((kind == GeologyKind.BlueHole || kind == GeologyKind.ReefChannels) &&
                Terrain.ExtractContents(chunk.GetCellValueFast(x, top, z)) != WaterBlock.Index)
                return false;
            while (ground > 4)
            {
                int id = Terrain.ExtractContents(chunk.GetCellValueFast(x, ground, z));
                if (dry && (id == WaterBlock.Index || id == MagmaBlock.Index || id == IceBlock.Index)) return false;
                if (id != WaterBlock.Index && id != MagmaBlock.Index && id != IceBlock.Index && id != SnowBlock.Index) break;
                ground--;
            }
            if (ground < 5 || top >= 250) return false;

            int target = shape.RelativeSurface ? ground + shape.Surface : shape.Surface;
            int surface = GeologyProfiles.Mix(ground, target, shape.Weight);
            bool tunnel = shape.CaveFloor != 0;
            if (volcano && shape.Waterline == 0)
            {
                // Keep a continuous rock face when a native spike would exceed a column's edit budget.
                const int rise = MaxHeightRange - SkinDepth - 1;
                surface = Math.Max(top - rise, Math.Min(ground + rise, surface));
            }
            if (tunnel) surface = Math.Max(surface, shape.CaveFloor);
            if (shape.Waterline != 0 && shape.Surface < shape.Waterline && shape.Weight >= .9f && !tunnel)
                surface = Math.Min(surface, shape.Waterline - 1);
            if (shape.Weight < .35f && surface == ground && !tunnel) return true;

            int fluidTop = shape.Waterline;
            int fluidValue = shape.Liquid;
            int sourceLine = shape.SourceLine;
            if (fluidTop == 0 && shape.Weight < .7f && Terrain.ExtractContents(chunk.GetCellValueFast(x, top, z)) == WaterBlock.Index)
            {
                fluidTop = sourceLine = top;
                fluidValue = Terrain.MakeBlockValue(WaterBlock.Index);
            }

            int low = Math.Min(ground, surface) - SkinDepth;
            if (tunnel) low = Math.Min(low, shape.CaveFloor - 2);
            if (shape.Foundation > 0) low = Math.Min(low, shape.Foundation);
            low = Math.Max(5, low);
            int high = Math.Max(top, Math.Max(surface, fluidTop));
            if (high > 248 || high - low >= MaxHeightRange) return false;

            int offset = TerrainChunk.CalculateCellIndex(x, 0, z);
            for (int y = low; y <= high; y++)
            {
                int contents = Terrain.ExtractContents(chunk.GetCellValueFast(offset + y));
                bool nativeClay = (volcano || kind == GeologyKind.CloudfallPeaks) && contents == ClayBlock.Index;
                if (!Natural(contents) && !nativeClay && !(volcano && contents == CoalBlock.Index))
                    return false;
            }

            int nativeCap = chunk.GetCellValueFast(offset + ground);
            int above = 0;
            for (int y = high; y >= low; y--)
            {
                int old = chunk.GetCellValueFast(offset + y);
                int oldContents = Terrain.ExtractContents(old);
                int value;
                bool hollow = tunnel && y > shape.CaveFloor && y <= shape.CaveRoof;
                if (!hollow && y <= surface)
                {
                    if (tunnel && (y == shape.CaveFloor || y == shape.CaveRoof + 1)) value = shape.CaveLining;
                    else if (y < surface - SkinDepth && y < ground && oldContents != 0 &&
                        oldContents != WaterBlock.Index && oldContents != MagmaBlock.Index) value = old;
                    else if (shape.Weight < .35f && y == surface && BlocksManager.Blocks[Terrain.ExtractContents(nativeCap)].IsCollidable) value = nativeCap;
                    else value = shape.MaterialAt(y, surface);
                }
                else if (y <= fluidTop)
                {
                    int contents = Terrain.ExtractContents(fluidValue);
                    bool sameAbove = above == contents || (contents == MineralWaterBlock.Index || contents == WaterBlock.Index) &&
                        (above == MineralWaterBlock.Index || above == WaterBlock.Index);
                    int data = FluidBlock.SetLevel(Terrain.ExtractData(fluidValue), y > sourceLine ? 1 : 0);
                    value = Terrain.MakeBlockValue(contents, 0, FluidBlock.SetIsTop(data, !sameAbove));
                }
                else value = 0;

                if (value != old) writes.Add(new CellEdit(offset + y, value));
                above = Terrain.ExtractContents(value);
            }
            return true;
        }

        private static bool Natural(int contents)
        {
            switch (contents)
            {
                case 0:
                case DirtBlock.Index:
                case GrassBlock.Index:
                case SandBlock.Index:
                case GravelBlock.Index:
                case GraniteBlock.Index:
                case BasaltBlock.Index:
                case SandstoneBlock.Index:
                case LimestoneBlock.Index:
                case WaterBlock.Index:
                case MagmaBlock.Index:
                case SnowBlock.Index:
                case IceBlock.Index:
                case TallGrassBlock.Index:
                case CoalOreBlock.Index:
                case IronOreBlock.Index:
                case CopperOreBlock.Index:
                case DiamondOreBlock.Index:
                case GermaniumOreBlock.Index:
                case SaltpeterOreBlock.Index:
                case SulphurOreBlock.Index: return true;
                default: return false;
            }
        }

        private readonly struct CellEdit
        {
            internal readonly int Index, Value;
            internal CellEdit(int index, int value) { Index = index; Value = value; }
        }
    }
}
