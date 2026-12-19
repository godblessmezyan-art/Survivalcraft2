using System;
using System.Collections.Generic;
using SCIEPort.Features.Creatures;

internal static class Program
{
    private static int checks;

    private static void Check(bool condition, string name)
    {
        checks++;
        if (!condition) throw new InvalidOperationException("Duat rules: " + name);
    }

    private static void Main()
    {
        Anchors();
        RegionAndVolume();
        Landing();
        Boundary();
        Protocol();
        Overlay();
        Scale();
        Console.WriteLine("Duat rules: " + checks + " checks passed.");
    }

    private static void Anchors()
    {
        foreach (int seed in new[] { 0, 1, 777, -123456789, int.MaxValue })
        {
            DuatRules.Anchor(seed, out int ax, out int az);
            DuatRules.Anchor(seed, out int bx, out int bz);
            Check(ax == bx && az == bz, "anchor deterministic " + seed);
            Check(DuatRules.ValidAnchor(ax, az), "anchor valid " + seed);
        Check(ax >= 180000 && ax <= 200000 && az >= 180000 && az <= 200000, "anchor in low-ulp band " + seed);
        Check(!DuatRules.ValidAnchor(170000, 180000), "old low coordinate rejected");
            Check(ax % 16 == 0 && az % 16 == 0, "anchor aligned " + seed);
            Check(ax >= DuatRules.AnchorBandMin && az >= DuatRules.AnchorBandMin, "anchor band min " + seed);
            Check(ax + DuatRules.RegionSize <= DuatRules.WorldLimit, "anchor x limit " + seed);
            Check(az + DuatRules.RegionSize <= DuatRules.WorldLimit, "anchor z limit " + seed);
            DuatRules.LegacyAnchor(seed, out int legacyX, out int legacyZ);
        Check(DuatRules.ValidAnchor(legacyX, legacyZ), "legacy far anchor accepted " + seed);
        Check(legacyX >= DuatRules.LegacyAnchorBandMin && legacyX <= DuatRules.LegacyAnchorBandMax, "legacy band bounds " + seed);
        int anchorChunkX = ax / 16, anchorChunkZ = az / 16;
        Check(DuatRules.BufferContainsChunk(ax, az, anchorChunkX - 5, anchorChunkZ - 5), "buffer min corner " + seed);
        Check(DuatRules.BufferContainsChunk(ax, az, anchorChunkX + 9, anchorChunkZ + 9), "buffer max corner " + seed);
        Check(!DuatRules.BufferContainsChunk(ax, az, anchorChunkX - 6, anchorChunkZ), "buffer west limit " + seed);
        Check(!DuatRules.BufferContainsChunk(ax, az, anchorChunkX, anchorChunkZ + 10), "buffer north limit " + seed);
        Check(DuatRules.RegionContainsChunk(ax, az, anchorChunkX + 4, anchorChunkZ + 4), "region corner chunk " + seed);
        Check(DuatRules.BufferContainsChunk(ax, az, anchorChunkX + 4, anchorChunkZ + 4), "region inside buffer " + seed);
        Check(!DuatRules.RegionContainsChunk(ax, az, anchorChunkX - 4, anchorChunkZ + 8), "camera window outside region " + seed);
        Check(DuatRules.BufferContainsChunk(ax, az, anchorChunkX - 4, anchorChunkZ + 8), "camera window inside buffer " + seed);
        Check(!DuatRules.ValidAnchor(ax + 1, az), "unanchored rejected");
            Check(!DuatRules.ValidAnchor(ax, -16), "negative anchor rejected");
            Check(!DuatRules.ValidAnchor(DuatRules.AnchorBandMax + 16, az), "anchor over band rejected");
        }
        int distinct = 0;
        DuatRules.Anchor(1, out int x1, out int z1);
        DuatRules.Anchor(2, out int x2, out int z2);
        if (x1 != x2 || z1 != z2) distinct++;
        Check(distinct == 1, "different seeds differ");
    }

    private static void RegionAndVolume()
    {
        DuatRules.Anchor(42, out int ax, out int az);
        int chunkX = ax / 16, chunkZ = az / 16;
        for (int i = 0; i < 5; i++)
        for (int j = 0; j < 5; j++)
            Check(DuatRules.RegionContainsChunk(ax, az, chunkX + i, chunkZ + j), "region chunk inside");
        Check(!DuatRules.RegionContainsChunk(ax, az, chunkX - 1, chunkZ), "region chunk west rejected");
        Check(!DuatRules.RegionContainsChunk(ax, az, chunkX + 5, chunkZ), "region chunk east rejected");
        Check(!DuatRules.RegionContainsChunk(ax, az, chunkX, chunkZ - 1), "region chunk north rejected");
        Check(!DuatRules.RegionContainsChunk(ax, az, chunkX, chunkZ + 5), "region chunk south rejected");
        Check(DuatRules.InRegion(ax, az, ax, az) && DuatRules.InRegion(ax, az, ax + 79, az + 79), "region corners");
        Check(!DuatRules.InRegion(ax, az, ax + 80, az) && !DuatRules.InRegion(ax, az, ax - 1, az + 79), "region outside");
        Check(DuatRules.InsideVolume(ax, az, ax + 40.5f, DuatRules.BaseY + 7f, az + 65.5f), "landing inside volume");
        Check(DuatRules.InsideVolume(ax, az, ax + 40.5f, DuatRules.BaseY + 7f, az + 20.5f), "boss inside volume");
        Check(!DuatRules.InsideVolume(ax, az, ax + 7.5f, DuatRules.BaseY + 7f, az + 40f), "wall outside volume");
        Check(!DuatRules.InsideVolume(ax, az, 0f, 64f, 0f), "overworld outside");
        Check(!DuatRules.InsideVolume(ax, az, float.NaN, 80f, az + 40f), "nan rejected");
    }

