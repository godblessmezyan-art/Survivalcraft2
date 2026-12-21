using Engine;
using Game;

namespace SCIEPort.Features.Creatures
{
    /// <summary>Deterministic Duat pocket-world layout. Local X/Z 0..79, local Y 0..39.</summary>
    internal static class DuatLayout
    {
        internal const int Unchanged = -1;
        private static readonly int[] GateZ = { 14, 22, 30, 38, 46, 54 };
        private static readonly int[] FlameZ = { 10, 18, 26, 34, 42, 50, 58 };
        private static readonly int[] PillarX = { 12, 67, 12, 67 };
        private static readonly int[] PillarZ = { 16, 16, 58, 58 };

        internal static int Block(int index, int data)
        {
            return Terrain.MakeBlockValue(index, 0, data & 15);
        }

        internal static int At(int x, int y, int z)
        {
            if (x < 0 || x >= DuatRules.RegionSize || z < 0 || z >= DuatRules.RegionSize ||
                y < 0 || y >= DuatRules.Height) return Unchanged;

            int scale = ScaleAt(x, y, z);
            if (scale != Unchanged) return scale;
            if (x == DuatRules.AltarX && y == DuatRules.FloorY && z == DuatRules.AltarZ)
                return DuatAltarBlock.Value(DuatAltarBlock.Idle);

            bool interior = x >= DuatRules.InteriorMin && x <= DuatRules.InteriorMax &&
                z >= DuatRules.InteriorMin && z <= DuatRules.InteriorMax;
            if (!interior)
            {
                int wall = WallCell(x, y, z);
                if (wall != Unchanged) return wall;
                return Block(DuatStoneBlock.Index, 0);
            }

            if (z >= DuatRules.RiverMinZ)
            {
                if (y == DuatRules.FloorY - 1) return Block(DuatStoneBlock.Index, 2);
                if (y == DuatRules.FloorY)
                {
                    int data = z >= DuatRules.RiverMaxZ ? 2 : DuatRules.Mix(x, z, 17) % 5 == 0 ? 1 : 0;
                    return Block(DuatRiverBlock.Index, data);
                }
                if (y >= DuatRules.FloorY + 1 && y <= DuatRules.AirHigh)
                {
                    if (y == DuatRules.FeetY && (z == DuatRules.RiverMinZ || z == DuatRules.RiverMinZ + 1) &&
                        DuatRules.Mix(x, z, 29) % 7 == 0) return Reed(x, z);
                    return 0;
                }
                if (y >= DuatRules.RoofLow) return RoofCell(x, y, z);
            }
            else
            {
                if (y == DuatRules.FloorY) return FloorCell(x, z);
                if (y >= DuatRules.FloorY + 1 && y <= DuatRules.AirHigh)
                {
                    int decor = InteriorDecor(x, y, z);
                    return decor == Unchanged ? 0 : decor;
                }
                if (y >= DuatRules.RoofLow) return RoofCell(x, y, z);
            }
            return Block(DuatStoneBlock.Index, 0);
        }

        private static int ScaleAt(int x, int y, int z)
        {
            if (z < DuatRules.ScaleMinZ || z > DuatRules.ScaleMaxZ) return Unchanged;
            int cx = DuatRules.ScaleCenterX, centerZ = DuatRules.ScaleMinZ + 1;
            int panOffset = DuatRules.ScalePanOffset;
            // Tiered pedestal (11 wide, then 7 wide) spanning the full 3-deep apse.
            if (y == DuatRules.ScaleMinY && System.Math.Abs(x - cx) <= 5)
                return Block(DuatScaleBlock.Index, DuatScaleBlock.Base);
            if (y == DuatRules.ScaleMinY + 1 && System.Math.Abs(x - cx) <= 3)
                return Block(DuatScaleBlock.Index, DuatScaleBlock.Base);
            // Central pillar and fulcrum.
            if (x == cx && z == centerZ && y >= DuatRules.ScaleMinY + 2 && y <= DuatRules.ScaleBeamY - 1)
                return Block(DuatScaleBlock.Index, DuatScaleBlock.Pillar);
            if (x == cx && z == centerZ && y == DuatRules.ScaleBeamY)
                return Block(DuatScaleBlock.Index, DuatScaleBlock.Beam);
            if (x == cx && z == centerZ && y == DuatRules.ScaleTopY)
                return Block(DuatScaleBlock.Index, DuatScaleBlock.Fulcrum);
            // 13-wide golden beam across the hall.
            if (y == DuatRules.ScaleBeamY && z == centerZ && x >= DuatRules.ScaleMinX && x <= DuatRules.ScaleMaxX)
                return Block(DuatScaleBlock.Index, DuatScaleBlock.Beam);
            // Hanging chains on both sides.
            bool chain = (x == cx - panOffset - 1 || x == cx - panOffset + 1 ||
                x == cx + panOffset - 1 || x == cx + panOffset + 1) && z == centerZ;
            if (chain && y >= DuatRules.ScalePanY + 1 && y < DuatRules.ScaleBeamY)
                return Block(DuatScaleBlock.Index, DuatScaleBlock.Chain);
            // 3x3 pans.
            if (y == DuatRules.ScalePanY && z >= DuatRules.ScaleMinZ && z <= DuatRules.ScaleMaxZ)
            {
                if (System.Math.Abs(x - (cx - panOffset)) <= 1)
                    return Block(DuatScaleBlock.Index, DuatScaleBlock.HeartPan);
                if (System.Math.Abs(x - (cx + panOffset)) <= 1)
                    return Block(DuatScaleBlock.Index, DuatScaleBlock.FeatherPan);
            }
            // Heart and Maat feather resting on their pans.
            if (y == DuatRules.ScalePanY + 1 && z == centerZ)
            {
                if (x == cx - panOffset) return Block(DuatScaleBlock.Index, DuatScaleBlock.Heart);
                if (x == cx + panOffset) return Block(DuatScaleBlock.Index, DuatScaleBlock.Feather);
            }
            return Unchanged;
        }

