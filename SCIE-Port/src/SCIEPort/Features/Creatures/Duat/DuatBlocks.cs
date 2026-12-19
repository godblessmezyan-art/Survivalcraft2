#pragma warning disable CS1591
using System.Collections.Generic;
using Engine;
using Engine.Graphics;
using Game;

namespace SCIEPort.Features.Creatures
{
    internal static class DuatTextures
    {
        private static Texture2D atlas;
        internal static Texture2D Atlas => atlas ?? (atlas = ContentManager.Get<Texture2D>("Textures/Duat"));
    }

    /// <summary>Scene-only Duat cube: unbreakable, no drops and hidden from the creative inventory.</summary>
    public abstract class DuatCubeBlock : CubeBlock
    {
        public override void Initialize()
        {
            _ = DuatTextures.Atlas;
            base.Initialize();
        }

        public override IEnumerable<int> GetCreativeValues() { yield break; }
        public override bool IsEditable_(int value) => false;
        public override bool IsPlaceable_(int value) => false;
        public override bool IsInteractive(SubsystemTerrain terrain, int value) => false;
        public override int GetFaceTextureSlot(int face, int value) => 0;
        public override int GetEmittedLightAmount(int value) => 0;

        public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry,
            int value, int x, int y, int z) =>
            base.GenerateTerrainVertices(generator, geometry.GetGeometry(DuatTextures.Atlas), value, x, y, z);

