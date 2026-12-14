using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using Engine;
using Engine.Graphics;
using Engine.Media;
using Game;
using Game.NetWork;
using GameEntitySystem;
using ZipArchive = System.IO.Compression.ZipArchive;

// Real x25.01.17 content, bone hierarchy, terrain, package streams and handlers, without a live network or world.
public static class PianoSeatingProbe
{
    const BindingFlags F = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;
    static Assembly mod;
    static int checks;
    static Type Home(string name) { return mod.GetType("SCIEPort.Features.Home." + name, true); }
    static object Field(object obj, string name) { return obj.GetType().GetField(name, F).GetValue(obj); }
    static object Call(object obj, string name, params object[] args)
    { return (obj as Type ?? obj.GetType()).GetMethod(name, F).Invoke(obj is Type ? null : obj, args); }
    static void Check(bool ok, string reason)
    { checks++; if (!ok) throw new Exception("Piano seating: " + reason); }
    static void Set(object obj, string name, object value)
    {
        for (Type t = obj.GetType(); t != null; t = t.BaseType)
        {
            var field = t.GetField(name, F) ?? t.GetField("<" + name + ">k__BackingField", F);
            if (field != null) { field.SetValue(obj, value); return; }
        }
        throw new Exception(name);
    }
    static T Bare<T>() { return (T)FormatterServices.GetUninitializedObject(typeof(T)); }

    public static void Run(Assembly assembly, ZipArchive zip)
    {
        mod = assembly;
        var thread = typeof(Dispatcher).GetField("m_mainThreadId", F);
        object previousThread = thread.GetValue(null);
        var cache = (IDictionary)typeof(ContentManager).GetField("Caches", F).GetValue(null);
        object oldFont = cache["Fonts/Pericles"];
        var oldHooks = ModsManager.ModHooks;
        var oldNet = CommonLib.Net;
        var oldRole = CommonLib.WorkType;
        var blocks = (Block[])BlocksManager.Blocks.Clone();
        try
        {
            thread.SetValue(null, Environment.CurrentManagedThreadId);
            cache["Fonts/Pericles"] = new List<object> { PianoNativeProbe.Metrics(zip) };
            ModsManager.ModHooks = new Dictionary<string, ModsManager.ModHook>();
            var piano = (Block)Activator.CreateInstance(Home("PianoBlock"));
            piano.BlockIndex = 826; piano.IsCollidable = true;
            BlocksManager.Blocks[0] = new AirBlock { IsCollidable = false };
            BlocksManager.Blocks[3] = new GraniteBlock { BlockIndex = 3, IsCollidable = true };
            BlocksManager.Blocks[826] = piano;
            var seat = Home("HomeSeatRules");
            Check((int)Call(seat, "Count", 826) == 1 && (int)Call(seat, "Count", 965) == 2, "seat counts");
            for (int i = 0; i < 16; i++)
            {
                Check((bool)Call(seat, "IsSeatValue", Terrain.MakeBlockValue(826, 0, i)) == (i < 8), "only old piano or paired root is a seat");
                if (i >= 12) continue;
                var boxes = (BoundingBox[])Call(Home("HomeBlock"), "Boxes", 826, i / 4, i & 3, false, false);
                ((IDictionary)Home("HomeBlock").GetField("collisions", F).GetValue(piano))[i] = boxes;
            }
            Footprint(piano);
            foreach (string gender in new[] { "Male", "Female" })
            using (var stream = zip.GetEntry("Assets/Models/Human" + gender + ".dae").Open())
            using (var model = new Model())
            {
                var data = ModelData.Load(stream);
                foreach (var b in data.Bones)
                    model.NewBone(b.Name, b.Transform, b.ParentBoneIndex < 0 ? null : model.Bones[b.ParentBoneIndex]);
                var human = new ComponentHumanModel();
                human.SetModel(model);
                for (int turn = 0; turn < 8; turn++) Pose(human, data, turn);
                if (gender == "Male") Network(human);
            }
        }
        finally
        {
            thread.SetValue(null, previousThread);
            if (oldFont != null) cache["Fonts/Pericles"] = oldFont; else cache.Remove("Fonts/Pericles");
            blocks.CopyTo(BlocksManager.Blocks, 0);
            CommonLib.WorkType = oldRole; CommonLib.Net = oldNet; ModsManager.ModHooks = oldHooks;
        }
        Console.WriteLine("Piano seating: " + checks + " native bone, seat, packet and observer checks passed.");
    }

    static object Gesture(bool music, params int[] notes)
    {
        var held = new bool[128];
        foreach (int note in notes) held[48 + note] = true;
        return Call(Home("PianoGesture"), "Read", held, 48, 24, music);
    }

