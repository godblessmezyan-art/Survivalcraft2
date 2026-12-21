using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Engine;
using Game;
using GameEntitySystem;
using TemplatesDatabase;

public static class MiracleNativeProbe
{
    private const BindingFlags Static = BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
    private const BindingFlags Instance = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
    private const int Id = 821;
    private static Assembly mod;
    private static int checks;
    private static readonly Point3[] Adjacent =
    {
        new Point3(-1, 0, 0), new Point3(1, 0, 0), new Point3(0, -1, 0),
        new Point3(0, 1, 0), new Point3(0, 0, -1), new Point3(0, 0, 1)
    };

    public static void Run(Assembly assembly, Func<TerrainGenerationMode, int, SubsystemTerrain> fixture)
    {
        mod = assembly;
        Check(BlocksManager.Blocks[Id].GetType().Assembly == mod &&
            !BlocksManager.Blocks[Id].GetCreativeValues().Any(), "existing 821 remains hidden");
        Temples();
        Geology(fixture);
        LightLandmark();
        BlockedAndBank();
        Scenery(fixture);
        Console.WriteLine("Miracle deposits: " + checks + " fixed-target checks passed.");
    }

    private static Type TypeOf(string name) { return mod.GetType("SCIEPort.Features." + name, true); }

    private static T Read<T>(object target, string name)
    {
        return (T)target.GetType().GetField(name, Instance).GetValue(target);
    }

    private static object Make(string name, params object[] args)
    {
        return Activator.CreateInstance(TypeOf(name), Instance, null, args, null);
    }

    private static object Call(string type, string name, params object[] args)
    {
        return TypeOf(type).GetMethod(name, Static).Invoke(null, args);
    }

    private static object Invoke(object target, string name, params object[] args)
    {
        return target.GetType().GetMethod(name, Instance).Invoke(target, args);
    }

    private static void Check(bool condition, string detail)
    {
        checks++;
        if (!condition) throw new InvalidOperationException("Miracle deposit: " + detail);
    }

    private static List<Point3> Cells(TerrainChunk chunk)
    {
        var result = new List<Point3>();
        for (int i = 0; i < chunk.Cells.Length; i++)
            if (Terrain.ExtractContents(chunk.Cells[i]) == Id)
                result.Add(new Point3((i >> 8) & 15, i & 255, i >> 12));
        return result;
    }

    private static TerrainChunk Chunk(Terrain terrain, Point2 origin)
    {
        return terrain.GetChunkAtCoords(origin.X >> 4, origin.Y >> 4) ?? terrain.AllocateChunk(origin.X >> 4, origin.Y >> 4);
    }

    private static bool Exposed(TerrainChunk chunk, Point3 p)
    {
        return Adjacent.Any(side =>
        {
            Point3 n = p + side;
            int id = chunk.GetCellContentsFast(n.X, n.Y, n.Z);
            return id == 0 || BlocksManager.Blocks[id] is WaterBlock;
        });
    }

    private static void Verify(TerrainChunk chunk, int count, bool dry, string description)
    {
        List<Point3> cells = Cells(chunk);
        Check(cells.Count == count, description + " exact count " + count + " (actual " + cells.Count + ")");
        Check(cells.All(p => p.X >= 1 && p.X <= 14 && p.Z >= 1 && p.Z <= 14 && Exposed(chunk, p)),
            description + " visible and inside the reward chunk");
        if (count == 3)
        {
            Point3 first = cells[0], last = cells[2];
            Check(first.Y == last.Y && Math.Abs(first.X - last.X) + Math.Abs(first.Z - last.Z) == 2,
                description + " one adjacent row");
        }
        if (dry)
            Check(cells.All(p => Adjacent.All(d => chunk.GetCellContentsFast(p.X + d.X, p.Y + d.Y, p.Z + d.Z) != MagmaBlock.Index)),
                description + " no contact with lava");
    }

    private static Point2 Origin(object deposit)
    {
        Point3 p = Read<Point3>(deposit, "Start");
        return new Point2(p.X & ~15, p.Z & ~15);
    }

