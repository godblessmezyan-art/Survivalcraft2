#pragma warning disable CS1591

using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;
using Game;
using SCIEPort.Features.Apple;
using SCIEPort.Features.Geology;
using SCIEPort.Features.Inventory;
using SCIEPort.Features.KellyPlants;

namespace SCIEPort.Features.Chef
{
    public abstract class ChefItemBlock : FlatBlock
    {
        internal static Texture2D Atlas { get; private set; }

        internal static void InitializeAtlas()
        {
            if (Atlas == null) Atlas = BlockTextureAtlas.Load("Textures/ChefItems");
        }

        public override void Initialize()
        {
            InitializeAtlas();
            base.Initialize();
        }

        public override void DrawBlock(PrimitivesRenderer3D renderer, int value, Color color, float size,
            ref Matrix matrix, DrawBlockEnvironmentData environment)
            => BlocksManager.DrawFlatBlock(renderer, value, size, ref matrix, Atlas, color, false, environment);

        public override BlockPlacementData GetPlacementValue(SubsystemTerrain terrain, ComponentMiner miner,
            int value, TerrainRaycastResult hit) => default;
    }

    public sealed class ChefContractBlock : ChefItemBlock
    {
        public const int Index = 820;

        public override IEnumerable<CraftingRecipe> GetProceduralCraftingRecipes()
        {
            string diamond = BlocksManager.Blocks[DiamondChunkBlock.Index].CraftingId;
            yield return new CraftingRecipe
            {
                ResultValue = Terrain.MakeBlockValue(Index),
                ResultCount = 1,
                Ingredients = new[] {
                    diamond, BlocksManager.Blocks[ShellLimestoneBlock.Index].CraftingId, diamond,
                    BlocksManager.Blocks[BandedGlacierIceBlock.Index].CraftingId, diamond,
                    BlocksManager.Blocks[LayeredKarstBlock.Index].CraftingId,
                    diamond, BlocksManager.Blocks[MiracleBlock.Index].CraftingId, diamond
                },
                Description = "厨师聘书"
            };
        }
    }

    public sealed class MiracleBlock : CubeBlock
    {
        public const int Index = 821;
        public override void Initialize()
        {
            ChefItemBlock.InitializeAtlas();
            base.Initialize();
        }


        public override IEnumerable<int> GetCreativeValues() => Array.Empty<int>();

        public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry,
            int value, int x, int y, int z) => base.GenerateTerrainVertices(generator, geometry.GetGeometry(ChefItemBlock.Atlas), value, x, y, z);

        public override void DrawBlock(PrimitivesRenderer3D renderer, int value, Color color, float size,
            ref Matrix matrix, DrawBlockEnvironmentData environment)
            => BlocksManager.DrawCubeBlock(renderer, value, new Vector3(size), ref matrix, color, color, environment, ChefItemBlock.Atlas);
    }

    public abstract class ChefMealBlock : ChefItemBlock
    {
        protected abstract int FirstIngredient { get; }
        protected abstract int SecondIngredient { get; }
        protected abstract float Nutrition { get; }

        public override float GetNutritionalValue(int value) => Nutrition;
        public override int GetRotPeriod(int value) => 0;

        public override IEnumerable<CraftingRecipe> GetProceduralCraftingRecipes()
        {
            var ingredients = new string[9];
            ingredients[0] = BlocksManager.Blocks[FirstIngredient].CraftingId;
            ingredients[1] = BlocksManager.Blocks[SecondIngredient].CraftingId;
            yield return new CraftingRecipe
            {
                ResultValue = Terrain.MakeBlockValue(BlockIndex),
                ResultCount = 1,
                RequiredHeatLevel = 1f,
                Ingredients = ingredients,
                Description = DefaultDisplayName
            };
        }
    }

    public sealed class MushroomChickenBlock : ChefMealBlock
    {
        public const int Index = 822;
        protected override int FirstIngredient => RawBirdBlock.Index;
        protected override int SecondIngredient => WildMushroomBlock.Index;
        protected override float Nutrition => .35f;
    }

    public sealed class SaltFishBlock : ChefMealBlock
    {
        public const int Index = 823;
        protected override int FirstIngredient => RawFishBlock.Index;
        protected override int SecondIngredient => SaltCrystalItemBlock.Index;
        protected override float Nutrition => .23f;
    }

    public sealed class ApplePieBlock : ChefMealBlock
    {
        public const int Index = 824;
        protected override int FirstIngredient => AppleBlock.Index;
        protected override int SecondIngredient => DoughBlock.Index;
        protected override float Nutrition => .28f;
    }
}
