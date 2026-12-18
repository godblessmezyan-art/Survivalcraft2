using System.Collections.Generic;
using Engine;
using Engine.Graphics;
using Game;

namespace SCIEPort.Features.Pyramid
{
    /// <summary>
    /// Original Egyptian tomb decor. One block index carries nine kinds via DATA, each with a
    /// baked Y-up model and a shared opaque atlas; meshes are cached per normalized DATA value.
    /// </summary>
    public sealed class PyramidDecorBlock : Block
    {
        /// <summary>Reserved content index; Terrain.ContentsMask caps block IDs at 1023.</summary>
        public const int Index = PyramidDecorRules.Index;
        private readonly Dictionary<int, BlockMesh> meshes = new Dictionary<int, BlockMesh>();
        private readonly Dictionary<int, BlockMesh> monumentMeshes = new Dictionary<int, BlockMesh>();
        private readonly Dictionary<int, BoundingBox[]> boundsByData = new Dictionary<int, BoundingBox[]>();
        private readonly Dictionary<int, Vector3> iconOffsets = new Dictionary<int, Vector3>();
        private Texture2D texture;
        /// <inheritdoc/>
        public override void Initialize()
        {
            // TerrainUpdater skips per-DATA emission entirely when the CSV default is zero.
            DefaultEmittedLightAmount = 13;
            texture = PyramidMaterials.Decor();
            for (int kind = 0; kind < PyramidDecorRules.KindCount; kind++)
            for (int variant = 0; variant < PyramidDecorRules.VariantCount(kind); variant++)
            for (int state = 0; state < (PyramidDecorRules.IsSwitchable(kind) ? 2 : 1); state++)
            for (int rotation = 0; rotation < 4; rotation++)
            {
                int data = PyramidDecorRules.Encode(kind, variant, state != 0, rotation);
                BlockMesh mesh = CreateMesh(PyramidDecorRules.Model(data), rotation, kind);
                mesh.GenerateSidesData();
                meshes[data] = mesh;
                BoundingBox bounds = mesh.CalculateBoundingBox();
                boundsByData[data] = new[] { bounds };
                if (rotation == 0)
                    iconOffsets[PyramidDecorRules.ItemData(data)] = -.5f * (bounds.Min + bounds.Max);
            }
            for (int kind = PyramidMonuments.Coffin; kind <= PyramidMonuments.Obelisk; kind++)
            {
                foreach (bool open in PyramidMonuments.Switchable(kind) ? new[] { false, true } : new[] { false })
                {
                    int data = PyramidMonuments.Data(kind, 0, open);
                    string name = PyramidMonuments.Model(kind, open);
                    meshes[data] = CreateMesh(name, 0, kind);
                    BoundingBox bounds = meshes[data].CalculateBoundingBox();
                    iconOffsets[data] = -.5f * (bounds.Min + bounds.Max);
                    for (int part = 0; part < PyramidMonuments.Size(kind); part++)
                    {
                        Point3 cell = PyramidMonuments.Offset(kind, part);
                        BlockMesh mesh = CreateMesh(name, 0, kind, "Part" + part, cell);
                        monumentMeshes[PyramidMonuments.RenderKey(kind, part, open)] = mesh;
                    }
                }
            }
            base.Initialize();
        }
        // Keep a margin on all four sides after rotation. Tall pieces have little spare
        // height, so increase their silhouette across the floor instead.
        private static Matrix Scale(int kind)
        {
            switch (kind)
            {
                case PyramidDecorRules.Sarcophagus: return Matrix.CreateScale(1.06f, 1.56f, 1.01f);
                case PyramidDecorRules.CanopicJar: return Matrix.CreateScale(1.43f, 1.04f, 1.43f);
                case PyramidDecorRules.StorageJar: return Matrix.CreateScale(1.31f, 1.12f, 1.31f);
                case PyramidDecorRules.Shabti: return Matrix.CreateScale(1.55f, 1.04f, 1.55f);
                case PyramidDecorRules.AnubisStatue: return Matrix.CreateScale(1.25f, 1.07f, 1.02f);
                case PyramidDecorRules.OfferingTable: return Matrix.CreateScale(1.03f, 1.34f, 1.24f);
                case PyramidDecorRules.Brazier: return Matrix.CreateScale(1.09f, 1f, 1.09f);
                case PyramidDecorRules.BookOfDead: return Matrix.CreateScale(1.04f, 1.6f, 1.4f);
                case PyramidDecorRules.Obelisk: return Matrix.CreateScale(1.38f, 1.02f, 1.38f);
                default: return Matrix.Identity;
            }
        }

