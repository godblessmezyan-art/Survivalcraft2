using System;
using System.Collections.Generic;
using Engine;
using Game;

namespace SCIEPort.Features.Architecture
{
    internal static class AzureCurtain
    {
        private const int MaximumWindowWidth = 4;

        internal static bool IsClosed(int data) => (data & AzureArchitecture.CurtainClosed) != 0;
        internal static bool IsCurtain(int data) =>
            ArchitectureRules.Valid(AzureArchitecture.Canopy, data) && AzureArchitecture.IsCurtainForm(ArchitectureRules.Form(AzureArchitecture.Canopy, data));

        private static int Form(int data) => ArchitectureRules.Form(AzureArchitecture.Canopy, data);
        private static bool IsPink(int form) => form == 7 || form == 8 || form == 12;

        private static Point3 Back(int data)
        {
            switch (data & 3)
            {
                case 0: return new Point3(0, 0, 1);
                case 1: return new Point3(1, 0, 0);
                case 2: return new Point3(0, 0, -1);
                default: return new Point3(-1, 0, 0);
            }
        }

        internal static Vector3 InteractionTarget(Point3 point, int data)
        {
            Point3 back = Back(data);
            float edge = IsClosed(data) ? 0f : (data & 4) != 0 ? .38f : -.38f;
            return new Vector3(point.X + .5f + back.X * .415f + back.Z * edge,
                point.Y + .5f, point.Z + .5f + back.Z * .415f - back.X * edge);
        }

        internal static List<Point3> Group(Point3 point, int data, Func<Point3, int> read)
        {
            int form = Form(data);
            bool pink = IsPink(form);
            int rise = form == 6 || form == 8 ? 2 : form >= 11 ? 1 : 0;
            Point3 top = new Point3(point.X, point.Y + rise, point.Z), back = Back(data);
            var group = new List<Point3>(6);
            AddColumn(group, top, data & 3, pink, read);

            // Glass separates windows. A curtain placed on a wall still operates as a single column.
            if (Terrain.ExtractContents(read(top + back)) != AzureArchitecture.Glass) return group;
            Point3 tangent = new Point3(back.Z, 0, -back.X);
            int left = 0, right = 0;
            while (left > -MaximumWindowWidth && BehindGlass(top, tangent, left - 1, back, read)) left--;
            while (right < MaximumWindowWidth && BehindGlass(top, tangent, right + 1, back, read)) right++;
            if (right - left + 1 > MaximumWindowWidth) return group;
            for (int offset = left; offset <= right; offset++)
            {
                if (offset == 0) continue;
                Point3 other = Along(top, tangent, offset);
                AddColumn(group, other, data & 3, pink, read);
            }
            return group;
        }

        private static Point3 Along(Point3 top, Point3 tangent, int offset) =>
            new Point3(top.X + tangent.X * offset, top.Y, top.Z + tangent.Z * offset);

        private static bool BehindGlass(Point3 top, Point3 tangent, int offset, Point3 back, Func<Point3, int> read) =>
            Terrain.ExtractContents(read(Along(top, tangent, offset) + back)) == AzureArchitecture.Glass;

        private static void AddColumn(List<Point3> group, Point3 top, int orientation, bool pink, Func<Point3, int> read)
        {
            for (int down = 0; down <= 2; down++)
            {
                Point3 part = new Point3(top.X, top.Y - down, top.Z);
                if (part.Y < 1 || part.Y > 254) continue;
                int value = read(part), data = Terrain.ExtractData(value);
                int expected = down == 1 ? (pink ? 12 : 11) : (pink ? 7 : 5) + (down == 2 ? 1 : 0);
                if (Terrain.ExtractContents(value) == AzureArchitecture.Canopy && IsCurtain(data) &&
                    Form(data) == expected && (data & 3) == orientation)
                    group.Add(part);
            }
        }
    }
}
