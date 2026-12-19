using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using Engine;
using Game;
using Game.NetWork;
using GameEntitySystem;
using TemplatesDatabase;

public static class PyramidNativeProbe
{
    public delegate SubsystemTerrain Fixture(GameDatabase db, TerrainGenerationMode mode, out Project project,
        out SubsystemBlockBehavior palace, int seed);

    private const BindingFlags Instance = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
    private const BindingFlags Static = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static;
    private const int MechanismId = 1023, Full = (1 << 25) - 1;
    private const string SeedText = "SunPyramid";
    private static readonly Point3[] SealPoints =
    {
        new Point3(11, 2, 25), new Point3(67, 2, 37), new Point3(39, 19, 25)
    };
    private static readonly Point2[] Directions =
    {
        new Point2(1, 0), new Point2(-1, 0), new Point2(0, 1), new Point2(0, -1)
    };
    private static Type siteType, layoutType, stateType, runtimeType, packetType;
    private static int checks;

    public static void Run(Assembly mod, GameDatabase database, Fixture fixture)
    {
        CommonLib.WorkType = WorkType.Local;
        siteType = TypeOf(mod, "PyramidSite");
        layoutType = TypeOf(mod, "PyramidLayout");
        stateType = TypeOf(mod, "PyramidState");
        runtimeType = TypeOf(mod, "SubsystemPyramid");
        packetType = TypeOf(mod, "PyramidPackage");
        Validation(mod, database);
        StateCases(mod);
        var site = Create(siteType, new Point2(0, 0), 72, 0, 953);
        LayoutRoutes(site);
        MazeCases();
        int seed = SeedText.Select((c, i) => c * (1 + 29 * i)).Sum();
        GenerateWorlds(database, fixture, seed);
        HauntedCases(database, fixture, seed);
        MonumentInteraction(database, fixture, seed);
        LegacyDecor(database, fixture, seed);
        Reward(database, fixture, seed, WorkType.Local);
        Reward(database, fixture, seed, WorkType.Server);
        Console.WriteLine("Pyramid fixed target: " + checks + " checks passed.");
    }

    private static Type TypeOf(Assembly mod, string name) { return mod.GetType("SCIEPort.Features.Pyramid." + name, true); }
    private static object Create(Type type, params object[] args) { return Activator.CreateInstance(type, Instance, null, args, null); }
    private static T Field<T>(object target, string name) { return (T)target.GetType().GetField(name, Instance).GetValue(target); }
    private static T Property<T>(object target, string name) { return (T)target.GetType().GetProperty(name, Instance).GetValue(target); }
    private static object Call(object target, string name, params object[] args)
    {
        return target.GetType().GetMethod(name, Instance).Invoke(target, args);
    }
    private static int Value(int data) { return Terrain.MakeBlockValue(MechanismId, 0, data); }
    private static void Check(bool condition, string reason)
    {
        checks++;
        if (!condition) throw new InvalidOperationException("Pyramid: " + reason);
    }

    private static void Validation(Assembly mod, GameDatabase database)
    {
        var block = BlocksManager.Blocks[MechanismId];
        Check(block.GetType() == TypeOf(mod, "PyramidMechanismBlock") && !block.GetCreativeValues().Any() &&
            block.GetCategory(Value(0)) == "SCIEPort.Structures", "registered world-only mechanism");
        var decor = BlocksManager.Blocks[886];
        Check(block.GetEmittedLightAmount(Value(11)) == 9 && block.GetEmittedLightAmount(Value(16)) == 7 &&
            block.GetEmittedLightAmount(Value(15)) == 6 && block.GetEmittedLightAmount(Value(14)) == 3 &&
            block.GetEmittedLightAmount(Value(13)) == 3 && block.GetEmittedLightAmount(Value(3)) == 7 &&
            block.GetEmittedLightAmount(Value(6)) == 4, "dimmer stone lights and markings");
        Check(decor.GetEmittedLightAmount(Terrain.MakeBlockValue(886, 0, 134)) == 8 &&
            decor.GetEmittedLightAmount(Terrain.MakeBlockValue(886, 0, 139)) == 6 &&
            decor.GetEmittedLightAmount(Terrain.MakeBlockValue(886, 0, 11)) == 0, "dimmer native brazier lights");
        var unique = mod.GetTypes().Concat(typeof(Block).Assembly.GetTypes()).Where(t => !t.IsAbstract && t.IsSubclassOf(typeof(Block)))
            .Select(t => t.GetField("Index", Static | BindingFlags.DeclaredOnly))
            .Count(f => f != null && f.IsLiteral && (int)f.GetRawConstantValue() == MechanismId);
        Check(unique == 1, "contents ID is unique in both native and mod assemblies");
        for (int data = 0; data <= 12; data++)
        {
            int value = Terrain.ReplaceLight(Value(data), 15);
            Check(Terrain.ExtractContents(value) == MechanismId && Terrain.ExtractData(value) == data &&
                block.GetFaceTextureSlot(0, value) == data && block.IsInteractive(null, value) == (data < 3),
                "native 10-bit contents mask and intended DATA " + data);
        }
        foreach (string project in new[] { "Project", "GameProject" })
        {
            var values = new ValuesDictionary();
            values.PopulateFromDatabaseObject(database.Database.FindDatabaseObject(project, database.ProjectTemplateType, true));
            var runtime = values.GetValue<ValuesDictionary>("SCIEPortPyramid");
            Check(runtime.GetValue<string>("Class") == runtimeType.FullName &&
                values.ContainsKey("BlockEntities") && values.ContainsKey("Terrain"), project + " real XDB member");
        }
        foreach (string name in new[] { "MalePlayer", "FemalePlayer" })
        {
            var values = new ValuesDictionary();
            values.PopulateFromDatabaseObject(database.Database.FindDatabaseObject(name, database.EntityTemplateType, true));
            var body = new ComponentBody { BoxSize = values.GetValue<ValuesDictionary>("Body").GetValue<Vector3>("BoxSize") };
            Check(body.StanceBoxSize.Y > 1f, name + " cannot stand through a one-cell entrance");
            body.m_crouchFactor = 1f;
            Check(body.StanceBoxSize.Y < 1f && body.StanceBoxSize.X < 1f && body.StanceBoxSize.Z < 1f,
                name + " has native one-cell crouch clearance");
        }
        var packet = (IPackage)Create(packetType);
        var allIds = typeof(IPackage).Assembly.GetTypes().Concat(mod.GetTypes())
            .Where(t => !t.IsAbstract && !t.IsInterface && typeof(IPackage).IsAssignableFrom(t))
            .Select(t => ((IPackage)FormatterServices.GetUninitializedObject(t)).ID);
        Check(packet.ID == 234 && allIds.Count(id => id == packet.ID) == 1, "unique packet ID");
        var expected = new Point3(-113, 77, 175);
        TidePalaceProbe.Put(packet, "Point", expected);
        using (var writer = new PackageStreamWriter())
        {
            packet.WriteData(writer);
            Check(writer.BaseStream.Length == 12, "fixed native point payload");
            var copy = (IPackage)Create(packetType);
            using (var reader = new PackageStreamReader(writer.Data())) copy.ReadData(reader);
            Check(Field<Point3>(copy, "Point") == expected, "native signed coordinates round trip");
        }
    }