    private static void Temples()
    {
        using (var terrain = new Terrain())
        {
            object pyramid = Make("Pyramid.PyramidSite", new Point2(-80, 0), 84, 0, 951, 7723, -10, true, true, true, true);
            object group = Call("Miracles.TempleMiracles", "Pyramid", pyramid);
            Check(group != null, "new pyramid has an unlocked hall deposit");
            TerrainChunk chunk = Chunk(terrain, Origin(group));
            object layout = Make("Pyramid.PyramidLayout", pyramid, chunk.Origin);
            Call("Pyramid.PyramidTerrain", "Write", chunk, pyramid, layout);
            Invoke(group, "Stamp", chunk);
            Verify(chunk, 3, true, "pyramid");
            Check(Cells(chunk).All(p => chunk.GetCellContentsFast(p.X, p.Y + 1, p.Z) == 0),
                "pyramid blocks are clear above the entrance-hall floor");
        }
        using (var terrain = new Terrain())
        {
            object palace = Make("TidePalace.PalaceSite", new Point2(-64, -48), 33, 17);
            object group = Call("Miracles.TempleMiracles", "Palace", palace);
            Check(group != null, "sunken temple has an unlocked antechamber deposit");
            TerrainChunk chunk = Chunk(terrain, Origin(group));
            Check((bool)Call("TidePalace.PalaceTerrain", "Apply", chunk, palace, 64), "valid palace slice commits");
            Invoke(group, "Stamp", chunk);
            Verify(chunk, 3, true, "sunken temple");
            Check(Cells(chunk).All(p => chunk.GetCellContentsFast(p.X, p.Y + 1, p.Z) == 0),
                "palace blocks are clear above the pre-gate floor");
        }
    }

    private static Subsystem Ledger(SubsystemTerrain world, ValuesDictionary saved)
    {
        var ledger = (Subsystem)Make("Miracles.SubsystemMiracleSites");
        TidePalaceProbe.Add(world.Project, ledger);
        ledger.Load(saved);
        return ledger;
    }

    private static void NativePasses(ITerrainContentsGenerator generator, TerrainChunk chunk)
    {
        generator.GenerateChunkContentsPass1(chunk);
        generator.GenerateChunkContentsPass2(chunk);
        generator.GenerateChunkContentsPass3(chunk);
    }

    private static void Geology(Func<TerrainGenerationMode, int, SubsystemTerrain> fixture)
    {
        var found = new HashSet<string>();
        var unavailable = new HashSet<string>();
        var large = new HashSet<string> { "Crater", "MagmaCrater", "CraterLakes", "KarstBridges", "CloudfallPeaks" };
        MethodInfo choose = TypeOf("Geology.GeologySites").GetMethod("Choose", Static);
        MethodInfo deposit = TypeOf("Geology.GeologyTerrain").GetMethod("FindDeposit", Static);
        MethodInfo stamp = TypeOf("Geology.GeologyTerrain").GetMethod("GenerateWithMiracles", Static);
        const TerrainGenerationMode mode = TerrainGenerationMode.Continent;
        foreach (int seed in new[] { 167537, 128343, 900137 })
        {
            var world = fixture(mode, seed);
            var native = new TerrainContentsGenerator24(world);
            Subsystem ledger = Ledger(world, new ValuesDictionary());
            for (int radius = 0; radius <= 48 && found.Count < 24; radius++)
            for (int z = -radius; z <= radius && found.Count < 24; z++)
            for (int x = -radius; x <= radius && found.Count < 24; x++)
            {
                if (Math.Max(Math.Abs(x), Math.Abs(z)) != radius) continue;
                object site = choose.Invoke(null, new object[] { native, seed, new Point2(x * 192, z * 192) });
                if (site == null) continue;
                string kind = Read<object>(site, "Kind").ToString();
                if (found.Contains(kind)) continue;
                object group = deposit.Invoke(null, new[] { native, site });
                if (group == null)
                {
                    unavailable.Add(kind);
                    continue;
                }
                Point2 origin = Origin(group);
                int count = large.Contains(kind) ? 3 : 1;
                Check(Read<int>(group, "Count") == count, kind + " yield table");
                Point2 center = new Point2(Read<int>(site, "X") & ~15, Read<int>(site, "Z") & ~15);
                Point2 neighbor = origin == center ? origin + new Point2(16, 0) : center;
                TerrainChunk other = Chunk(world.Terrain, neighbor);
                FinishGeology(stamp, other, native, seed, mode, ledger);
                Check(Cells(other).Count == 0, kind + " early neighbor gets no duplicate");
                TerrainChunk anchor = Chunk(world.Terrain, origin);
                FinishGeology(stamp, anchor, native, seed, mode, ledger);
                Verify(anchor, count, large.Contains(kind), kind);
                if (found.Count == 0) OldAndMined(fixture, seed, mode, anchor, other, ledger, stamp);
                found.Add(kind);
                Console.WriteLine("Miracle " + kind + " anchor " + origin + " ×" + count + ".");
            }
        }
        Console.WriteLine("Miracle geology coverage: " + string.Join(", ", found.OrderBy(k => k)) +
            "; candidates rejected safely: " + string.Join(", ", unavailable.OrderBy(k => k)));
        Check(found.Count == 24, "all 24 geological kinds have a native sample with a group");
    }

