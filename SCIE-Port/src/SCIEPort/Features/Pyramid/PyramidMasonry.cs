using Engine;
using Game;

namespace SCIEPort.Features.Pyramid
{
    internal sealed partial class PyramidLayout
    {
        private void DressExterior(int seed)
        {
            int pattern = Pick(seed, 0, 0, 12) % 3;
            int firstCourse = 4 + pattern;
            for (int y = firstCourse; y < PeakY - 6; y += 7)
            {
                int depth = PeakY - y, width = depth * BaseHalfWidth / PeakY;
                int stone = pattern == 1 && y % 2 == 0 ? Marble : Sandstone;
                Fill(CenterX - width, y, CenterZ - depth, CenterX + width, y, CenterZ - depth, stone);
                Fill(CenterX - width, y, CenterZ + depth, CenterX + width, y, CenterZ + depth, stone);
                Fill(CenterX - width, y, CenterZ - depth, CenterX - width, y, CenterZ + depth, stone);
                Fill(CenterX + width, y, CenterZ - depth, CenterX + width, y, CenterZ + depth, stone);
            }
            // Inlay the recessed north entrance into the existing courses.
            for (int y = 1; y <= 5; y++)
            {
                int front = CenterZ - PeakY + y;
                for (int x = 34; x <= 40; x++)
                {
                    int distance = System.Math.Abs(x - 37);
                    if (distance == 3 || (y >= 3 && distance <= 5 - y))
                        Set(x, y, front, y == 3 ? Relief : Basalt);
                }
            }
            // Paired recessed bays bring shadow and depth to the lower face. The backing stays
            // inside the shell, well away from the entrance path and underground rooms.
            for (int y = 1; y <= 3; y++)
            {
                int front = CenterZ - PeakY + y;
                int span = 2 - (y == 3 ? 1 : 0);
                int offset = 19 + 2 * pattern;
                foreach (int x in new[] { CenterX - offset, CenterX + offset })
                {
                    Fill(x - span, y, front, x + span, y, front, Terrain.MakeBlockValue(SandstoneSlabBlock.Index));
                    Fill(x - span, y, front + 1, x + span, y, front + 1, y == 2 ? Relief : Basalt);
                }
            }
        }

        private void DressMaze(PyramidMaze maze)
        {
            for (int level = 0; level < PyramidMaze.Levels; level++)
            for (int cell = 0; cell < PyramidMaze.Count; cell++)
            {
                if ((level == 0 && cell == 3) || (level == 2 && cell == PyramidMaze.Count - 1)) continue;
                Point3 room = PyramidMaze.Room(level, cell);
                int pattern = Pick(maze.Seed, level, cell, 12) % 5;
                if (pattern > 2) continue;
                int x = room.X, y = room.Y, z = room.Z;
                int trim = pattern == 0 ? Basalt : pattern == 1 ? Sandstone : Marble;
                // Floor bands mark room thresholds. The arches preserve two full clear cells and
                // never modify either of the landing levels in the side transfer shafts.
                InlayFloor(x, y, z, trim);
                if (maze.East(level, cell))
                {
                    for (int side = -1; side <= 1; side++)
                    {
                        InlayFloor(x + 3, y, z + side, trim);
                        if (Air(x + 3, y + 3, z + side)) Set(x + 3, y + 3, z + side, trim);
                    }
                }
                if (maze.South(level, cell))
                {
                    for (int side = -1; side <= 1; side++)
                    {
                        InlayFloor(x + side, y, z + 3, trim);
                        if (Air(x + side, y + 3, z + 3)) Set(x + side, y + 3, z + 3, trim);
                    }
                }
            }
        }

        private void InlayFloor(int x, int y, int z, int material)
        {
            if (x < x0 || x >= x0 + 16 || z < z0 || z >= z0 + 16) return;
            int original = At(x - x0, y, z - z0);
            if (original == Limestone || original == Sandstone) Set(x, y, z, material);
        }

        private void DressMainTomb(int seed)
        {
            int trim = Pick(seed, 2, 63, 12) % 2 == 0 ? Basalt : Sandstone;
            Fill(58, -7, 60, 64, -7, 70, trim);
            Fill(60, -7, 63, 62, -7, 68, 0);
            Fill(60, -12, 59, 62, -12, 70, Marble);
            for (int z = 61; z <= 69; z += 4)
            {
                Set(57, -9, z, Relief);
                Set(65, -9, z, Relief);
            }
            Set(60, -7, 61, Lamp);
            Set(62, -7, 69, Lamp);
            Set(58, -11, 68, trim);
            Place(58, -10, 68, PyramidDecorRules.BookOfDead, rotation: 1);
        }
    }
}
