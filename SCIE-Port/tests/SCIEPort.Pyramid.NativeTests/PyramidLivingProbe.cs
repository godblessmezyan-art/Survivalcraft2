using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Engine;
using Game;
using Game.NetWork;
using GameEntitySystem;
using TemplatesDatabase;

public static partial class PyramidGuardianProbe
{
    private static void LivingTomb(Project project, SubsystemTerrain terrain, SubsystemBlockBehavior runtime,
        SubsystemBlockBehavior decor, ComponentPlayer player, object site, WorkType role, Action tick)
    {
        var anubis = (Subsystem)Create(runtimeType.Assembly.GetType("SCIEPort.Features.Creatures.SubsystemAnubis"));
        TidePalaceProbe.Add(project, anubis);
        anubis.Load(new ValuesDictionary());
        var cells = terrain.Terrain;
        var state = State(runtime);
        TidePalaceProbe.Put(state, "Slices", Full);
        var origin = new Point3(-80, 72, -80);
        var shabtis = new List<Point3>();
        var write = runtimeType.Assembly.GetType("SCIEPort.Features.Pyramid.PyramidTerrain").GetMethod("Write", Static);
        Func<Point3, int> at = p => Terrain.ReplaceLight(cells.GetCellValue(p.X, p.Y, p.Z), 0);
        Action<Point3> register = p => decor.OnBlockGenerated(at(p), p.X, p.Y, p.Z, true);
        for (int x = -5; x < 0; x++)
        for (int z = -5; z < 0; z++)
        {
            var chunk = cells.GetChunkAtCell(x * 16, z * 16) ?? cells.AllocateChunk(x, z);
            chunk.State = TerrainChunkState.Valid;
            write.Invoke(null, new object[] { chunk, site, Create(layoutType, site, chunk.Origin) });
            for (int i = 0; i < 16; i++)
            for (int j = 0; j < 16; j++)
            for (int y = 61; y <= 81; y++)
            {
                var p = new Point3(x * 16 + i, y, z * 16 + j);
                int value = at(p);
                if (Terrain.ExtractContents(value) != 886) continue;
                register(p);
                if ((Terrain.ExtractData(value) & 31) == 3 && at(p + new Point3(0, 2, 0)) == 0) shabtis.Add(p);
            }
        }
        project.FindSubsystem<SubsystemGameInfo>(true).WorldSettings.GameMode = GameMode.Creative;
        var door = origin + new Point3(37, 1, 11);
        player.ComponentBody.Position = new Vector3(door) + new Vector3(.5f, .01f, .5f);
        CommonLib.WorkType = WorkType.Client;
        tick();
        Check(project.Entities.Count == 0, "client cannot create residents");
        CommonLib.WorkType = role;
        tick();
        Check(project.Entities.Any(e => e.ValuesDictionary.DatabaseObject.Name == "SCIEPortMummy"),
            role + " sees a mummy from the short entrance before any coffin is opened");
        for (int i = 0; i < 13; i++)
        {
            if (i == 8) continue;
            Vector3 pos = (Vector3)guardianType.GetMethod("SpawnPosition", Static).Invoke(null, new object[] { site, i });
            player.ComponentBody.Position = pos; // test occupied centre and fallback cells
            for (int j = 0; j < 5 && (Spawned(state) & (1 << i)) == 0; j++) tick();
            Check((Spawned(state) & (1 << i)) != 0, role + " resident in current three-tier layout " + i);
        }
        Check(project.Entities.Count(e => e.ValuesDictionary.DatabaseObject.Name == "SCIEPortMummy") == 12,
            "twelve independent resident mummies");
        foreach (Entity e in project.Entities.ToArray()) project.RemoveEntity(e, true);

        var fire = origin + new Point3(58, -11, 65);
        player.ComponentBody.Position = new Vector3(fire) + new Vector3(1.5f, .01f, .5f);
        var states = new HashSet<int>();
        for (int i = 0; i < 90; i++) { tick(); states.Add(at(fire)); }
        Check(states.SetEquals(new [] { Terrain.MakeBlockValue(886, 0, 11), Terrain.MakeBlockValue(886, 0, 139) }),
            "ritual brazier changes both ways, preserving type");
        decor.OnChunkDiscarding(cells.GetChunkAtCell(fire.X, fire.Z));
        int last = at(fire);
        for (int i = 0; i < 32; i++) tick();
        Check(at(fire) == last, "discarded chunk stops changing");
        register(fire);
        var gallery = (Point3)stateType.GetMethod("Coffin", Instance).Invoke(state, new object[] { 4 });
        int seed = project.FindSubsystem<SubsystemGameInfo>(true).WorldSeed;
        var statue = gallery + new Point3(-2, 0, (seed & 1) == 0 ? -2 : 4);
        var wall = statue - new Point3(1, 0, 0);
        var eye = new Vector3(statue) + new Vector3(-2.5f, 1.55f, .5f);
        player.ComponentBody.Position = eye - Vector3.UnitY * 1.54f;
        player.ComponentCreatureModel.m_eyePosition = eye;
        for (int i = 0; i < 2; i++) cells.SetCellValueFast(wall.X, wall.Y + i, wall.Z, GraniteBlock.Index);
        tick();
        Check(project.Entities.Count == 0, "wall blocks statue");
        for (int i = 0; i < 2; i++) cells.SetCellValueFast(wall.X, wall.Y + i, wall.Z, 0);
        CommonLib.WorkType = WorkType.Client;
        tick();
        Check(project.Entities.Count == 0 && at(statue) != 0, "ordinary client cannot awaken a statue");
        CommonLib.WorkType = role;
        tick();
        Check(project.Entities.Count == 1 && project.Entities.Single().ValuesDictionary.DatabaseObject.Name == "SCIEPortAnubis" &&
            Enumerable.Range(0, 3).All(i => at(statue + new Point3(0, i, 0)) == 0), role + " stone jackal awakens without ghost parts");
        var boss = project.Entities.Single().FindComponent<ComponentChaseBehavior>(true);
        Check(boss.Target == player, "jackal targets the intruder on waking");
        tick();
        Check(project.Entities.Count == 1, "no duplicate statue spawn");
        AnubisCombat(project, anubis, boss, player, role);
        AmmitCombat(project, anubis, boss, player, role);
        foreach (Entity e in project.Entities.ToArray()) project.RemoveEntity(e, true);
        // Supply headless interaction boxes for the small figurines (normally baked on the GPU).
        var block = BlocksManager.Blocks[886];
        var boxes = (Dictionary<int, BoundingBox[]>)block.GetType().GetField("boundsByData", Instance).GetValue(block);
        for (int i = 0; i < 4; i++)
            boxes[3 | (i << 8)] = new[] { new BoundingBox(new Vector3(.2f, 0f, .2f), new Vector3(.8f, .9f, .8f)) };
        foreach (var p in shabtis)
        {
            player.ComponentBody.Position = new Vector3(p) + new Vector3(-.6f, .01f, .5f);
            player.ComponentCreatureModel.m_eyePosition = player.ComponentBody.Position + Vector3.UnitY * 1.5f;
            tick();
            if (project.Entities.Count == 0) continue;
            Check(at(p) == 0 && project.Entities.Single().ValuesDictionary.DatabaseObject.Name == "SCIEPortMummy" &&
                project.Entities.Single().FindComponent<ComponentChaseBehavior>(true).Target == player, "shabti becomes an attacking mummy");
            break;
        }
        Check(project.Entities.Count == 1 && shabtis.Count(p => at(p) != 0) > 0, "only some figurines wake");
        Console.WriteLine(role + " living tomb: 12 residents, brazier cycle, jackal, shabti and all-creature pursuit.");
    }

