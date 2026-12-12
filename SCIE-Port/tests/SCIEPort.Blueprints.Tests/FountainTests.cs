using Engine;
using Engine.Graphics;
using Game;
using SCIEPort.Features.Architecture;
using SCIEPort.Features.Home;

internal static partial class BlueprintTests
{
    private static void CheckFountain()
    {
        var start = new Vector3(.65f, 2 + FountainLayout.Lip, 0);
        var end = new Vector3(2.97f, FountainLayout.Surface, 0);
        Vector3 apex = FountainParticles.Arc(start, end, .85f, .36f);
        Check(apex.Y > start.Y + .84f && apex.X > start.X && apex.X < end.X, "jet rises above the bowl");
        Check((FountainParticles.Arc(start, end, .85f, 1) - end).Length() < .0001f, "jet lands on actual pool height");

        using (var terrain = new Terrain())
        {
            for (int i = -1; i <= 0; i++)
            for (int j = -1; j <= 0; j++) terrain.AllocateChunk(i, j);
            for (int x = -4; x < 4; x++)
            for (int z = -4; z < 4; z++)
                terrain.SetCellValueFast(x, 60, z, Terrain.MakeBlockValue(875, 15, 72));
            int nozzle = Terrain.MakeBlockValue(875, 15, 64);
            terrain.SetCellValueFast(-1, 62, -1, nozzle);
            Check(FountainLayout.Quarter(terrain, -1, 62, -1) == -1, "individual nozzle");
            terrain.SetCellValueFast(0, 62, -1, Terrain.MakeBlockValue(875, 0, 67));
            terrain.SetCellValueFast(-1, 62, 0, Terrain.MakeBlockValue(875, 0, 69));
            terrain.SetCellValueFast(0, 62, 0, nozzle);
            int mask = 0;
            for (int x = -1; x <= 0; x++)
            for (int z = -1; z <= 0; z++)
            {
                int quarter = FountainLayout.Quarter(terrain, x, 62, z);
                mask |= 1 << quarter;
                var shape = FountainLayout.Quarters[quarter];
                Check(shape.Opaque.Indices.Count <= 3 * 1600 && shape.Bounds.Min.X >= -.0001f &&
                    shape.Bounds.Min.Z >= -.0001f && shape.Bounds.Max.X < 1.0001f && shape.Bounds.Max.Z < 1.0001f,
                    "one budgeted piece per cell");
                var spout = shape.Opaque.Vertices.Array[shape.Opaque.Vertices.Count - 1].Position;
                Check((spout + new Vector3(x, -FountainLayout.Outlet, z)).Length() < .0001f, "four outlets coincide exactly");
            }
            Check(mask == 15, "one combined bowl at a four-chunk junction");
            terrain.SetCellValueFast(1, 62, 0, nozzle);
            Check(FountainLayout.Quarter(terrain, -1, 62, -1) == -1 && FountainLayout.Quarter(terrain, 0, 62, 0) == -1,
                "no partial joins in larger clusters");
            terrain.SetCellValueFast(1, 62, 0, 0);

            for (int x = -1; x <= 0; x++)
            for (int z = -1; z <= 0; z++)
                terrain.SetCellValueFast(x, 61, z, Terrain.MakeBlockValue(MarbleBlock.Index));
            var effect = new FountainParticles(terrain, new Point3(-1, 62, -1), true);
            var batch = new FlatBatch3D();
            int Draw(bool near)
            {
                batch.Clear();
                effect.Queue(batch, new Vector3(-3, 64, -7), Vector3.UnitX, near, 1);
                return batch.TriangleVertices.Count;
            }
            int high = Draw(true);
            Check(high > 0 && high < 9000, "close spray fits native ushort batch headroom");
            foreach (var v in batch.TriangleVertices)
            {
                Vector3 p = v.Position;
                Check(p.Y >= 60.7f && p.Y < 65.5f && p.X > -4 && p.X < 4 && p.Z > -4 && p.Z < 4,
                    "finite splash, spray and ripple positions inside courtyard");
            }
            int low = Draw(false);
            Check(low > 0 && low < high / 2, "distant fountain reduces geometry");
            System.Console.WriteLine("Fountain: {0} near / {1} distant vertices; joined cross-chunk, marble trim and impact tests", high, low);
            for (int x = -4; x < 4; x++)
            for (int z = -4; z < 4; z++) terrain.SetCellValueFast(x, 60, z, 0);
            for (int i = 0; i < 6; i++) effect.Simulate(.1f);
            Check(Draw(true) < high, "no floating rings after removing water");
            terrain.SetCellValueFast(0, 62, 0, 0);
            Check(FountainLayout.Quarter(terrain, -1, 62, -1) == -1, "breaking one cell restores individual fountains");
        }
    }
}