    private static void Landing()
    {
        DuatRules.Anchor(7, out int ax, out int az);
        var used = new HashSet<long>();
        for (int i = 0; i < DuatRules.MaxParticipants; i++)
        {
            DuatRules.LandingSlot(i, out int lx, out int lz);
            Check(lx >= DuatRules.ArenaMinX && lx <= DuatRules.ArenaMaxX, "landing x in arena " + i);
            Check(lz >= DuatRules.ArenaMinZ && lz <= DuatRules.ArenaMaxZ, "landing z in arena " + i);
            Check(lz >= 63 && lz <= 67, "landing on southern bank " + i);
            long key = ((long)lx << 32) | (uint)lz;
            Check(used.Add(key), "landing unique " + i);
            float fx = ax + lx + .5f, fz = az + lz + .5f, fy = DuatRules.BaseY + DuatRules.FeetY;
            Check(DuatRules.InsideVolume(ax, az, fx, fy, fz), "landing in volume " + i);
            Check(!DuatRules.ClampToArena(ax, az, fx, fy, fz, out _, out _, out _), "landing not clamped " + i);
        }
        DuatRules.LandingSlot(-1, out int nx, out int nz);
        DuatRules.LandingSlot(0, out int ox, out int oz);
        Check(nx == ox && nz == oz, "negative landing slot clamps");
        DuatRules.LandingSlot(DuatRules.MaxParticipants, out nx, out nz);
        Check(nx == ox && nz == oz, "overflow landing slot wraps");
    }

    private static void Boundary()
    {
        DuatRules.Anchor(99, out int ax, out int az);
        float minX = ax + DuatRules.ArenaMinX + .25f, maxX = ax + DuatRules.ArenaMaxX + .75f;
        float minZ = az + DuatRules.ArenaMinZ + .25f, maxZ = az + DuatRules.ArenaMaxZ + .75f;
        float minY = DuatRules.BaseY + DuatRules.MinPlayerY, maxY = DuatRules.BaseY + DuatRules.MaxPlayerY + .75f;
        Check(!DuatRules.ClampToArena(ax, az, ax + 40.5f, minY + 1, az + 40.5f, out _, out _, out _), "center unchanged");
        Check(DuatRules.ClampToArena(ax, az, ax - 500f, minY, az - 500f, out float cx, out float cy, out float cz), "far clamped");
        Check(cx == minX && cz == minZ && cy == minY, "clamp min corner");
        Check(DuatRules.ClampToArena(ax, az, ax + 999f, maxY + 50f, az + 999f, out cx, out cy, out cz), "high clamped");
        Check(cx == maxX && cz == maxZ && cy == maxY, "clamp max corner");
        Check(maxZ < az + DuatRules.RiverMinZ, "guard keeps players out of the night river");
        Check(maxX < ax + DuatRules.InteriorMax + 1 && minX > ax + DuatRules.InteriorMin - 1, "guard inside walls");
        Check(minY >= DuatRules.BaseY + DuatRules.FloorY + 1, "guard above floor");
    }