    private static void ReloadedTerrain(Project project, SubsystemTerrain terrain, SubsystemBlockBehavior runtime,
        ComponentPlayer player, IDictionary sites, WorkType role, Action tick, Action reload)
    {
        // Keep the actual generated cells, discard both the save table and the block notification cache.
        foreach (Entity e in project.Entities.ToArray()) project.RemoveEntity(e, true);
        sites.Clear();
        runtime.Load(new ValuesDictionary());
        var hook = runtimeType.GetMethod("AfterNativeUpdates", Instance);
        Action frame = () => { tick(); hook.Invoke(runtime, null); };
        var origin = new Point3(-80, 72, -80);
        var room = origin + new Point3(37, 1, 20);
        player.ComponentBody.Position = new Vector3(room) + new Vector3(.5f, .01f, .5f);
        Func<int> count = () => project.Entities.Count(e => e.ValuesDictionary.DatabaseObject.Name == "SCIEPortMummy");
        CommonLib.WorkType = WorkType.Client;
        for (int i = 0; i < 12; i++) frame();
        Check(count() == 0, "client cannot seed a pack in a reloaded room");
        CommonLib.WorkType = role;
        for (int i = 0; i < 18; i++) frame();
        Check(count() == 5, "reloaded entrance has five live mummies before opening anything, got " + count());
        for (int i = 0; i < 14; i++) frame();
        Check(count() == 5, "nearby patrol limit");
        foreach (Entity e in project.Entities.ToArray()) project.RemoveEntity(e, true);
        for (int i = 0; i < 6; i++) frame();
        Check(count() == 0, "no immediate replacement after clearing the room");
        project.FindSubsystem<SubsystemTime>(true).m_gameTime += 61;
        for (int i = 0; i < 12; i++) frame();
        Check(count() == 5, "a previously cleared pyramid can repopulate");
        foreach (Entity e in project.Entities.ToArray()) project.RemoveEntity(e, true);

        var root = origin + new Point3(60, -11, 67);
        var fire = origin + new Point3(58, -11, 65);
        var cells = terrain.Terrain;
        Func<Point3, int> data = p => Terrain.ExtractData(cells.GetCellValue(p.X, p.Y, p.Z));
        player.ComponentBody.Position = new Vector3(root) + new Vector3(3.5f, .01f, 1.5f);
        player.ComponentCreatureModel.m_eyePosition = player.ComponentBody.Position + Vector3.UnitY * 1.55f;
        player.m_subsystemPlayerStats = project.FindSubsystem<SubsystemPlayerStats>(true);
        var miner = new ComponentMiner { m_entity = player.Entity, ComponentPlayer = player, ComponentCreature = player,
            m_subsystemTerrain = terrain, m_subsystemBlockBehaviors = terrain.m_subsystemBlockBehaviors,
            m_subsystemBodies = project.FindSubsystem<SubsystemBodies>(true),
            m_subsystemMovingBlocks = project.FindSubsystem<SubsystemMovingBlocks>(true),
            m_subsystemGameInfo = project.FindSubsystem<SubsystemGameInfo>(true) };
        Action tap = () => {
            var eye = player.ComponentCreatureModel.EyePosition;
            var hit = miner.Raycast<TerrainRaycastResult>(new Ray3(eye, -Vector3.UnitX), RaycastMode.Interaction);
            Check(hit.HasValue && Terrain.ExtractContents(hit.Value.Value) == 886 &&
                (Terrain.ExtractData(hit.Value.Value) & 31) == 9 && miner.Interact(hit.Value), "native miner tap");
        };
        // Restore a closed lid in this isolated copy.
        cells.SetCellValueFast(root.X, root.Y, root.Z, Terrain.MakeBlockValue(886, 0, 9));
        tap();
        if (role == WorkType.Local)
        {
            Check(data(root) == 137, "local interaction opens immediately");
            player.ComponentMiner = miner;
            player.ComponentInput = new ComponentInput { m_componentPlayer = player, IsControlledByTouch = true };
            player.ComponentInput.m_playerInput.Interact = new Ray3(player.ComponentCreatureModel.EyePosition, -Vector3.UnitX);
            hook.Invoke(runtime, null);
            Check(data(root) == 137, "creative fallback cannot reclose a successful tap");
            player.ComponentInput.m_playerInput.Interact = null;
        }
        for (int i = 0; i < 9; i++)
        {
            if (i == 4) reload();
            frame();
        }
        Check(data(root) == 137 && count() == 8 && project.Entities.Count == 9 &&
            project.Entities.Any(e => e.ValuesDictionary.DatabaseObject.Name == "SCIEPortPharaoh"),
            "terrain-only coffin survives reload during its wave");
        int changes = 0, previous = data(fire);
        for (int i = 0; i < 54; i++)
        {
            frame();
            if (data(fire) != previous) { changes++; previous = data(fire); }
        }
        Check(changes >= 2, "a brazier with no OnBlockGenerated callback goes dark and relights");
        reload();
        tap();
        tick();
        tap();
        tick();
        Check(data(root) == 137 && project.Entities.Count == 9 && sites.Count == 0,
            "orphan coffin cannot farm a second wave or fabricate a reward");
        if (role == WorkType.Local)
        {
            foreach (Entity e in project.Entities.ToArray()) project.RemoveEntity(e, true);
            player.ComponentInput.m_playerInput.Interact = new Ray3(player.ComponentCreatureModel.EyePosition, -Vector3.UnitX);
            hook.Invoke(runtime, null);
            player.ComponentInput.m_playerInput.Interact = null;
            Check(data(root) == 9, "creative touch works when a held item consumed the native interaction");
        }
        Console.WriteLine(role + " terrain-only tomb: native miner, five patrols, cooldown, restored wave and fire cycle.");
    }

