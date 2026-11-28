using Engine;
using Game;

namespace SCIEPort.Compatibility
{
    internal static class TerrainGlazing
    {
        internal static void Generate(Block block, BlockGeometryGenerator generator, int x, int y, int z,
            BlockMesh glass, TerrainGeometrySubset target)
        {
            int start = target.Vertices.Count;
            generator.GenerateMeshVertices(block, x, y, z, glass, Color.White, null, target);
            // Legacy shelter color adjustment. The transparent terrain shader
            // interprets vertex alpha as a face selector, with opacity in the texture.
            for (int i = 0; i < glass.Vertices.Count; i++)
            {
                ref TerrainVertex vertex = ref target.Vertices.Array[start + i];
                Color color = vertex.Color;
                int alpha = glass.Vertices.Array[i].Color.A;
                vertex.Color = new Color(color.R * alpha / 255, color.G * alpha / 255, color.B * alpha / 255, alpha);
            }
        }
    }
}