    private static void Protocol()
    {
        Check(DuatRules.Newer(2, 1) && DuatRules.Newer(1, 0), "newer increasing");
        Check(!DuatRules.Newer(1, 1) && !DuatRules.Newer(0, 1) && !DuatRules.Newer(5, 9), "newer rejects stale");
        Check(DuatRules.Newer(unchecked(uint.MaxValue), uint.MaxValue - 1), "newer accepts next");
        Check(DuatRules.Newer(0x80000001u, 0x7fffffffu), "newer wrap window");
        Check(!DuatRules.Newer(0, 0), "zero serial rejected");
        DuatRules.Anchor(3, out int ax, out int az);
        Check(DuatRules.ValidAnchor(ax, az) && DuatRules.ValidPoint(ax + 40.5f, 87f, az + 40.5f), "valid packet point");
        Check(!DuatRules.ValidPoint(float.NaN, 80f, 0f) && !DuatRules.ValidPoint(0f, -1f, 0f), "invalid point rejected");
        Check(!DuatRules.ValidPoint(DuatRules.PacketCoordinateLimit + 1f, 80f, 0f), "far point rejected");
        Check(DuatRules.ValidYaw(0f) && DuatRules.ValidYaw(-3.14f) && !DuatRules.ValidYaw(float.PositiveInfinity), "yaw bounds");
        for (byte kind = 0; kind <= DuatRules.KindExit; kind++) Check(DuatRules.ValidKind(kind), "kind " + kind);
        Check(!DuatRules.ValidKind(9), "unknown kind rejected");
        for (byte phase = DuatRules.PhaseOpening; phase <= DuatRules.PhaseReturning; phase++) Check(DuatRules.ValidPhase(phase), "phase " + phase);
        Check(!DuatRules.ValidPhase(0) && !DuatRules.ValidPhase(5), "invalid phase rejected");
        Check(DuatRules.Authority(true, false) && DuatRules.Authority(false, true) && !DuatRules.Authority(false, false), "authority modes");
        Check(DuatRules.OpeningSeconds > DuatRules.OverlayFadeIn, "opening covers fade-in");
        Check(DuatRules.EmptyAbortSeconds >= 5.0 && DuatRules.OpeningSeconds < DuatRules.LoadTimeout, "session timings");
        Check(DuatRules.RepairChangesPerFrame > 0 && DuatRules.RepairCellsPerFrame > 0, "bounded repair budget");
    }

    private static void Overlay()
    {
        Check(DuatRules.PresentEntry == 0 && DuatRules.PresentVictory == 1 && DuatRules.PresentReturn == 2,
            "entry, persistent victory and return presentations distinct");
        double start = 100.0;
        Check(DuatRules.OverlayAlpha(start, start, -1) == 0f, "overlay starts clear");
        Check(Math.Abs(DuatRules.OverlayAlpha(start + DuatRules.OverlayFadeIn * .5, start, -1) - .5f) < .001f, "fade in half");
        Check(DuatRules.OverlayAlpha(start + DuatRules.OverlayFadeIn, start, -1) == 1f, "fade in complete");
        Check(DuatRules.OverlayAlpha(start + DuatRules.OverlayFadeIn + DuatRules.OverlayHold, start, -1) == 1f, "held fully dark");
        double release = DuatRules.ReleaseTime(start, start + DuatRules.OpeningSeconds);
        Check(Math.Abs(release - (start + DuatRules.OverlayFadeIn + DuatRules.OverlayHold)) < 1e-6, "minimum hold respected");
        Check(DuatRules.ReleaseTime(start, start + 5.0) == start + 5.0, "late release immediate");
        Check(DuatRules.OverlayAlpha(release, start, release) == 1f, "release starts at full black");
        Check(Math.Abs(DuatRules.OverlayAlpha(release + DuatRules.OverlayFadeOut * .5, start, release) - .5f) < .001f, "fade out half");
        Check(DuatRules.OverlayAlpha(release + DuatRules.OverlayFadeOut, start, release) < 1e-4f, "fade out done");
        Check(DuatRules.OverlayAlpha(release + 10, start, release) == 0f, "fade out stays clear");
        double earlyRelease = start + DuatRules.OverlayFadeIn * .5;
        Check(DuatRules.OverlayAlpha(earlyRelease, start, earlyRelease) < .6f, "early release keeps partial alpha");
        Check(DuatRules.OverlayAlpha(start - 1, start, -1) == 0f, "before start clear");
    }

    private static void Scale()
    {
        int width = DuatRules.ScaleMaxX - DuatRules.ScaleMinX + 1;
        int height = DuatRules.ScaleTopY - DuatRules.FeetY + 1;
        Check(width >= 13, "scale beam at least 13 wide");
        Check(height >= 10, "scale at least 10 tall");
        Check(DuatRules.ScaleCenterX == 40, "scale centered");
        Check(DuatRules.ScaleBeamY > DuatRules.ScalePanY && DuatRules.ScalePanY > DuatRules.FloorY, "beam above pans above floor");
        Check(DuatRules.ScalePanY + 1 < DuatRules.ScaleBeamY, "pans hang below beam");
        Check(DuatRules.ScaleMinZ == DuatRules.InteriorMin && DuatRules.ScaleMaxZ <= DuatRules.AltarZ - 1, "scale sits in north apse before altar");
        Check(DuatRules.BossZ > DuatRules.AltarZ && DuatRules.LandingZ > DuatRules.BossZ, "boss between altar and landing");
        Check(DuatRules.ScalePanOffset * 2 + 1 <= width - 2, "pans inside beam span");
        Check(DuatRules.ScaleMinX <= DuatRules.ScaleCenterX - DuatRules.ScalePanOffset - 1 &&
            DuatRules.ScaleMaxX >= DuatRules.ScaleCenterX + DuatRules.ScalePanOffset + 1, "chains inside beam span");
        Check(DuatRules.AltarZ >= DuatRules.ArenaMinZ && DuatRules.AltarZ < DuatRules.BossZ, "altar visible north of arena");
    }
}
