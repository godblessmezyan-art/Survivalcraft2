using Game;

namespace SCIEPort.Features.Creatures
{
    internal static class DuatTerrain
    {
        private static bool ResolveRegionAnchor(int seed, int chunkX, int chunkZ, out int anchorX, out int anchorZ)
        {
            DuatRules.Anchor(seed, out anchorX, out anchorZ);
            if (DuatRules.RegionContainsChunk(anchorX, anchorZ, chunkX, chunkZ)) return true;
            DuatRules.LegacyAnchor(seed, out anchorX, out anchorZ);
            return DuatRules.RegionContainsChunk(anchorX, anchorZ, chunkX, chunkZ);
        }

        internal static bool IsReservedChunk(TerrainChunk chunk, int seed)
        {
            DuatRules.Anchor(seed, out int anchorX, out int anchorZ);
            return DuatRules.BufferContainsChunk(anchorX, anchorZ, chunk.Coords.X, chunk.Coords.Y);
        }

        internal static bool IsBufferOnlyChunk(TerrainChunk chunk, int seed)
        {
            return IsReservedChunk(chunk, seed) && !ResolveRegionAnchor(seed, chunk.Coords.X, chunk.Coords.Y, out _, out _);
        }

        /// <summary>
        /// Pass1 interception for the pocket and its streamed isolation ring. The native
        /// scene/tree/landmark passes are skipped entirely; the pocket is filled in Pass4 and
        /// the ring stays cheap all-air so camera streaming around the arena cannot stall.
        /// </summary>
        internal static bool InterceptPass1(TerrainChunk chunk, int seed)
        {
            if (!IsReservedChunk(chunk, seed)) return false;
            for (int z = 0; z < DuatRules.ChunkSize; z++)
            for (int x = 0; x < DuatRules.ChunkSize; x++)
            for (int y = 0; y < 256; y++)
                chunk.SetCellValueFast(x, y, z, 0);
            chunk.ModificationCounter++;
            return true;
        }

        /// <summary>Fills one generated pocket chunk; contents were already cleared in Pass1.</summary>
        internal static bool Apply(TerrainChunk chunk, int seed)
        {
            if (!ResolveRegionAnchor(seed, chunk.Coords.X, chunk.Coords.Y, out int anchorX, out int anchorZ)) return false;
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
