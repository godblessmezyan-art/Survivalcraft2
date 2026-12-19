#pragma warning disable CS1591
using System.Collections.Generic;
using Engine;
using Engine.Graphics;
using Game;
using Game.NetWork;
using TemplatesDatabase;

namespace SCIEPort.Features.Creatures
{
    public sealed class LargeWildlifeSpawnBlock : Block
    {
        public const int Index = 891;
        // DATA is persistent. Append variants without changing the order of existing items.
        internal static readonly int[] Species = { WildlifeRules.MossbackTurtle, WildlifeRules.CloudwingRay, WildlifeRules.Yeti, WildlifeRules.Anubis };
        private static readonly string[] Labels = { "苔背巨龟生成器", "云翼巨鳐生成器", "雪怪生成器", "阿努比斯生成器" };
        private readonly BlockMesh[] meshes = new BlockMesh[Species.Length];
        private Texture2D texture, yetiTexture, anubisTexture;

        public override void Initialize()
        {
            meshes[0] = CreateIcon("MossbackTurtle", .25f, -.72f);
            meshes[1] = CreateIcon("CloudwingRay", .145f, -.46f);
            meshes[2] = CreateIcon("Yeti", .32f, -1.32f);
            meshes[3] = CreateIcon("Anubis", .31f, -1.49f);
            anubisTexture = ContentManager.Get<Texture2D>("Textures/Anubis");
            texture = ContentManager.Get<Texture2D>("Textures/LargeWildlife");
            yetiTexture = ContentManager.Get<Texture2D>("Textures/Yeti");
            base.Initialize();
        }

        internal static BlockMesh CreateIcon(string modelName, float scale, float y)
        {
            var icon = new BlockMesh();
            Model model = ContentManager.Get<Model>("Models/" + modelName);
            foreach (ModelMesh mesh in model.Meshes)
            {
                Matrix transform = BlockMesh.GetBoneAbsoluteTransform(mesh.ParentBone)
                    * Matrix.CreateTranslation(0f, y, 0f) * Matrix.CreateScale(scale);
                foreach (ModelMeshPart part in mesh.MeshParts)
                    icon.AppendModelMeshPart(part, transform, false, false, false, false, Color.White);
            }
            return icon;
        }

        public override string GetDisplayName(SubsystemTerrain terrain, int value)
        {
            int kind = Terrain.ExtractData(value);
            return Labels[kind < Labels.Length ? kind : 0];
        }

        public override IEnumerable<int> GetCreativeValues()
        {
            for (int kind = 0; kind < Species.Length; kind++)
                yield return Terrain.MakeBlockValue(Index, 0, kind);
        }

        public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry,
            int value, int x, int y, int z) { }

        public override void DrawBlock(PrimitivesRenderer3D renderer, int value, Color color, float size,
            ref Matrix matrix, DrawBlockEnvironmentData environment)
        {
            int kind = Terrain.ExtractData(value);
            if (kind >= meshes.Length) return;
            BlocksManager.DrawMeshBlock(renderer, meshes[kind], kind == 3 ? anubisTexture : kind == 2 ? yetiTexture : texture,
                color, size, ref matrix, environment);
        }
    }

    public sealed class SubsystemLargeWildlifeSpawnBehavior : SubsystemBlockBehavior
    {
        private SubsystemCreatureSpawn spawn;
        public override int[] HandledBlocks => new[] { LargeWildlifeSpawnBlock.Index };

        public override void Load(ValuesDictionary values)
        {
            base.Load(values);
            spawn = Project.FindSubsystem<SubsystemCreatureSpawn>(true);
        }

        public override bool OnUse(Ray3 ray, ComponentMiner miner)
        {
            int value = miner.ActiveBlockValue;
            if (Terrain.ExtractContents(value) != LargeWildlifeSpawnBlock.Index) return false;
            if (CommonLib.WorkType == WorkType.Client) return true;
            int kind = Terrain.ExtractData(value);
            if (kind >= LargeWildlifeSpawnBlock.Species.Length) return true;
            int species = LargeWildlifeSpawnBlock.Species[kind];
            TerrainRaycastResult? hit = miner.Raycast<TerrainRaycastResult>(ray, RaycastMode.Digging);
            if (!hit.HasValue || hit.Value.CellFace.Face != 4) return true;
            Point3 p = hit.Value.CellFace.Point;
            p.Y++;
            Terrain terrain = spawn.m_subsystemTerrain.Terrain;
            bool flying = species == WildlifeRules.CloudwingRay;
            bool yeti = species == WildlifeRules.Yeti;
            if (yeti && terrain.GetCellContents(p.X, p.Y - 1, p.Z) == SnowBlock.Index) p.Y--;
            bool anubis = species == WildlifeRules.Anubis;
            Vector3 destination = yeti || anubis ? YetiHabitat.Position(p) : LargeWildlifeHabitat.SpawnPosition(p, flying);
            if (anubis)
            {
                if (!AnubisHabitat.HasRoom(terrain, p)) return true;
            }
            else if (yeti)
            {
                if (!YetiHabitat.HasRoom(terrain, p)) return true;
            }
            else if (flying)
            {
                if (destination.Y >= 238 || !LargeWildlifeHabitat.TryFlightFloor(terrain, destination, out float floor)
                    || floor + 4f > destination.Y) return true;
            }
            else if (!LargeWildlifeHabitat.TurtleFooting(terrain, destination, false, out int floor)
                || floor > p.Y) return true;

            foreach (ComponentCreature existing in spawn.Creatures)
                if (existing.ComponentHealth.Health > 0f && (existing.ComponentBody.Position - destination).LengthSquared() < 2f)
                    return true;
            string template = WildlifeRules.Names[species];
            if (spawn.SpawnCreature(template, destination, true) != null) miner.RemoveActiveTool(1);
            return true;
        }
    }
}