    private sealed class InterruptedWrite : SubsystemBlockBehavior
    {
        public override int[] HandledBlocks { get { return new int[] { 826 }; } }
        public override void OnBlockAdded(int value, int oldValue, int x, int y, int z)
        {
            if (Terrain.ExtractData(value) >= 8) throw new InvalidOperationException("interrupted piano part write");
        }
    }

    static void Footprint(Block piano)
    {
        var project = new Project();
        var runtime = (SubsystemBlockBehavior)Activator.CreateInstance(Home("SubsystemHomeFurniture"));
        var clock = new SubsystemTime { m_gameTime = 3 };
        var world = Bare<SubsystemTerrain>();
        var info = new SubsystemGameInfo { WorldSettings = Bare<WorldSettings>() };
        info.WorldSettings.DisableBlocks = string.Empty;
        var drops = new SubsystemPickables { m_subsystemGameInfo = info };
        foreach (Subsystem s in new Subsystem[] { world, info, runtime, clock, drops, new SubsystemPlayers(), new SubsystemBodies() })
        {
            project.m_subsystems.Add(s);
            Set(s, "m_project", project);
        }
        Set(runtime, "clock", clock);
        Set(runtime, "SubsystemTerrain", world);
        Set(runtime, "m_subsystemBlockEntities", new SubsystemBlockEntities());
        var net = CommonLib.Net = Bare<NetNode>();
        Set(net, "PendingPackages", new List<IPackage>());
        net.Clients = new Dictionary<int, Client>();
        world.m_subsystemPickables = drops;
        world.m_dropValues = new List<BlockDropValue>();
        world.m_modifiedCells = new Dictionary<Point3, bool>();
        world.m_subsystemBlockBehaviors = new SubsystemBlockBehaviors();
        var handlers = new SubsystemBlockBehavior[BlocksManager.Blocks.Length][];
        world.m_subsystemBlockBehaviors.m_blockBehaviorsByContents = handlers;
        for (int i = 0; i < handlers.Length; i++) handlers[i] = new SubsystemBlockBehavior[0];
        handlers[826] = new[] { runtime };
        using (var terrain = new Terrain())
        {
            Set(world, "Terrain", terrain);
            var updater = Bare<TerrainUpdater>();
            Set(updater, "m_terrain", terrain);
            Set(world, "TerrainUpdater", updater);
            var a = terrain.AllocateChunk(0, 0);
            var b = terrain.AllocateChunk(1, 0);
            Action ready = () => { a.State = b.State = TerrainChunkState.Valid; };
            Action tick = () => { ready(); clock.m_gameTime += .3; ((IUpdateable)runtime).Update(.03f); };
            Func<Point3, int> cell = at => terrain.GetCellValue(at.X, at.Y, at.Z);
            var root = new Point3(15, 64, 8);
            var part = new Point3(16, 64, 8);
            int value = Terrain.MakeBlockValue(826, 0, 4);
            int mate = Terrain.MakeBlockValue(826, 0, 8);
            var human = new ComponentHumanModel();
            var player = new ComponentPlayer { ComponentCreatureModel = human };
            var miner = new ComponentMiner { ComponentCreature = player };
            var hit = new TerrainRaycastResult { CellFace = new CellFace(15, 63, 8, 4) };
            var geo = Home("HomeExtensionGeometry");
            ready();
            foreach (int y in new[] { 0, 255 })
                Check(!(bool)Call(geo, "CanPlace", world, new Point3(15, y, 8), 0, 826), "invalid height");
            Check(!(bool)Call(geo, "CanPlace", world, new Point3(int.MaxValue, 64, 8), 0, 826), "bounded coordinates");
            CommonLib.WorkType = WorkType.Local;
            for (int turn = 0; turn < 4; turn++)
            {
                ready();
                human.m_eyeRotation = Quaternion.CreateFromAxisAngle(Vector3.UnitY, (turn + 2) * MathUtils.PI / 2);
                var other = root + (Point3)Call(geo, "Offset", turn, 1);
                int next = Terrain.MakeBlockValue(826, 0, 4 + turn);
                Check(piano.GetPlacementValue(world, miner, 826, hit).Value == next, "oriented two-cell placement");
                terrain.SetCellValueFast(other.X, other.Y, other.Z, 3);
                Check(piano.GetPlacementValue(world, miner, 826, hit).Value == 0, "obstruction blocks placement before consumption");
                terrain.SetCellValueFast(other.X, other.Y, other.Z, 0);
                world.ChangeCell(15, 64, 8, next);
                tick();
                Check(cell(root) == next && cell(other) == Terrain.MakeBlockValue(826, 0, 8 + turn), "owned secondary cell");
                ready();
                Check((bool)Call(runtime, "InteractionBelongsTo", root, 826, other), "line of sight can hit either half");
                var target = turn % 2 == 0 ? root : other;
                world.DestroyCell(1, target.X, target.Y, target.Z, 0, false, true);
                Check(cell(root) == 0 && cell(other) == 0 && drops.Pickables.Sum(d => d.Count) == turn + 1,
                    "one drop from either half during relighting");
            }
            CommonLib.WorkType = WorkType.Server;
            ready();
            b.State = TerrainChunkState.InvalidContents4;
            Check(!(bool)Call(geo, "CanPlace", world, root, 0, 826), "unfinished second chunk");
            ready();
            world.ChangeCell(15, 64, 8, value);
            world.ChangeCell(15, 64, 8, 0);
            tick();
            Check(cell(part) == 0 && drops.Pickables.Count == 4, "cancelled root never writes secondary");
            world.ChangeCell(15, 64, 8, value);
            terrain.SetCellValueFast(16, 64, 8, 3);
            tick();
            Check(cell(root) == 0 && cell(part) == 3 && drops.Pickables.Count == 5, "late obstruction preserved and root refunded");
            world.ChangeCell(15, 64, 8, 826);
            runtime.OnBlockGenerated(826, 15, 64, 8, true);
            tick();
            Check(cell(root) == 826 && cell(part) == 3, "legacy piano never expands on reload");
            world.ChangeCell(15, 64, 8, 0);
            terrain.SetCellValueFast(16, 64, 8, 0);
            handlers[826] = new SubsystemBlockBehavior[] { runtime, new InterruptedWrite() };
            world.ChangeCell(15, 64, 8, value);
            tick();
            handlers[826] = new[] { runtime };
            Check(cell(root) == 0 && cell(part) == 0 && drops.Pickables.Count == 6, "interruption rolls back both cells exactly once");
            world.ChangeCell(15, 64, 8, value);
            tick();
            ready();
            world.DestroyCell(1, 16, 64, 8, 0, false, true);
            Check(cell(root) == 0 && cell(part) == 0 && drops.Pickables.Count == 7, "cross-chunk secondary removal on host");
            terrain.SetCellValueFast(15, 64, 8, 826);
            terrain.SetCellValueFast(16, 64, 8, mate);
            runtime.OnBlockGenerated(mate, 16, 64, 8, true);
            a.State = TerrainChunkState.InvalidContents4;
            b.State = TerrainChunkState.Valid;
            ((IUpdateable)runtime).Update(.03f);
            Check(cell(part) == mate, "orphan checks wait for neighboring chunk");
            tick();
            Check(cell(root) == 826 && cell(part) == 0 && drops.Pickables.Count == 7, "orphan cannot bind to or drop a legacy piano");
            for (int i = 0; i < 140; i++) runtime.OnBlockGenerated(mate, 16, 64, 8, true);
            Check(((ICollection)Field(runtime, "pianoChecks")).Count == 128, "bounded validation queue");
            tick();
            Check(((ICollection)Field(runtime, "pianoChecks")).Count == 120, "eight validations per update");
            CommonLib.WorkType = WorkType.Client;
            world.ChangeCellNet(15, 64, 8, 0);
            world.ChangeCellNet(15, 64, 8, value);
            tick();
            Check(cell(part) == 0, "ordinary client waits for native paired update");
            world.ChangeCellNet(16, 64, 8, mate);
            world.ChangeCellNet(16, 64, 8, 0);
            tick();
            Check(cell(root) == value && drops.Pickables.Count == 7, "ordinary client never writes root or creates drops");
        }
    }