        public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size,
            ref Matrix matrix, DrawBlockEnvironmentData environmentData) =>
            BlocksManager.DrawCubeBlock(primitivesRenderer, value, new Vector3(size), ref matrix, color, color,
                environmentData, DuatTextures.Atlas);

        public override void GetDropValues(SubsystemTerrain terrain, int oldValue, int newValue, int toolLevel,
            List<BlockDropValue> drops, out bool debris) => debris = false;
    }

    public sealed class DuatStoneBlock : DuatCubeBlock
    {
        public const int Index = 827;
        public override void Initialize() { DefaultEmittedLightAmount = 4; base.Initialize(); }
        public override int GetFaceTextureSlot(int face, int value) => Terrain.ExtractData(value) % 4;
        public override int GetEmittedLightAmount(int value) => Terrain.ExtractData(value) % 4 == 3 ? 4 : 0;
    }

    public sealed class DuatBrickBlock : DuatCubeBlock
    {
        public const int Index = 828;
        public override int GetFaceTextureSlot(int face, int value) => 4 + Terrain.ExtractData(value) % 3;
    }

    public sealed class DuatLightBlock : DuatCubeBlock
    {
        public const int Index = 829;
        private static readonly int[] Emission = { 11, 15, 8, 10 };
        public override void Initialize() { DefaultEmittedLightAmount = 15; base.Initialize(); }
        public override int GetFaceTextureSlot(int face, int value) => 7 + Terrain.ExtractData(value) % 4;
        public override int GetEmittedLightAmount(int value) => Emission[Terrain.ExtractData(value) % 4];
    }

    /// <summary>Non-solid translucent night-river surface (no flow, no drowning, no collision).</summary>
    public sealed class DuatRiverBlock : Block
    {
        public const int Index = 830;
        public override void Initialize()
        {
            _ = DuatTextures.Atlas;
            base.Initialize();
        }
        public override IEnumerable<int> GetCreativeValues() { yield break; }
        public override bool IsEditable_(int value) => false;
        public override bool IsPlaceable_(int value) => false;
        public override bool IsCollidable_(int value) => false;
        public override bool IsFluidBlocker_(int value) => false;
        public override bool IsInteractive(SubsystemTerrain terrain, int value) => false;
        public override bool IsFaceTransparent(SubsystemTerrain terrain, int face, int value) => true;
        public override int GetFaceTextureSlot(int face, int value) => 11 + Terrain.ExtractData(value) % 3;
        public override int GetEmittedLightAmount(int value) => 0;
        public override int GetShadowStrength(int value) => 0;

        public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry,
            int value, int x, int y, int z)
        {
            TerrainGeometry target = geometry.GetGeometry(DuatTextures.Atlas);
            generator.GenerateCubeVertices(this, value, x, y, z, Color.White, target.TransparentSubsetsByFace);
        }

        public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size,
            ref Matrix matrix, DrawBlockEnvironmentData environmentData) =>
            BlocksManager.DrawCubeBlock(primitivesRenderer, value, new Vector3(size), ref matrix, color, color,
                environmentData, DuatTextures.Atlas);

        public override void GetDropValues(SubsystemTerrain terrain, int oldValue, int newValue, int toolLevel,
            List<BlockDropValue> drops, out bool debris) => debris = false;
    }

    /// <summary>Crossed soul reeds: glowing, walk-through and does not stop projectiles.</summary>
    public sealed class DuatReedBlock : CrossBlock
    {
        public const int Index = 831;
        public override void Initialize() { DefaultEmittedLightAmount = 5; _ = DuatTextures.Atlas; base.Initialize(); }
        public override IEnumerable<int> GetCreativeValues() { yield break; }
        public override bool IsEditable_(int value) => false;
        public override bool IsPlaceable_(int value) => false;
        public override bool IsCollidable_(int value) => false;
        public override bool IsFluidBlocker_(int value) => false;
        public override bool IsInteractive(SubsystemTerrain terrain, int value) => false;
        public override int GetFaceTextureSlot(int face, int value) => 14 + (Terrain.ExtractData(value) & 1);
        public override int GetEmittedLightAmount(int value) => (Terrain.ExtractData(value) & 1) == 0 ? 3 : 5;
        public override int GetShadowStrength(int value) => 2 + (Terrain.ExtractData(value) & 1);

        public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry,
            int value, int x, int y, int z) =>
            generator.GenerateCrossfaceVertices(this, value, x, y, z, Color.White, GetFaceTextureSlot(0, value),
                geometry.GetGeometry(DuatTextures.Atlas).SubsetAlphaTest);

        public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size,
            ref Matrix matrix, DrawBlockEnvironmentData environmentData) =>
            BlocksManager.DrawFlatOrImageExtrusionBlock(primitivesRenderer, value, size, ref matrix,
                DuatTextures.Atlas, color, false, environmentData);

        public override void GetDropValues(SubsystemTerrain terrain, int oldValue, int newValue, int toolLevel,
            List<BlockDropValue> drops, out bool debris) => debris = false;
    }

    /// <summary>Heart-weighing core (idle / weighing / done). DATA drives the stage glow.</summary>
    public sealed class DuatAltarBlock : DuatCubeBlock
    {
        public const int Index = 832;
        public const int Idle = 0, Weighing = 1, Done = 2;
        public static int Value(int data) => Terrain.MakeBlockValue(Index, 0, data & 15);
        public static int Data(int value) => Terrain.ExtractData(value);
        public override void Initialize() { DefaultEmittedLightAmount = 14; base.Initialize(); }
        public override int GetFaceTextureSlot(int face, int value) => 16 + Terrain.ExtractData(value) % 3;
        public override int GetEmittedLightAmount(int value)
        {
            int data = Terrain.ExtractData(value) % 3;
            return data == Idle ? 5 : data == Weighing ? 8 : 14;
        }
    }

    public sealed class DuatGateGlyphBlock : DuatCubeBlock
    {
        public const int Index = 833;
        public override void Initialize() { DefaultEmittedLightAmount = 3; base.Initialize(); }
        public override int GetFaceTextureSlot(int face, int value) => 19 + Terrain.ExtractData(value) % 12;
        public override int GetEmittedLightAmount(int value) => 3;
    }

    /// <summary>Giant Maat scale pieces (base/pillar/beam/chain/pans/heart/feather/fulcrum).</summary>
    public sealed class DuatScaleBlock : DuatCubeBlock
    {
        public const int Index = 834;
        public const int Base = 0, Pillar = 1, Beam = 2, Chain = 3, HeartPan = 4,
            FeatherPan = 5, Heart = 6, Feather = 7, Fulcrum = 8;
        public override void Initialize() { DefaultEmittedLightAmount = 13; base.Initialize(); }
        public override int GetFaceTextureSlot(int face, int value) => 31 + Terrain.ExtractData(value) % 9;
        public override int GetEmittedLightAmount(int value)
        {
            int data = Terrain.ExtractData(value) % 9;
            return data == Heart ? 12 : data == Feather ? 10 : data == Fulcrum ? 13 : 0;
        }
    }
}
