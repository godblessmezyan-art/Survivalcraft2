#pragma warning disable CS1591
using Engine;
using Engine.Graphics;
using Game;

namespace SCIEPort.Features.Creatures
{
    internal static class AnubisHabitat
    {
        internal static bool Suitable(Terrain terrain, Point3 point)
        {
            int x = point.X, z = point.Z;
            return point.Y <= 126 && terrain.GetTemperature(x, z) >= 10 && terrain.GetHumidity(x, z) <= 4 &&
                terrain.GetTopHeight(x, z) == point.Y - 1 && terrain.GetCellContents(x, point.Y - 1, z) == SandBlock.Index &&
                HasRoom(terrain, point);
        }

        internal static bool HasRoom(Terrain terrain, Point3 p)
        {
            if (!YetiHabitat.HasRoom(terrain, p)) return false;
            // Ears clear the third cell by a few centimetres at the spawn offset.
            for (int x = p.X - 1; x <= p.X + 1; x++)
            for (int z = p.Z - 1; z <= p.Z + 1; z++)
                if (terrain.GetCellContents(x, p.Y, z) != 0 || terrain.GetCellContents(x, p.Y + 3, z) != 0)
                    return false;
            return true;
        }
    }

    public sealed class AnubisHeartBlock : Block
    {
        public const int Index = 861;
        private BlockMesh mesh;
        private Texture2D texture;

        public override void Initialize()
        {
            mesh = LargeWildlifeSpawnBlock.CreateIcon("AnubisHeart", 1.02f, .04f);
            texture = ContentManager.Get<Texture2D>("Textures/Anubis");
            base.Initialize();
        }

        public override void DrawBlock(PrimitivesRenderer3D renderer, int value, Color color, float size,
            ref Matrix matrix, DrawBlockEnvironmentData environment)
            => BlocksManager.DrawMeshBlock(renderer, mesh, texture, color, size, ref matrix, environment);

        public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry,
            int value, int x, int y, int z) { }
    }

    public sealed class ComponentAnubisModel : ComponentIdleHumanModel
    {
        internal float Casting;
        protected override bool LocalZUp => true;
        protected override bool FreeHands => Casting == 0f;

        protected override void Pose()
        {
            float stare = idle.Pulse(0, .25f, 1.3f, .52f);
            IdleMotion.Offset(this, m_headBone.Index, Matrix.CreateRotationY(-.24f * stare));
            IdleMotion.Offset(this, m_hand1Bone.Index, Matrix.CreateRotationX(.53f * idle.Pulse(.3f, .7f, .29f, .35f)));
        }

        public override void Animate()
        {
            base.Animate();
            if (Casting <= 0f || DeathPhase > 0f || m_componentCreature.ComponentHealth.Health <= 0f) return;
            IdleMotion.Offset(this, m_hand1Bone.Index, Matrix.CreateRotationX(Casting * 1.51f));
            IdleMotion.Offset(this, m_hand2Bone.Index, Matrix.CreateRotationY(-Casting * .65f));
        }
    }
}
