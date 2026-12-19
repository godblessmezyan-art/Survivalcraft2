using System;
using Engine;
using Game;
using Stone = SCIEPort.Features.Pyramid.PyramidMechanismBlock;

namespace SCIEPort.Features.Pyramid
{
    internal sealed partial class PyramidLayout
    {
        private enum Path { Plain, Fracture, Curse, Sink, Ridge, Chicane }

        // Each throat owns exactly the middle three rows between rooms. Seed and endpoints
        // suffice to reproduce a trap on the update thread without loading a layout or a neighbour.
        private static Path Passage(PyramidMaze maze, int level, int cell, bool east, out int side)
        {
            int draw = Pick(maze.Seed, level, cell, east ? 21 : 22);
            side = (draw & 1) == 0 ? -1 : 1;
            int next = cell + (east ? 1 : PyramidMaze.Width);
            // The main tomb's vaulted ceiling rises into the bedding of the middle floor.
            if ((level == 0 && (cell == 3 || next == 3)) || (level >= 1 && next == PyramidMaze.Count - 1))
                return Path.Plain;
            switch ((draw >> 1) % 12)
            {
                case 0: case 1: return Path.Fracture;
                case 2: case 3: return Path.Curse;
                case 4: return Path.Sink;
                case 5: case 6: return Path.Ridge;
                case 7: case 8: return Path.Chicane;
                default: return Path.Plain;
            }
        }

        internal static bool TrapAt(PyramidSite site, Point3 world, int data, out Point3 root)
        {
            root = world;
            if (!site.Haunted) return false;
            Point3 p = world - site.World(new Point3(19, 0, 20));
            if (p.Y > 0 || p.Y < -12 || p.Y % 6 != 0 || p.X < -1 || p.Z < -1 || p.X > 43 || p.Z > 43)
                return false;
            int level = -p.Y / 6, col = (p.X + 1) / 6, row = (p.Z + 1) / 6;
            int cell = row * PyramidMaze.Width + col;
            int dx = p.X - col * 6, dz = p.Z - row * 6;
            bool east = dx >= 2;
            if (east ? !site.Maze.East(level, cell) : !site.Maze.South(level, cell)) return false;
            Path path = Passage(site.Maze, level, cell, east, out int side);
            int along = east ? dx : dz, across = east ? dz : dx;
            if (data == Stone.Fang) return path == Path.Curse && along == 3 && across == 0;
            if (data != Stone.Cracked || path != Path.Fracture || along < 2 || along > 3 ||
                (across != 0 && across != side)) return false;
            int edge = Math.Min(0, side);
            root = site.World(PyramidMaze.Room(level, cell) + new Point3(east ? 2 : edge, 0, east ? edge : 2));
            return true;
        }

        private void HauntMaze(PyramidMaze maze)
        {
            for (int level = 0; level < PyramidMaze.Levels; level++)
            {
                for (int cell = 0; cell < PyramidMaze.Count; cell++)
                {
                    Point3 room = PyramidMaze.Room(level, cell);
                    if (room.X < x0 - 5 || room.X > x0 + 20 || room.Z < z0 - 5 || room.Z > z0 + 20) continue;
                    if (maze.East(level, cell)) BreakPassage(maze, level, cell, room, true);
                    if (maze.South(level, cell)) BreakPassage(maze, level, cell, room, false);
                    if (level == 0 && cell == 3 || level == 2 && cell == 63) continue;
                    DressCrypt(maze, level, cell, room);
                    // A side chapel fits inside the solid island between four rooms.
                    // It only touches the north and west passages, never cuts through a closed edge.
                    // The last diagonal island shares masonry with the enlarged royal chamber.
                    if (cell % 8 < 7 && cell < 56 && !(level == 2 && cell == 54) &&
                        (maze.East(level, cell) || maze.South(level, cell)) &&
                        Pick(maze.Seed, level, cell, 33) % 3 == 0)
                        Chapel(room);
                }
                SideVault(maze.Seed, level);
            }
            UpperGallery(CoffinRoot(maze.Seed, Gallery));
            // Leave the entry spawn on limestone. These two marble inlays move the
            // three-block miracle deposit off the spawn row without moving the encounter.
            Set(36, 0, 20, Marble);
            Set(38, 0, 20, Marble);
            Set(37, 4, 17, Stone.Value(Stone.Eye));
            Set(57, -9, 63, Stone.Value(Stone.Soul));
            Set(65, -9, 63, Stone.Value(Stone.Soul));
        }