        private static int FloorCell(int x, int z)
        {
            int dx = System.Math.Abs(x - DuatRules.BossX);
            int dz = System.Math.Abs(z - 40);
            int r2 = dx * dx + dz * dz;

            // Stagger the recessed lamps. The next row covers the gaps in the previous one.
            // Keep the last row between the even X landing slots on the quay.
            if (z == 12 && (x == 34 || x == 40 || x == 46))
                return Block(DuatLightBlock.Index, 3);
            if ((z >= 14 && z <= 62 && (z - 14) % 6 == 0) || z == 66)
            {
                bool offset = z == 66 || (z - 14) % 12 != 0;
                if (x >= 10 && x <= 70 && (x - (offset ? 13 : 10)) % 6 == 0)
                    return Block(DuatLightBlock.Index, 2);
            }

            // The landing and avenue are flush with the arena so pursuit and strafing stay clear.
            if (z >= 62)
            {
                if (z == 62 || z == 67 || dx == 8) return Block(DuatBrickBlock.Index, 0);
                if (dx <= 7) return Block(DuatBrickBlock.Index, dx == 6 ? 1 : 2);
                return Block(DuatStoneBlock.Index, DuatRules.Mix(x, z, 41) % 13 == 0 ? 1 : 0);
            }
            if (r2 <= 10 || (r2 >= 36 && r2 <= 49)) return Block(DuatBrickBlock.Index, 2);
            if (r2 <= 210)
            {
                if (r2 >= 169 || dx == dz || dx == 0 || dz == 0) return Block(DuatBrickBlock.Index, 0);
                return Block(DuatStoneBlock.Index, 2);
            }
            if (z >= 14 && dx <= 3)
            {
                if (dx == 3) return Block(DuatBrickBlock.Index, 1);
                if (dx == 0 || z % 6 == 2) return Block(DuatBrickBlock.Index, 2);
                return Block(DuatStoneBlock.Index, 2);
            }
            if (((x == 16 || x == 63) && z >= 14) || ((z == 14 || z == 61) && x >= 16 && x <= 63))
                return Block(DuatBrickBlock.Index, 0);
            if (x == DuatRules.InteriorMin || x == DuatRules.InteriorMax || z == DuatRules.InteriorMin)
                return Block(DuatStoneBlock.Index, 2);
            return Block(DuatStoneBlock.Index, DuatRules.Mix(x, z, 43) % 17 == 0 ? 1 : 0);
        }

        private static int InteriorDecor(int x, int y, int z)
        {
            // Recessed hour gates between stepped piers outside the playable rectangle.
            int edge = System.Math.Min(x, DuatRules.RegionSize - 1 - x) - DuatRules.InteriorMin;
            if (edge <= 1 && z >= 9 && z <= 59 && y <= 21)
            {
                int side = System.Math.Abs((z - 6) % 8 - 4);
                if (edge == 0 && side == 0 && (y == 10 || y == 18)) return Block(DuatLightBlock.Index, 0);
                if ((side == 0 && edge == 0) || (side <= 1 && (y <= 8 || y >= 19)))
                    return Block(DuatBrickBlock.Index, y == 8 || y == 19 ? 0 : 1);
            }
            for (int i = 0; i < 4; i++)
            {
                if (x != PillarX[i] || z != PillarZ[i]) continue;
                if (y >= DuatRules.FeetY && y <= DuatRules.FeetY + 4)
                    return Block(DuatBrickBlock.Index, 1);
                if (y == DuatRules.FeetY + 5) return Block(DuatLightBlock.Index, 0);
            }
            if (y == DuatRules.AirHigh)
            {
                if ((x == 20 || x == 60) && (z == 20 || z == 56) || (x == 40 && z == 40))
                    return Block(DuatLightBlock.Index, 1);
            }
            if (y == DuatRules.FeetY && z == 67 && (x < 30 || x > 60) &&
                DuatRules.Mix(x, z, 53) % 4 == 0) return Reed(x, z);
            return Unchanged;
        }

