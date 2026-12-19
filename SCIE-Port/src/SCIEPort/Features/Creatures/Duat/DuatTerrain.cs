using Game;

namespace SCIEPort.Features.Creatures
{
    internal static class DuatTerrain
    {
        /// <summary>Overrides one generated chunk inside the reserved Duat footprint (Pass4 tail).</summary>
        internal static bool Apply(TerrainChunk chunk, int seed)
        {
            DuatRules.Anchor(seed, out int anchorX, out int anchorZ);
            if (!DuatRules.RegionContainsChunk(anchorX, anchorZ, chunk.Coords.X, chunk.Coords.Y)) return false;
            int originX = chunk.Origin.X, originZ = chunk.Origin.Y;
            for (int z = 0; z < DuatRules.ChunkSize; z++)
            for (int x = 0; x < DuatRules.ChunkSize; x++)
            {
                int localX = originX + x - anchorX;
                int localZ = originZ + z - anchorZ;
                for (int y = 0; y < DuatRules.Height; y++)
                    chunk.SetCellValueFast(x, DuatRules.BaseY + y, z, DuatLayout.At(localX, y, localZ));
                // The vault must stay sealed even if natural terrain rose above it.
                for (int y = DuatRules.BaseY + DuatRules.Height; y < 256; y++)
                    chunk.SetCellValueFast(x, y, z, 0);
            }
            chunk.ModificationCounter++;
            return true;
        }

        internal static int Expected(int anchorX, int anchorZ, int worldX, int worldY, int worldZ)
        {
            int localX = worldX - anchorX, localY = worldY - DuatRules.BaseY, localZ = worldZ - anchorZ;
            return DuatLayout.At(localX, localY, localZ);
        }

        internal static bool SameCell(int actual, int expected)
        {
            return Terrain.ExtractContents(actual) == Terrain.ExtractContents(expected) &&
                Terrain.ExtractData(actual) == Terrain.ExtractData(expected);
        }
    }
}
