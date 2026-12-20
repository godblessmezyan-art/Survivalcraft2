using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using Engine;
using Engine.Graphics;
using Engine.Media;
using Game;
using Game.NetWork;
using GameEntitySystem;
using TemplatesDatabase;

public static partial class PyramidGuardianProbe
{
    private static BitmapFont hudFont;

    public static void LoadHudFont(System.IO.Compression.ZipArchive zip)
    {
        hudFont = PianoNativeProbe.Metrics(zip);
        using (var language = zip.GetEntry("Assets/Lang/zh-CN.json").Open()) LanguageControl.loadJson(language);
    }

    private static void MythicHud(ComponentChaseBehavior boss, ComponentChaseBehavior beast)
    {
        var caches = (IDictionary)typeof(ContentManager).GetField("Caches", Static).GetValue(null);
        var previous = caches["Fonts/Pericles"];
        caches["Fonts/Pericles"] = new List<object> { hudFont };
        var gui = (ComponentGui)FormatterServices.GetUninitializedObject(typeof(ComponentGui));
        var root = new CanvasWidget();
        gui.ControlsContainerWidget = root;
        var type = runtimeType.Assembly.GetType("SCIEPort.Features.Creatures.AnubisHud", true);
        var hud = Create(type, gui);
        try
        {
            var show = type.GetMethod("Show", Instance);
            var health = beast.m_componentCreature.ComponentHealth;
            health.Health = .75f;
            foreach (var size in new[] { new Vector2(360, 740), new Vector2(640, 360), new Vector2(960, 540),
                new Vector2(1280, 720), new Vector2(2340, 1080) })
            {
                gui.m_leftControlsContainerWidget = new CanvasWidget();
                gui.m_rightControlsContainerWidget = new CanvasWidget();
                Widget.LayoutWidgetsHierarchy(gui.m_leftControlsContainerWidget, new Vector2(144, 60));
                Widget.LayoutWidgetsHierarchy(gui.m_rightControlsContainerWidget, new Vector2(120, 60));
                Widget.LayoutWidgetsHierarchy(root, size);
                show.Invoke(hud, new object[] { gui, boss, beast, 5d });
                Widget.LayoutWidgetsHierarchy(root, size);
                Check(root.Children.Count == 2, "two mythic bars without accumulating views");
                var bars = root.Children.Cast<CanvasWidget>().ToArray();
                var titles = bars.Select(b => b.Children.OfType<LabelWidget>().Single(l => l.IsVisible)).ToArray();
                Check(titles[0].Text == "神话 · 阿努比斯" && titles[1].Text == "神话 · 阿米特" &&
                    titles.All(l => l.m_lines.Single() == l.Text), "mythic names fit " + size +
                    string.Join("/", titles.Select(l => l.Text + " " + string.Join(";", l.m_lines))));
                var plates = bars.Select(b => b.Children.OfType<RectangleWidget>().ToArray()).ToArray();
                var pos = plates.Select(row => row[0].WidgetToScreen(Vector2.Zero)).ToArray();
                Check(pos[0].X + plates[0][0].ActualSize.X <= pos[1].X ||
                    pos[0].Y + plates[0][0].ActualSize.Y <= pos[1].Y - 22, "separate bars " + size);
                for (int i = 0; i < 2; i++)
                {
                    var bar = plates[i];
                    Check(bar.All(r => !r.IsHitTestVisible) && !titles[i].IsHitTestVisible &&
                        !bars[i].IsHitTestVisible, "transparent to touches");
                    Check(Math.Abs(bar[3].ActualSize.X - (bar[0].ActualSize.X - 8) * (i == 0 ? .5f : .75f)) < .01f,
                        "independent health fraction " + size);
                    Check(bar.All(r => r.WidgetToScreen(Vector2.Zero).X >= 0 &&
                        r.WidgetToScreen(r.ActualSize).X <= size.X && r.WidgetToScreen(r.ActualSize).Y <= size.Y) &&
                        (pos[i].Y >= 85 || (pos[i].X >= 144 && pos[i].X + bar[0].ActualSize.X <= size.X - 120)),
                        "inside screen and clear of top controls " + size);
                }
            }
            show.Invoke(hud, new object[] { gui, boss, null, 6d });
            Check(root.Children[0].IsVisible && !root.Children[1].IsVisible, "restore single boss bar");
            type.GetMethod("Remove", Instance).Invoke(hud, null);
            Check(root.Children.Count == 0, "release both bars");
            health.Health = 1;
        }
        finally
        {
            if (previous == null) caches.Remove("Fonts/Pericles");
            else caches["Fonts/Pericles"] = previous;
        }
    }