    private static void StateCases(Assembly mod)
    {
        var loot = TypeOf(mod, "PyramidLoot");
        var draw = (Func<Game.Random, int>)loot.GetMethod("Draw", Static).CreateDelegate(typeof(Func<Game.Random, int>));
        var eligible = (Func<int, bool>)loot.GetMethod("IsEligible", Static).CreateDelegate(typeof(Func<int, bool>));
        var valid = (Func<int, bool>)loot.GetMethod("IsRegistered", Static).CreateDelegate(typeof(Func<int, bool>));
        var pool = Enumerable.Range(0, BlocksManager.Blocks.Length)
            .Where(id => id != 951 && BlocksManager.Blocks[id].DefaultCategory == "SCIEPort.Artifacts").ToArray();
        Check(pool.SequenceEqual(Enumerable.Range(0, BlocksManager.Blocks.Length).Where(eligible)) &&
            pool.Length == 9 && !eligible(951), "pool is every registered artifact except Poseidon");
        Check(pool.All(valid), "all rewards validate the actual registered block and single-slot support");
        var random = new Game.Random(43512);
        var counts = new Dictionary<int, int>();
        for (int i = 0; i < 9000; i++)
        {
            int id = draw(random);
            Check(eligible(id), "draw excludes Poseidon and non-artifact blocks");
            counts[id] = counts.ContainsKey(id) ? counts[id] + 1 : 1;
        }
        Check(counts.Count == 9 && counts.Values.All(count => count >= 850 && count <= 1150), "balanced fixed-seed sample");
        for (int order = 0; order < 6; order++)
        {
            var site = Create(siteType, new Point2(-80, -80), 72, order, 952);
            var state = Create(stateType, site, Full - 1, 0, false, 0);
            int[] pattern = Enumerable.Range(0, 3).Select(step => (int)Call(site, "SealAt", step)).ToArray();
            Check(pattern.Distinct().Count() == 3 && !(bool)Call(state, "Press", pattern[0]), "incomplete site cannot progress");
            TidePalaceProbe.Put(state, "Slices", Full);
            Check((bool)Call(state, "Press", pattern[0]) && (bool)Call(state, "Press", pattern[2]) &&
                Property<int>(state, "Progress") == 0, "wrong next seal resets the sequence");
            foreach (int seal in pattern) Check((bool)Call(state, "Press", seal), "correct seal advances");
            Check(Property<bool>(state, "Solved") && !(bool)Call(state, "Press", pattern[0]), "completion latches");
            Call(state, "MarkStocked");
            Check(Property<bool>(state, "Stocked"), "once-only stocking ledger");
        }
    }

    private static void LayoutRoutes(object site)
    {
        var planned = Plan(site);
        Func<Point3, int> at = point =>
        {
            if (point.X < 0 || point.X >= 80 || point.Z < 0 || point.Z >= 80 || point.Y < -14) return SandstoneBlock.Index;
            if (point.Y > 36) return 0;
            int value = planned(point);
            return value == -2 || (value == -1 && point.Y < 0) ? SandstoneBlock.Index : Math.Max(0, value);
        };
        Check(at(new Point3(39, 36, 39)) == Value(12), "36-block sandstone pyramid summit");
        for (int index = 0; index < 3; index++)
            Check(at(SealPoints[index]) == Value(index) && at(new Point3(36 + index * 3, 6, 43)) == Value(6 + index),
                "matching seal and mural symbol");

        var entry = new Point3(40, 1, 8);
        Check(Distance(at, entry, new Point3(40, 1, 21), false, false, 36) >= 1, "front gate connects to the main hall");
        var bridge = new Point3(26, 1, 26);
        var west = new Point3(12, 1, 25);
        Check(Distance(at, bridge, west, false, false, 8) < 0, "west seal cannot be reached by just walking across gaps");
        Check(Distance(at, bridge, west, true, false, 8) >= 4, "west seal uses short jumps across bridge pillars");
        Check(Distance(at, new Point3(20, -4, 29), bridge, false, false, 8) >= 0, "bridge pit has walkable recovery steps");
        Check(Distance(at, entry, new Point3(67, 1, 35), false, false, 9) >= 55, "east labyrinth requires navigating alternating corridors");
        Check(Distance(at, entry, new Point3(41, 18, 26), false, false, 24) >= 30, "two flights reach the upper seal");
        var altar = new Point3(40, -9, 64);
        Check(Distance(at, entry, altar, false, false, 11) < 0, "closed gate blocks the underground chamber");
        Check(Distance(at, entry, altar, false, true, 11) >= 40, "opening the gate exposes a continuous staircase to the altar");
    }

    private static Func<Point3, int> Plan(object site, bool reverse = false)
    {
        var slices = new Func<int, int, int, int>[5, 5];
        Point2 origin = Field<Point2>(site, "Origin");
        for (int i = 0; i < 25; i++)
        {
            int index = reverse ? 24 - i : i;
            int x = index % 5, z = index / 5;
            var layout = Create(layoutType, site, new Point2(origin.X + x * 16, origin.Y + z * 16));
            slices[x, z] = (Func<int, int, int, int>)layoutType.GetMethod("At", Instance)
                .CreateDelegate(typeof(Func<int, int, int, int>), layout);
        }
        return p => p.X < 0 || p.X >= 80 || p.Z < 0 || p.Z >= 80 || p.Y < -14 || p.Y > 36
            ? -1 : slices[p.X >> 4, p.Z >> 4](p.X & 15, p.Y, p.Z & 15);
    }

    private static readonly Point3 MazeDoor = new Point3(37, 1, 12);
    private static readonly Point3 TombDoor = new Point3(37, 1, 10);
    private static readonly Point3 PointedDoor = new Point3(37, 1, 11);
    private static readonly Point3 MazeAltar = new Point3(61, -10, 64);
    private static readonly Point3[] Neighbors =
    {
        new Point3(1, 0, 0), new Point3(-1, 0, 0), new Point3(0, 0, 1),
        new Point3(0, 0, -1), new Point3(0, 1, 0), new Point3(0, -1, 0)
    };

    private static bool InShell(Point3 p, bool tomb, bool pointed)
    {
        if (pointed)
        {
            if (p.Y < -14 || p.Y > 35 || p == TombDoor) return false;
            int depth = 35 - Math.Max(0, p.Y);
            return Math.Abs(p.X - 40) <= depth * 38 / 35 && Math.Abs(p.Z - 44) <= depth;
        }
        int edge = Math.Min(Math.Min(p.X - 5, 74 - p.X),
            Math.Min(p.Z - (tomb ? 10 : 12), (tomb ? 79 : 74) - p.Z));
        return edge >= 0 && p.Y >= -14 && p.Y <= 2 + edge;
    }

