#pragma warning disable CS1591
using System.Collections.Generic;
using Engine;
using Engine.Graphics;
using Game;
using SCIEPort.Features.Home;

namespace SCIEPort.Features.Santa
{
    public sealed class ChristmasPresentBlock : ChristmasBlock { public const int Index = 842; }
    public sealed class ChristmasStockingBlock : ChristmasBlock { public const int Index = 843; }
    public sealed class CandyCaneBlock : ChristmasBlock { public const int Index = 844; }

    public abstract class ChristmasBlock : Block
    {
        private BlockMesh icon;
        private BlockMesh[] meshes;
        private BoundingBox[][] boxes;
        private Texture2D texture;

        public override void Initialize()
        {
            bool sock = BlockIndex == ChristmasStockingBlock.Index;
            string name = sock ? "ChristmasStocking" : BlockIndex == CandyCaneBlock.Index ? "CandyCane" : "ChristmasPresent";
            texture = ContentManager.Get<Texture2D>("Textures/Christmas");
            meshes = new BlockMesh[sock ? 8 : 1];
            boxes = new BoundingBox[meshes.Length][];
            for (int state = 0; state < (sock ? 2 : 1); state++)
            {
                Model model = ContentManager.Get<Model>("Models/" + name + (state == 1 ? "Full" : ""));
                for (int rotation = 0; rotation < (sock ? 4 : 1); rotation++)
                {
                    int i = 4 * state + rotation;
                    Matrix transform = Matrix.CreateRotationY(rotation * MathUtils.PI / 2f)
                        * Matrix.CreateTranslation(.5f, 0f, .5f);
                    meshes[i] = BuildMesh(model, transform);
                    boxes[i] = new[] { meshes[i].CalculateBoundingBox() };
                    if (i == 0)
                    {
                        BoundingBox b = boxes[0][0];
                        icon = BuildMesh(model, transform * Matrix.CreateTranslation(-.5f * (b.Min + b.Max)));
                    }
                    meshes[i].GenerateSidesData();
                }
            }
            base.Initialize();
        }

        private static BlockMesh BuildMesh(Model model, Matrix transform)
        {
            var result = new BlockMesh();
            foreach (ModelMesh mesh in model.Meshes)
            {
                Matrix bind = BlockMesh.GetBoneAbsoluteTransform(mesh.ParentBone) * transform;
                foreach (ModelMeshPart part in mesh.MeshParts)
                    result.AppendModelMeshPart(part, bind, false, false, false, false, Color.White);
            }
            return result;
        }

        private int Shape(int value)
        {
            int data = Terrain.ExtractData(value);
            return BlockIndex == ChristmasStockingBlock.Index
                ? (data & 3) + (ChristmasRewards.StockingItem(data) != 0 ? 4 : 0) : 0;
        }

        public override bool IsFaceTransparent(SubsystemTerrain terrain, int face, int value) => true;
        public override BoundingBox[] GetCustomCollisionBoxes(SubsystemTerrain terrain, int value) => boxes[Shape(value)];
        public override BoundingBox[] GetCustomInteractionBoxes(SubsystemTerrain terrain, int value) => boxes[Shape(value)];

        public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry,
            int value, int x, int y, int z)
            => generator.GenerateShadedMeshVertices(this, x, y, z, meshes[Shape(value)], Color.White, null, null,
                geometry.GetGeometry(texture).SubsetOpaque);

        public override void DrawBlock(PrimitivesRenderer3D renderer, int value, Color color, float size,
            ref Matrix matrix, DrawBlockEnvironmentData environment)
            => BlocksManager.DrawMeshBlock(renderer, icon, texture, color, size, ref matrix, environment);

        public override BlockPlacementData GetPlacementValue(SubsystemTerrain terrain, ComponentMiner miner,
            int value, TerrainRaycastResult hit)
        {
            var result = new BlockPlacementData { CellFace = hit.CellFace };
            int face = hit.CellFace.Face;
            if (BlockIndex == CandyCaneBlock.Index || face < 0 || face > 5) return result;
            Point3 n = CellFace.FaceToPoint3(face);
            Point3 p = hit.CellFace.Point + n;
            if (!HomeSeatRules.Valid(p) || terrain.Terrain.GetChunkAtCell(p.X, p.Z)?.State != TerrainChunkState.Valid ||
                terrain.Terrain.GetCellContents(p.X, p.Y, p.Z) != 0) return result;
            int rotation = 0;
            if (BlockIndex == ChristmasStockingBlock.Index)
            {
                if (n.Y != 0) return result;
                rotation = n.Z < 0 ? 0 : n.X < 0 ? 1 : n.Z > 0 ? 2 : 3;
                if (!HomeExtensionGeometry.HasWall(terrain, p, rotation)) return result;
            }
            else if (n.Y != 1 || !Solid(terrain.Terrain, hit.CellFace.Point)) return result;
            // Never place a pre-filled stocking, even if an item carried stale world DATA.
            result.Value = Terrain.MakeBlockValue(BlockIndex, 0, rotation);
            return result;
        }

        internal static bool Solid(Terrain map, Point3 p)
        {
            int value = map.GetCellValue(p.X, p.Y, p.Z);
            return BlocksManager.Blocks[Terrain.ExtractContents(value)]?.IsCollidable_(value) == true;
        }

        public override void GetDropValues(SubsystemTerrain terrain, int oldValue, int newValue, int toolLevel,
            List<BlockDropValue> drops, out bool showDebris)
        {
            showDebris = false;
            drops.Add(new BlockDropValue { Value = Terrain.MakeBlockValue(BlockIndex), Count = 1 });
            if (BlockIndex != ChristmasStockingBlock.Index) return;
            int item = ChristmasRewards.StockingItem(Terrain.ExtractData(oldValue));
            if (item != 0) drops.Add(new BlockDropValue { Value = Terrain.MakeBlockValue(item), Count = 1 });
        }
    }
}
