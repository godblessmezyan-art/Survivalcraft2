#pragma warning disable CS1591
using System.Collections.Generic;
using Engine;
using Engine.Graphics;
using Game;
using Game.NetWork;
using SCIEPort.Features.Inventory;

namespace SCIEPort.Features.Scenery
{
    internal static class IslandAtlas
    {
        private static Texture2D atlas;
        internal static Texture2D Texture => atlas ?? (atlas = BlockTextureAtlas.Load("Textures/SkyIsland"));
    }

    public abstract class IslandRock : SceneryCubeBlock
    {
        protected override Texture2D Texture => IslandAtlas.Texture;
        protected override void LoadTexture() { _ = Texture; }
        public override IEnumerable<int> GetCreativeValues() { yield return Terrain.MakeBlockValue(BlockIndex); }
    }

    public sealed class CloudTurfBlock : IslandRock
    {
        public const int Index = 835;
        protected override int Textures(int face, int data) => face == 4 ? 0 : face == 5 ? 2 : 1;
    }

    public sealed class WindRockBlock : IslandRock
    {
        public const int Index = 836;
        protected override int Textures(int face, int data) => 3;
    }

    public sealed class SkyOreBlock : IslandRock
    {
        public const int Index = 837;
        protected override int Textures(int face, int data) => 4;
    }

    public abstract class IslandPlant : CrossBlock
    {
        public override void Initialize() { _ = IslandAtlas.Texture; base.Initialize(); }
        public override IEnumerable<int> GetCreativeValues() { yield return Terrain.MakeBlockValue(BlockIndex); }
        public override int GetFaceTextureSlot(int face, int value) => 5 + BlockIndex - WindBellBlock.Index;
        public override BlockPlacementData GetPlacementValue(SubsystemTerrain world, ComponentMiner miner, int value, TerrainRaycastResult hit)
        {
            var cell = hit.CellFace;
            if (cell.Face != 4 || cell.Y < 1 || cell.Y > 253 ||
                !Supported(BlockIndex,world.Terrain.GetCellContents(cell.X,cell.Y,cell.Z))) return default;
            return new BlockPlacementData { CellFace = cell, Value = Terrain.MakeBlockValue(BlockIndex) };
        }

        internal static bool Supported(int plant, int ground)
            => ground == CloudTurfBlock.Index || ground == DirtBlock.Index || ground == GrassBlock.Index ||
                (plant == StarCapBlock.Index && (ground == WindRockBlock.Index || ground == SkyOreBlock.Index ||
                    ground == SceneryCloudstoneBlock.Index));

        public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry,
            int value, int x, int y, int z) =>
            generator.GenerateCrossfaceVertices(this, value, x, y, z, Color.White, GetFaceTextureSlot(0, value),
                geometry.GetGeometry(IslandAtlas.Texture).SubsetAlphaTest);

        public override void DrawBlock(PrimitivesRenderer3D renderer, int value, Color color, float size,
            ref Matrix matrix, DrawBlockEnvironmentData environment) =>
            BlocksManager.DrawFlatBlock(renderer, value, size, ref matrix, IslandAtlas.Texture, color, false, environment);

        public override void GetDropValues(SubsystemTerrain terrain, int oldValue, int newValue, int toolLevel,
            List<BlockDropValue> drops, out bool debris)
        {
            drops.Add(new BlockDropValue { Value = Terrain.MakeBlockValue(BlockIndex), Count = 1 });
            debris = false;
        }
    }

    public sealed class SubsystemIslandPlants : SubsystemBlockBehavior
    {
        public override int[] HandledBlocks => new[] { WindBellBlock.Index, WingFernBlock.Index, StarCapBlock.Index };

        public override void OnNeighborBlockChanged(int x, int y, int z, int nx, int ny, int nz)
        {
            if (CommonLib.WorkType == WorkType.Client || y < 2 || y > 254 || ny != y-1) return;
            var map = SubsystemTerrain.Terrain;
            int id = map.GetCellContents(x,y,z);
            if (id >= WindBellBlock.Index && id <= StarCapBlock.Index && !IslandPlant.Supported(id,map.GetCellContents(x,y-1,z)))
                SubsystemTerrain.DestroyCell(0,x,y,z,0,false,true,null);
        }
    }

    public sealed class WindBellBlock : IslandPlant { public const int Index = 838; }
    public sealed class WingFernBlock : IslandPlant { public const int Index = 839; }
    public sealed class StarCapBlock : IslandPlant { public const int Index = 840; }
}