        private static BlockMesh CreateMesh(string modelName, int rotation, int kind, string bone = null, Point3 cell = default)
        {
            Model model = ContentManager.Get<Model>("Models/" + modelName);
            var mesh = new BlockMesh();
            Matrix placement = Scale(kind) * Matrix.CreateRotationY(rotation * MathUtils.PI / 2f) *
                Matrix.CreateTranslation(.5f - cell.X, -cell.Y, .5f - cell.Z);
            foreach (ModelMesh source in model.Meshes)
            {
                if (bone != null && source.ParentBone.Name != bone) continue;
                foreach (ModelMeshPart part in source.MeshParts)
                    mesh.AppendModelMeshPart(part, BlockMesh.GetBoneAbsoluteTransform(source.ParentBone) * placement, false, false, false, false, Color.White);
            }
            for (int i = 0; i < mesh.Vertices.Count; i++)
            {
                BlockMeshVertex v = mesh.Vertices.Array[i];
                float y = v.Position.Y + cell.Y;
                // Stretch only the topmost segment, keeping all shared cut planes fixed.
                if (kind == PyramidMonuments.Coffin && y > 1f) v.Position.Y += (y - 1f) * 1.35f;
                if (kind == PyramidMonuments.Brazier && y > 1f) v.Position.Y += (y - 1f) * 2.2f;
                if (kind == PyramidMonuments.Guardian && y > 2f) v.Position.Y += (y - 2f) * .32f;
                if (kind == PyramidMonuments.Obelisk && y > 2f) v.Position.Y += (y - 2f) * .56f;
                // SCNET flips V on COLLADA import. The flame tile and jackal eye inlays
                // retain colour even when a nearby torch goes out.
                int tile = (3 - (int)(v.TextureCoordinates.Y * 4)) * 4 + (int)(v.TextureCoordinates.X * 4);
                // Reuse entire material islands so the sarcophagus, stele and statue
                // have distinct silhouettes even at the same light level.
                if (tile == 6 && kind == PyramidMonuments.Coffin)
                    v.TextureCoordinates.Y += .25f; // basalt to lapis
                if (tile == 6 && kind == PyramidMonuments.Obelisk)
                    v.TextureCoordinates += new Vector2(.25f, .25f); // basalt to faience
                if (tile == 0 && kind == PyramidMonuments.Obelisk)
                    v.TextureCoordinates.X += .25f; // gilt cap
                bool eyes = tile == 1 && (kind == PyramidMonuments.Guardian && y > 2.24f ||
                    kind == PyramidDecorRules.AnubisStatue && y > .68f);
                if (tile == 10 || eyes)
                {
                    v.IsEmissive = true;
                    v.Color = eyes ? new Color(255, 48, 18) : Color.White;
                }
                mesh.Vertices.Array[i] = v;
            }
            return mesh;
        }
        private int Data(int value) => PyramidDecorRules.Normalize(Terrain.ExtractData(value));
        /// <inheritdoc/>
        public override BlockPlacementData GetPlacementValue(SubsystemTerrain terrain, ComponentMiner miner, int value, TerrainRaycastResult hit)
            => PyramidMonuments.IsMonument(Terrain.ExtractData(value)) ? default : base.GetPlacementValue(terrain, miner, value, hit);
        /// <inheritdoc/>
        public override bool IsInteractive(SubsystemTerrain terrain, int value)
        {
            int data = Terrain.ExtractData(value);
            return PyramidMonuments.IsMonument(data)
                ? PyramidMonuments.Switchable(PyramidDecorRules.Kind(data))
                : base.IsInteractive(terrain, value);
        }
        /// <inheritdoc/>
        public override BoundingBox[] GetCustomCollisionBoxes(SubsystemTerrain terrain, int value)
        {
            int data = Terrain.ExtractData(value);
            return PyramidMonuments.IsMonument(data)
                ? PyramidMonuments.CollisionBoxes(PyramidDecorRules.Kind(data), PyramidMonuments.Part(data))
                : boundsByData[Data(value)];
        }
        /// <inheritdoc/>
        public override BoundingBox[] GetCustomInteractionBoxes(SubsystemTerrain terrain, int value)
            => GetCustomCollisionBoxes(terrain, value);
        /// <inheritdoc/>
        public override bool IsFaceTransparent(SubsystemTerrain terrain, int face, int value) => true;
        /// <inheritdoc/>
        public override int GetEmittedLightAmount(int value)
        {
            int data = Terrain.ExtractData(value);
            if (!PyramidDecorRules.IsOpen(data)) return 0;
            if (PyramidMonuments.IsMonument(data)) return PyramidDecorRules.Kind(data) == PyramidMonuments.Brazier ? 9 : 0;
            return PyramidDecorRules.Kind(data) == PyramidDecorRules.Brazier ? 13 : 0;
        }
        /// <inheritdoc/>
        public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
        {
            int data = Terrain.ExtractData(value);
            BlockMesh mesh;
            if (PyramidMonuments.IsMonument(data))
            {
                int kind = PyramidDecorRules.Kind(data), part = PyramidMonuments.Part(data);
                Point3 offset = PyramidMonuments.Offset(kind, part);
                int root = Terrain.ReplaceLight(generator.Terrain.GetCellValueFastChunkExists(x - offset.X, y - offset.Y, z - offset.Z), 0);
                if (root != PyramidMonuments.Value(kind, 0) && root != PyramidMonuments.Value(kind, 0, true)) return;
                int geometryData = data | (Terrain.ExtractData(root) & PyramidDecorRules.StateBit);
                mesh = monumentMeshes[geometryData];
            }
            else mesh = meshes[Data(value)];
            if (mesh.Indices.Count == 0) return;
            TerrainGeometrySubset subset = geometry.GetGeometry(texture).SubsetOpaque;
            int first = subset.Vertices.Count;
            generator.GenerateShadedMeshVertices(this, x, y, z, mesh, Color.White, null, null, subset);
            // Keep native corner shading. A dim, directional fill preserves glazes in deep shadow.
            for (int i = 0; i < mesh.Vertices.Count; i++)
            {
                BlockMeshVertex source = mesh.Vertices.Array[i];
                if (source.IsEmissive) continue;
                int min = source.Color.R * 3 / 8;
                if (subset.Vertices.Array[first + i].Color.R < min)
                    subset.Vertices.Array[first + i].Color = new Color(min, min, min);
            }
        }

