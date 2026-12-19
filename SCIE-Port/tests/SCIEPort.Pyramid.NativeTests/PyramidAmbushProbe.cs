using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using Engine;
using Game;
using Game.NetWork;
using GameEntitySystem;
using TemplatesDatabase;

public static partial class PyramidGuardianProbe
{
    private static void Ambush(GameDatabase db, PyramidNativeProbe.Fixture fixture, WorkType role, int seed)
    {
        CommonLib.WorkType = role;
        Project project;
        SubsystemBlockBehavior palace;
        var terrain = fixture(db, TerrainGenerationMode.Continent, out project, out palace, seed);
        AddSystems(project);
        project.FindSubsystem<SubsystemGameInfo>(true).WorldSettings.GameMode = GameMode.Creative;
        SettingsManager.CreativeReach = 7.5f;
        var runtime = (SubsystemBlockBehavior)Create(runtimeType);
        var config = new ValuesDictionary();
        config.PopulateFromDatabaseObject(db.Database.FindDatabaseObject("GameProject", db.ProjectTemplateType, true));
        runtime.Initialize(project, config.GetValue<ValuesDictionary>("SCIEPortPyramid"));
        project.m_subsystems.Insert(0, runtime);
        runtime.Load(new ValuesDictionary());
        var decor = (SubsystemBlockBehavior)Create(runtimeType.Assembly.GetType("SCIEPort.Features.Pyramid.SubsystemPyramidDecor"));
        decor.Initialize(project, config.GetValue<ValuesDictionary>("SCIEPortPyramidDecor"));
        project.m_subsystems.Insert(0, decor);
        decor.Load(new ValuesDictionary());
        var registry = terrain.m_subsystemBlockBehaviors = project.FindSubsystem<SubsystemBlockBehaviors>(true);
        var bindings = BlocksManager.Blocks.Select(b => b.Behaviors).ToArray();
        try
        {
            for (int i = 0; i < bindings.Length; i++)
                if (i != 886 && i != 1023) BlocksManager.Blocks[i].Behaviors = string.Empty;
            registry.Load(new ValuesDictionary());
            Check(registry.GetBlockBehaviors(886).Single() == decor &&
                registry.GetBlockBehaviors(1023).Single() == runtime, "native GameProject and CSV route tomb interactions once");
        }
        finally
        {
            for (int i = 0; i < bindings.Length; i++) BlocksManager.Blocks[i].Behaviors = bindings[i];
        }
        var updater = (TerrainUpdater)FormatterServices.GetUninitializedObject(typeof(TerrainUpdater));
        TidePalaceProbe.Put(updater, "m_terrain", terrain.Terrain);
        TidePalaceProbe.Put(terrain, "<TerrainUpdater>k__BackingField", updater);
        var origin = new Point2(-80, -80);
        var site = Create(siteType, origin, 72, 0, 953, seed, 0, true, true, true, true, true);
        var sites = (IDictionary)runtimeType.GetField("sites", Instance).GetValue(runtime);
        sites.Add(new Point2(-1, -1), Create(stateType, site, Full, 0, true, 0));
        var player = TidePalaceProbe.MakePlayer(project);
        player.ComponentBody = new ComponentBody { m_entity = player.Entity, BoxSize = new Vector3(.8f, 1.8f, .8f) };
        var players = project.FindSubsystem<SubsystemPlayers>(true);
        players.m_playersData.Add(player.PlayerData);
        players.UpdateComponentPlayers();
        project.FindSubsystem<SubsystemBodies>(true).AddBody(player.ComponentBody);
        var time = project.FindSubsystem<SubsystemTime>(true);
        Action tick = () => { time.m_gameTime += .5; ((IUpdateable)runtime).Update(.5f); };
        Action reload = () => {
            var save = new ValuesDictionary();
            runtime.Save(save);
            sites.Clear();
            runtime.Load(save);
        };
        Vector3 oldBoss = (Vector3)guardianType.GetMethod("SpawnPosition", Static).Invoke(null, new object[] { site, 8 });
        Check((int)guardianType.GetMethod("EncounterFor", Static).Invoke(null, new object[] { State(runtime), oldBoss }) < 0,
            "the monumental chamber no longer has a second proximity boss");
        var layout = new Dictionary<Point2, object>();
        var at = layoutType.GetMethod("At", Instance);
        for (int slot = 0; slot < 5; slot++)
        {
            Point3 root = (Point3)stateType.GetMethod("Coffin", Instance).Invoke(State(runtime), new object[] { slot });
            for (int x = root.X - 3; x <= root.X + 4; x++)
            for (int z = root.Z - 3; z <= root.Z + 4; z++)
            {
                var chunk = terrain.Terrain.GetChunkAtCell(x, z) ?? terrain.Terrain.AllocateChunk(x >> 4, z >> 4);
                chunk.State = TerrainChunkState.Valid;
                if (!layout.ContainsKey(chunk.Origin)) layout[chunk.Origin] = Create(layoutType, site, chunk.Origin);
                for (int y = root.Y - 1; y <= root.Y + 2; y++)
                {
                    int value = (int)at.Invoke(layout[chunk.Origin], new object[] { x & 15, y - 72, z & 15 });
                    terrain.Terrain.SetCellValueFast(x, y, z, Math.Max(0, value));
                }
            }
            Check(terrain.Terrain.GetCellValue(root.X, root.Y, root.Z) == Terrain.MakeBlockValue(886, 0, 9),
                "live layout contains closed coffin " + slot);
            var hit = root + new Point3(1, 1, 1);
            player.ComponentBody.Position = new Vector3(root) + new Vector3(2.5f, .01f, 1.5f);
            player.ComponentCreatureModel.m_eyePosition = new Vector3(hit) + new Vector3(1.5f, .17f, .5f);
            var miner = new ComponentMiner { m_entity = player.Entity, ComponentPlayer = player };
            Action open = () => {
                Check(decor.OnInteract(new TerrainRaycastResult {
                    CellFace = new CellFace(hit.X, hit.Y, hit.Z, 1),
                    Value = terrain.Terrain.GetCellValue(hit.X, hit.Y, hit.Z)
                }, miner), "upper lid interaction");
            };
            tick();
            Check(project.Entities.Count == 0, role + " no proximity boss");
            var blocked = root + new Point3(0, 1, -1);
            terrain.Terrain.SetCellValueFast(blocked.X, blocked.Y, blocked.Z, GraniteBlock.Index);
            if (role == WorkType.Server)
            {
                int slice = (int)siteType.GetMethod("ChunkBit", Instance)
                    .Invoke(site, new object[] { new Point2(root.X, root.Z) });
                TidePalaceProbe.Put(State(runtime), "Slices", Full & ~slice);
                var live = terrain.Terrain.GetChunkAtCell(root.X, root.Z);
                live.State = TerrainChunkState.InvalidContents4;
                open();
                tick();
                Check(project.Entities.Count == 0 && terrain.Terrain.GetCellValue(root.X, root.Y, root.Z) ==
                    Terrain.MakeBlockValue(886, 0, 9), "unready terrain rejects the request even with all twelve parts");
                live.State = TerrainChunkState.Valid;
                // Deliberately keep the stale saved mask for the successful physical interaction.
            }
            open();
            open();
            open();
            CommonLib.WorkType = WorkType.Client;
            tick();
            Check(project.Entities.Count == 0, "client cannot advance the wave");
            CommonLib.WorkType = role;
            tick();
            Check(project.Entities.Count == 1 && project.Entities.Single().ValuesDictionary.DatabaseObject.Name == "SCIEPortPharaoh",
                role + " opens coffin " + slot + " once despite repeated interactions");
            Vector3 approach = player.ComponentBody.Position;
            player.ComponentBody.Position = approach + 9f * Vector3.UnitY;
            tick();
            Check(project.Entities.Count == 1, "another floor cannot advance the wave");
            player.ComponentBody.Position = approach;
            for (int i = 2; i <= 9; i++)
            {
                if (i == 5) reload();
                tick();
                Check(project.Entities.Count == i, role + " one spawn per update across reload, step " + i);
            }
            var occupants = project.Entities.Select(e => e.FindComponent<ComponentBody>(true)).ToArray();
            Check(occupants.Select(b => b.Position).Distinct().Count() == 9 &&
                occupants.All(b => !b.BoundingBox.Intersection(player.ComponentBody.BoundingBox) &&
                    Terrain.ToCell(b.Position) + new Point3(0, 1, 0) != blocked &&
                    Vector3.Distance(b.Position, new Vector3(root) + new Vector3(1f, 0, 1.5f)) <= 4f) &&
                project.Entities.Count(e => e.ValuesDictionary.DatabaseObject.Name == "SCIEPortMummy") == 8,
                "eight dispersed mummies and a pharaoh, no obstructed or occupied spawn");
            if (slot == 0) Combat(project, runtime, player, role);
            foreach (Entity entity in project.Entities.ToArray()) project.RemoveEntity(entity, true);
            reload();
            open();
            open();
            tick();
            Check(project.Entities.Count == 0, "opening a cleared coffin after reload never farms more guardians");
        }
        Console.WriteLine(role + " five royal coffins: 5 pharaohs + 40 mummies, no duplicates.");
        LivingTomb(project, terrain, runtime, decor, player, site, role, tick);
        ReloadedTerrain(project, terrain, runtime, player, sites, role, tick, reload);
    }