    private static int CheckMaze(Func<Point3, int> at, bool tomb = false, bool pointed = false,
        bool monumental = false, bool haunted = false, List<Point3> collapsed = null)
    {
        Point3 door = pointed ? PointedDoor : tomb ? TombDoor : MazeDoor;
        Check(at(door) == 0 && at(door + new Point3(0, 1, 0)) > 0 &&
            at(door + new Point3(0, -1, 0)) > 0, "one flat-floor crawl aperture");
        int holes = 0;
        for (int x = 2; x <= 78; x++)
        for (int z = 9; z <= 79; z++)
        for (int y = -14; y <= 36; y++)
        {
            var p = new Point3(x, y, z);
            if (!InShell(p, tomb, pointed)) continue;
            int value = at(p);
            if (Terrain.ExtractContents(value) == MechanismId)
            {
                int data = Terrain.ExtractData(value);
                if (data < 10 || data > (haunted ? 16 : 12))
                    throw new InvalidOperationException("Unexpected mechanism at " + p);
            }
            if (value != 0) continue;
            foreach (Point3 direction in Neighbors)
            {
                if (InShell(p + direction, tomb, pointed)) continue;
                if (p != door || direction != new Point3(0, 0, -1))
                    throw new InvalidOperationException("Maze opens through its shell at " + p);
                holes++;
            }
        }
        Check(holes == 1, "shell and basement enclose every passage except the north entrance");
        Check(at(MazeAltar) == Value(10), "deepest level has the single prize pedestal");

        var up = new Point3(0, 1, 0);
        Func<Point3, bool> stand = p => InShell(p, tomb, pointed) && at(p) == 0 && at(p - up) > 0 &&
            (p == door || (tomb && p == door + new Point3(0, 0, 1)) || at(p + up) == 0);
        var seen = new Dictionary<Point3, int> { { door, 0 } };
        var queue = new Queue<Point3>();
        queue.Enqueue(door);
        while (queue.Count > 0)
        {
            Point3 p = queue.Dequeue();
            foreach (Point2 direction in Directions)
            for (int y = -1; y <= 1; y++)
            {
                var target = p + new Point3(direction.X, y, direction.Y);
                if (!stand(target) || seen.ContainsKey(target)) continue;
                if ((y > 0 && at(p + up + up) != 0) || (y < 0 && at(target + up + up) != 0)) continue;
                seen.Add(target, seen[p] + 1);
                queue.Enqueue(target);
            }
        }
        for (int level = 0; level < 3; level++)
        for (int z = 0; z < 8; z++)
        for (int x = 0; x < 8; x++)
            Check(seen.ContainsKey(new Point3(19 + 6 * x, 1 - level * 6, 20 + 6 * z)), "every chamber connects to the entrance");
        if (monumental)
        {
            Check(seen.ContainsKey(new Point3(59, -11, 68)) && seen.ContainsKey(new Point3(62, -11, 68)) &&
                seen.ContainsKey(new Point3(60, -11, 70)), "both side aisles and rear of the coffin are accessible");
            var root = new Point3(60, -11, 67);
            for (int i = 0; i < 12; i++)
                Check(at(root + new Point3(i % 2, i / 6, i / 2 % 3)) == Terrain.MakeBlockValue(886, 0, 9 | (i << 10)),
                    "the generated coffin uses every cell of its authored footprint");
            for (int y = 0; y < 3; y++)
            {
                Check(at(new Point3(59, -11 + y, 61)) == Terrain.MakeBlockValue(886, 0, 10 | (y << 10)),
                    "left guardian is three cells high");
                Check(at(new Point3(63, -11 + y, 61)) == Terrain.MakeBlockValue(886, 0, 10 | (y << 10)),
                    "right guardian is three cells high");
            }
            Check(at(new Point3(58, -11, 65)) == Terrain.MakeBlockValue(886, 0, 11 | 128) &&
                at(new Point3(64, -11, 68)) == Terrain.MakeBlockValue(886, 0, 11),
                "only one rear brazier starts lit");
        }
        if (haunted)
        {
            Check(seen.Keys.Any(p => p.X == 35 && p.Y == 9 && p.Z >= 37 && p.Z <= 51),
                "west staircase reaches the upper sarcophagus");
            Check(seen.Keys.Any(p => p.X == 29 && p.Y == 6), "bridge fall has a return path");
            for (int layer = 0; layer < 3; layer++)
                Check(seen.Keys.Any(p => p.Z == 70 && p.X <= 46 && p.Y == 1 - layer * 6),
                    "side vault accessible on tier " + layer);
        }
        if (collapsed != null)
            foreach (Point3 tile in collapsed) Check(seen.ContainsKey(tile - up), "pit exit at " + tile);
        return seen[new Point3(61, -11, 62)];
    }

    private static void CheckPointedShell(Func<Point3, int> plan)
    {
        int previousWidth = 80, previousDepth = 80;
        for (int y = 0; y <= 35; y++)
        {
            int left = 80, right = -1, front = 80, back = -1, count = 0;
            for (int z = 0; z < 80; z++)
            for (int x = 0; x < 80; x++)
            {
                int value = plan(new Point3(x, y, z));
                if (value <= 0) continue;
                left = Math.Min(left, x);
                right = Math.Max(right, x);
                front = Math.Min(front, z);
                back = Math.Max(back, z);
                count++;
            }
            int width = right - left + 1, depth = back - front + 1;
            Check(left + right == 80 && front + back == 88 && width < previousWidth && depth < previousDepth,
                "course " + y + " recedes on all four faces around a fixed center");
            if (y == 0)
            {
                Check(width == 77 && depth == 71, "rectangular bottom course");
                for (int x = left; x <= right; x++)
                    Check(plan(new Point3(x, y, front)) > 0 && plan(new Point3(x, y, back)) > 0,
                        "bottom course has straight north and south edges");
                for (int z = front; z <= back; z++)
                    Check(plan(new Point3(left, y, z)) > 0 && plan(new Point3(right, y, z)) > 0,
                        "bottom course has straight east and west edges");
            }
            if (y == 35) Check(count == 1, "one-block summit");
            previousWidth = width;
            previousDepth = depth;
        }
        Check(plan(new Point3(40, 35, 44)) == LimestoneBlock.Index && plan(new Point3(40, 36, 44)) == -1,
            "centered limestone apex without a platform above");
    }

    private static void MazeCases()
    {
        var origin = new Point2(-80, -80);
        var oldMaze = Create(siteType, origin, 72, 0, 953, 68251, -10, false);
        Check(CheckMaze(Plan(oldMaze)) >= 350, "the 1.6 tomb record still draws its own layout");
        int min = int.MaxValue, max = 0;
        for (int seed = -12; seed <= 12; seed++)
        {
            var site = Create(siteType, origin, 72, 0, 953, 17321 * seed, 0, true, true);
            var plan = Plan(site);
            int route = CheckMaze(plan, true, true);
            min = Math.Min(min, route);
            max = Math.Max(max, route);
        }
        Check(CheckMaze(Plan(Create(siteType, origin, 72, 0, 953, 68251, -9, true)), true) >= 350,
            "legacy tomb keeps its original envelope and raised entrance");
        Check(min >= 350 && max > min, "three floors give long, seed-dependent routes, observed " + min + "–" + max);
        Console.WriteLine("Pyramid maze, 25 seeds: shortest walk to the vault is " + min + "–" + max + " moves.");

        var fixedSite = Create(siteType, origin, 72, 0, 953, 68251, 0, true, true);
        var forward = Plan(fixedSite);
        CheckPointedShell(forward);
        var reverse = Plan(fixedSite, true);
        for (int x = 0; x < 80; x++)
        for (int z = 0; z < 80; z++)
        for (int y = -14; y <= 36; y++)
        {
            var point = new Point3(x, y, z);
            if (forward(point) != reverse(point)) throw new InvalidOperationException("Order changed the maze at " + point);
        }
        Check(true, "a persisted seed gives identical voxels in reverse generation order");
        var chunk = new Terrain().AllocateChunk(-5, -5);
        chunk.SetCellValueFast(5, 72, 12, Value(10));
        var terrainType = TypeOf(runtimeType.Assembly, "PyramidTerrain");
        var prepare = terrainType.GetMethod("Prepare", Static);
        Check(prepare.Invoke(null, new[] { chunk, fixedSite }) == null && chunk.ModificationCounter == 0 &&
            chunk.GetCellValueFast(5, 72, 12) == Value(10) && chunk.GetCellValueFast(5, 73, 12) == 0,
            "foreign occupancy rejects the entire slice before the first write");
        chunk.SetCellValueFast(5, 72, 12, 0);
        object layout = prepare.Invoke(null, new[] { chunk, fixedSite });
        Check(layout != null, "prepared fresh native substrate");
        chunk.SetCellValueFast(5, 73, 12, SeaUrchinBlock.Index);
        var natural = terrainType.GetMethod("Natural", Static);
        Check(!(bool)natural.Invoke(null, new object[] { SeaUrchinBlock.Index }), "native bottom decoration reproduces old veto");
        terrainType.GetMethod("Write", Static).Invoke(null, new[] { chunk, fixedSite, layout });
        Check(chunk.GetCellValueFast(5, 73, 12) == SandstoneBlock.Index && chunk.ModificationCounter == 1,
            "native decoration between passes cannot veto an approved slice");
    }