    static void Pose(ComponentHumanModel h, ModelData data, int turn)
    {
        var rules = Home("HomeSeatRules");
        int value = Terrain.MakeBlockValue(826, 0, turn);
        var at = (Vector3)Call(rules, "Position", new Point3(), value, 0);
        var yaw = (float)Call(rules, "Yaw", value, 0);
        var boxes = BlocksManager.Blocks[826].GetCustomCollisionBoxes(null, value);
        var bench = boxes.Last();
        bool paired = turn >= 4;
        turn &= 3;
        if (paired)
        {
            Point3 offset = (Point3)Call(Home("HomeExtensionGeometry"), "Offset", turn, 1);
            var opposite = BlocksManager.Blocks[826].GetCustomCollisionBoxes(null, Terrain.MakeBlockValue(826, 0, 8 + turn)).Last();
            Vector3 shift = new Vector3(offset.X, 0, offset.Z);
            bench = new BoundingBox(Vector3.Min(bench.Min, opposite.Min + shift), Vector3.Max(bench.Max, opposite.Max + shift));
            Check(Math.Abs(Math.Max(bench.Max.X - bench.Min.X, bench.Max.Z - bench.Min.Z) - .78f) < .0001f, "continuous paired bench");
        }
        Check(Vector3.Distance(new Vector3(at.X, bench.Max.Y, at.Z), new Vector3(
            (bench.Min.X + bench.Max.X) / 2, bench.Max.Y, (bench.Min.Z + bench.Max.Z) / 2)) < .001f &&
            at.Y > bench.Max.Y && at.Y - bench.Max.Y < .02f, "seat over cushion");
        var perf = Activator.CreateInstance(Home("PianoPerformance"), true);
        var local = Matrix.CreateTranslation(-.5f, 0, -.5f) * Matrix.CreateRotationY(-turn * MathUtils.PI / 2) *
            Matrix.CreateTranslation(.5f, 0, .5f);
        Action apply = () => {
            Call(perf, "Pose", h, at, yaw);
            h.ProcessBoneHierarchy(h.m_bodyBone, local, h.AbsoluteBoneTransformsForCamera);
        };
        Func<string, Vector3> tip = name => {
            var mesh = data.Meshes.Single(m => m.Name == name);
            Vector3 center = (mesh.BoundingBox.Min + mesh.BoundingBox.Max) * .5f;
            center.Z = mesh.BoundingBox.Min.Z;
            return Vector3.Transform(center, h.AbsoluteBoneTransformsForCamera[mesh.ParentBoneIndex]);
        };
        for (int i = 0; i < 8; i++) Call(perf, "Step", .05f, i * .05);
        apply();
        var left = tip("Hand1"); var right = tip("Hand2");
        float mid = paired ? 1 : .5f;
        Check(left.X > mid && right.X < mid && left.Z > .5f && right.Z > .5f, "facing the keyboard");
        Call(perf, "Input", Gesture(false, 0, 24), .5);
        for (int i = 0; i < 6; i++) Call(perf, "Step", .04f, .5 + .04 * i);
        apply();
        Check(tip("Hand1").X > left.X + .06f && tip("Hand2").X < right.X - .06f, "both arms spread to chord");
        Check(left.Y - tip("Hand1").Y > .06f && right.Y - tip("Hand2").Y > .06f, "both hands descend");
        foreach (string name in new[] { "Hand1", "Hand2" })
        {
            var p = tip(name);
            Check(p.Y >= .55f && p.Y <= .66f && p.Z >= .50f && p.Z < .66f, "hand above keys " + p);
        }
        foreach (string name in new[] { "Leg1", "Leg2" })
        {
            var mesh = data.Meshes.Single(m => m.Name == name);
            var mtx = h.AbsoluteBoneTransformsForCamera[mesh.ParentBoneIndex];
            var box = mesh.BoundingBox;
            foreach (float x in new[] { box.Min.X, box.Max.X })
            foreach (float y in new[] { box.Min.Y, box.Max.Y })
            foreach (float z in new[] { box.Min.Z, box.Max.Z })
            {
                Vector3 p = Vector3.Transform(new Vector3(x, y, z), mtx);
                Check(p.Y > -.005f && p.Z < .732f, "feet clear ground and piano " + p);
            }
        }
        Call(perf, "Step", .10f, 2.0); apply();
        Check(tip("Hand1").Y > left.Y - .01f && tip("Hand2").Y > right.Y - .01f, "stale motion resets");
        Call(perf, "Input", Gesture(true), 2.0);
        for (int i = 0; i < 4; i++) Call(perf, "Step", .04f, 2.0 + i * .04);
        apply(); float delta = tip("Hand1").Y - tip("Hand2").Y;
        for (int i = 0; i < 9; i++) Call(perf, "Step", .04f, 2.16 + i * .04);
        apply();
        Check(delta > .04f && tip("Hand2").Y - tip("Hand1").Y > .04f, "automatic alternation");
    }

