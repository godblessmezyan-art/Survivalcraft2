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
            Check(!(bool)Call(seat, "IsSeatValue", Terrain.MakeBlockValue(826, 0, 4)), "reject non-rotation DATA");
            for (int i = 0; i < 4; i++)
            {
                var boxes = (BoundingBox[])Call(Home("HomeBlock"), "Boxes", 826, 0, i, false, false);
                ((IDictionary)Home("HomeBlock").GetField("collisions", F).GetValue(piano))[i] = boxes;
            }
            foreach (string gender in new[] { "Male", "Female" })
            using (var stream = zip.GetEntry("Assets/Models/Human" + gender + ".dae").Open())
            using (var model = new Model())
            {
                var data = ModelData.Load(stream);
                foreach (var b in data.Bones)
                    model.NewBone(b.Name, b.Transform, b.ParentBoneIndex < 0 ? null : model.Bones[b.ParentBoneIndex]);
                var human = new ComponentHumanModel();
                human.SetModel(model);
                for (int turn = 0; turn < 4; turn++) Pose(human, data, turn);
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
    static void Pose(ComponentHumanModel h, ModelData data, int turn)
    {
        var rules = Home("HomeSeatRules");
        int value = Terrain.MakeBlockValue(826, 0, turn);
        var at = (Vector3)Call(rules, "Position", new Point3(), value, 0);
        var yaw = (float)Call(rules, "Yaw", value, 0);
        var boxes = BlocksManager.Blocks[826].GetCustomCollisionBoxes(null, value);
        var bench = boxes.Last();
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
        Check(left.X > .5f && right.X < .5f && left.Z > .5f && right.Z > .5f, "facing the keyboard");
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
            Check(source.ID == 238 && w.BaseStream.Length == 38, "fixed 238 layout " + w.BaseStream.Length);
            var copy = (IPackage)Activator.CreateInstance(source.GetType());
            using (var reader = new PackageStreamReader(w.Data())) copy.ReadData(reader);
            copy.From = from;
            return copy;
        }
    }

    static void Network(ComponentHumanModel human)
    {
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
            int value = Terrain.MakeBlockValue(826);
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
            Call(runtime, "ReleaseFurnitureSeats", root);
            var stand = packets.Last();
            Check(!(bool)Call(runtime, "HasSeat", p) && human.m_componentMiner == p.ComponentMiner &&
                p.ComponentBody.BoxSize.X == .6f && !(bool)Field(stand, "Active"), "removal releases seat");
            Call(runtime, "ClearSeats");
            CommonLib.WorkType = WorkType.Client;
            Wire(seated, server).Handle(project, net, false);
            Call(runtime, "UpdateSeats", .04f); Call(runtime, "AfterSeatUpdates");
            Check((bool)Call(runtime, "HasSeat", p), "observer has assigned seat");
            var state = ((IDictionary)Field(runtime, "seats"))[(ushort)17];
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
                var hit = new TerrainRaycastResult { CellFace = new CellFace(8,64,8,2), Value = value, CollisionBoxIndex = 4 };
                Check(((SubsystemBlockBehavior)runtime).OnInteract(hit, p.ComponentMiner), "touch bench " + role);
                Check(DialogsManager.Dialogs.Count == 0, "wait for assignment " + role);
                if (role == WorkType.Client)
                {
                    Check((byte)Field(packets.Single(), "Kind") == 0, "ordinary client requests seat");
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
                    (byte)Field(packets.Single(), "Kind") == (role == WorkType.Server ? 7 : 6), "local playing " + role);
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