    private static int Distance(Func<Point3, int> at, Point3 from, Point3 to, bool jump, bool open, int ceiling)
    {
        Func<int, bool> isAir = value => value == 0 || (open && value == Value(9));
        Func<Point3, bool> hasRoom = p => isAir(at(p)) && isAir(at(p + new Point3(0, 1, 0)));
        Func<Point3, bool> stand = p => p.Y >= -13 && p.Y <= ceiling &&
            !isAir(at(p + new Point3(0, -1, 0))) && hasRoom(p);
        var seen = new Dictionary<Point3, int> { { from, 0 } };
        var queue = new Queue<Point3>();
        queue.Enqueue(from);
        while (queue.Count > 0)
        {
            Point3 point = queue.Dequeue();
            if (point == to) return seen[point];
            foreach (var step in Directions)
            {
                var horizontal = new Point3(step.X, 0, step.Y);
                for (int y = -1; y <= 1; y++)
                {
                    var next = point + horizontal + new Point3(0, y, 0);
                    if (stand(next) && !seen.ContainsKey(next))
                    {
                        seen.Add(next, seen[point] + 1);
                        queue.Enqueue(next);
                    }
                }
                Point3 landing = point + horizontal + horizontal;
                if (jump && hasRoom(point + horizontal) && stand(landing) && !seen.ContainsKey(landing))
                {
                    seen.Add(landing, seen[point] + 2);
                    queue.Enqueue(landing);
                }
            }
        }
        return -1;
    }

    private static SubsystemBlockBehavior AddRuntime(SubsystemTerrain terrain)
    {
        var runtime = (SubsystemBlockBehavior)Create(runtimeType);
        TidePalaceProbe.Add(terrain.Project, runtime);
        runtime.Load(new ValuesDictionary());
        return runtime;
    }

    private static ITerrainContentsGenerator Generator(SubsystemTerrain terrain, TerrainGenerationMode mode)
    {
        if (mode == TerrainGenerationMode.Island)
            terrain.Project.FindSubsystem<SubsystemGameInfo>(true).WorldSettings.IslandSize = new Vector2(4096f, 4096f);
        return mode == TerrainGenerationMode.Better
            ? (ITerrainContentsGenerator)new TerrainContentsGeneratorBetter(terrain) : new TerrainContentsGenerator24(terrain);
    }

    private static void GenerateWorlds(GameDatabase database, Fixture fixture, int seed)
    {
        int originalSeed = seed;
        foreach (TerrainGenerationMode mode in new[] { TerrainGenerationMode.Continent, TerrainGenerationMode.Island, TerrainGenerationMode.Better })
        {
            seed = originalSeed;
            if (mode == TerrainGenerationMode.Island)
                seed = "IslandPyramid".Select((c, i) => c * (1 + 29 * i)).Sum();
            Project project;
            SubsystemBlockBehavior palace;
            var terrain = fixture(database, mode, out project, out palace, seed);
            var runtime = AddRuntime(terrain);
            var generator = Generator(terrain, mode);
            var wrapper = (ITerrainContentsGenerator)Create(runtimeType.Assembly.GetType("SCIEPort.Features.Plants.PlantTerrainGenerator", true),
                generator, project.FindSubsystem<SubsystemGameInfo>(true));
            var choose = siteType.GetMethod("Choose", Static);
            var sites = new List<object>();
            for (int z = -4; z < 12; z++)
            for (int x = -4; x < 12; x++)
            {
                object result = choose.Invoke(null, new object[] { generator, seed, new Point2(x, z) });
                if (result != null) sites.Add(result);
            }
            if (sites.Count == 0)
            {
                int climate = 0, ground = 0, free = 0;
                var checkGround = siteType.GetMethod("TryBase", Static);
                var checkGeology = siteType.GetMethod("OverlapsGeology", Static);
                for (int z = -4; z < 12; z++)
                for (int x = -4; x < 12; x++)
                for (int candidate = 0; candidate < 9; candidate++)
                {
                    int px = x * 384 + 64 + (candidate % 3) * 80, pz = z * 384 + 64 + (candidate / 3) * 80;
                    if (generator.CalculateTemperature(px + 40, pz + 40) >= 8 &&
                        generator.CalculateHumidity(px + 40, pz + 40) <= 6) climate++;
                    if (!(bool)checkGround.Invoke(null, new object[] { generator, px, pz, 0 })) continue;
                    ground++;
                    if (!(bool)checkGeology.Invoke(null, new object[] { generator, seed, new Point2(px, pz) })) free++;
                }
                Check(false, mode + " has no site. Climate " + climate + ", ground " + ground + ", free " + free);
            }
            object site = sites.OrderBy(s => Field<Point2>(s, "Origin").X * Field<Point2>(s, "Origin").X +
                Field<Point2>(s, "Origin").Y * Field<Point2>(s, "Origin").Y).First();
            Point2 origin = Field<Point2>(site, "Origin");
            int b = Field<int>(site, "BaseY");
            Console.WriteLine(mode + " Pyramid " + sites.Count + "/256, " + seed + " origin " + origin + ", deck " + b);
            var chunks = new List<TerrainChunk>();
            for (int z = 0; z < 5; z++)
            for (int x = 0; x < 5; x++)
            {
                var chunk = terrain.Terrain.AllocateChunk((origin.X >> 4) + x, (origin.Y >> 4) + z);
                generator.GenerateChunkContentsPass1(chunk);
                generator.GenerateChunkContentsPass2(chunk);
                generator.GenerateChunkContentsPass3(chunk);
                chunks.Add(chunk);
            }
            int maxFoundationExposure = 0;
            for (int z = 9; z <= 79; z++)
            for (int x = 2; x <= 78; x++)
            {
                if (x != 2 && x != 78 && z != 9 && z != 79) continue;
                var chunk = chunks[(z >> 4) * 5 + (x >> 4)];
                maxFoundationExposure = Math.Max(maxFoundationExposure, b - chunk.CalculateTopmostCellHeight(x & 15, z & 15));
            }
            Check(maxFoundationExposure <= 2, mode + " rim rests on native terrain, largest gap " + maxFoundationExposure);
            CommonLib.WorkType = WorkType.Client;
            Check(Call(runtime, "Prepare", chunks[0], generator, seed, mode) == null, "pure clients cannot generate");
            CommonLib.WorkType = WorkType.Local;
            chunks[0].IsLoaded = true;
            Check(Call(runtime, "Prepare", chunks[0], generator, seed, mode) == null &&
                chunks[0].ModificationCounter == 0, "already loaded chunk untouched");
            chunks[0].IsLoaded = false;
            var stored = (HashSet<Point2>)TidePalaceProbeStorage(terrain, "Existing");
            stored.Add(chunks[24].Coords);
            var blocker = (SubsystemBlockBehavior)Create(runtimeType);
            TidePalaceProbe.Add(project, blocker);
            blocker.Load(new ValuesDictionary());
            Check(Call(blocker, "Prepare", chunks[0], generator, seed, mode) == null, "saved neighbor rejects the footprint");
            stored.Clear();
            foreach (var chunk in chunks.AsEnumerable().Reverse()) wrapper.GenerateChunkContentsPass4(chunk);
            var records = Field<IDictionary>(runtime, "sites");
            int written = records.Count == 1 ? Field<int>(records.Values.Cast<object>().Single(), "Slices") : 0;
            Check(written == Full, mode + " wrote all 25 native slices through the real entry point. " +
                (written == Full ? string.Empty : RejectedSlices(site, b, written, chunks)));
            Check(terrain.Terrain.GetCellContents(origin.X + 40, b + 35, origin.Y + 44) == LimestoneBlock.Index &&
                terrain.Terrain.GetCellContents(origin.X + 39, b + 35, origin.Y + 44) == 0 &&
                terrain.Terrain.GetCellContents(origin.X + 40, b + 35, origin.Y + 45) == 0, "one-block limestone summit written");
            Func<Point3, int> at = p => Terrain.ReplaceLight(terrain.Terrain.GetCellValue(origin.X + p.X, b + p.Y, origin.Y + p.Z), 0);
            Check(Field<bool>(site, "Haunted") && CheckMaze(at, true, true, true, true) >= 350,
                mode + " long route works in actually generated terrain");
            Check(Field<bool>(site, "Dressed") && at(new Point3(60, -12, 67)) == MarbleBlock.Index &&
                Terrain.ExtractContents(at(new Point3(58, -10, 68))) == 886,
                "new sites add the burial aisle inlay and raised papyrus display");
            CheckGroundEntrance(origin, b, Field<int>(site, "ApproachFloor"), chunks);
            var display = (Point3)Call(site, "World", MazeAltar);
            Check(project.FindSubsystem<SubsystemBlockEntities>(true).GetBlockEntity(display.X, display.Y, display.Z) == null,
                "generation alone cannot create a reward inventory");
            FinishMazeReward(terrain, runtime, display, Field<int>(site, "RewardId"));
        }
    }