    static IPackage Wire(IPackage source, Client from)
    {
        using (var w = new PackageStreamWriter())
        {
            source.WriteData(w);
            if (source.ID == 223)
                Check(w.BaseStream.Length == new int[] { 19, 974, 11 }[(byte)Field(source, "Kind")], "fixed 223 layout");
            else Check(source.ID == 238 && w.BaseStream.Length == 38, "fixed 238 layout " + w.BaseStream.Length);
            var copy = (IPackage)Activator.CreateInstance(source.GetType());
            using (var reader = new PackageStreamReader(w.Data())) copy.ReadData(reader);
            copy.From = from;
            return copy;
        }
    }

    static IPackage Audio(byte kind, uint revision, uint sequence)
    {
        var packet = (IPackage)Activator.CreateInstance(Home("PianoAudioPackage"));
        Set(packet, "Actor", (ushort)17); Set(packet, "Revision", revision); Set(packet, "Sequence", sequence);
        Set(packet, "Kind", kind);
        if (kind == 0) Set(packet, "Notes", (1UL << 12) | (1UL << 36));
        if (kind == 1)
        {
            byte[] frame = PianoMp3Probe.Sample[sequence % 3];
            if (frame == null)
            {
                var tone = (short[])Call(Home("PianoKeys"), "Render", 60);
                frame = (byte[])Call(Home("PianoCodec"), "Encode", tone.Take(1920).ToArray());
            }
            Set(packet, "Data", frame);
        }
        return packet;
    }