    private static void EyeGlow(Type world, ComponentFourLeggedModel model)
    {
        var draw = world.GetMethod("QueueEyeGlow", Static);
        var batch = new FlatBatch3D();
        var head = model.Model.FindBone("Head");
        var transforms = model.AbsoluteBoneTransformsForCamera;
        Action<float, double> render = (yaw, now) => {
            batch.Clear();
            model.SetBoneTransform(model.Model.RootBone.Index, Matrix.CreateRotationY((float)Math.PI) *
                Matrix.CreateTranslation(0, 0, -5));
            model.SetBoneTransform(head.Index, Matrix.CreateRotationY(yaw));
            model.ProcessBoneHierarchy(model.Model.RootBone, Matrix.Identity, transforms);
            draw.Invoke(null, new object[] { batch, model, now, false });
        };
        model.IsVisibleForCamera = true;
        foreach (var angle in new[] { 0f, .35f, -.35f })
        {
            render(angle, 2);
            Check(batch.TriangleVertices.Count == 204, "two eyes, three red layers each");
            for (int i = 0; i < 2; i++)
            {
                Vector3 local = Vector3.Transform(batch.TriangleVertices.Array[102 * i].Position,
                    Matrix.Invert(transforms[head.Index]));
                var slit = new Vector3(i == 0 ? -.345f : .345f, .232f, -.53f);
                Check(Vector3.Distance(local, slit) < .045f && local.Z < slit.Z, "glow tracks pupil through head yaw");
            }
        }
        render(0, 1);
        var rim = batch.TriangleVertices.Array[1].Position;
        render(0, 1.4);
        Check(Vector3.Distance(rim, batch.TriangleVertices.Array[1].Position) > .001f, "pulse");
        var reduced = world.Assembly.GetType("SCIEPort.Features.Stormhammer.StormhammerOptions").GetField("ReducedFlashes", Static);
        var prior = reduced.GetValue(null);
        try
        {
            reduced.SetValue(null, true);
            render(0, 1);
            rim = batch.TriangleVertices.Array[1].Position;
            render(0, 1.4);
            Check(batch.TriangleVertices.Array[1].Position == rim, "steady eyes under reduced flashes");
        }
        finally { reduced.SetValue(null, prior); }
        model.m_componentCreature.ComponentHealth.Health = 0;
        render(0, 2);
        Check(batch.TriangleVertices.Count == 0, "eyes go dark on death");
        model.m_componentCreature.ComponentHealth.Health = 1;
        render((float)Math.PI, 2);
        Check(batch.TriangleVertices.Count == 0, "no glow on the back of the head");
        model.IsVisibleForCamera = false;
        render(0, 2);
        Check(batch.TriangleVertices.Count == 0, "no offscreen glow");
        model.Animate();
    }

    private static void AmmitTemplate(GameDatabase database, string assets, IDictionary caches, Texture2D texture)
    {
        foreach (var type in runtimeType.Assembly.GetTypes())
        {
            if (type.IsAbstract || !type.IsSubclassOf(typeof(Block))) continue;
            var index = type.GetField("Index", Static);
            if (index == null || !index.IsLiteral) continue;
            int id = (int)index.GetRawConstantValue();
            if (id < 827 || id > 834) continue;
            BlocksManager.Blocks[id] = (Block)Activator.CreateInstance(type);
            BlocksManager.Blocks[id].BlockIndex = id;
        }
        BlocksManager.LoadBlocksData(File.ReadAllText(Path.Combine(assets, "Blocks/Duat.csv")));
        var values = new ValuesDictionary();
        values.PopulateFromDatabaseObject(database.Database.FindDatabaseObject("SCIEPortAmmit", database.EntityTemplateType, true));
        DatabaseManager.m_valueDictionaries.Add("SCIEPortAmmit", values);
        var egg = values.GetValue<ValuesDictionary>("CreatureEggData");
        Check(!egg.GetValue<bool>("ShowEgg") && egg.GetValue<int>("EggTypeIndex") == -1 &&
            !values.GetValue<ValuesDictionary>("Spawn").GetValue<bool>("AutoDespawn"), "Ammit is arena-only");
        using (var png = File.OpenRead(Path.Combine(assets, "Textures/Ammit.png")))
        {
            var image = Engine.Media.Image.Load(png);
            Check(image.Width == 128 && image.Height == 32, "Ammit palette");
        }
        caches.Add("Textures/Ammit", new List<object> { texture });
        using (var dae = File.OpenRead(Path.Combine(assets, "Models/Ammit.dae")))
        {
            var model = new Model();
            var data = ModelData.Load(dae);
            foreach (var bone in data.Bones)
                model.NewBone(bone.Name, bone.Transform, bone.ParentBoneIndex < 0 ? null : model.Bones[bone.ParentBoneIndex]);
            Check(data.Meshes.Count == 7 && model.Bones.Count == 7 && model.FindBone("Jaw").ParentBone == model.FindBone("Head"),
                "Ammit seven native bones and lower jaw");
            caches.Add("Models/Ammit", new List<object> { model });
        }
    }