        private static int IconData(int value)
        {
            int data = Terrain.ExtractData(value);
            return PyramidMonuments.IsMonument(data)
                ? PyramidMonuments.Data(PyramidDecorRules.Kind(data), 0, PyramidDecorRules.IsOpen(data))
                : PyramidDecorRules.ItemData(data);
        }
        /// <inheritdoc/>
        public override void DrawBlock(PrimitivesRenderer3D renderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environment)
            => BlocksManager.DrawMeshBlock(renderer, meshes[IconData(value)], texture, color, size, ref matrix, environment);
        /// <inheritdoc/>
        public override Vector3 GetIconBlockOffset(int value, DrawBlockEnvironmentData environment)
            => iconOffsets[IconData(value)];
        /// <inheritdoc/>
        public override IEnumerable<int> GetCreativeValues()
        {
            for (int kind = 0; kind < PyramidDecorRules.KindCount; kind++)
            for (int variant = 0; variant < PyramidDecorRules.VariantCount(kind); variant++)
                yield return Terrain.MakeBlockValue(Index, 0, PyramidDecorRules.Encode(kind, variant, false, 0));
        }
        /// <inheritdoc/>
        public override void GetDropValues(SubsystemTerrain terrain, int oldValue, int newValue, int toolLevel, List<BlockDropValue> drops, out bool showDebris)
        {
            showDebris = true;
            if (PyramidMonuments.IsMonument(Terrain.ExtractData(oldValue))) return;
            drops.Add(new BlockDropValue { Value = Terrain.MakeBlockValue(Index, 0, PyramidDecorRules.ItemData(Terrain.ExtractData(oldValue))), Count = 1 });
        }
        /// <inheritdoc/>
        public override string GetDisplayName(SubsystemTerrain terrain, int value)
        {
            int data = Terrain.ExtractData(value);
            return PyramidMonuments.IsMonument(data) ? PyramidMonuments.Name(PyramidDecorRules.Kind(data)) : PyramidDecorRules.Name(data);
        }
    }
}