    static void AudioChecks()
    {
        var origin = Vector3.Zero;
        var audio = Home("PianoAudio");
        Check((float)Call(audio, "Gain", new Vector3(4,0,0), origin) == 1 &&
            (float)Call(audio, "Gain", new Vector3(18,0,0), origin) == .5f &&
            (float)Call(audio, "Gain", new Vector3(32,0,0), origin) == 0, "distance and cutoff");
        var packet = Audio(0, 1, 1);
        Set(packet, "Notes", 1UL << 61);
        Check(!(bool)Call(packet, "Valid"), "out-of-range notes");
        Set(packet, "Notes", 511UL);
        Check(!(bool)Call(packet, "Valid"), "voice limit");
        packet = Audio(1, 1, 2);
        Set(packet, "Data", new byte[962]);
        Check(!(bool)Call(packet, "Valid"), "short block");
        byte[] bad = new byte[963]; bad[2] = 89; Set(packet, "Data", bad);
        Check(!(bool)Call(packet, "Valid"), "invalid step index");
        using (var seat = (IDisposable)Activator.CreateInstance(audio, true))
        {
            for (uint i = 1; i <= 7; i++)
                Check((bool)Call(seat, "Accept", Audio(1, 4, i), 9.0) == (i <= 6), "burst limit");
            Check((bool)Call(seat, "Accept", Audio(1, 4, 8), 9.08), "frame budget refill");
        }
        using (var ring = (StreamingSource)Activator.CreateInstance(Home("PianoStream"), true))
        {
            var block = (byte[])Field(Audio(1, 1, 2), "Data");
            for (int i = 0; i < 9; i++) Call(ring, "Append", block);
            var pcm = new byte[6 * 3840 + 60];
            ring.Read(pcm, 0, 307); ring.Read(pcm, 307, pcm.Length - 307);
            Check(pcm.Take(3840).Any(b => b != 0) && pcm.Skip(6 * 3840).All(b => b == 0), "bounded ring, odd reads and silence");
        }
    }