    private static void CheckGroundEntrance(Point2 origin, int baseY, int approachFloor, IList<TerrainChunk> chunks)
    {
        // New sites are anchored so the local y=1 doorway is flush with the desert in front of it.
        // The base is buried, so there is no approach floor to climb and no exterior stair to build.
        Check(approachFloor == 0, "no approach floor: pyramid sits on the desert");
        int doorway = baseY + TombDoor.Y;
        var front = chunks[2]; // chunk column containing the entrance (local x 32..47)
        int surface = front.CalculateTopmostCellHeight(TombDoor.X & 15, TombDoor.Z - 1);
        Check(Math.Abs(surface - doorway) <= 1,
            "doorway is flush with native ground at " + doorway + ", surface " + surface + ", origin " + origin);
        // No carved limestone stair tread may rise in front of the doorway: local z 0..9 keeps
        // native ground. (The old approach paved this strip with limestone; it is gone now.)
        for (int z = 0; z < TombDoor.Z; z++)
        for (int x = TombDoor.X - 2; x <= TombDoor.X + 2; x++)
        {
            int content = Terrain.ExtractContents(front.GetCellValueFast(x & 15, doorway, z));
            Check(content != LimestoneBlock.Index && content != MarbleBlock.Index && !(BlocksManager.Blocks[content] is StairsBlock),
                "no exterior stair tread at " + origin + " local " + x + "," + doorway + "," + z);
        }
    }

    private static void FinishMazeReward(SubsystemTerrain terrain, SubsystemBlockBehavior runtime, Point3 point, int reward)
    {
        terrain.m_subsystemBlockBehaviors = new SubsystemBlockBehaviors
        {
            m_blockBehaviorsByContents = Enumerable.Range(0, BlocksManager.Blocks.Length).Select(n => new SubsystemBlockBehavior[0]).ToArray()
        };
        var updater = (TerrainUpdater)FormatterServices.GetUninitializedObject(typeof(TerrainUpdater));
        TidePalaceProbe.Put(updater, "m_terrain", terrain.Terrain);
        TidePalaceProbe.Put(terrain, "<TerrainUpdater>k__BackingField", updater);
        var chunk = terrain.Terrain.GetChunkAtCell(point.X, point.Z);
        chunk.State = TerrainChunkState.Valid;
        object state = Field<IDictionary>(runtime, "sites").Values.Cast<object>().Single();
        var site = Field<object>(state, "Site");
        int bit = (int)Call(site, "ChunkBit", chunk.Origin);
        TidePalaceProbe.Put(state, "Slices", bit);
        runtime.OnChunkInitialized(chunk);
        ((IUpdateable)runtime).Update(0f);
        Check(Property<bool>(state, "Stocked"), "only the final chamber slice is needed for an artifact");
        var blockEntities = terrain.Project.FindSubsystem<SubsystemBlockEntities>(true);
        var chest = blockEntities.GetBlockEntity(point.X, point.Y, point.Z).Entity.FindComponent<ComponentChest>(true);
        Check(chest.GetSlotCount(0) == 1 && chest.GetSlotValue(0) == Terrain.MakeBlockValue(reward),
            "maze altar stocks once without a seal interaction");
        chest.RemoveSlotItems(0, 1);
        runtime.OnChunkInitialized(chunk);
        ((IUpdateable)runtime).Update(0f);
        Check(chest.GetSlotCount(0) == 0, "explored altar cannot restock");
        var values = new ValuesDictionary();
        runtime.Save(values);
        var saved = (ValuesDictionary)values.GetValue<ValuesDictionary>("Pyramids").Values.Single();
        Check(saved.ContainsKey("MazeSeed") && saved.ContainsKey("ApproachFloor") && saved.GetValue<bool>("Tomb") &&
            saved.GetValue<bool>("Pointed") && saved.GetValue<bool>("Monumental") && saved.GetValue<bool>("Dressed") &&
            saved.GetValue<bool>("Haunted") && saved.GetValue<int>("Progress") == 0 && saved.GetValue<bool>("Stocked"),
            "maze identity and treasure persist without legacy progress");
        runtime.Load(values);
        var restored = Field<IDictionary>(runtime, "sites").Values.Cast<object>().Single();
        Check(Field<bool>(Field<object>(restored, "Site"), "Pointed") &&
            Field<bool>(Field<object>(restored, "Site"), "Monumental") &&
            Field<bool>(Field<object>(restored, "Site"), "Dressed") &&
            Field<bool>(Field<object>(restored, "Site"), "Haunted") && Property<bool>(restored, "Stocked"),
            "a resumed site keeps its pointed shell and consumed reward");
    }