    private static void FinishGeology(MethodInfo stamp, TerrainChunk chunk, ITerrainContentsGenerator native,
        int seed, TerrainGenerationMode mode, Subsystem ledger)
    {
        NativePasses(native, chunk);
        object pending = stamp.Invoke(null, new object[] { chunk, native, seed, mode, ledger });
        native.GenerateChunkContentsPass4(chunk);
        Call("Geology.GeologyTerrain", "Finish", chunk, native, seed, mode);
        if (pending != null) Invoke(pending, "Finish", chunk, ledger);
    }

    private static void OldAndMined(Func<TerrainGenerationMode, int, SubsystemTerrain> fixture, int seed,
        TerrainGenerationMode mode, TerrainChunk anchor, TerrainChunk other, Subsystem ledger, MethodInfo stamp)
    {
        var saved = new ValuesDictionary();
        ledger.Save(saved);
        Check(saved.GetValue<ValuesDictionary>("MiracleSites").Count != 0, "admission survives the save boundary");
        var oldWorld = fixture(mode, seed);
        oldWorld.TerrainSerializer.m_storage.Save(other.Coords, new byte[0], 0);
        var native = new TerrainContentsGenerator24(oldWorld);
        TerrainChunk oldAnchor = Chunk(oldWorld.Terrain, anchor.Origin);
        FinishGeology(stamp, oldAnchor, native, seed, mode, Ledger(oldWorld, new ValuesDictionary()));
        Check(Cells(oldAnchor).Count == 0, "one old saved slice prevents a new prize");

        var resumed = fixture(mode, seed);
        resumed.TerrainSerializer.m_storage.Save(other.Coords, new byte[0], 0);
        var resumedNative = new TerrainContentsGenerator24(resumed);
        TerrainChunk resumedAnchor = Chunk(resumed.Terrain, anchor.Origin);
        Subsystem resumedLedger = Ledger(resumed, saved);
        FinishGeology(stamp, resumedAnchor, resumedNative, seed, mode, resumedLedger);
        Check(Cells(resumedAnchor).Count == Cells(anchor).Count, "a continuing new site keeps its one saved reservation");
        foreach (Point3 p in Cells(resumedAnchor)) resumedAnchor.SetCellValueFast(p.X, p.Y, p.Z, 0);
        resumedAnchor.IsLoaded = true;
        stamp.Invoke(null, new object[] { resumedAnchor, resumedNative, seed, mode, resumedLedger });
        Check(Cells(resumedAnchor).Count == 0, "loading a harvested chunk does not replenish the group");
    }

    private static void LightLandmark()
    {
        var native = new Flat(80);
        using (var terrain = new Terrain())
        {
            int found = 0;
            for (int x = -18; x <= 18; x++)
            for (int z = -6; z <= 6; z++)
            {
                TerrainChunk chunk = terrain.AllocateChunk(x, z);
                native.GenerateChunkContentsPass4(chunk);
                Call("Landmarks.NaturalLandmarks", "GenerateWithMiracles", chunk, native, 167537, TerrainGenerationMode.Continent, true);
                int count = Cells(chunk).Count;
                if (count == 0) continue;
                Verify(chunk, 1, true, "small landmark");
                found++;
            }
            Check(found > 0, "ordinary landmarks can spawn one prize");
        }
    }

    private static void BlockedAndBank()
    {
        var native = new Flat(80);
        using (var terrain = new Terrain())
        {
            TerrainChunk chunk = terrain.AllocateChunk(-1, 0);
            native.GenerateChunkContentsPass4(chunk);
            var plan = new Dictionary<Point3, int>
            {
                { new Point3(7, 80, 8), GraniteBlock.Index },
                { new Point3(8, 80, 8), GraniteBlock.Index }
            };
            Check(Call("Miracles.MiracleDeposit", "Choose", chunk, plan, 3, false, new Point3(8, 80, 8)) == null &&
                plan.Count == 2 && Cells(chunk).Count == 0, "an incomplete candidate never writes a partial three-block group");

            object landmark = Make("Landmarks.LandmarkTerrain", chunk, native, 5, 0, 0);
            object bank = Make("Landmarks.LandmarkPlan", landmark);
            Type tree = TypeOf("SpecialTrees.TreeSpecies");
            object sakura = tree.GetField("Sakura", Static).GetValue(null);
            int root = (int)tree.GetField("RootFlag", Static).GetRawConstantValue();
            var empty = new Func<int, bool>(block => block == 0);
            Check((bool)Invoke(bank, "Set", new Point2(8, 8), 81, Terrain.MakeBlockValue(Read<int>(sakura, "Wood"), 0, root), empty),
                "native Sakura-bank fixture has a planted root");
            Check((bool)Invoke(bank, "AddMiracle"), "Sakura creek with no masonry terrace still has a bank deposit");
            Invoke(bank, "Commit");
            Verify(chunk, 1, true, "Sakura creek bank");
            Check(chunk.GetCellContentsFast(8, 81, 8) == Read<int>(sakura, "Wood"), "bank deposit preserves trunk");
        }
    }