        private void BreakPassage(PyramidMaze maze, int level, int cell, Point3 room, bool east)
        {
            Path path = Passage(maze, level, cell, east, out int side);
            if (path == Path.Plain) return;
            for (int t = 2; t <= 4; t++)
            for (int s = -1; s <= 1; s++)
            {
                int x = room.X + (east ? t : s), y = room.Y, z = room.Z + (east ? s : t);
                if (path == Path.Fracture || path == Path.Sink)
                {
                    if (s == -side) continue; // unbroken ledge
                    if (t == 4)
                    {
                        Set(x, y, z, 0);
                        Set(x, y - 1, z, Limestone);
                    }
                    else
                    {
                        Set(x, y, z, path == Path.Fracture ? Stone.Value(Stone.Cracked) : 0);
                        Set(x, y - 1, z, 0);
                        Set(x, y - 2, z, t == 2 && s == 0 ? Stone.Value(Stone.Soul) : Basalt);
                    }
                }
                else if (path == Path.Curse && t == 3)
                {
                    Set(x, y, z, s == 0 ? Stone.Value(Stone.Fang) : Basalt);
                    if (s == side) Set(x, y + 3, z, Stone.Value(Stone.Eye));
                }
                else if (path == Path.Ridge)
                {
                    Set(x, y + 1, z, t == 3 ? Marble : Sandstone);
                    Set(x, y + 3, z, 0);
                }
                else if (path == Path.Chicane)
                {
                    if (t == 3) Set(x, y + 3, z, s == 0 ? Stone.Value(Stone.Soul) : Basalt);
                    else if (s != (t == 2 ? side : -side))
                        Fill(x, y + 1, z, x, y + 3, z, s == 0 ? Relief : Basalt);
                }
            }
        }

        private void Chapel(Point3 p)
        {
            int x = p.X + 2, y = p.Y, z = p.Z + 2;
            Fill(x, y + 1, z, x + 1, y + 3, z + 1, 0);
            Fill(x, y, z, x + 1, y, z + 1, Basalt);
            Set(x + 1, y, z + 1, Marble);
            Place(x + 1, y + 1, z + 1, PyramidDecorRules.Shabti, rotation: 2);
            Set(x + 1, y + 2, z + 2, Stone.Value(Stone.Eye));
        }

        private void DressCrypt(PyramidMaze maze, int level, int cell, Point3 room)
        {
            int draw = Pick(maze.Seed, level, cell, 29);
            int group = (draw >> 2) % 10;
            int dx = (draw & 1) == 0 ? -1 : 1, dz = group < 2 || (draw & 2) != 0 ? 1 : -1;
            int x = room.X + dx, y = room.Y + 1, z = room.Z + dz;
            if (ReservedCorner(maze, level, cell, dx, dz)) return;
            switch (group)
            {
                case 0:
                case 1:
                    PlaceMonument(x, y, z, PyramidMonuments.Guardian);
                    Set(x, y + 3, z, Stone.Value(Stone.Eye));
                    break;
                case 2:
                    PlaceMonument(x, y, z, PyramidMonuments.Obelisk);
                    Set(x, y + 3, z, Stone.Value(Stone.Soul));
                    break;
                case 3:
                    PlaceMonument(x, y, z, PyramidMonuments.Brazier, true);
                    break;
                case 4:
                case 5:
                case 6:
                    Set(x, y, z, Basalt);
                    int[] palette = level == 0 ? UpperDecor : level == 1 ? MiddleDecor : LowerDecor;
                    int kind = palette[(draw >> 6) % palette.Length];
                    Place(x, y + 1, z, kind, kind == PyramidDecorRules.CanopicJar ? cell & 3 : 0,
                        kind == PyramidDecorRules.Brazier, dz > 0 ? 2 : 0);
                    Set(x, y + 3, z, Stone.Value(level == 0 ? Stone.Lamp : Stone.Soul));
                    break;
            }
        }

        private static bool ReservedCorner(PyramidMaze maze, int level, int cell, int dx, int dz)
        {
            int horizontal = dx > 0 ? cell : cell - 1, vertical = dz > 0 ? cell : cell - PyramidMaze.Width;
            return horizontal >= 0 && maze.East(level, horizontal) && Needed(horizontal, true, dx, dz) ||
                vertical >= 0 && maze.South(level, vertical) && Needed(vertical, false, dz, dx);

            bool Needed(int start, bool east, int along, int across)
            {
                Path path = Passage(maze, level, start, east, out int side);
                if (path == Path.Chicane) return side * along == across;
                return (path == Path.Fracture || path == Path.Sink) && across == -side;
            }
        }