    static void Network(ComponentHumanModel human)
    {
        AudioChecks();
        var project = Bare<ProjectNet>();
        var players = new SubsystemPlayers(); var clock = new SubsystemTime { m_gameTime = 8 };
        var runtime = (Subsystem)Activator.CreateInstance(Home("SubsystemHomeFurniture"));
        var subsystems = new List<Subsystem> { players, runtime, new SubsystemBodies(), clock };
        Set(project, "m_subsystems", subsystems);
        foreach (var s in subsystems) Set(s, "m_project", project);
        Set(runtime, "clock", clock);
        var entity = Bare<Entity>(); entity.EntityId = 17;
        Set(entity, "m_project", project); Set(entity, "m_isAddedToProject", true);
        var p = new ComponentPlayer { m_entity = entity };
        var data = Bare<PlayerData>(); data.PlayerGUID = Guid.NewGuid(); data.ComponentPlayer = p;
        data.m_stateMachine = new StateMachine(); data.m_stateMachine.m_currentState = new StateMachine.State { Name = "Playing" };
        p.PlayerData = data; players.m_playersData.Add(data); players.m_componentPlayers.Add(p);
        p.ComponentBody = new ComponentBody { m_entity = entity, BoxSize = new Vector3(.6f, 1.77f, .6f) };
        p.ComponentBody.Position = new Vector3(8.5f, 64, 7f);
        p.ComponentBody.netPosition = new NetPosition(p.ComponentBody.Position);
        p.ComponentBody.netRotation = new NetRotation(Quaternion.Identity);
        p.ComponentBody.netVelocity = new NetVelocity(Vector3.Zero);
        p.ComponentHealth = new ComponentHealth { m_entity = entity, Health = 1 };
        p.ComponentMiner = new ComponentMiner { m_entity = entity };
        p.ComponentLocomotion = new ComponentLocomotion { m_entity = entity };
        p.ComponentRider = new ComponentRider { m_entity = entity, ComponentCreature = p };
        p.ComponentSleep = new ComponentSleep { m_entity = entity, m_componentPlayer = p };
        p.ComponentCreatureModel = human;
        human.m_componentCreature = p; human.m_entity = entity; human.m_componentMiner = p.ComponentMiner;
        Set(entity, "m_components", new List<Component> { p, p.ComponentBody, human });
        var packets = new List<IPackage>();
        var net = CommonLib.Net = Bare<NetNode>();
        Set(net, "PendingPackages", packets);
        var remote = new Client(data.PlayerGUID, null) { State = ClientState.Playing };
        var server = net.Server = new Client(Guid.NewGuid(), null);
        net.Clients = new Dictionary<int, Client> { { 2, remote }, { 0, server } };
        Set(remote, "ID", (byte)2); Set(remote, "SubsystemPlayers", players);
        using (var terrain = new Terrain())
        {
            var root = new Point3(8, 64, 8);
            int value = Terrain.MakeBlockValue(826, 0, 4);
            int part = Terrain.MakeBlockValue(826, 0, 8);
            terrain.AllocateChunk(0, 0).State = TerrainChunkState.Valid;
            terrain.SetCellValueFast(8, 64, 8, value);
            terrain.SetCellValueFast(8, 63, 7, 3);
            var world = Bare<SubsystemTerrain>(); Set(world, "Terrain", terrain); Set(runtime, "SubsystemTerrain", world);
            CommonLib.WorkType = WorkType.Server;
            var sit = (IPackage)Activator.CreateInstance(Home("HomeSeatingPackage"));
            Set(sit, "Actor", (ushort)17); Set(sit, "Revision", 1u); Set(sit, "Expected", value); Set(sit, "Root", root);
            Check(remote.PlayerData == data && p.IsAddedToProject, "player connection");
            Check((bool)Call(runtime, "MaySit", p), "may sit");
            Check((bool)Call(runtime, "Ready", root) && (int)Call(runtime, "Signature", root) == value, "root is ready");
            Check((bool)Call(runtime, "SeatPermission", p, root), "seat permission");
            Check(!(bool)Call(runtime, "SeatAvailable", p, root, value), "cannot sit on incomplete piano");
            terrain.SetCellValueFast(9, 64, 8, part);
            Check((bool)Call(runtime, "SeatAvailable", p, root, value), "complete piano seat");
            Check((bool)Call(runtime, "RoomFor", p, (Vector3)Call(Home("HomeSeatRules"), "Position", root, value, 0),
                new Vector3(.42f,1.77f,.42f)), "seat has clearance");
            Wire(sit, remote).Handle(project, net, true);
            Check(((ICollection)Field(runtime, "seatRequests")).Count == 1, "seat queued");
            Call(runtime, "UpdateSeats", .04f);
            Check((bool)Call(runtime, "HasSeat", p) && human.m_componentMiner == null, "host accepts seat and hides held item, packets " + string.Join(",", packets.Select(q => Field(q,"Kind").ToString())));
            var seated = packets.First(q => (byte)Field(q, "Kind") == 2);
            uint revision = (uint)Field(seated, "Revision");
            var perf = Activator.CreateInstance(Home("PianoPerformance"), true);
            Call(perf, "Input", Gesture(false, 1, 22), 8.0);
            var request = (IPackage)Call(perf, "Outgoing", 8.0, false, (ushort)17, root, value, revision);
            Check(Call(perf, "Outgoing", 8.03, false, (ushort)17, root, value, revision) == null, "rate cap");
            packets.Clear();
            foreach (string field in new[] { "Actor", "Revision", "Root", "Expected", "Exit", "Kind" })
            {
                var bad = Wire(request, remote);
                object invalid = new Dictionary<string,object> { { "Actor", (ushort)23 }, { "Revision", 99u },
                    { "Root", new Point3(7,64,8) }, { "Expected", 960 }, { "Exit", new Vector3(2, 25.5f, 1) },
                    { "Kind", (byte)7 } }[field];
                Set(bad, field, invalid);
                bad.Handle(project, net, true);
            }
            Call(runtime, "UpdatePianos", .04f);
            Check(packets.Count == 0, "wrong sender, revision, seat, item, motion and authority rejected");
            Wire(request, remote).Handle(project, net, true);
            Call(runtime, "UpdatePianos", .04f);
            var relay = packets.Single();
            Check((byte)Field(relay, "Kind") == 7 && (Vector3)Field(relay, "Exit") == new Vector3(2,23,1), "host relay");
            var peerEntity = Bare<Entity>(); peerEntity.EntityId = 18;
            Set(peerEntity, "m_project", project); Set(peerEntity, "m_isAddedToProject", true);
            var peer = new ComponentPlayer { m_entity = peerEntity, ComponentBody = new ComponentBody { m_entity = peerEntity } };
            var listener = Bare<PlayerData>(); listener.PlayerGUID = Guid.NewGuid(); listener.ComponentPlayer = peer;
            peer.PlayerData = listener;
            var client = new Client(listener.PlayerGUID, null) { State = ClientState.Playing };
            Set(client, "ID", (byte)3); Set(client, "SubsystemPlayers", players); net.Clients.Add(3, client);
            players.m_playersData.Add(listener); players.m_componentPlayers.Add(peer);
            var near = new Vector3(10, 64, 8);
            packets.Clear();
            Action<IPackage,Client> send = (q, from) => Wire(q, from).Handle(project, net, true);
            Action tick = () => Call(runtime, "UpdatePianos", .04f);
            peer.ComponentBody.Position = near + new Vector3(40, 0, 0);
            send(Audio(0, revision, 1), remote); tick();
            Check(packets.Count == 0, "out of range");
            peer.ComponentBody.Position = near;
            send(Audio(0, revision + 1, 20), remote); send(Audio(0, revision, 20), client);
            send(Audio(0, revision, 2), remote); send(Audio(0, revision, 2), remote);
            for (uint i = 3; i < 6; i++) send(Audio(1, revision, i), remote);
            send(Audio(2, revision, 6), remote); tick();
            var messages = packets.ToArray();
            Check(messages.Length == 5 && messages.All(q => q.ID == 223 && q.To == client && q.From == null),
                "only authenticated, fresh audio to the near listener, no echo");
            Check(((byte[])Field(messages[1], "Data")).SequenceEqual((byte[])Field(Audio(1, revision, 3), "Data")), "exact frame relay");
            listener.SetMain();
            float music = SettingsManager.MusicVolume, effects = SettingsManager.SoundsVolume;
            SettingsManager.MusicVolume = SettingsManager.SoundsVolume = .0001f;
            send(Audio(0, revision, 7), remote); tick();
            var hostAudio = Field(((IDictionary)Field(runtime, "seats"))[(ushort)17], "Audio");
            Check(((bool[])Field(hostAudio, "pressed"))[48] && packets.Count == 5, "host hears remote key without echo");
            Call(runtime, "ReleaseFurnitureSeats", root);
            Check(Field(hostAudio, "voices") == null, "host releases voices");
            var stand = packets.Last();
            Check(!(bool)Call(runtime, "HasSeat", p) && human.m_componentMiner == p.ComponentMiner &&
                p.ComponentBody.BoxSize.X == .6f && !(bool)Field(stand, "Active"), "removal releases seat");
            Call(runtime, "ClearSeats");
            CommonLib.WorkType = WorkType.Client;
            Wire(seated, server).Handle(project, net, false);
            Call(runtime, "UpdateSeats", .04f); Call(runtime, "AfterSeatUpdates");
            Check((bool)Call(runtime, "HasSeat", p), "observer has assigned seat");
            var state = ((IDictionary)Field(runtime, "seats"))[(ushort)17];
            var receiver = Field(state, "Audio");
            Wire(messages[1], remote).Handle(project, net, false); tick();
            Check(Field(receiver, "stream") == null, "peer cannot bypass server");
            foreach (var q in messages.Take(4)) Wire(q, server).Handle(project, net, false);
            tick();
            var pressed = (bool[])Field(receiver, "pressed");
            Check(pressed[48] && pressed[72] && pressed.Count(x => x) == 2, "listener hears exact chord");
            Check(Field(receiver, "sound") != null && Field(receiver, "stream") != null, "listener stream playing");
            Wire(messages[4], server).Handle(project, net, false); tick();
            Check(Field(receiver, "sound") == null && Field(receiver, "stream") == null && pressed[48], "pause music independently");
            Wire(Audio(1,revision,7), server).Handle(project, net, false); tick();
            Check(Field(receiver, "stream") != null, "mid-track resume");
            peer.ComponentBody.Position = near + new Vector3(40,0,0); tick();
            Check(Field(receiver, "stream") == null && Field(receiver, "voices") == null, "walk out of range");
            SettingsManager.MusicVolume = music; SettingsManager.SoundsVolume = effects;
            Set(listener, "m_isMainPlayer", false);
            peer.ComponentBody.Position = near;
            var observer = Field(state, "Performance");
            Wire(relay, remote).Handle(project, net, false);
            Call(runtime, "UpdatePianos", .04f);
            Check((float)Field(observer, "leftDown") == 0, "observer ignores peer pose");
            Wire(relay, server).Handle(project, net, false);
            Call(runtime, "UpdatePianos", .04f);
            Check((float)Field(observer, "leftDown") > .8f && (float)Field(observer, "rightDown") > .8f &&
                (bool)Call(runtime, "AnimateSeat", human), "observer applies both hands in model hook");
            Check(!(bool)Call(observer, "Receive", relay, 8.1), "duplicate frame rejected");
            Wire(stand, server).Handle(project, net, false);
            Call(runtime, "UpdateSeats", .04f);
            Check(!(bool)Call(runtime, "HasSeat", p) && human.m_componentMiner == p.ComponentMiner, "observer restores player");

            // A local touch must wait for a seat. A remote assignment must never open the observer's keyboard.
            Check(DialogsManager.Dialogs.Count == 0, "no observer dialog");
            data.SetMain();
            p.ComponentMiner.ComponentPlayer = p;
            data.GameWidget = Bare<GameWidget>();
            data.GameWidget.GuiWidget = new CanvasWidget { WidgetsHierarchyInput = new WidgetInput(WidgetInputDevice.Touch) };
            Widget.LayoutWidgetsHierarchy(data.GameWidget.GuiWidget, new Vector2(800, 480));
            foreach (WorkType role in new[] { WorkType.Local, WorkType.Server, WorkType.Client })
            {
                CommonLib.WorkType = role;
                clock.m_gameTime += 1;
                Call(runtime, "ClearSeats");
                packets.Clear();
                bool other = role != WorkType.Server;
                var hit = new TerrainRaycastResult { CellFace = new CellFace(other ? 9 : 8,64,8,2), Value = other ? part : value, CollisionBoxIndex = 3 };
                Check(((SubsystemBlockBehavior)runtime).OnInteract(hit, p.ComponentMiner), "touch bench " + role);
                Check(DialogsManager.Dialogs.Count == 0, "wait for assignment " + role);
                if (role == WorkType.Client)
                {
                    Check((byte)Field(packets.Single(), "Kind") == 0 && (Point3)Field(packets.Single(), "Root") == root &&
                        (int)Field(packets.Single(), "Expected") == value, "ordinary client requests root from secondary");
                    Wire(seated, server).Handle(project, net, false);
                }
                Call(runtime, "UpdateSeats", .04f);
                Check((bool)Call(runtime, "HasSeat", p) && DialogsManager.Dialogs.Count == 1, "seat opens keyboard " + role);
                var dialog = DialogsManager.Dialogs.Single();
                var held = (bool[])Field(dialog, "held");
                held[48] = held[72] = true;
                packets.Clear();
                Call(runtime, "UpdatePianos", .04f);
                Check(role == WorkType.Local ? packets.Count == 0 :
                    (byte)Field(packets.Single(q => q.ID == 238), "Kind") == (role == WorkType.Server ? 7 : 6), "local playing " + role);
                if (role != WorkType.Local)
                {
                    var chord = packets.Single(q => q.ID == 223);
                    Check((ulong)Field(chord, "Notes") == ((1UL << 12) | (1UL << 36)) &&
                        (role == WorkType.Client ? chord.To == null : chord.To == client), "actual chord " + role);
                    Call(dialog, "ToggleSharing"); packets.Clear(); tick();
                    Check((ulong)Field(packets.Single(q => q.ID == 223), "Notes") == 0, "private releases keys");
                    held[53] = true; packets.Clear(); tick();
                    Check(packets.All(q => q.ID != 223), "no private audio");
                }
                Call(dialog, "Close");
                clock.m_gameTime += .30;
                Call(runtime, "UpdateSeats", .04f);
                if (role == WorkType.Client)
                {
                    Check(packets.Any(q => (byte)Field(q, "Kind") == 1), "client requests stand");
                    Wire(stand, server).Handle(project, net, false);
                }
                Call(runtime, "UpdateSeats", .04f);
                Check(!(bool)Call(runtime, "HasSeat", p) && human.m_componentMiner == p.ComponentMiner &&
                    !DialogsManager.HasDialogs(p.GuiWidget), "keyboard close restores player " + role);
                DialogsManager.Update();
            }
        }
    }
}