    private static void AnubisCombat(Project project, Subsystem world, ComponentChaseBehavior boss, ComponentPlayer player, WorkType role)
    {
        var time = project.FindSubsystem<SubsystemTime>(true);
        var origin = new Vector3(-24.5f, 120.01f, -24.5f);
        boss.m_componentCreature.ComponentBody.Position = origin;
        player.ComponentBody.Position = origin + Vector3.UnitX * 6;
        var animal = Animal(project, origin + Vector3.UnitX * 2);
        var other = Animal(project, origin + Vector3.UnitX * 4);
        Action scan = () => { time.m_gameTime += .3; ((IUpdateable)boss).Update(.05f); };
        CommonLib.WorkType = WorkType.Client;
        scan();
        Check(boss.Target == player, "client cannot change Anubis target");
        CommonLib.WorkType = role;
        foreach (CreatureCategory kind in Enum.GetValues(typeof(CreatureCategory)))
        {
            animal.Category = kind;
            scan();
            Check(boss.Target == animal && boss.ScoreTarget(animal) > 0, "Anubis attacks " + kind);
        }
        boss.m_componentCreature.ComponentHealth.Injure(.001f, other, false, "test");
        Check(boss.Target == other, "Anubis retaliates against a living animal");
        var burst = world.GetType().GetMethod("Burst", Instance);
        burst.Invoke(world, new object[] { boss, 100U, animal.ComponentBody.Position, false });
        Check(animal.ComponentHealth.Health < 1 && other.ComponentHealth.Health < 1 &&
            boss.m_componentCreature.ComponentHealth.Health > .998f, "mark damages both animals and excludes caster");
        float health = animal.ComponentHealth.Health;
        world.GetType().GetMethod("Launch", Instance).Invoke(world, new object[] { boss, origin + Vector3.UnitY,
            animal.ComponentBody.BoundingBox.Center(), false });
        ((IUpdateable)world).Update(.15f);
        Check(animal.ComponentHealth.Health < health, "soul bolt damages non-player");
        animal.ComponentHealth.Health = other.ComponentHealth.Health = 0;
        scan();
        Check(boss.Target == player, "dead creatures excluded, creative player still targeted");
        foreach (var name in new[] { "SCIEPortMummy", "SCIEPortPharaoh", "SCIEPortAnubis" })
        {
            var entity = DatabaseManager.CreateEntity(project, name, true);
            entity.FindComponent<ComponentBody>(true).Position = origin + Vector3.UnitX * 2;
            project.AddEntity(entity);
            scan();
            Check(boss.Target == entity.FindComponent<ComponentCreature>(true), "Anubis hunts other " + name);
            project.RemoveEntity(entity, true);
        }
        foreach (var a in new[] { animal, other }) project.FindSubsystem<SubsystemBodies>(true).RemoveBody(a.ComponentBody);
    }
}