        // Stable save slots: royal chamber, one side vault per tier, then the gallery.
        internal const int Gallery = 1 + PyramidMaze.Levels;

        internal static Point3 CoffinRoot(int seed, int slot)
        {
            if (slot == 0) return new Point3(60, -11, 67);
            if (slot == Gallery) return new Point3(36, 9, 37 + 6 * (Pick(seed, 0, 0, 36) % 3));
            int level = slot - 1;
            return new Point3(18 + 12 * (Pick(seed, level, 0, 35) % 3), 1 - 6 * level, 68);
        }

        // The west balcony loops back to the same landing so it cannot bypass a tier.
        // Its lowest floor sits above the maze ceiling, even under the broken stone span.
        private void UpperGallery(Point3 coffin)
        {
            int z = coffin.Z + 1;
            Fill(14, 1, z - 1, 17, 3, z + 1, 0);
            Set(13, 2, z, Stone.Value(Stone.Eye));
            Fill(20, 8, z - 8, 39, 8, z + 8, Limestone);
            Fill(20, 9, z - 8, 39, 14, z + 8, 0);
            Fill(24, 5, z - 4, 33, 5, z + 4, Basalt);
            Fill(24, 6, z - 4, 33, 8, z + 4, 0);
            Fill(24, 8, z, 33, 8, z, Marble);
            for (int side = -1; side <= 1; side += 2)
            {
                for (int i = 1; i <= 6; i++) Stair(14, 16, z + side * i, i);
                int landing = z + side * 6;
                for (int x = 17; x <= 19; x++)
                {
                    int step = x - 11;
                    Fill(x, step, landing - 1, x, step, landing + 1, Basalt);
                    Fill(x, step + 1, landing - 1, x, step + 3, landing + 1, 0);
                }
                Fill(side < 0 ? 24 : 30, 8, z + side, side < 0 ? 27 : 33, 8, z + side, Sandstone);
                // Exit one lane away from the statues on the banks.
                int bank = side < 0 ? 24 : 33;
                Fill(bank, 6, z + side * 2, bank, 7, z + side * 2, Limestone);
                Set(bank - side, 6, z + side * 2, Limestone);
                Set(29, 5, z + side * 2, Stone.Value(Stone.Soul));
                Pillar(22, 9, landing, 14);
                Pillar(36, 9, landing, 14);
                PlaceMonument(34, 9, z + side * 3, PyramidMonuments.Guardian);
                PlaceMonument(23, 9, z + side * 3, PyramidMonuments.Brazier, side < 0);
                PlaceMonument(29, 6, z + side * 4, PyramidMonuments.Obelisk);
            }
            Fill(39, 9, z - 3, 39, 13, z + 3, Basalt);
            Fill(39, 10, z - 2, 39, 12, z + 2, Relief);
            Set(39, 11, z, Stone.Value(Stone.Eye));
            PlaceMonument(coffin.X, coffin.Y, coffin.Z, PyramidMonuments.Coffin);
        }

        private void SideVault(int seed, int level)
        {
            // Keep the entire sarcophagus inside one native chunk, with a different approach per tier.
            Point3 coffin = CoffinRoot(seed, level + 1);
            int x = coffin.X + 1, y = coffin.Y - 1;
            Fill(x - 3, y, 66, x + 3, y, 72, Basalt);
            Fill(x - 3, y + 1, 66, x + 3, y + 3, 72, 0);
            Fill(x - 1, y + 1, 64, x + 1, y + 3, 65, 0);
            Set(x, y + 1, 65, Marble);
            Set(x, y + 2, 65, Stone.Value(Stone.Eye));
            Set(x, y + 3, 65, Basalt);
            PlaceMonument(coffin.X, coffin.Y, coffin.Z, PyramidMonuments.Coffin);
            PlaceMonument(x - 2, y + 1, 71, PyramidMonuments.Guardian);
            PlaceMonument(x + 2, y + 1, 71, PyramidMonuments.Guardian);
            PlaceMonument(x + 2, y + 1, 67, PyramidMonuments.Brazier, true);
            Set(x - 2, y + 3, 72, Stone.Value(Stone.Soul));
            Set(x, y + 2, 73, Stone.Value(Stone.Eye));
        }
    }
}