    private static void HauntedCases(GameDatabase database, Fixture fixture, int seed)
    {
        var origin = new Point2(0, 0);
        var old = Create(siteType, origin, 72, 0, 953, seed, 0, true, true, true, true);
        Check(!Field<bool>(old, "Haunted") && CheckMaze(Plan(old), true, true, true) >= 350,
            "pre-haunting dressed records keep their own graph and mechanism range");
        var trapAt = layoutType.GetMethod("TrapAt", Static);
        var up = new Point3(0, 1, 0);
        foreach (int key in new[] { seed, -68251, 0, 7723 })
        {
            object site = Create(siteType, origin, 72, 0, 953, key, 0, true, true, true, true, true);
            var plan = Plan(site);
            var reverse = Plan(site, true);
            var plates = new List<Point3>();
            var roots = new HashSet<Point3>();
            var fangs = new List<Point3>();
            int coffins = 0;
            for (int x = 0; x < 80; x++)
            for (int z = 0; z < 80; z++)
            for (int y = -14; y <= 36; y++)
            {
                var p = new Point3(x, y, z);
                int value = plan(p);
                if (value != reverse(p)) throw new InvalidOperationException("Haunted slice order at " + p);
                if (value == Terrain.MakeBlockValue(886, 0, 9)) coffins++;
                if (value != Value(13) && value != Value(14)) continue;
                object[] args = { site, p + new Point3(0, 72, 0), Terrain.ExtractData(value), new Point3() };
                Check((bool)trapAt.Invoke(null, args), "every generated trap has matching runtime coordinates");
                if (value == Value(14)) fangs.Add(p);
                else
                {
                    plates.Add(p);
                    roots.Add((Point3)args[3] - new Point3(0, 72, 0));
                    Check(plan(p - up) == 0 && plan(p - up - up) > 0, "two-cell shaft with a floor");
                }
            }
            Check(coffins == 5 && roots.Count > 0 && roots.Count * 4 == plates.Count && fangs.Count > 0,
                "complete four-tile traps, fang plates, three annexes, gallery and main coffin");
            Func<Point3, int> after = p => plan(p) == Value(13) ? 0 : plan(p);
            Check(CheckMaze(after, true, true, true, true, plates) >= 350, "all traps open, all rooms reachable");
            if (key == seed)
                foreach (WorkType role in new[] { WorkType.Local, WorkType.Server })
                    Pressure(database, fixture, seed, site, plan, roots.First(), fangs[0], role);
        }
    }

    private static void Pressure(GameDatabase database, Fixture fixture, int seed, object site,
        Func<Point3, int> plan, Point3 plate, Point3 fang, WorkType role)
    {
        Project project;
        SubsystemBlockBehavior palace;
        var terrain = fixture(database, TerrainGenerationMode.Continent, out project, out palace, seed);
        var runtime = AddRuntime(terrain);
        Field<IDictionary>(runtime, "sites").Add(new Point2(), Create(stateType, site, Full, 0, true, Full));
        terrain.m_subsystemBlockBehaviors = new SubsystemBlockBehaviors
        {
            m_blockBehaviorsByContents = Enumerable.Range(0, BlocksManager.Blocks.Length).Select(n => new SubsystemBlockBehavior[0]).ToArray()
        };
        terrain.m_subsystemBlockBehaviors.m_blockBehaviorsByContents[MechanismId] = new[] { runtime };
        var updater = (TerrainUpdater)FormatterServices.GetUninitializedObject(typeof(TerrainUpdater));
        TidePalaceProbe.Put(updater, "m_terrain", terrain.Terrain);
        TidePalaceProbe.Put(terrain, "<TerrainUpdater>k__BackingField", updater);
        var offset = new Point3(0, 72, 0);
        Point3[] cells = Enumerable.Range(0, 4).Select(i => plate + new Point3(i % 2, 0, i / 2)).ToArray();
        foreach (Point3 cell in cells)
        for (int h = 0; h <= 2; h++)
        {
            Point3 p = cell - new Point3(0, h, 0);
            Write(terrain.Terrain, p + offset, plan(p));
        }
        Write(terrain.Terrain, fang + offset, Value(14));
        var player = TidePalaceProbe.MakePlayer(project);
        player.m_subsystemPlayerStats = new SubsystemPlayerStats();
        player.ComponentHealth.m_componentCreature = player;
        player.ComponentBody = new ComponentBody { m_entity = player.Entity };
        project.FindSubsystem<SubsystemPlayers>(true).m_componentPlayers.Add(player);
        var time = project.FindSubsystem<SubsystemTime>(true);
        Func<Point3, int> read = p => Terrain.ReplaceLight(terrain.Terrain.GetCellValue(p.X, p.Y + 72, p.Z), 0);
        Action<double, Point3> tick = (seconds, p) =>
        {
            player.ComponentBody.Position = new Vector3(p + offset) + new Vector3(.5f, 1.01f, .5f);
            player.ComponentBody.StandingOnValue = read(p);
            time.m_gameTime += seconds;
            ((IUpdateable)runtime).Update((float)seconds);
        };
        try
        {
            CommonLib.WorkType = WorkType.Client;
            tick(.1, plate);
            tick(.4, fang);
            Check(read(plate) == Value(13) && read(fang) == Value(14) && player.ComponentHealth.Health == 1f,
                "client leaves traps and health alone");
            CommonLib.WorkType = role;
            tick(.1, plate);
            tick(.1, cells[3]);
            Check(cells.All(p => read(p) == Value(13)), role + " pressure delay");
            Write(terrain.Terrain, cells[2] + offset, MarbleBlock.Index);
            tick(.3, fang);
            Check(read(cells[2]) == MarbleBlock.Index && read(plate) == Value(13), "changed slab cancels the batch");
            Check(read(fang) == Value(17) && Math.Abs(player.ComponentHealth.Health - .88f) < .0001f, role + " curse");
            tick(.1, fang);
            Check(Math.Abs(player.ComponentHealth.Health - .88f) < .0001f, role + " spent curse cannot retrigger");
            Write(terrain.Terrain, cells[2] + offset, Value(13));
            tick(.1, cells[3]);
            tick(.4, fang);
            Check(cells.All(p => read(p) == 0), role + " a non-root step collapses exactly four plates");
        }
        finally { CommonLib.WorkType = WorkType.Local; }
    }

    private static string RejectedSlices(object site, int baseY, int written, IList<TerrainChunk> chunks)
    {
        var natural = (Func<int, bool>)TypeOf(runtimeType.Assembly, "PyramidTerrain").GetMethod("Natural", Static)
            .CreateDelegate(typeof(Func<int, bool>));
        var rejected = new List<string>();
        for (int i = 0; i < chunks.Count; i++)
        {
            if ((written & (1 << i)) != 0) continue;
            TerrainChunk chunk = chunks[i];
            object layout = Create(layoutType, site, chunk.Origin);
            var at = (Func<int, int, int, int>)layoutType.GetMethod("At", Instance)
                .CreateDelegate(typeof(Func<int, int, int, int>), layout);
            var types = new HashSet<string>();
            for (int x = 0; x < 16; x++)
            for (int z = 0; z < 16; z++)
            for (int y = -14; y <= 36; y++)
            {
                if (at(x, y, z) < 0) continue;
                int old = Terrain.ExtractContents(chunk.GetCellValueFast(x, baseY + y, z));
                if (!natural(old)) types.Add(old + "/" + BlocksManager.Blocks[old].GetType().Name);
            }
            rejected.Add(chunk.Origin + "=" + string.Join(",", types));
        }
        return string.Join(" ", rejected);
    }

    private static object TidePalaceProbeStorage(SubsystemTerrain terrain, string name)
    {
        return terrain.TerrainSerializer.m_storage.GetType().GetField(name, Instance).GetValue(terrain.TerrainSerializer.m_storage);
    }