        private static int Reed(int x, int z)
        {
            return Block(DuatReedBlock.Index, DuatRules.Mix(x, z, 61) & 1);
        }

        private static int RoofCell(int x, int y, int z)
        {
            if (y == DuatRules.RoofLow)
            {
                int dx = System.Math.Abs(x - 40), dz = System.Math.Abs(z - 40);
                int r2 = dx * dx + dz * dz;
                if (r2 <= 5 || (r2 >= 90 && r2 <= 110 && (dx % 5 == 0 || dz % 5 == 0)))
                    return Block(DuatLightBlock.Index, 1);
                if (r2 >= 81 && r2 <= 121) return Block(DuatBrickBlock.Index, 2);
                if ((dx == dz && dx <= 16) || dx == 0 || dz == 0 || dx == 20 || dz == 20)
                    return Block(DuatBrickBlock.Index, 0);
                return Block(DuatStoneBlock.Index, 2);
            }
            return Block(DuatStoneBlock.Index, DuatRules.Mix(x, y, z) % 23 == 0 ? 1 : 0);
        }

        private static int WallCell(int x, int y, int z)
        {
            bool west = x == DuatRules.InteriorMin - 1 && z >= DuatRules.InteriorMin && z <= DuatRules.InteriorMax;
            bool east = x == DuatRules.InteriorMax + 1 && z >= DuatRules.InteriorMin && z <= DuatRules.InteriorMax;
            bool north = z == DuatRules.InteriorMin - 1 && x >= DuatRules.InteriorMin && x <= DuatRules.InteriorMax;
            bool south = z == DuatRules.InteriorMax + 1 && x >= DuatRules.InteriorMin && x <= DuatRules.InteriorMax;
            if (west || east)
            {
                for (int i = 0; i < GateZ.Length; i++)
                {
                    int gz = GateZ[i];
                    if (y >= 8 && y <= 11 && (z == gz - 1 || z == gz + 1))
                        return Block(DuatBrickBlock.Index, 1);
                    if (y == 12 && z >= gz - 1 && z <= gz + 1)
                        return Block(DuatBrickBlock.Index, 1);
                    if (y == 10 && z == gz)
                        return Block(DuatGateGlyphBlock.Index, west ? i : i + GateZ.Length);
                }
                for (int i = 0; i < FlameZ.Length; i++)
                    if (y == 13 && z == FlameZ[i]) return Block(DuatLightBlock.Index, 0);
                if (y == 18 && (z == 18 || z == 34 || z == 50)) return Block(DuatLightBlock.Index, 3);
                if (y >= DuatRules.FeetY && y <= 12) return Block(DuatStoneBlock.Index, 2);
                if (y >= 14 && y <= 30 && DuatRules.Mix(x, y, z) % 29 == 0)
                    return Block(DuatStoneBlock.Index, 3);
                if (y >= DuatRules.RoofLow) return Block(DuatStoneBlock.Index, 2);
                return Unchanged;
            }
            if (north)
            {
                if ((x == 32 || x == 48) && y == 10) return Block(DuatLightBlock.Index, 2);
                if ((x == 32 || x == 48) && y == 13) return Block(DuatLightBlock.Index, 3);
                if (y == 18 && (x == 24 || x == 40 || x == 56)) return Block(DuatLightBlock.Index, 3);
                if (y == DuatRules.ScaleBeamY && x >= DuatRules.ScaleMinX && x <= DuatRules.ScaleMaxX)
                    return Block(DuatBrickBlock.Index, 0);
                if (y >= DuatRules.FeetY && y <= 12) return Block(DuatStoneBlock.Index, 2);
                if (y >= 14 && y <= 30 && DuatRules.Mix(x, y, z) % 29 == 0)
                    return Block(DuatStoneBlock.Index, 3);
                return Unchanged;
            }
            if (south)
            {
                if (y >= DuatRules.FeetY && y <= 12) return Block(DuatStoneBlock.Index, 2);
                if (y == 9 && x % 8 == 0) return Block(DuatLightBlock.Index, 3);
                if (y == 13 && (x % 8 == 0)) return Block(DuatLightBlock.Index, 0);
                if (y == 18 && (x == 24 || x == 40 || x == 56)) return Block(DuatLightBlock.Index, 3);
                return Unchanged;
            }
            return Unchanged;
        }
    }
}