    private static void Combat(Project project, SubsystemBlockBehavior runtime, ComponentPlayer player, WorkType role)
    {
        var guards = project.Entities.Select(e => e.FindComponent<ComponentCreature>(true)).ToArray();
        var mummy = guards.First(c => c.Entity.ValuesDictionary.DatabaseObject.Name == "SCIEPortMummy");
        var pharaoh = guards.Single(c => c.Entity.ValuesDictionary.DatabaseObject.Name == "SCIEPortPharaoh");
        var time = project.FindSubsystem<SubsystemTime>(true);
        var settings = project.FindSubsystem<SubsystemGameInfo>(true).WorldSettings;
        var original = player.ComponentBody.Position;
        var origin = new Vector3(-20.5f, 90.01f, -13.5f);
        mummy.ComponentBody.Position = origin;
        pharaoh.ComponentBody.Position = origin + Vector3.UnitX;
        player.ComponentBody.Position = origin + 4 * Vector3.UnitX;
        settings.GameMode = GameMode.Survival;
        var chase = mummy.Entity.FindComponent<ComponentChaseBehavior>(true);
        var boss = pharaoh.Entity.FindComponent<ComponentChaseBehavior>(true);
        Action scan = () => {
            time.m_gameTime += .4;
            ((IUpdateable)chase).Update(.05f);
            ((IUpdateable)boss).Update(.05f);
        };
        CommonLib.WorkType = WorkType.Client;
        scan();
        Check(chase.Target == null && boss.Target == null, "clients do not choose targets");
        CommonLib.WorkType = role;
        mummy.ComponentHealth.Health = .2f;
        var cells = project.FindSubsystem<SubsystemTerrain>(true).Terrain;
        cells.SetCellValueFast(-19, 91, -14, GraniteBlock.Index);
        scan();
        Check(chase.Target == null && boss.Target == null, "no initial lock through the burial wall");
        cells.SetCellValueFast(-19, 91, -14, 0);
        scan();
        Check(chase.Target == player && boss.Target == player && chase.m_isPersistent && boss.m_isPersistent,
            "both guardians immediately pursue the player even at low health");
        mummy.Entity.FindComponent<ComponentBehaviorSelector>(true).Update(.05f);
        Check(chase.IsActive, "native selector chooses the chase even at low health");
        Check(Math.Abs(chase.m_componentMiner.AttackPower - 14.4f) < .001f, "aura works before the first strike");
        settings.GameMode = GameMode.Creative;
        scan();
        Check(chase.Target == player && boss.Target == player, "creative players still trigger pursuit");
        settings.GameMode = GameMode.Harmless;
        chase.IsActive = false;
        scan();
        Check(chase.Target == null && boss.Target == null, "native harmless mode protects the player");
        settings.GameMode = GameMode.Survival;
        player.ComponentBody.Position = origin + 35 * Vector3.UnitX;
        var bodies = project.FindSubsystem<SubsystemBodies>(true);
        var animal = Animal(project, origin + 2 * Vector3.UnitX);
        var second = Animal(project, origin + 5 * Vector3.UnitX);
        mummy.ComponentHealth.Injure(.001f, second, false, "test retaliation");
        Check(chase.Target == second, "immediate retaliation against a living animal");
        mummy.ComponentHealth.Injure(.001f, pharaoh, false, "test ally event");
        Check(chase.Target == second, "an allied injury event cannot provoke retaliation");
        mummy.ComponentHealth.Health = .2f;
        foreach (CreatureCategory kind in Enum.GetValues(typeof(CreatureCategory)))
        {
            animal.Category = kind;
            scan();
            Check(chase.Target == animal && boss.Target == animal && chase.ScoreTarget(animal) > 0f,
                role + " hunts living " + kind + " at native chase priority");
            animal.ComponentHealth.Health = 0;
            scan();
            Check(chase.Target == second && boss.Target == second, "dead target immediately replaced");
            animal.ComponentHealth.Health = 1;
        }
        second.ComponentBody.Position = origin + new Vector3(0, 0, 3);
        var loader = (ModLoader)Create(runtimeType.Assembly.GetType("SCIEPort.Mod.SCIEPortLoader"));
        foreach (var source in new[] { mummy, pharaoh })
        foreach (var ally in guards)
        {
            float power = 12f, impulse = 5f, stun = .3f;
            bool recalculate = true, skip;
            float playerChance = 1, animalChance = 1;
            loader.OnMinerHit(source.Entity.FindComponent<ComponentMiner>(true), ally.ComponentBody, origin,
                Vector3.UnitX, ref power, ref playerChance, ref animalChance, out skip);
            Check(skip && power == 0 && animalChance == 0, "native hit on allied body is suppressed");
            power = 12f;
            Check(loader.AttackBody(ally.ComponentBody, source, origin, Vector3.UnitX, ref power, true) && power == 0,
                "friendly attack canceled");
            loader.AttackPowerParameter(ally.ComponentBody, source, origin, Vector3.UnitX, ref impulse, ref stun, ref recalculate);
            loader.OnCreatureInjure(ally.ComponentHealth, .1f, source, false, "test", out skip);
            Check(skip && impulse == 0 && stun == 0, "friendly strike cannot injure, push or stun");
        }
        float melee = 12f;
        loader.AttackBody(animal.ComponentBody, mummy, origin, Vector3.UnitX, ref melee, true);
        Check(melee == 16f && animal.ComponentLocomotion.StunTime == .7f, "mummy bonus and snare apply to animals");
        melee = 24;
        loader.AttackBody(animal.ComponentBody, pharaoh, origin, Vector3.UnitX, ref melee, true);
        Check(melee == 30f, "pharaoh melee bonus applies to animals");
        time.m_gameTime += .9;
        ((IUpdateable)runtime).Update(.05f);
        Check(animal.ComponentHealth.Health < 1 && second.ComponentHealth.Health < 1 &&
            pharaoh.ComponentHealth.Health == 1 && mummy.ComponentHealth.Health == .2f, "verdict damages two enemies but no guardians");
        float before = animal.ComponentHealth.Health;
        time.m_gameTime += 6;
        ((IUpdateable)runtime).Update(.05f);
        Check(Math.Abs(before - animal.ComponentHealth.Health - .21f) < .001f, "all three curse ticks affect a non-player");
        bodies.RemoveBody(animal.ComponentBody);
        bodies.RemoveBody(second.ComponentBody);
        TidePalaceProbe.Put(animal.Entity, "m_isAddedToProject", false);
        TidePalaceProbe.Put(second.Entity, "m_isAddedToProject", false);
        scan();
        Check(chase.Target == null && boss.Target == null, "no targeting other guardians after despawn");
        pharaoh.ComponentBody.Position += 20 * Vector3.UnitX;
        scan();
        Check(Math.Abs(chase.m_componentMiner.AttackPower - 12f) < .001f, "aura leaves no attack drift");
        player.ComponentBody.Position = original;
    }

    private static ComponentCreature Animal(Project project, Vector3 position)
    {
        var entity = (Entity)FormatterServices.GetUninitializedObject(typeof(Entity));
        TidePalaceProbe.Put(entity, "m_project", project);
        TidePalaceProbe.Put(entity, "m_isAddedToProject", true);
        var animal = new ComponentCreature {
            m_entity = entity, Category = CreatureCategory.LandOther,
            ComponentBody = new ComponentBody { m_entity = entity, BoxSize = new Vector3(.8f), Position = position, Mass = 60f },
            ComponentHealth = new ComponentHealth { m_entity = entity, AttackResilience = 100f, Health = 1f },
            ComponentCreatureModel = new ComponentCreatureModel { m_entity = entity },
            ComponentLocomotion = new ComponentLocomotion { m_entity = entity }
        };
        animal.ComponentHealth.m_componentCreature = animal;
        TidePalaceProbe.Put(entity, "m_components", new List<Component> { animal, animal.ComponentBody,
            animal.ComponentHealth, animal.ComponentCreatureModel, animal.ComponentLocomotion });
        project.FindSubsystem<SubsystemBodies>(true).AddBody(animal.ComponentBody);
        return animal;
    }
}