    private static void MonumentInteraction(GameDatabase database, Fixture fixture, int seed)
    {
        Project project;
        SubsystemBlockBehavior palace;
        var terrain = fixture(database, TerrainGenerationMode.Continent, out project, out palace, seed);
        var runtime = AddRuntime(terrain);
        var decor = (SubsystemBlockBehavior)Create(TypeOf(runtimeType.Assembly, "SubsystemPyramidDecor"));
        TidePalaceProbe.Add(project, decor);
        decor.Load(new ValuesDictionary());
        terrain.m_subsystemBlockBehaviors = new SubsystemBlockBehaviors
        {
            m_blockBehaviorsByContents = Enumerable.Range(0, BlocksManager.Blocks.Length).Select(n => new SubsystemBlockBehavior[0]).ToArray()
        };
        terrain.m_subsystemBlockBehaviors.m_blockBehaviorsByContents[886] = new[] { decor };
        var updater = (TerrainUpdater)FormatterServices.GetUninitializedObject(typeof(TerrainUpdater));
        TidePalaceProbe.Put(updater, "m_terrain", terrain.Terrain);
        TidePalaceProbe.Put(terrain, "<TerrainUpdater>k__BackingField", updater);
        var site = Create(siteType, new Point2(0, 0), 72, 0, 948, seed, 0, true, true, true);
        object state = Create(stateType, site, Full, 0, true, 0);
        Field<IDictionary>(runtime, "sites").Add(new Point2(0, 0), state);
        var steps = Field<int[]>(state, "CoffinSteps");
        Point3 root = new Point3(60, 61, 67);
        var parts = new List<Point3>();
        for (int i = 0; i < 12; i++)
        {
            Point3 cell = root + new Point3(i % 2, i / 6, i / 2 % 3);
            parts.Add(cell);
            Write(terrain.Terrain, cell, Terrain.MakeBlockValue(886, 0, 9 | (i << 10)));
        }
        Point3 hit = parts[9];
        Point3 obstruction = hit + new Point3(1, 0, 0);
        int closed = Terrain.MakeBlockValue(886, 0, 9);
        int opened = Terrain.MakeBlockValue(886, 0, 9 | 128);
        var player = TidePalaceProbe.MakePlayer(project);
        player.ComponentCreatureModel.m_eyePosition = new Vector3(hit.X + 2.5f, hit.Y + .17f, hit.Z + .5f);
        var miner = new ComponentMiner { m_entity = player.Entity, ComponentPlayer = player };
        Action request = () =>
        {
            var result = new TerrainRaycastResult { CellFace = new CellFace(hit.X, hit.Y, hit.Z, 1),
                Value = terrain.Terrain.GetCellValue(hit.X, hit.Y, hit.Z) };
            Check(decor.OnInteract(result, miner), "the upper non-root piece accepts use");
            ((IUpdateable)runtime).Update(0f);
        };
        var settings = project.FindSubsystem<SubsystemGameInfo>(true).WorldSettings;
        var clock = project.FindSubsystem<SubsystemTime>(true);
        settings.GameMode = GameMode.Survival;
        SettingsManager.CreativeReach = 7.5f;
        player.ComponentCreatureModel.m_eyePosition = new Vector3(hit.X + 7, hit.Y + .2f, hit.Z + .5f);
        request();
        Check(steps[0] == 0, "survival keeps five-block reach");
        settings.GameMode = GameMode.Creative;
        Write(terrain.Terrain, obstruction, GraniteBlock.Index);
        request();
        Check(terrain.Terrain.GetCellValue(root.X, root.Y, root.Z) == closed, "coffin use is rejected through a wall");
        Check(steps.Length == 1 && steps[0] == 0, "a blocked interaction cannot awaken the old royal tomb");
        Write(terrain.Terrain, obstruction, 0);
        request();
        Check(terrain.Terrain.GetCellValue(root.X, root.Y, root.Z) == opened, "upper piece opens the root with native reach");
        Check(steps[0] == 1, "creative reaches beyond five blocks");
        request();
        Check(terrain.Terrain.GetCellValue(root.X, root.Y, root.Z) == opened, "one tap cannot immediately reclose");
        clock.m_gameTime += .4;
        SettingsManager.CreativeReach = 0f; // headless authority without local settings
        hit = parts[8]; // centre ray crosses part 9
        request();
        Check(terrain.Terrain.GetCellValue(root.X, root.Y, root.Z) == closed, "adjacent panel of same coffin is valid");
        SettingsManager.CreativeReach = 7.5f;
        clock.m_gameTime += .4;
        hit = parts[9];
        request();
        clock.m_gameTime += .4;
        CommonLib.WorkType = WorkType.Server;
        try
        {
            var networkProject = (ProjectNet)FormatterServices.GetUninitializedObject(typeof(ProjectNet));
            TidePalaceProbe.Put(networkProject, "m_subsystems", project.m_subsystems);
            var players = project.FindSubsystem<SubsystemPlayers>(true);
            var sender = new Client(player.PlayerGuid, null) { State = ClientState.ProjectLoaded };
            TidePalaceProbe.Put(sender, "<SubsystemPlayers>k__BackingField", players);
            TidePalaceProbe.Put(sender, "<ID>k__BackingField", (byte)7);
            CommonLib.Net.Clients[7] = sender;
            players.m_playersData.Add(player.PlayerData);
            var packet = (IPackage)Create(packetType);
            TidePalaceProbe.Put(packet, "Point", hit);
            packet.From = sender;
            packet.Handle(networkProject, CommonLib.Net, true);
            ((IUpdateable)runtime).Update(0f);
            Check(terrain.Terrain.GetCellValue(root.X, root.Y, root.Z) == closed, "the existing remote request closes the same root");
            Check(steps[0] == 1, "closing does not reset a wave");
            steps[0] = 0;
            clock.m_gameTime += .4;
            packet.Handle(networkProject, CommonLib.Net, true);
            ((IUpdateable)runtime).Update(0f);
            Check(steps[0] == 1, "a remote opening awakens the same root on the host");
        }
        finally { CommonLib.WorkType = WorkType.Local; }
        terrain.ChangeCell(hit.X, hit.Y, hit.Z, 0);
        Check(parts.All(p => terrain.Terrain.GetCellContents(p.X, p.Y, p.Z) == 0),
            "taking out any piece clears the generated coffin footprint");
    }

