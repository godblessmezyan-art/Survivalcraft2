#pragma warning disable CS1591
using Engine;
using Engine.Graphics;
using Game;
using Game.NetWork;
using GameEntitySystem;
using TemplatesDatabase;

namespace SCIEPort.Features.Creatures
{
    public class RoyalGuardSpawnBlock : Block
    {
        public const int Index = 864;
        private readonly BlockMesh mesh = new BlockMesh();
        private Texture2D texture;
        protected virtual string AssetName => "RoyalGuard";

        public override void Initialize()
        {
            Model model = ContentManager.Get<Model>("Models/" + AssetName);
            foreach (ModelMesh partMesh in model.Meshes)
            {
                Matrix transform = BlockMesh.GetBoneAbsoluteTransform(partMesh.ParentBone)
                    * Matrix.CreateTranslation(0f, -1.14f, 0f) * Matrix.CreateScale(.40f);
                foreach (ModelMeshPart part in partMesh.MeshParts)
                    mesh.AppendModelMeshPart(part, transform, false, false, false, false, Color.White);
            }
            texture = ContentManager.Get<Texture2D>("Textures/" + AssetName);
            base.Initialize();
        }

        public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry,
            int value, int x, int y, int z) { }

        public override void DrawBlock(PrimitivesRenderer3D renderer, int value, Color color, float size,
            ref Matrix matrix, DrawBlockEnvironmentData environment)
            => BlocksManager.DrawMeshBlock(renderer, mesh, texture, color, size, ref matrix, environment);
    }

    public sealed class CastleGuardSpawnBlock : RoyalGuardSpawnBlock
    {
        public new const int Index = 863;
        protected override string AssetName => "CastleGuard";
    }

    public sealed class RoyalArcherSpawnBlock : RoyalGuardSpawnBlock
    {
        public new const int Index = 862;
        protected override string AssetName => "RoyalArcher";
    }

    public sealed class SubsystemRoyalGuardSpawnBehavior : SubsystemBlockBehavior
    {
        internal const string TemplateName = "SCIEPortRoyalGuard";
        internal const string CastleTemplateName = "SCIEPortCastleGuard";
        internal const string ArcherTemplateName = "SCIEPortRoyalArcher";
        public override int[] HandledBlocks => new[]
            { RoyalGuardSpawnBlock.Index, CastleGuardSpawnBlock.Index, RoyalArcherSpawnBlock.Index };
        private SubsystemTerrain terrain;
        private SubsystemBodies bodies;

        public override void Load(ValuesDictionary values)
        {
            base.Load(values);
            terrain = Project.FindSubsystem<SubsystemTerrain>(true);
            bodies = Project.FindSubsystem<SubsystemBodies>(true);
        }

        public override bool OnUse(Ray3 ray, ComponentMiner miner)
        {
            int value = miner.ActiveBlockValue;
            int contents = Terrain.ExtractContents(value);
            bool castleGuard = contents == CastleGuardSpawnBlock.Index;
            bool archer = contents == RoyalArcherSpawnBlock.Index;
            if (!castleGuard && !archer && contents != RoyalGuardSpawnBlock.Index) return false;
            if (CommonLib.WorkType == WorkType.Client || Terrain.ExtractData(value) != 0) return true;
            TerrainRaycastResult? hit = miner.Raycast<TerrainRaycastResult>(ray, RaycastMode.Digging);
            if (!hit.HasValue || hit.Value.CellFace.Face != 4) return true;
            Point3 cell = hit.Value.CellFace.Point;
            if (cell.Y > 252 || !BlocksManager.Blocks[Terrain.ExtractContents(hit.Value.Value)].IsCollidable_(hit.Value.Value))
                return true;
            for (int y = 1; y <= 3; y++)
                if (terrain.Terrain.GetCellContents(cell.X, cell.Y + y, cell.Z) != 0) return true;

            Vector3 floor = new Vector3(cell.X + .5f, cell.Y, cell.Z + .5f);
            TerrainRaycastResult? support = terrain.Raycast(floor + Vector3.UnitY * 1.05f, floor, false, true,
                (block, _) => BlocksManager.Blocks[Terrain.ExtractContents(block)].IsCollidable_(block));
            if (!support.HasValue || support.Value.CellFace.Point != cell) return true;
            Vector3 position = support.Value.HitPoint(.015f);
            Vector3 offset = miner.ComponentCreature.ComponentBody.Position - position;
            float yaw = MathUtils.Atan2(-offset.X, -offset.Z);
            DynamicArray<ComponentBody> nearby = new DynamicArray<ComponentBody>();
            bodies.FindBodiesAroundPoint(position.XZ, 1.5f, nearby);
            BoundingBox space = new BoundingBox(position + new Vector3(-.47f, 0f, -.33f),
                position + new Vector3(.47f, 2.29f, .33f));
            foreach (ComponentBody body in nearby)
                if (space.Intersection(body.BoundingBox)) return true;

            string template = archer ? ArcherTemplateName : castleGuard ? CastleTemplateName : TemplateName;
            Entity entity = DatabaseManager.CreateEntity(Project, template, true);
            if (castleGuard && miner.ComponentCreature is ComponentPlayer player)
                entity.FindComponent<ComponentCastleGuard>(true).AssignCreator(player.PlayerGuid);
            ComponentBody guard = entity.FindComponent<ComponentBody>(true);
            guard.Position = position;
            guard.Rotation = Quaternion.CreateFromAxisAngle(Vector3.UnitY, yaw);
            entity.FindComponent<ComponentCreature>(true).ConstantSpawn = true;
            Project.AddEntity(entity);
            miner.RemoveActiveTool(1);
            return true;
        }
    }
}
