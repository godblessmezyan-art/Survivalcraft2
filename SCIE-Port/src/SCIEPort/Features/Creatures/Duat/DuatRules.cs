using System;

namespace SCIEPort.Features.Creatures
{
    /// <summary>Pure Duat rules shared by authority, clients, tests and tools. No Engine types.</summary>
    internal static class DuatRules
    {
        // Pocket region: 5x5 chunks at a far-east reserved band, local 0..79 on X/Z.
        internal const int RegionSize = 80;
        internal const int RegionChunks = 5;
        internal const int ChunkSize = 16;
        internal const int BaseY = 80;
        internal const int Height = 40;
        internal const int FloorY = 6;
        internal const int AirLow = 7;
        internal const int AirHigh = 32;
        internal const int RoofLow = 33;
        internal const int FeetY = FloorY + 1;
        internal const int InteriorMin = 8;
        internal const int InteriorMax = 71;
        internal const int ArenaMinX = 10;
        internal const int ArenaMaxX = 69;
        internal const int ArenaMinZ = 14;
        internal const int ArenaMaxZ = 67;
        internal const int MinPlayerY = FeetY;
        internal const int MaxPlayerY = AirHigh - 1;
        internal const int BossX = 40;
        internal const int BossZ = 20;
        internal const int LandingX = 40;
        internal const int LandingZ = 65;
        internal const int AltarX = 40;
        internal const int AltarZ = 15;
        // Giant heart-weighing scale (Maat's balance) in the northern apse.
        internal const int ScaleCenterX = 40;
        internal const int ScaleMinX = 34;
        internal const int ScaleMaxX = 46;
        internal const int ScaleMinZ = 8;
        internal const int ScaleMaxZ = 10;
        internal const int ScaleMinY = FloorY + 1;
        internal const int ScaleBeamY = FloorY + 10;
        internal const int ScaleTopY = FloorY + 11;
        internal const int ScalePanY = FloorY + 6;
        internal const int ScalePanOffset = 5;
        internal const int RiverMinZ = 68;
        internal const int RiverMaxZ = 71;
        // Low-ULP reserved band: at 180k-200k a float still steps by 0.015625 blocks instead
        // of 0.25 blocks at the old 3.8M-3.99M band, so movement and collision stay smooth.
        internal const int AnchorBandMin = 180000;
        internal const int AnchorBandMax = 200000;
        // Old 1.24.x saves may still hold an active session anchored in the far band.
        internal const int LegacyAnchorBandMin = 3800000;
        internal const int LegacyAnchorBandMax = 3990000;
        // Cheap all-air isolation ring around the pocket. Chunk offsets relative to the anchor chunk:
        // the native camera content window (radius 64 blocks) spans -4..8 chunks around the arena,
        // so -5..9 keeps every streamed neighbor inside this cheap ring (15x15 chunks = 240x240 blocks).
        internal const int BufferChunkMin = -5;
        internal const int BufferChunkMax = 9;
        internal const int AnchorStep = 16;
        internal const int WorldLimit = 4000000;
        internal const int PacketCoordinateLimit = 8000030;
        internal const int MaxParticipants = 64;
        internal const double OpeningSeconds = 0.9;
        internal const double LoadTimeout = 25.0;
        internal const double CommitTimeout = 5.0;
        internal const double EmptyAbortSeconds = 5.0;
        internal const double ReturnTimeout = 12.0;
        internal const double OverlayFadeIn = 0.45;
        internal const double OverlayHold = 1.6;
        internal const double OverlayFadeOut = 0.55;
        internal const int MaxLootEntries = 16;
        internal const int MaxLootCount = 64;
        internal const int RepairChangesPerFrame = 512;
        internal const int RepairCellsPerFrame = 8192;

        internal const byte PhaseNone = 0;
        internal const byte PhaseOpening = 1;
        internal const byte PhaseLoading = 2;
        internal const byte PhaseInDuat = 3;
        internal const byte PhaseReturning = 4;

        internal const byte KindBegin = 0;
        internal const byte KindPrepare = 1;
        internal const byte KindReady = 2;
        internal const byte KindCommit = 3;
        internal const byte KindAck = 4;
        internal const byte KindFinish = 5;
        internal const byte KindVictory = 6;
        internal const byte KindCancel = 7;
        internal const byte KindExit = 8;

        internal const int PresentEntry = 0;
        internal const int PresentVictory = 1;
        internal const int PresentReturn = 2;

        internal static int Mix(int a, int b, int c)
        {
            unchecked
            {
                uint h = (uint)a * 374761393u + (uint)b * 668265263u + (uint)c * 2147483647u + 1274126177u;
                h ^= h >> 13;
                h *= 1274126177u;
                h ^= h >> 16;
                return (int)(h & 0x7fffffff);
            }
        }

        internal static int AnchorCoordinate(int seed, int salt)
        {
            return AnchorCoordinate(seed, salt, AnchorBandMin, AnchorBandMax);
        }

        private static int AnchorCoordinate(int seed, int salt, int min, int max)
        {
            int span = ((max - min) / AnchorStep) + 1;
            int index = Mix(seed, salt, 0x5eed) % span;
            return min + index * AnchorStep;
        }

        internal static void Anchor(int seed, out int x, out int z)
        {
            x = AnchorCoordinate(seed, 1);
            z = AnchorCoordinate(seed, 2);
        }