    private static void LegacyDecor(GameDatabase database, Fixture fixture, int seed)
    {
        Project project;
        SubsystemBlockBehavior palace;
        var terrain = fixture(database, TerrainGenerationMode.Continent, out project, out palace, seed);
        terrain.m_subsystemBlockBehaviors = new SubsystemBlockBehaviors
        {
            m_blockBehaviorsByContents = Enumerable.Range(0, BlocksManager.Blocks.Length).Select(n => new SubsystemBlockBehavior[0]).ToArray()
        };
        var updater = (TerrainUpdater)FormatterServices.GetUninitializedObject(typeof(TerrainUpdater));
        TidePalaceProbe.Put(updater, "m_terrain", terrain.Terrain);
        TidePalaceProbe.Put(terrain, "<TerrainUpdater>k__BackingField", updater);
        var runtime = AddRuntime(terrain);
        var row = new ValuesDictionary();
        row.SetValue("Origin", new Point2(0, 0));
        row.SetValue("Base", 72);
        row.SetValue("Order", 0);
        row.SetValue("Reward", 953);
        row.SetValue("MazeSeed", 68251);
        row.SetValue("Tomb", true);
        row.SetValue("Slices", Full);
        var records = new ValuesDictionary();
        records.SetValue("Pyramid0", row);
        var values = new ValuesDictionary();
        values.SetValue("Pyramids", records);
        runtime.Load(values);

        var brazier = new Point3(64, 61, 62);
        var unrelated = brazier + new Point3(0, 1, 0);
        var shelterPart = new Point3(58, 61, 64);
        Write(terrain.Terrain, brazier, Terrain.MakeBlockValue(947, 0, 6));
        Write(terrain.Terrain, unrelated, Terrain.MakeBlockValue(947, 0, 6));
        Write(terrain.Terrain, shelterPart, Terrain.MakeBlockValue(947, 0, 1));
        Write(terrain.Terrain, shelterPart + new Point3(0, 1, 0), Terrain.MakeBlockValue(947, 0, 65));
        foreach (Point3 point in new[] { brazier, shelterPart })
        {
            var chunk = terrain.Terrain.GetChunkAtCell(point.X, point.Z);
            chunk.IsLoaded = true;
            runtime.OnChunkInitialized(chunk);
        }
        Check(terrain.Terrain.GetCellValue(brazier.X, brazier.Y, brazier.Z) == Terrain.MakeBlockValue(886, 0, 6),
            "a known legacy brazier migrates while preserving its toggled state");
        Check(terrain.Terrain.GetCellContents(unrelated.X, unrelated.Y, unrelated.Z) == 947 &&
            terrain.Terrain.GetCellContents(shelterPart.X, shelterPart.Y, shelterPart.Z) == 947,
            "unrelated or shelter values using 947 are untouched");
    }

    private static void Reward(GameDatabase database, Fixture fixture, int seed, WorkType mode)
    {
        CommonLib.WorkType = mode;
        Project project;
        SubsystemBlockBehavior palace;
        var terrain = fixture(database, TerrainGenerationMode.Continent, out project, out palace, seed);
        var runtime = AddRuntime(terrain);
        terrain.m_subsystemBlockBehaviors = new SubsystemBlockBehaviors
        {
            m_blockBehaviorsByContents = Enumerable.Range(0, BlocksManager.Blocks.Length).Select(n => new SubsystemBlockBehavior[0]).ToArray()
        };
        var updater = (TerrainUpdater)FormatterServices.GetUninitializedObject(typeof(TerrainUpdater));
        TidePalaceProbe.Put(updater, "m_terrain", terrain.Terrain);
        TidePalaceProbe.Put(terrain, "<TerrainUpdater>k__BackingField", updater);
        var site = Create(siteType, new Point2(0, 0), 72, 0, mode == WorkType.Local ? 948 : 971);
        var state = Create(stateType, site, Full, 0, false, 0);
        Field<IDictionary>(runtime, "sites").Add(new Point2(0, 0), state);
        var entities = project.FindSubsystem<SubsystemBlockEntities>(true);
        var display = (Point3)Call(site, "World", new Point3(40, -9, 65));
        Write(terrain.Terrain, display, Value(10));
        var door = (Point3)Call(site, "World", new Point3(38, 1, 45));
        Write(terrain.Terrain, door, Value(9));
        var player = TidePalaceProbe.MakePlayer(project);
        var miner = new ComponentMiner { m_entity = player.Entity, ComponentPlayer = player };
        var networkProject = (ProjectNet)FormatterServices.GetUninitializedObject(typeof(ProjectNet));
        TidePalaceProbe.Put(networkProject, "m_subsystems", project.m_subsystems);
        var players = project.FindSubsystem<SubsystemPlayers>(true);
        var client = new Client(player.PlayerGuid, null) { State = ClientState.ProjectLoaded };
        TidePalaceProbe.Put(client, "<SubsystemPlayers>k__BackingField", players);
        TidePalaceProbe.Put(client, "<ID>k__BackingField", (byte)7);
        CommonLib.Net.Clients[7] = client;
        players.m_playersData.Add(player.PlayerData);
        var seals = SealPoints.Select(p => (Point3)Call(site, "World", p)).ToArray();
        for (int i = 0; i < seals.Length; i++) Write(terrain.Terrain, seals[i], Value(i));
        Action<int> click = index =>
        {
            Point3 p = seals[index];
            player.ComponentCreatureModel.m_eyePosition = new Vector3(p.X + .5f, p.Y + .5f, p.Z - 1.5f);
            if (mode == WorkType.Local)
            {
                var hit = new TerrainRaycastResult { CellFace = new CellFace(p.X, p.Y, p.Z, 2), Value = Value(index) };
                Check(runtime.OnInteract(hit, miner), "native local interaction accepted");
            }
            else
            {
                Check(client.PlayerData == player.PlayerData, "native client identity resolves current player");
                var packet = (IPackage)Create(packetType);
                TidePalaceProbe.Put(packet, "Point", p);
                packet.From = client;
                packet.Handle(networkProject, CommonLib.Net, true);
            }
            ((IUpdateable)runtime).Update(0f);
        };
        var wall = seals[0] + new Point3(0, 0, -1);
        Write(terrain.Terrain, wall, GraniteBlock.Index);
        click(0);
        Check(Property<int>(state, "Progress") == 0, "through-wall input rejected");
        Write(terrain.Terrain, wall, 0);
        click(0);
        click(2);
        Check(Property<int>(state, "Progress") == 0 && entities.GetBlockEntity(display.X, display.Y, display.Z) == null,
            "wrong seal resets, core still empty");
        click(0);
        click(1);
        Check(terrain.Terrain.GetCellValue(door.X, door.Y, door.Z) == Value(9) &&
            entities.GetBlockEntity(display.X, display.Y, display.Z) == null, "two seals leave the gate and empty core locked");
        click(2);
        var entity = entities.GetBlockEntity(display.X, display.Y, display.Z);
        Check(entity != null && terrain.Terrain.GetCellValue(door.X, door.Y, door.Z) == 0 && Property<bool>(state, "Stocked"),
            "third seal opens the gate and creates a real native display");
        var chest = entity.Entity.FindComponent<ComponentChest>(true);
        Check(chest.SlotsCount == 1 && chest.GetSlotCount(0) == 1 &&
            chest.GetSlotValue(0) == Terrain.MakeBlockValue(Field<int>(site, "RewardId")), "one real fixed artifact");
        chest.RemoveSlotItems(0, 1);
        Call(runtime, "Synchronize", state);
        Check(chest.GetSlotCount(0) == 0, "empty chest cannot restock");
        project.RemoveEntity(entity.Entity, true);
        Write(terrain.Terrain, display, 0);
        var save = new ValuesDictionary();
        runtime.Save(save);
        var reloaded = (SubsystemBlockBehavior)Create(runtimeType);
        TidePalaceProbe.Add(project, reloaded);
        reloaded.Load(save);
        var restored = Field<IDictionary>(reloaded, "sites")[new Point2(0, 0)];
        Call(reloaded, "Synchronize", restored);
        Check(Property<bool>(restored, "Stocked") && Field<int>(Field<object>(restored, "Site"), "RewardId") == Field<int>(site, "RewardId") &&
            entities.GetBlockEntity(display.X, display.Y, display.Z) == null, "restored claim and stable prize survive removal and reload");
    }

    private static void Write(Terrain terrain, Point3 point, int value)
    {
        var chunk = terrain.GetChunkAtCell(point.X, point.Z) ?? terrain.AllocateChunk(point.X >> 4, point.Z >> 4);
        chunk.State = TerrainChunkState.Valid;
        terrain.SetCellValueFast(point.X, point.Y, point.Z, value);
    }
}