    private static void Scenery(Func<TerrainGenerationMode, int, SubsystemTerrain> fixture)
    {
        const int seed = 20261122;
        Type rules = TypeOf("Scenery.SceneryRules"), siteType = TypeOf("Scenery.ScenerySite");
        Type adapter = TypeOf("Scenery.SceneryGenerator");
        var sites = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(siteType));
        MethodInfo visit = rules.GetMethod("VisitSites", Static);
        MethodInfo stamp = adapter.GetMethod("GenerateWithMiracles", Static);
        object blocks = adapter.GetMethod("CreateBlockSet", Static).Invoke(null, null);
        foreach (string kind in new[] { "Shipwreck", "Airship", "SkyIsland" })
        {
            var native = new Flat(kind == "Shipwreck" ? 49 : 80);
            Func<int, int, float> height = (x, z) => native.CalculateHeight(x, z);
            object found = null;
            for (int z = -60; z <= 60 && found == null; z++)
            for (int x = -60; x <= 60 && found == null; x++)
            {
                visit.Invoke(null, new object[] { seed, x, z, 64, height, sites });
                foreach (object site in sites)
                    if (Read<object>(site, "Kind").ToString() == kind) { found = site; break; }
            }
            Check(found != null, kind + " exists with production selection");
            object group = adapter.GetMethod("FindDeposit", Static).Invoke(null, new[] { native, found, blocks });
            Check(group != null, kind + " has a safe boarding reward");
            var world = fixture(TerrainGenerationMode.Continent, seed);
            TerrainChunk chunk = Chunk(world.Terrain, Origin(group));
            native.GenerateChunkContentsPass4(chunk);
            Subsystem ledger = Ledger(world,new ValuesDictionary());
            stamp.Invoke(null, new object[] { chunk, native, seed, null, ledger });
            Verify(chunk, 1, false, kind);
            if (kind != "SkyIsland") continue;
            var state = new ValuesDictionary();
            ledger.Save(state);
            Check(chunk.Cells.Any(v => Terrain.ExtractContents(v) == 835),"fresh island uses new turf");
            foreach (bool restore in new[]{false,true})
            {
                var next = fixture(TerrainGenerationMode.Continent,seed);
                next.TerrainSerializer.m_storage.Save(chunk.Coords + new Point2(1,0), new byte[0],0);
                var slice = Chunk(next.Terrain,chunk.Origin);
                native.GenerateChunkContentsPass4(slice);
                stamp.Invoke(null,new object[]{slice,native,seed,null,Ledger(next,restore ? state : new ValuesDictionary())});
                if (restore) Check(slice.Cells.SequenceEqual(chunk.Cells),"new island resumes exactly after another chunk saved");
                else
                {
                    Check(!slice.Cells.Any(v => Terrain.ExtractContents(v) >= 835 && Terrain.ExtractContents(v) <= 840),
                        "legacy slice cannot acquire expanded terrain");
                    Check(slice.Cells.Any(v => Terrain.ExtractContents(v)==880),"legacy slice still loads its cloudstone");
                }
            }
        }
    }

    private sealed class Flat : ITerrainContentsGenerator
    {
        private readonly int height;
        internal Flat(int height) { this.height = height; }
        public int OceanLevel { get { return 64; } }
        public Vector3 FindCoarseSpawnPosition() { return new Vector3(0, height, 0); }
        public float CalculateOceanShoreDistance(float x, float z) { return height > 64 ? 40 : -20; }
        public float CalculateHeight(float x, float z) { return height; }
        public int CalculateHumidity(float x, float z) { return 9; }
        public int CalculateTemperature(float x, float z) { return 10; }
        public float CalculateMountainRangeFactor(float x, float z) { return 0; }
        public void GenerateChunkContentsPass1(TerrainChunk chunk) { }
        public void GenerateChunkContentsPass2(TerrainChunk chunk) { }
        public void GenerateChunkContentsPass3(TerrainChunk chunk) { }
        public void GenerateChunkContentsPass4(TerrainChunk chunk)
        {
            for (int z = 0; z < 16; z++)
            for (int x = 0; x < 16; x++)
            {
                chunk.SetTemperatureFast(x, z, 10);
                chunk.SetHumidityFast(x, z, 9);
                for (int y = height - 16; y < height; y++) chunk.SetCellValueFast(x, y, z, GraniteBlock.Index);
                chunk.SetCellValueFast(x, height, z, height > 64 ? GrassBlock.Index : SandBlock.Index);
                for (int y = height + 1; y <= 64; y++) chunk.SetCellValueFast(x, y, z, WaterBlock.Index);
            }
        }
    }
}