        internal static void LegacyAnchor(int seed, out int x, out int z)
        {
            x = AnchorCoordinate(seed, 1, LegacyAnchorBandMin, LegacyAnchorBandMax);
            z = AnchorCoordinate(seed, 2, LegacyAnchorBandMin, LegacyAnchorBandMax);
        }

        private static bool InAnchorBand(int value, int min, int max)
        {
            return value >= min && value <= max && (value % AnchorStep) == 0;
        }

        internal static bool ValidAnchor(int x, int z)
        {
            if (x + RegionSize > WorldLimit || z + RegionSize > WorldLimit) return false;
            return (InAnchorBand(x, AnchorBandMin, AnchorBandMax) && InAnchorBand(z, AnchorBandMin, AnchorBandMax)) ||
                (InAnchorBand(x, LegacyAnchorBandMin, LegacyAnchorBandMax) && InAnchorBand(z, LegacyAnchorBandMin, LegacyAnchorBandMax));
        }

        internal static bool BufferContainsChunk(int anchorX, int anchorZ, int chunkX, int chunkZ)
        {
            int startX = anchorX / ChunkSize, startZ = anchorZ / ChunkSize;
            int dx = chunkX - startX, dz = chunkZ - startZ;
            return dx >= BufferChunkMin && dx <= BufferChunkMax &&
                dz >= BufferChunkMin && dz <= BufferChunkMax;
        }

        internal static bool RegionContainsChunk(int anchorX, int anchorZ, int chunkX, int chunkZ)
        {
            int startX = anchorX / ChunkSize, startZ = anchorZ / ChunkSize;
            return chunkX >= startX && chunkX < startX + RegionChunks &&
                chunkZ >= startZ && chunkZ < startZ + RegionChunks;
        }

        internal static bool InRegion(int anchorX, int anchorZ, int worldX, int worldZ)
        {
            return worldX >= anchorX && worldX < anchorX + RegionSize &&
                worldZ >= anchorZ && worldZ < anchorZ + RegionSize;
        }

        internal static bool InsideVolume(int anchorX, int anchorZ, float x, float y, float z)
        {
            if (!Finite(x) || !Finite(y) || !Finite(z)) return false;
            return x >= anchorX + InteriorMin && x < anchorX + InteriorMax + 1 &&
                z >= anchorZ + InteriorMin && z < anchorZ + InteriorMax + 1 &&
                y >= BaseY + FloorY - 1 && y <= BaseY + RoofLow;
        }

        internal static void LandingSlot(int index, out int localX, out int localZ)
        {
            int slot = index < 0 ? 0 : index % MaxParticipants;
            int row = slot / 13;
            int column = slot % 13;
            localX = 33 + column * 2 - (row & 1);
            localZ = 63 + row;
        }

        internal static bool ClampToArena(int anchorX, int anchorZ, float x, float y, float z,
            out float clampedX, out float clampedY, out float clampedZ)
        {
            // Far coordinates lose sub-block precision in float; margins stay inside the guard cells.
            float minX = anchorX + ArenaMinX + .25f, maxX = anchorX + ArenaMaxX + .75f;
            float minZ = anchorZ + ArenaMinZ + .25f, maxZ = anchorZ + ArenaMaxZ + .75f;
            float minY = BaseY + MinPlayerY, maxY = BaseY + MaxPlayerY + .75f;
            clampedX = Math.Min(Math.Max(x, minX), maxX);
            clampedY = Math.Min(Math.Max(y, minY), maxY);
            clampedZ = Math.Min(Math.Max(z, minZ), maxZ);
            return Math.Abs(clampedX - x) > .001f || Math.Abs(clampedY - y) > .001f || Math.Abs(clampedZ - z) > .001f;
        }

        internal static bool Finite(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }

        internal static bool ValidPoint(float x, float y, float z)
        {
            return Finite(x) && Finite(y) && Finite(z) &&
                Math.Abs(x) <= PacketCoordinateLimit && Math.Abs(z) <= PacketCoordinateLimit &&
                y >= 0f && y <= 256f;
        }

        internal static bool ValidYaw(float yaw)
        {
            return Finite(yaw) && Math.Abs(yaw) <= 16f;
        }

        internal static bool Newer(uint value, uint previous)
        {
            return value != 0 && unchecked((int)(value - previous)) > 0;
        }

        internal static bool ValidPhase(byte phase)
        {
            return phase >= PhaseOpening && phase <= PhaseReturning;
        }

        internal static bool ValidKind(byte kind)
        {
            return kind <= KindExit;
        }

        internal static float OverlayAlpha(double now, double start, double releasedAt)
        {
            double elapsed = now - start;
            if (elapsed <= 0) return 0f;
            float fadeIn = elapsed < OverlayFadeIn ? (float)(elapsed / OverlayFadeIn) : 1f;
            if (releasedAt < 0 || now < releasedAt) return fadeIn;
            double fade = (now - releasedAt) / OverlayFadeOut;
            if (fade >= 1) return 0f;
            return fadeIn * (float)(1.0 - fade);
        }

        internal static double ReleaseTime(double start, double now)
        {
            return Math.Max(now, start + OverlayFadeIn + OverlayHold);
        }

        internal static bool Authority(bool local, bool server)
        {
            return local || server;
        }
    }
}
