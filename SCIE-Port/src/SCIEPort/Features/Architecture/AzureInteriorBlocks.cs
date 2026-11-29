using System.Collections.Generic;
using Engine;
using Game;
using SCIEPort.Features.Home;

namespace SCIEPort.Features.Architecture
{
    /// <summary>Entity-backed palace cabinets. The selected form determines whether a companion cell is required.</summary>
    public sealed class AzureStorageBlock : ArchitectureBlock
    {
        /// <summary>Content index.</summary>
        public const int Index = AzureArchitecture.Storage;
        private static readonly BoundingBox[][] NightstandTargets = CreateNightstandTargets();

        private static BoundingBox[][] CreateNightstandTargets()
        {
            var shapes = new BoundingBox[4][];
            Point3 origin = Point3.Zero;
            for (int r = 0; r < shapes.Length; r++)
            {
                Vector3 cabinetMin = HomeSeatRules.Transform(origin, r, new Vector3(.07f,.06f,.08f));
                Vector3 cabinetMax = HomeSeatRules.Transform(origin, r, new Vector3(.93f,.634f,.92f));
                Vector3 lampMin = HomeSeatRules.Transform(origin, r, new Vector3(.35f,.634f,.13f));
                Vector3 lampMax = HomeSeatRules.Transform(origin, r, new Vector3(.65f,.947f,.425f));
                shapes[r] = new[] { new BoundingBox(Vector3.Min(cabinetMin,cabinetMax),Vector3.Max(cabinetMin,cabinetMax)),
                    new BoundingBox(Vector3.Min(lampMin,lampMax),Vector3.Max(lampMin,lampMax)) };
            }
            return shapes;
        }

        /// <inheritdoc/>
        public override BoundingBox[] GetCustomInteractionBoxes(SubsystemTerrain terrain, int value)
        {
            int data = Terrain.ExtractData(value);
            return AzureArchitecture.IsNightstand(Index, data) ? NightstandTargets[data & 3] : base.GetCustomInteractionBoxes(terrain, value);
        }

        /// <inheritdoc/>
        public override BlockPlacementData GetPlacementValue(SubsystemTerrain terrain, ComponentMiner miner, int value, TerrainRaycastResult hit)
        {
            BlockPlacementData result = base.GetPlacementValue(terrain, miner, value, hit);
            Point3 target = hit.CellFace.Point + CellFace.FaceToPoint3(hit.CellFace.Face);
            if (target.Y <= 0 || target.Y >= 255 || terrain.Project.FindSubsystem<SubsystemHomeFurniture>(false)?.MayPlace != true)
                result.Value = 0;
            if (result.Value != 0 && AzureArchitecture.IsWardrobe(Index, Terrain.ExtractData(result.Value)) &&
                (target.Y >= 254 || terrain.Terrain.GetCellContents(target.X, target.Y + 1, target.Z) != 0)) result.Value = 0;
            return result;
        }
    }

    /// <summary>Owned wardrobe upper cell, emitted by the host with no independent item.</summary>
    public sealed class AzureWardrobeUpperBlock : ArchitectureBlock
    {
        /// <summary>Content index.</summary>
        public const int Index = AzureArchitecture.WardrobeUpper;
        /// <inheritdoc/>
        public override IEnumerable<int> GetCreativeValues() { yield break; }
        /// <inheritdoc/>
        public override BlockPlacementData GetPlacementValue(SubsystemTerrain terrain, ComponentMiner miner, int value, TerrainRaycastResult hit)
            => new BlockPlacementData { CellFace = hit.CellFace, Value = 0 };
        /// <inheritdoc/>
        public override void GetDropValues(SubsystemTerrain terrain, int oldValue, int newValue, int toolLevel, List<BlockDropValue> drops, out bool debris)
            => debris = false;
    }

    /// <summary>Native furnace inventory and recipes behind the palace stove geometry.</summary>
    public sealed class AzureStoveBlock : ArchitectureBlock
    {
        /// <summary>Content index.</summary>
        public const int Index = AzureArchitecture.Stove;
        /// <inheritdoc/>
        public override float GetHeat(int value) => (Terrain.ExtractData(value) & ArchitectureRules.LightOff) != 0 ? 1f : 0f;

        /// <inheritdoc/>
        public override BlockPlacementData GetPlacementValue(SubsystemTerrain terrain, ComponentMiner miner, int value, TerrainRaycastResult hit)
        {
            BlockPlacementData result = base.GetPlacementValue(terrain, miner, value, hit);
            Point3 target = hit.CellFace.Point + CellFace.FaceToPoint3(hit.CellFace.Face);
            if (target.Y <= 0 || target.Y >= 255 || terrain.Project.FindSubsystem<SubsystemHomeFurniture>(false)?.MayPlace != true)
                result.Value = 0;
            return result;
        }
    }

    /// <summary>One-cell wall control linked to a fixed six-light chandelier pattern.</summary>
    public sealed class AzureLightingControllerBlock : ArchitectureBlock
    {
        /// <summary>Content index.</summary>
        public const int Index = AzureArchitecture.Controller;

        /// <inheritdoc/>
        public override BlockPlacementData GetPlacementValue(SubsystemTerrain terrain, ComponentMiner miner, int value, TerrainRaycastResult hit)
        {
            Point3 normal = CellFace.FaceToPoint3(hit.CellFace.Face);
            if (normal.Y != 0) return new BlockPlacementData { CellFace = hit.CellFace };
            BlockPlacementData result = base.GetPlacementValue(terrain, miner, value, hit);
            if (result.Value != 0)
            {
                int r = normal.Z < 0 ? 0 : normal.X < 0 ? 1 : normal.Z > 0 ? 2 : 3;
                result.Value = Terrain.MakeBlockValue(Index, 0, r);
            }
            return result;
        }
    }
}