    private static void AmmitCombat(Project project, Subsystem world, ComponentChaseBehavior boss, ComponentPlayer player, WorkType role)
    {
        var t = world.GetType();
        var time = project.FindSubsystem<SubsystemTime>(true);
        var info = project.FindSubsystem<SubsystemGameInfo>(true);
        var drops = project.FindSubsystem<SubsystemPickables>(true);
        drops.m_subsystemGameInfo = info;
        var terrain = project.FindSubsystem<SubsystemTerrain>(true).Terrain;
        var field = t.GetField("duat", Instance);
        var updater = project.FindSubsystem<SubsystemTerrain>(true).TerrainUpdater;
        var parameters = typeof(TerrainUpdater).GetField("m_updateParameters", Instance).GetValue(updater);
        TidePalaceProbe.Put(parameters, "Locations", new Dictionary<int, TerrainUpdater.UpdateLocation>());
        TidePalaceProbe.Put(updater, "m_updateParameters", parameters);
        TidePalaceProbe.Put(updater, "m_pendingLocations", new Dictionary<int, TerrainUpdater.UpdateLocation?>());
        TidePalaceProbe.Put(player.PlayerData, "m_isMainPlayer", true);
        player.PlayerData.m_stateMachine = new StateMachine();
        player.PlayerData.m_stateMachine.AddState("Playing", null, null, null);
        player.PlayerData.m_stateMachine.TransitionTo("Playing");
        object[] anchor = { info.WorldSeed, 0, 0 };
        t.Assembly.GetType("SCIEPort.Features.Creatures.DuatRules").GetMethod("Anchor", Static).Invoke(null, anchor);
        int ax = (int)anchor[1], az = (int)anchor[2];
        var center = new Vector3(ax + 40.5f, 87, az + 20.5f);
        var landing = center + new Vector3(-7, 0, 43);
        var origin = player.ComponentBody.Position;
        var leader = boss.m_componentCreature;
        // The headless fixture is a base Project. Use the actual ProjectNet ID allocator.
        var ids = (ProjectNet)FormatterServices.GetUninitializedObject(typeof(ProjectNet));
        ids.EntityMaps = new Dictionary<int, Entity>();
        ids.GenerateEntityId(boss.Entity);
        project.BeforeEntityAdded += (sender, e) => ids.GenerateEntityId(e.Entity);
        project.EntityRemoved += (sender, e) => ids.EntityMaps.Remove(e.Entity.EntityId);
        var apply = t.Assembly.GetType("SCIEPort.Features.Creatures.DuatTerrain").GetMethod("Apply", Static);
        for (int i = 0; i < 5; i++)
        for (int j = 0; j < 5; j++)
        {
            var chunk = terrain.AllocateChunk((ax >> 4) + i, (az >> 4) + j);
            Check((bool)apply.Invoke(null, new object[] { chunk, info.WorldSeed }), "generated Duat chunk");
            chunk.State = TerrainChunkState.Valid;
        }
        Action step = () => { time.m_gameTime += .05; ((IUpdateable)world).Update(.05f); };
        leader.ComponentHealth.Health = .51f;
        ((IUpdateable)boss).Update(.05f);
        Check(field.GetValue(world) == null && project.Entities.Count == 1, "no Ammit above half health");
        leader.ComponentHealth.Health = .5f;
        ((IUpdateable)boss).Update(.05f);
        var session = field.GetValue(world);
        Check(session != null && project.Entities.Count == 1 && boss.Target == null,
            "half health opens Duat without early spawn or continued attacks");
        Action ensure = () => t.GetMethod("EnsureAmmit", Instance).Invoke(world, new object[] { session, time.GameTime });
        ensure();
        Check(project.Entities.Count == 1, "no companion before commit");
        for (int i = 0; i < 100 && project.Entities.Count == 1; i++) step();
        ensure();
        Check(project.Entities.Count == 2 && player.ComponentBody.Position == landing &&
            leader.ComponentBody.Position == center, role + " one Ammit on combat entry");
        var entity = project.Entities.Single(e => e != boss.Entity);
        var beast = entity.FindComponent<ComponentChaseBehavior>(true);
        var ally = beast.m_componentCreature;
        Check(entity.EntityId > 0 && ally.DisplayName == "阿米特" && ally.ComponentHealth.AttackResilience == 2400 &&
            beast.m_componentMiner.AttackPower == 14 && !ally.ComponentSpawn.AutoDespawn, role + " native companion profile");
        var model = entity.FindComponent<ComponentFourLeggedModel>(true);
        EyeGlow(t, model);
        MythicHud(boss, beast);
        foreach (string cause in new[] { "死亡领域", "阿比斯·虚夜湮灭" })
        {
            var limit = boss.GetType().GetMethod("LimitExecution", Static);
            Check((bool)limit.Invoke(null, new object[] { ally.ComponentHealth, 1f, null, false, cause }) &&
                Math.Abs(ally.ComponentHealth.Health - .9f) < .001f, "Ammit resists " + cause);
            ally.ComponentHealth.Health = 1;
        }
        var jaw = model.Model.FindBone("Jaw");
        model.m_buttFactor = 1;
        model.m_buttPhase = .3f;
        model.Animate();
        Check(model.GetBoneTransform(jaw.Index).Value.M23 < -.35f, "open jaw before bite");
        model.m_buttPhase = .5f;
        model.Animate();
        Check(Math.Abs(model.GetBoneTransform(jaw.Index).Value.M23) < .001f, "snap shut on hit");
        Action tick = () => {
            time.m_gameTime += .4;
            ((IUpdateable)boss).Update(.05f);
            ((IUpdateable)beast).Update(.05f);
        };
        CommonLib.WorkType = WorkType.Client;
        tick();
        Check(beast.Target == null && boss.Target == null, "client does not choose targets");
        CommonLib.WorkType = role;
        tick();
        Check(boss.Target == player && beast.Target == player && beast.ScoreTarget(player) > 0 &&
            boss.ScoreTarget(player) > 0, role + " both target distant landing");
        var protect = t.GetMethod("FriendlyFire", Static);
        Check((bool)protect.Invoke(null, new object[] { ally.ComponentHealth, leader }) &&
              (bool)protect.Invoke(null, new object[] { leader.ComponentHealth, ally }) &&
              !(bool)protect.Invoke(null, new object[] { ally.ComponentHealth, player }), "reciprocal ally protection");
        var save = new ValuesDictionary();
        world.Save(save);
        var meta = save.GetValue<ValuesDictionary>("Duat").GetValue<ValuesDictionary>("Meta");
        Check(meta.GetValue<int>("AmmitId") == entity.EntityId, "companion bound to session");
        var savedField = t.GetField("duatSaved", Instance);
        t.GetMethod("LoadDuat", Instance).Invoke(world, new object[] { save });
        var saved = savedField.GetValue(world);
        Check(saved != null && (int)saved.GetType().GetField("AmmitId", Instance).GetValue(saved) == entity.EntityId,
            "round-trip Ammit id");
        field.SetValue(world, null);
        step();
        session = field.GetValue(world);
        Check(session != null && project.Entities.Count == 2 && entity.IsAddedToProject,
            "resume binds the existing Ammit without spawning a duplicate");
        var second = TidePalaceProbe.MakePlayer(project);
        second.ComponentBody = new ComponentBody { m_entity = second.Entity, Position = center + 6 * Vector3.UnitX };
        tick();
        Check(boss.Target == player && beast.Target == player, "a late arrival does not join combat");
        var party = (IList)field.FieldType.GetField("Participants", Instance).GetValue(session);
        var member = Create(party.GetType().GetGenericArguments()[0]);
        TidePalaceProbe.Put(member, "Player", second);
        TidePalaceProbe.Put(member, "Guid", second.PlayerGuid);
        TidePalaceProbe.Put(member, "Local", true);
        party.Add(member);
        tick();
        Check(boss.Target == second && beast.Target == second, "both switch to a closer participant");
        second.ComponentHealth.Health = 0;
        tick();
        Check(boss.Target == player && beast.Target == player, "both switch away from a dead participant");
        party.Remove(member);
        ally.ComponentBody.Position = center + 2 * Vector3.UnitZ;
        var animal = Animal(project, center + 4 * Vector3.UnitZ);
        tick();
        Check(boss.Target == player && beast.Target == player, "ignore nearer ally and bystander");
        var at = center + Vector3.UnitY * .65f;
        t.GetMethod("Launch", Instance).Invoke(world, new object[] { boss, at, at + Vector3.UnitZ * 6, false });
        ((IUpdateable)world).Update(.3f);
        Check(ally.ComponentHealth.Health == 1 && animal.ComponentHealth.Health < 1, "bolt passes through Ammit");
        t.GetMethod("Burst", Instance).Invoke(world, new object[] { boss, 150U, ally.ComponentBody.Position, false });
        Check(ally.ComponentHealth.Health == 1, "mark skips Ammit");
        project.FindSubsystem<SubsystemBodies>(true).RemoveBody(animal.ComponentBody);
        player.ComponentBody.Position = origin;
        tick();
        Check(beast.Target == null && boss.Target == null, "both disengage across realms");
        player.ComponentBody.Position = landing;
        tick();
        Check(beast.Target == player && boss.Target == player, "reacquire participant");
        var oldMode = info.WorldSettings.GameMode;
        info.WorldSettings.GameMode = GameMode.Harmless;
        tick();
        Check(beast.Target == null && boss.Target == null, "harmless disables both attackers");
        info.WorldSettings.GameMode = GameMode.Survival;
        player.ComponentBody.Mass = 70;
        player.m_subsystemPlayerStats = project.FindSubsystem<SubsystemPlayerStats>(true);
        player.ComponentHealth.m_componentCreature = player;
        player.ComponentHealth.AttackResilience = 100;
        player.ComponentBody.Position = ally.ComponentBody.Position + Vector3.UnitZ * 1.55f;
        player.ComponentCreatureModel.m_eyePosition = player.ComponentBody.Position + Vector3.UnitY * 1.55f;
        tick();
        entity.FindComponent<ComponentBehaviorSelector>(true).Update(.05f);
        Check(beast.IsActive && beast.IsTargetInAttackRange(player.ComponentBody), "selector enables native bite at contact");
        model.m_buttPhase = .44f;
        model.AttackOrder = true;
        model.Update(.05f);
        Check(model.IsAttackHitMoment, "native bite reaches hit frame");
        ((IUpdateable)beast).Update(.05f);
        Check(player.ComponentHealth.Health < .89f && player.ComponentHealth.Health > .83f, "native bite damages player");
        player.ComponentHealth.Health = 1f;
        info.WorldSettings.GameMode = oldMode;
        beast.IsActive = false;
        if (role == WorkType.Local)
        {
            ally.ComponentHealth.Health = 0;
            project.RemoveEntity(entity, true);
            time.m_gameTime += 12;
            ensure();
            save = new ValuesDictionary();
            world.Save(save);
            Check(project.Entities.Count == 1 && save.GetValue<ValuesDictionary>("Duat").GetValue<ValuesDictionary>("Meta")
                .GetValue<int>("AmmitId") == -1, "no respawn after Ammit dies");
            player.ComponentHealth.Health = 0;
            step();
            time.m_gameTime += 6;
            step();
            Check(field.GetValue(world) == null && leader.ComponentHealth.Health == 1, "empty arena resets fight");
            // An altar change invalidates lighting. This fixture has no background chunk worker.
            player.ComponentHealth.Health = 1;
            player.ComponentBody.Position = origin;
            leader.ComponentHealth.Health = .5f;
            ((IUpdateable)boss).Update(.05f);
            for (int frame = 0; frame < 100 && project.Entities.Count == 1; frame++)
            {
                for (int i = 0; i < 5; i++)
                for (int j = 0; j < 5; j++)
                    terrain.GetChunkAtCell(ax + i * 16, az + j * 16).State = TerrainChunkState.Valid;
                step();
            }
            Check(project.Entities.Count == 2, "a fresh encounter gets a new companion");
            player.ComponentHealth.Health = 0;
            step();
            time.m_gameTime += 6;
            step();
            Check(project.Entities.Count == 1 && field.GetValue(world) == null, "party wipe removes live Ammit");
            player.ComponentHealth.Health = 1;
        }
        else
        {
            leader.ComponentHealth.Health = 0;
            ((IUpdateable)world).Update(.05f);
            Check(!entity.IsAddedToProject && field.GetValue(world) == session &&
                (bool)field.FieldType.GetField("Victory", Instance).GetValue(session), "boss first, clear Ammit for manual exit");
            Check(drops.Pickables.Count(item => Terrain.ExtractContents(item.Value) == 861 &&
                Vector3.DistanceSquared(item.Position, center) < 4) == 1, "one heart in the hall");
            field.SetValue(world, null);
        }
        player.ComponentBody.Position = origin;
        Console.WriteLine(role + " Duat: Ammit spawn, focus, jaw, friendly fire, save and cleanup passed.");
    }
}
