using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Xml.Linq;
using Engine;
using Engine.Graphics;
using Engine.Media;
using Game;
using GameEntitySystem;
using TemplatesDatabase;

public static class WildlifeNativeProbe
{
    static int checks;
    static void Check(bool ok, string label) { checks++; if (!ok) throw new Exception("Wildlife: " + label); }
    public static int Run(XElement xml, Assembly mod, ModelData guardModel, ModelData scorpionModel, ModelData patrolModel, ModelData archerModel, string assets)
    {
        var db = XmlDatabaseSerializer.LoadDatabase(xml);
        var gd = new GameDatabase(db);
        var nativeEgg = new EggBlock();
        var eggRoot=new Guid("300ff557-775f-4c7c-a88a-26655369f00b");
        // Traverse the same effective egg declarations as native EggBlock.Initialize,
        // without its graphics calls. This catches sparse tables and inherited collisions.
        int ownEggs=0;
        foreach(var entry in gd.Database.Root.GetExplicitNestingChildren(gd.ParameterSetType,false))
        {
            if(entry.EffectiveInheritanceRoot.Guid!=eggRoot) continue;
            int index=entry.GetNestedValue<int>("EggTypeIndex");
            if(index<0) continue;
            if(index>=nativeEgg.m_eggTypes.Count) nativeEgg.m_eggTypes.Count=index+1;
            nativeEgg.m_eggTypes[index]=new EggBlock.EggType {EggTypeIndex=index,TemplateName=entry.NestingParent.Name};
            if(index==50) {ownEggs++;Check(entry.NestingParent.Name=="SCIEPortChicken","egg 50 belongs to chicken");}
        }
        Check(ownEggs==1,"one effective chicken egg declaration");
        for(int i=0;i<nativeEgg.m_eggTypes.Count;i++) Check(nativeEgg.m_eggTypes[i]!=null,"dense native egg table "+i);
        foreach (string name in new[] { "Fox", "Rabbit", "Chicken", "Cat" })
        {
            var values = new ValuesDictionary();
            values.PopulateFromDatabaseObject(db.FindDatabaseObject("SCIEPort"+name, gd.EntityTemplateType, true));
            var model = values.GetValue<ValuesDictionary>("FourLeggedModel");
            Check(model.GetValue<string>("ModelName")=="Models/"+name,"model "+name);
            Check(model.GetValue<string>("TextureOverride")=="Textures/WildlifePalette","palette "+name);
            var animation = mod.GetType(model.GetValue<string>("Class"),true);
            Check(animation.Name == "Component"+name+"Model" &&
                (name=="Chicken" ? typeof(ComponentBirdModel) : typeof(ComponentFourLeggedModel)).IsAssignableFrom(animation),
                "native animation with species gestures "+name);
            var egg = values.GetValue<ValuesDictionary>("CreatureEggData");
            Check(egg.GetValue<int>("EggTypeIndex")== (name=="Chicken"?50:-1),"unique egg "+name);
            Check(!egg.GetValue<bool>("ShowEgg"),"no vanilla creative egg migration "+name);
            var eat = values.GetValue<ValuesDictionary>("EatPickableBehavior").GetValue<ValuesDictionary>("FoodFactors");
            Check(eat.GetValue<float>(name=="Cat" || name=="Fox"?"Fish":"Grass")>0,"native food "+name);
            if (name=="Chicken")
            {
                var lay=values.GetValue<ValuesDictionary>("LayEggBehavior");
                Check(lay.GetValue<string>("Class")==typeof(ComponentLayEggBehavior).FullName,"native laying component");
                Check(Math.Abs(lay.GetValue<float>("LayFrequency")-1f/480)<1e-7,"480 second mean opportunity");
                foreach (string field in new[]{"FlyAnimationSpeed","PeckAnimationSpeed","WalkAnimationSpeed","WalkBobHeight"}) Check(model.GetValue<float>(field)>=0,"bird setting "+field);
                Check(egg.GetValue<float>("NutritionalValue")>0,"egg edible");
            }
            if (name=="Cat") Check(values.GetValue<ValuesDictionary>("Creature").GetValue<CreatureCategory>("Category")==CreatureCategory.LandPredator,"cat excluded from fox prey mask");
        }
        Check(nativeEgg.GetEggTypeByCreatureTemplateName("SCIEPortChicken").EggTypeIndex==50,"native lookup resolves chicken");
        int data=EggBlock.SetIsLaid(EggBlock.SetEggType(0,50),true);
        Check(nativeEgg.GetEggType(data).TemplateName=="SCIEPortChicken" && !EggBlock.GetIsCooked(data),"native laid-egg data roundtrip");
        IdleMotionNativeProbe.Run(gd, mod, assets);
        CheckArthropods(gd, mod);
        CheckWorldModelCapacity(mod, guardModel, scorpionModel, patrolModel, archerModel);
        CheckLargeWildlife(gd, mod);
        CheckSkyHawk(gd,mod);
        CheckRoyalGuard(gd, mod);
        var flags=BindingFlags.Static|BindingFlags.NonPublic;
        var runtime=mod.GetType("SCIEPort.Features.Creatures.CreatureWorldSpawn",true);
        var spawn=new SubsystemCreatureSpawn();
        for(int repeat=0;repeat<3;repeat++) for(int i=0;i<10;i++) runtime.GetMethod("Register",flags).Invoke(null,new object[]{spawn,i});
        Check(spawn.m_creatureTypes.Count==10,"world registration idempotent");
        var old=Game.NetWork.CommonLib.WorkType;
        try
        {
            Game.NetWork.CommonLib.WorkType=Game.NetWork.WorkType.Local;
            CheckYeti(gd, spawn, mod);
            Game.NetWork.CommonLib.WorkType=Game.NetWork.WorkType.Client;
            foreach(var type in spawn.m_creatureTypes) Check(type.SpawnSuitabilityFunction(type,new Engine.Point3())==0,"client suitability rejected before world access");
            foreach(var type in spawn.m_creatureTypes) Check(type.SpawnFunction(type,new Engine.Point3())==0,"client spawn rejected before world access");
        }
        finally {Game.NetWork.CommonLib.WorkType=old;}
        return checks;
    }

    sealed class StockModelLoader : ModLoader { }

    static void CheckWorldModelCapacity(Assembly mod, ModelData guardModel, ModelData scorpionModel, ModelData patrolModel, ModelData archerModel)
    {
        const string hook = "GetMaxInstancesCount";
        var stock = new StockModelLoader();
        ModsManager.RegisterHook(hook, stock);
        var shader = (ModelShader)FormatterServices.GetUninitializedObject(typeof(ModelShader));
        shader.Transforms = new ShaderTransforms(stock.GetMaxInstancesCount());
        bool stockRejectsGuard = false;
        try { shader.InstancesCount = guardModel.Bones.Count; }
        catch (InvalidOperationException) { stockRejectsGuard = true; }
        Check(stockRejectsGuard, "stock renderer cannot draw the nine-bone guard at its default capacity");

        var loader = (ModLoader)Activator.CreateInstance(mod.GetType("SCIEPort.Mod.SCIEPortLoader", true));
        loader.__ModInitialize();
        int capacity = 0;
        ModsManager.HookAction(hook, registered =>
        {
            capacity = Math.Max(capacity, registered.GetMaxInstancesCount());
            return false;
        });
        Check(capacity >= scorpionModel.Bones.Count,
            "native world renderer obtains the expanded capacity through the loader's registered hook");

        shader.Transforms = new ShaderTransforms(capacity);
        foreach (ModelData model in new[] { guardModel, scorpionModel, patrolModel, archerModel })
        {
            shader.InstancesCount = model.Bones.Count;
            Check(shader.InstancesCount == model.Bones.Count &&
                model.Meshes.All(mesh => mesh.ParentBoneIndex >= 0 && mesh.ParentBoneIndex < shader.InstancesCount),
                "native shader accepts all imported world model bones");
        }
    }

    static void CheckRoyalGuard(GameDatabase gd, Assembly mod)
    {
        const string prefix = "SCIEPort.Features.Creatures.";
        var template = gd.Database.FindDatabaseObject("SCIEPortRoyalGuard", gd.EntityTemplateType, true);
        var values = new ValuesDictionary();
        values.PopulateFromDatabaseObject(template);
        var modelValues = values.GetValue<ValuesDictionary>("RoyalGuardModel");
        Check(modelValues.GetValue<string>("ModelName") == "Models/RoyalGuard"
            && modelValues.GetValue<string>("TextureOverride") == "Textures/RoyalGuard", "royal guard authored assets");
        Check(!values.GetValue<ValuesDictionary>("Spawn").GetValue<bool>("AutoDespawn"), "guards persist");
        var locomotion = values.GetValue<ValuesDictionary>("Locomotion");
        foreach (string speed in new[] { "WalkSpeed", "TurnSpeed", "JumpSpeed" })
            Check(locomotion.GetValue<float>(speed) > 0f, "guard patrol can navigate on foot: " + speed);
        foreach (string speed in new[] { "SwimSpeed", "FlySpeed", "LadderSpeed" })
            Check(locomotion.GetValue<float>(speed) == 0f, "guard patrol uses ground locomotion: " + speed);
        Check(values.GetValue<ValuesDictionary>("Pathfinding").GetValue<string>("Class") == typeof(ComponentPathfinding).FullName
            && values.GetValue<ValuesDictionary>("Pilot").GetValue<string>("Class") == typeof(ComponentPilot).FullName,
            "guard inherits fixed native navigation components");
        Check(!values.Values.OfType<ValuesDictionary>().Any(v =>
            v.GetValue<string>("Class", "").EndsWith("Behavior", StringComparison.Ordinal)), "guard template has no roaming or combat AI");
        var guardBlock = mod.GetType(prefix + "RoyalGuardSpawnBlock", true);
        var blockIds = mod.GetTypes().Where(type => type.IsSubclassOf(typeof(Block)))
            .Select(type => type.GetField("Index", BindingFlags.Public | BindingFlags.Static))
            .Where(field => field != null && field.IsLiteral).Select(field => (int)field.GetRawConstantValue());
        Check((int)guardBlock.GetField("Index").GetRawConstantValue() == 864 && blockIds.Count(id => id == 864) == 1,
            "unique royal guard item ID");
        var packages = mod.GetTypes().Concat(typeof(Game.NetWork.IPackage).Assembly.GetTypes())
            .Where(t => !t.IsAbstract && !t.IsInterface && typeof(Game.NetWork.IPackage).IsAssignableFrom(t))
            .Select(t => (Game.NetWork.IPackage)Activator.CreateInstance(t));
        Check(packages.Count(p => p.ID == 229) == 1 && packages.Count(p => p.ID == 228) == 1,
            "royal guard bow and strike packet IDs are unique");

        var model = (ComponentCreatureModel)Activator.CreateInstance(mod.GetType(modelValues.GetValue<string>("Class"), true));
        var creature = new ComponentCreature { ComponentBody = new ComponentBody { Position = new Vector3(5.5f, 63, 5.5f),
            Rotation = Quaternion.Identity },
            ComponentHealth = new ComponentHealth { Health = 1 } };
        creature.ComponentHealth.m_componentCreature = creature;
        var animal = new ComponentCreature { ComponentBody = new ComponentBody { Position = new Vector3(7f, 63, 5.5f), BoxSize = new Vector3(.8f) },
            ComponentHealth = new ComponentHealth { Health = 1, AttackResilience = 25 }, Category = CreatureCategory.LandPredator };
        animal.ComponentHealth.m_componentCreature = animal;
        var visitor = new ComponentPlayer { ComponentBody = new ComponentBody(), ComponentHealth = new ComponentHealth { Health = 1 } };
        var players = new SubsystemPlayers();
        players.m_componentPlayers.Add(visitor);
        var time = new SubsystemTime();
        var terrain = (SubsystemTerrain)FormatterServices.GetUninitializedObject(typeof(SubsystemTerrain));
        var bodies = new SubsystemBodies();
        const BindingFlags members = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        var project = (Project)FormatterServices.GetUninitializedObject(typeof(Project));
        typeof(Project).GetField("m_subsystems", members).SetValue(project,
            new List<Subsystem> { new SubsystemPlayerStats(), bodies, terrain, time, players });
        var addEntity = EntityBinder(project);
        var world = (WorldSettings)FormatterServices.GetUninitializedObject(typeof(WorldSettings));
        world.GameMode = GameMode.Challenging;
        var chase = new ComponentChaseBehavior { m_componentCreature = animal, m_range = 10, m_subsystemTime = time,
            m_subsystemGameInfo = new SubsystemGameInfo { WorldSettings = world },
            m_autoChaseMask = CreatureCategory.LandOther, m_chaseNonPlayerProbability = 1f };
        var duty = (Component)Activator.CreateInstance(mod.GetType(prefix + "ComponentRoyalGuardDuty", true));
        var path = new ComponentPathfinding { m_componentPilot = new ComponentPilot() };
        addEntity(61, new Component[] { creature, creature.ComponentBody, creature.ComponentHealth, model,
            new ComponentSpawn(), new ComponentCreatureSounds(), new ComponentLocomotion(), path, path.m_componentPilot, duty });
        addEntity(62, new Component[] { animal, animal.ComponentBody, animal.ComponentHealth, chase });
        addEntity(63, new Component[] { visitor, visitor.ComponentBody, visitor.ComponentHealth });
        creature.Load(values.GetValue<ValuesDictionary>("Creature"), null);
        typeof(SubsystemTerrain).GetProperty("Terrain").SetValue(terrain, new Terrain(), null);
        typeof(ComponentCreatureModel).GetField("m_componentCreature", members).SetValue(model, creature);
        typeof(ComponentCreatureModel).GetField("m_subsystemTime", members).SetValue(model, time);
        model.GetType().GetField("players", members).SetValue(model, players);
        model.GetType().GetField("terrain", members).SetValue(model, terrain);
        model.GetType().GetField("duty", members).SetValue(model, duty);
        duty.Load(new ValuesDictionary(), null);
        duty.OnEntityAdded();
        bodies.OnEntityAdded(animal.Entity);
        Action<double> dutyTick = now => { time.m_gameTime = now; ((IUpdateable)duty).Update(.16f); };
        var started = model.GetType().GetField("bowStarted", members);
        Func<double> lastBow = () => (double)started.GetValue(model);
        var braceUntil = model.GetType().GetField("braceUntil", members);
        Func<double> bracedUntil = () => (double)braceUntil.GetValue(model);
        var armor = model.GetType().GetMethod("HasAnimalArmor", BindingFlags.Static | BindingFlags.NonPublic);
        Func<ComponentCreature, bool> hasArmor = attacker => (bool)armor.Invoke(null, new object[] { creature.ComponentBody, attacker });
        Action<double, float, float> tick = (now, x, height) =>
        {
            visitor.ComponentBody.Position = creature.ComponentBody.Position + new Vector3(x, height, 0);
            time.m_gameTime = now;
            model.Update(.16f);
        };
        var role = Game.NetWork.CommonLib.WorkType;
        model.OnEntityAdded();
        try
        {
            terrain.Terrain.AllocateChunk(0, 0).State = TerrainChunkState.Valid;
            BlocksManager.Blocks[AirBlock.Index] = new AirBlock { IsCollidable = false };
            BlocksManager.Blocks[GraniteBlock.Index] = new GraniteBlock { IsCollidable = true };
            Check(MathUtils.IsPowerOf2((long)creature.Category) && !Enum.IsDefined(typeof(CreatureCategory), creature.Category),
                "soldier uses a single bit outside stock prey categories");
            Check(chase.ScoreTarget(creature) == 0f, "stock chase rejects the guard as automatic prey");
            CreatureCategory soldierCategory = creature.Category;
            creature.Category = CreatureCategory.LandOther;
            Check(chase.ScoreTarget(creature) > 0f, "the same hunt would have picked the old guard");
            creature.Category = soldierCategory;
            Check(hasArmor(animal) && !hasArmor(visitor) && !hasArmor(null), "animal-only armor leaves visitors and environment alone");
            var loader = (ModLoader)Activator.CreateInstance(mod.GetType("SCIEPort.Mod.SCIEPortLoader", true));
            Game.NetWork.CommonLib.WorkType = Game.NetWork.WorkType.Server;
            float power = 10f, impulseFactor = 5f, stunTime = .25f;
            bool recalculate = true;
            loader.AttackBody(creature.ComponentBody, animal, Vector3.Zero, Vector3.UnitX, ref power, true);
            loader.AttackPowerParameter(creature.ComponentBody, animal, Vector3.Zero, Vector3.UnitX,
                ref impulseFactor, ref stunTime, ref recalculate);
            Check(power == 3f && impulseFactor == 0f && stunTime == 0f && !recalculate,
                "native hooks reduce bite damage and remove bite knockback and stun");
            Game.NetWork.CommonLib.WorkType = Game.NetWork.WorkType.Client;
            tick(1, 2, 0);
            Check(double.IsNegativeInfinity(lastBow()), "client does not start an unsynchronized greeting");
            Game.NetWork.CommonLib.WorkType = Game.NetWork.WorkType.Local;
            tick(2, 2.6f, 0);
            tick(3, 2, 1);
            Check(double.IsNegativeInfinity(lastBow()), "outside greeting radius or on another floor");
            terrain.Terrain.SetCellValueFast(6, 64, 5, GraniteBlock.Index);
            tick(4, 2, 0);
            Check(double.IsNegativeInfinity(lastBow()), "wall occludes greetings");
            terrain.Terrain.SetCellValueFast(6, 64, 5, 0);
            tick(5, 2.5f, 0);
            Check(lastBow() == 5, "player arriving triggers bow");
            var weight = model.GetType().GetMethod("BowWeight", members);
            var anotherVisitor = new ComponentPlayer { ComponentBody = new ComponentBody
                { Position = creature.ComponentBody.Position + new Vector3(3f, 0, 0) }, ComponentHealth = new ComponentHealth { Health = 1 } };
            players.m_componentPlayers.Add(anotherVisitor);
            tick(7, 4, 0);
            Check(lastBow() == 5 && (float)weight.Invoke(model, new object[] { 7d }) > .99f,
                "a remaining visitor keeps the guard bowed beyond the old animation length");
            players.m_componentPlayers.Remove(anotherVisitor);
            tick(8, 3.1f, 0);
            tick(9, 2, 0);
            Check(lastBow() == 5, "lingering player does not repeat bow");
            tick(10, 3.3f, 0);
            Check(double.IsNegativeInfinity(lastBow()) && (float)weight.Invoke(model, new object[] { 10.5d }) == 0,
                "last visitor leaving the outer radius releases the bow");
            Game.NetWork.CommonLib.WorkType = Game.NetWork.WorkType.Server;
            tick(11, 2, 0);
            Check(lastBow() == 11, "host greets on re-entry");
            Check(creature.ComponentBody.Position == new Vector3(5.5f, 63, 5.5f), "greeting keeps feet in place");
            Check(bracedUntil() == 0, "a nearby animal does not trigger brace without an attack");
            creature.ComponentHealth.NetInjure(.01f, visitor, "");
            Check(bracedUntil() == 0 && lastBow() == 11, "no defense pose or retaliation against visitors");
            time.m_gameTime = 11.1;
            creature.ComponentHealth.NetInjure(.01f, animal, "");
            Check(double.IsNegativeInfinity(lastBow()) && bracedUntil() > 11.1, "native animal injury interrupts the greeting");
            Vector3 post = creature.ComponentBody.Position;
            animal.ComponentBody.Position = new Vector3(10, 63, 5.5f);
            animal.Category = CreatureCategory.LandOther;
            dutyTick(12);
            dutyTick(12.4);
            Check(!path.Destination.HasValue, "guard leaves passive animals alone");
            animal.Category = CreatureCategory.LandPredator;
            terrain.Terrain.SetCellValueFast(7, 63, 5, GraniteBlock.Index);
            terrain.Terrain.SetCellValueFast(7, 64, 5, GraniteBlock.Index);
            dutyTick(13);
            dutyTick(13.4);
            Check(!path.Destination.HasValue, "guard does not acquire a hidden animal through a wall");
            terrain.Terrain.SetCellValueFast(7, 63, 5, 0);
            terrain.Terrain.SetCellValueFast(7, 64, 5, 0);
            dutyTick(14);
            dutyTick(14.1);
            Check(path.Destination == animal.ComponentBody.Position, "host automatically pursues a visible predator on the native path");
            tick(14.2, 2, 0);
            Check(double.IsNegativeInfinity(lastBow()), "guard suspends greeting while away on duty");
            creature.ComponentBody.Position = new Vector3(8.2f, 63, 5.5f);
            dutyTick(14.4);
            terrain.Terrain.SetCellValueFast(9, 63, 5, GraniteBlock.Index);
            terrain.Terrain.SetCellValueFast(9, 64, 5, GraniteBlock.Index);
            dutyTick(14.7);
            Check(animal.ComponentHealth.Health == 1f, "strike rechecks terrain at impact");
            terrain.Terrain.SetCellValueFast(9, 63, 5, 0);
            terrain.Terrain.SetCellValueFast(9, 64, 5, 0);
            dutyTick(15.4);
            dutyTick(15.7);
            Check(animal.ComponentHealth.Health > 0f && animal.ComponentHealth.Health < 1f && !path.Destination.HasValue,
                "guard stops in melee range and lands the first native injury");
            dutyTick(16.3);
            Game.NetWork.CommonLib.WorkType = Game.NetWork.WorkType.Client;
            dutyTick(16.6);
            Check(animal.ComponentHealth.Health > 0f, "client cannot finish the pending strike");
            Game.NetWork.CommonLib.WorkType = Game.NetWork.WorkType.Server;
            dutyTick(16.6);
            Check(animal.ComponentHealth.Health == 0f, "host keeps striking the same enemy until it dies");
            dutyTick(16.8);
            Check(path.Destination == post, "guard navigates to the original post after the enemy dies");
            var saved = new ValuesDictionary();
            duty.Save(saved, null);
            Check(saved.GetValue<Vector3>("PostPosition") == post && saved.GetValue<Quaternion>("PostRotation") == Quaternion.Identity,
                "saving away from the post preserves original position and direction");
            path.Stop();
            duty = (Component)Activator.CreateInstance(duty.GetType());
            duty.m_entity = creature.Entity;
            duty.Load(saved, null);
            duty.OnEntityAdded();
            model.GetType().GetField("duty", members).SetValue(model, duty);
            dutyTick(17.3);
            Check(path.Destination == post, "loading away from the post continues the return");
            creature.ComponentBody.Position = post;
            dutyTick(18);
            Check(!path.Destination.HasValue && creature.ComponentBody.Rotation == Quaternion.Identity, "on arrival the guard stops and restores its post facing");
            tick(18.2, 2, 0);
            Check(lastBow() == 18.2, "guard greets again after returning to its post");
            model.OnEntityRemoved();
            CheckCastlePatrol(gd, mod, creature, model, animal, terrain, time, members);
            CheckRoyalArcher(gd, mod, project, terrain, bodies, time, animal, visitor, addEntity, members);
        }
        finally
        {
            Game.NetWork.CommonLib.WorkType = role;
            terrain.Terrain.Dispose();
        }
    }

    static void CheckRoyalArcher(GameDatabase gd, Assembly mod, Project project, SubsystemTerrain terrain,
        SubsystemBodies bodies, SubsystemTime time, ComponentCreature target, ComponentPlayer visitor,
        Action<ushort, Component[]> addEntity, BindingFlags members)
    {
        const string prefix = "SCIEPort.Features.Creatures.";
        var values = new ValuesDictionary();
        values.PopulateFromDatabaseObject(gd.Database.FindDatabaseObject("SCIEPortRoyalArcher", gd.EntityTemplateType, true));
        var modelValues = values.GetValue<ValuesDictionary>("RoyalGuardModel");
        var dutyValues = values.GetValue<ValuesDictionary>("RoyalGuardDuty");
        Check(modelValues.GetValue<string>("ModelName") == "Models/RoyalArcher" && dutyValues.GetValue<bool>("Ranged")
            && !values.GetValue<ValuesDictionary>("Spawn").GetValue<bool>("AutoDespawn"), "archer template activates ranged post duty");
        Check((int)mod.GetType(prefix + "RoyalArcherSpawnBlock", true).GetField("Index").GetRawConstantValue() == 862,
            "archer has a dedicated spawner ID");
        var shots = (Subsystem)Activator.CreateInstance(mod.GetType(prefix + "SubsystemRoyalArrows", true));
        shots.GetType().GetField("terrain", members).SetValue(shots, terrain);
        shots.GetType().GetField("bodies", members).SetValue(shots, bodies);
        ((List<Subsystem>)typeof(Project).GetField("m_subsystems", members).GetValue(project)).Add(shots);
        var archer = new ComponentCreature { ComponentBody = new ComponentBody
            { Position = new Vector3(3.5f, 63, 5.5f), BoxSize = new Vector3(.85f, 2.28f, .66f), Rotation = Quaternion.Identity },
            ComponentHealth = new ComponentHealth { Health = 1 } };
        archer.ComponentHealth.m_componentCreature = archer;
        var model = (ComponentCreatureModel)Activator.CreateInstance(mod.GetType(modelValues.GetValue<string>("Class"), true));
        var duty = (Component)Activator.CreateInstance(mod.GetType(dutyValues.GetValue<string>("Class"), true));
        var pilot = new ComponentPilot();
        var path = new ComponentPathfinding { m_componentPilot = pilot };
        addEntity(64, new Component[] { archer, archer.ComponentBody, archer.ComponentHealth, model, duty, pilot, path,
            new ComponentCreatureSounds(), new ComponentSpawn(), new ComponentLocomotion() });
        archer.Load(values.GetValue<ValuesDictionary>("Creature"), null);
        duty.Load(dutyValues, null);
        duty.OnEntityAdded();
        typeof(ComponentCreatureModel).GetField("m_componentCreature", members).SetValue(model, archer);
        typeof(ComponentCreatureModel).GetField("m_subsystemTime", members).SetValue(model, time);
        bodies.OnEntityAdded(archer.Entity);
        BlocksManager.Blocks[ArrowBlock.Index] = new ArrowBlock();
        target.ComponentBody.Position = new Vector3(14.5f, 63, 5.5f);
        target.Category = CreatureCategory.LandPredator;
        target.ComponentHealth.Health = 1f;
        visitor.ComponentBody.Position = new Vector3(9.5f, 63, 8.5f);
        visitor.ComponentBody.BoxSize = new Vector3(.8f, 2f, .8f);
        bodies.OnEntityAdded(visitor.Entity);

        var flightList = (System.Collections.ICollection)shots.GetType().GetField("flights", members).GetValue(shots);
        Func<bool> shoot = () => (bool)shots.GetType().GetMethod("TryShoot", members).Invoke(shots, new object[] { archer, target.ComponentBody });
        Action<double> tick = now => { time.m_gameTime = now; ((IUpdateable)duty).Update(.05f); };
        Action stepFlight = () => { for (int i = 0; i < 30; i++) ((IUpdateable)shots).Update(.05f); };
        Action<int> wall = id =>
        {
            for (int y = 63; y <= 65; y++) terrain.Terrain.SetCellValueFast(9, y, 5, id);
        };

        tick(30);
        tick(30.2);
        Check(flightList.Count == 0, "archer draws before firing");
        tick(30.9);
        Check(flightList.Count == 1 && !path.Destination.HasValue, "archer fires from his post at a distant predator");
        stepFlight();
        Check(target.ComponentHealth.Health < 1f && flightList.Count == 0, "swept arrow reaches a hostile target");

        target.ComponentHealth.Health = 1f;
        wall(GraniteBlock.Index);
        Check(!shoot(), "archer refuses a shot through a solid wall");
        wall(AirBlock.Index);
        Check(shoot(), "clear shot creates an arrow");
        wall(GraniteBlock.Index);
        stepFlight();
        Check(target.ComponentHealth.Health == 1f && terrain.Terrain.GetCellContents(9, 64, 5) == GraniteBlock.Index,
            "new terrain intercepts a shot without receiving projectile damage");
        wall(AirBlock.Index);

        Check(shoot(), "another arrow is in flight");
        visitor.ComponentBody.Position = new Vector3(8.5f, 63, 5.5f);
        stepFlight();
        Check(visitor.ComponentHealth.Health == 1f && target.ComponentHealth.Health == 1f,
            "visitor crossing the flight path is unharmed and stops the shot");
        Check(!shoot(), "visible visitor in the way prevents a shot");
        visitor.ComponentBody.Position = new Vector3(9.5f, 63, 8.5f);
        target.Category = CreatureCategory.LandOther;
        Check(!shoot(), "passive wildlife does not qualify for archery");
        target.Category = CreatureCategory.LandPredator;
        Vector3 post = archer.ComponentBody.Position;
        target.ComponentBody.Position = post + new Vector3(1.1f, 0, 0);
        tick(33);
        tick(34);
        Check(!shoot() && target.ComponentHealth.Health == 1f, "a close creature is not hit by unsafe bow fire");
        archer.ComponentBody.Position = post - new Vector3(.35f, 0, 0);
        archer.ComponentHealth.Injure(.01f, target, false, "test bite");
        tick(34.1);
        Check(target.ComponentHealth.Health == 1f && flightList.Count == 0, "counterattack has a windup before melee damage");
        tick(34.4);
        Check(target.ComponentHealth.Health < 1f && flightList.Count == 0 && visitor.ComponentHealth.Health == 1f,
            "archer counters the attacker after knockback without harming the visitor or firing an arrow");

        target.ComponentHealth.Health = 1f;
        archer.ComponentBody.Position = post;
        tick(36);
        archer.ComponentHealth.Injure(.01f, target, false, "test bite");
        tick(36.1);
        terrain.Terrain.SetCellValueFast(4, 63, 5, GraniteBlock.Index);
        terrain.Terrain.SetCellValueFast(4, 64, 5, GraniteBlock.Index);
        tick(36.4);
        Check(target.ComponentHealth.Health == 1f, "terrain added during the counterattack prevents damage");
        terrain.Terrain.SetCellValueFast(4, 63, 5, AirBlock.Index);
        terrain.Terrain.SetCellValueFast(4, 64, 5, AirBlock.Index);

        visitor.ComponentHealth.m_componentCreature = visitor;
        visitor.ComponentHealth.AttackResilience = 40f;
        visitor.ComponentMiner = new ComponentMiner();
        visitor.PlayerData = (PlayerData)FormatterServices.GetUninitializedObject(typeof(PlayerData));
        visitor.m_subsystemPlayerStats = project.FindSubsystem<SubsystemPlayerStats>(true);
        visitor.ComponentBody.Position = post + new Vector3(0, 0, -1.35f);
        tick(38);
        archer.ComponentHealth.Injure(.01f, visitor, false, "test player strike");
        tick(38.1);
        tick(38.4);
        Check(visitor.ComponentHealth.Health < 1f && target.ComponentHealth.Health == 1f,
            "archer retaliates against a player who hit him without switching to a bystander");

        var previous = Game.NetWork.CommonLib.WorkType;
        try
        {
            Game.NetWork.CommonLib.WorkType = Game.NetWork.WorkType.Client;
            Check(!shoot(), "client cannot launch an authoritative arrow");
            archer.ComponentHealth.NetInjure(.01f, target, "host injury notification");
            tick(40);
            tick(40.4);
            Check(target.ComponentHealth.Health == 1f, "client does not retaliate after the injury notification");
        }
        finally { Game.NetWork.CommonLib.WorkType = previous; }
    }

    static void CheckCastlePatrol(GameDatabase gd, Assembly mod, ComponentCreature guard,
        ComponentCreatureModel model, ComponentCreature tiger, SubsystemTerrain terrain, SubsystemTime time, BindingFlags members)
    {
        const string prefix = "SCIEPort.Features.Creatures.";
        var template = gd.Database.FindDatabaseObject("SCIEPortCastleGuard", gd.EntityTemplateType, true);
        var values = new ValuesDictionary();
        values.PopulateFromDatabaseObject(template);
        Check(values.GetValue<ValuesDictionary>("RoyalGuardModel").GetValue<string>("ModelName") == "Models/CastleGuard"
            && values.GetValue<ValuesDictionary>("CastlePatrol").GetValue<string>("Class") == prefix + "ComponentCastleGuard",
            "patrol template resolves separate equipped model and saved patrol component");
        var block = mod.GetType(prefix + "CastleGuardSpawnBlock", true);
        Check((int)block.GetField("Index").GetRawConstantValue() == 863, "patrol spawner keeps its own block ID");

        var routeType = mod.GetType(prefix + "CastleGuardRoute", true);
        var create = routeType.GetMethod("Create", BindingFlags.Static | BindingFlags.NonPublic);
        var first = new Point3(3, 62, 3);
        var last = new Point3(10, 62, 10);
        var one = new Point3(6, 62, 7);
        var two = new Point3(8, 62, 8);
        Func<Point3[], object> routeFor = stops => create.Invoke(null, new object[] { first, last, stops });
        object route = routeFor(new[] { one, two });
        Check(route != null && routeFor(new[] { one, one }) == null && routeFor(new[] { first, new Point3(11, 62, 10) }) == null,
            "patrol accepts a bounded loop and rejects duplicate or out-of-zone stops");
        terrain.Terrain.SetCellValueFast(one.X, one.Y, one.Z, GraniteBlock.Index);
        terrain.Terrain.SetCellValueFast(two.X, two.Y, two.Z, GraniteBlock.Index);

        var components = (List<Component>)typeof(Entity).GetField("m_components", members).GetValue(guard.Entity);
        var old = components.Single(c => c.GetType().Name == "ComponentRoyalGuardDuty");
        components.Remove(old);
        var duty = (Component)Activator.CreateInstance(old.GetType());
        var config = (Component)Activator.CreateInstance(mod.GetType(prefix + "ComponentCastleGuard", true));
        foreach (Component component in new[] { duty, config })
        {
            component.m_entity = guard.Entity;
            components.Add(component);
        }
        duty.Load(new ValuesDictionary(), null);
        config.Load(new ValuesDictionary(), null);
        duty.OnEntityAdded();
        model.GetType().GetField("duty", members).SetValue(model, duty);
        var path = guard.Entity.FindComponent<ComponentPathfinding>(true);
        tiger.ComponentHealth.Health = 1;
        tiger.Category = CreatureCategory.LandPredator;
        Action<double> tick = now => { time.m_gameTime = now; ((IUpdateable)duty).Update(.16f); };
        tiger.ComponentBody.Position = guard.ComponentBody.Position + new Vector3(1.6f, 0, 0);
        tick(18);
        tick(18.1);
        tick(18.4);
        Check(tiger.ComponentHealth.Health < 1f, "newly placed patrol guard defends its post before a route is assigned");

        config.GetType().GetMethod("ReplaceRoute", members).Invoke(config, new[] { route });
        tiger.ComponentHealth.Health = 1f;
        tiger.ComponentBody.Position = new Vector3(11.8f, 63, 7.5f);
        tick(19);
        Check(path.Destination.HasValue && Terrain.ToCell(path.Destination.Value.X) == one.X,
            "patrol walks to first stop and ignores a predator outside its defense area");
        guard.ComponentBody.Position = path.Destination.Value;
        tick(19.7);
        tick(20.3);
        Check(path.Destination.HasValue && Terrain.ToCell(path.Destination.Value.X) == two.X,
            "patrol advances to the next waypoint in order");
        tiger.ComponentBody.Position = new Vector3(9.5f, 63, 7.5f);
        tick(21.1);
        tick(21.6);
        Check(path.Destination == tiger.ComponentBody.Position, "patrol proactively chases an in-zone predator");
        guard.ComponentBody.Position = new Vector3(7.5f, 63, 7.5f);
        tick(21.65);
        tick(21.95);
        float injured = tiger.ComponentHealth.Health;
        Check(injured < 1f, "configured patrol lands the spear strike after closing on the predator");
        tiger.ComponentBody.Position = new Vector3(11.8f, 63, 7.5f);
        tick(22.1);
        Check(path.Destination.HasValue && Terrain.ToCell(path.Destination.Value.X) == two.X &&
            tiger.ComponentHealth.Health == injured, "crossing the defense boundary aborts pursuit and resumes the loop");
        var saved = new ValuesDictionary();
        config.Save(saved, null);
        config.Load(saved, null);
        Check(saved.GetValue<ValuesDictionary>("Patrol").GetValue<Point3>("Stop1") == two &&
            (int)config.GetType().GetProperty("NextStop", members).GetValue(config, null) == 1,
            "route and resume waypoint survive native component save/load");
    }

    static void CheckArthropods(GameDatabase gd, Assembly mod)
    {
        const string prefix = "SCIEPort.Features.Creatures.";
        var flags = BindingFlags.Static | BindingFlags.NonPublic;
        foreach (string species in new[] { "SandScorpion", "FiddlerCrab" })
        {
            bool scorpion = species == "SandScorpion";
            var values = new ValuesDictionary();
            values.PopulateFromDatabaseObject(gd.Database.FindDatabaseObject("SCIEPort" + species, gd.EntityTemplateType, true));
            var model = values.GetValue<ValuesDictionary>("ArthropodModel");
            Check(model.GetValue<string>("Class") == prefix + "ComponentWildArthropodModel", species + " model component");
            Check(model.GetValue<string>("ModelName") == "Models/" + species, species + " native asset");
            Check(model.GetValue<string>("TextureOverride") == "Textures/WildArthropods", species + " atlas");
            Check(values.GetValue<ValuesDictionary>("Arthropod").GetValue<bool>("IsScorpion") == scorpion, species + " behavior type");
            Check(values.GetValue<ValuesDictionary>("Body").GetValue<Vector3>("BoxSize").Y < .44f, species + " low physical body");
            Check(values.GetValue<ValuesDictionary>("Locomotion").GetValue<float>("FlySpeed") == 0f, species + " ground locomotion");
            if (!scorpion)
                Check(values.GetValue<ValuesDictionary>("Loot").GetValue<ValuesDictionary>("Loot").GetValue<string>("Crab") ==
                    "CrabBaitBlock;1;1", "crab drops one bait");
        }

        var packet = (Game.NetWork.IPackage)Activator.CreateInstance(mod.GetType(prefix + "ArthropodStingPackage", true));
        var nativePackages = typeof(Game.NetWork.IPackage).Assembly.GetTypes()
            .Where(t => !t.IsAbstract && !t.IsInterface && typeof(Game.NetWork.IPackage).IsAssignableFrom(t))
            .Select(t => (Game.NetWork.IPackage)Activator.CreateInstance(t));
        Check(packet.ID == 232 && nativePackages.All(p => p.ID != packet.ID), "native collision-free sting cue ID");
        packet.Handle(null, null, true);

        var habitat = mod.GetType(prefix + "ArthropodHabitat", true);
        var suitable = habitat.GetMethod("Suitable", flags);
        using (var terrain = new Terrain())
        {
            var chunk = terrain.AllocateChunk(0, 0);
            BlocksManager.Blocks[AirBlock.Index] = new AirBlock { IsCollidable = false };
            BlocksManager.Blocks[SandBlock.Index] = new SandBlock { IsCollidable = true };
            BlocksManager.Blocks[WaterBlock.Index] = new WaterBlock { IsCollidable = false };
            BlocksManager.Blocks[GraniteBlock.Index] = new GraniteBlock { IsCollidable = true };
            var p = new Point3(7, 65, 7);
            chunk.SetCellValueFast(p.X, p.Y - 1, p.Z, Terrain.MakeBlockValue(SandBlock.Index));
            chunk.SetShaftValueFast(p.X, p.Z, Terrain.ReplaceTopHeight(Terrain.ReplaceTemperature(0, 12), 64));
            Func<int, bool> habitatAt = species => (bool)suitable.Invoke(null, new object[] {terrain, species, p});
            Check(habitatAt(4), "warm exposed sand supports scorpion");
            Check(!habitatAt(5), "inland sand excludes crab");
            chunk.SetCellValueFast(8, 64, 7, Terrain.MakeBlockValue(WaterBlock.Index));
            chunk.SetCellValueFast(8, 63, 7, Terrain.MakeBlockValue(SandBlock.Index));
            Check(habitatAt(5), "shore beside shallow water supports crab");
            chunk.SetCellValueFast(8, 63, 7, Terrain.MakeBlockValue(WaterBlock.Index));
            Check(!habitatAt(5), "deep water does not provide crab refuge");
            chunk.SetCellValueFast(p.X, p.Y - 1, p.Z, Terrain.MakeBlockValue(GraniteBlock.Index));
            Check(!habitatAt(4), "bare granite is not a sand habitat");
            chunk.SetCellValueFast(p.X, p.Y - 1, p.Z, Terrain.MakeBlockValue(SandBlock.Index));
            chunk.SetCellValueFast(p.X, p.Y + 1, p.Z, Terrain.MakeBlockValue(GraniteBlock.Index));
            Check(!habitatAt(4) && !habitatAt(5), "covered site rejects both wildlife");
        }

        var strike = mod.GetType(prefix + "ComponentWildArthropod", true).GetMethod("CanSting", flags);
        Func<Vector3, bool> hit = delta => (bool)strike.Invoke(null, new object[] {delta, new Vector2(1, 0)});
        Check(hit(new Vector3(1.35f, .08f, .12f)), "locked strike line can hit");
        Check(!hit(new Vector3(1.35f, 0, .55f)), "side step escapes strike");
        Check(!hit(new Vector3(1.92f, 0, 0)) && !hit(new Vector3(-.2f, 0, 0)), "backing away or passing behind escapes strike");
        var bait = mod.GetType("SCIEPort.Features.Fishing.SubsystemFishing", true).GetMethod("IsBaitValue", flags);
        Func<int, bool> baitValue = value => (bool)bait.Invoke(null, new object[] {value});
        Check(baitValue(Terrain.MakeBlockValue(887)) && !baitValue(Terrain.MakeBlockValue(887, 0, 1)), "crab bait only accepts DATA 0");
        Check(baitValue(Terrain.MakeBlockValue(SeedsBlock.Index, 0, (int)SeedsBlock.SeedType.Rye)) &&
            baitValue(Terrain.MakeBlockValue(SeedsBlock.Index, 0, (int)SeedsBlock.SeedType.WildRye)), "existing rye baits preserved");
    }

    static Action<ushort, Component[]> EntityBinder(Project project)
    {
        const BindingFlags members = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        return (id, components) =>
        {
            var entity = (Entity)FormatterServices.GetUninitializedObject(typeof(Entity));
            entity.EntityId = id;
            typeof(Entity).GetField("m_project", members).SetValue(entity, project);
            typeof(Entity).GetField("m_isAddedToProject", members).SetValue(entity, true);
            typeof(Entity).GetField("m_components", members).SetValue(entity, new List<Component>(components));
            foreach (Component component in components) component.m_entity = entity;
        };
    }

    sealed class SkyRecorder : ModLoader
    {
        internal int Hits;
        internal ComponentBody Victim;
        public override bool AttackBody(ComponentBody target, ComponentCreature attacker, Vector3 point,
            Vector3 direction, ref float power, bool melee)
        {
            Check(melee && power == 5f, "hawk contact uses native melee power");
            Hits++;
            Victim = target;
            power = 0;
            return true;
        }
    }

    static void CheckSkyHawk(GameDatabase gd, Assembly mod)
    {
        const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public;
        var values = new ValuesDictionary();
        values.PopulateFromDatabaseObject(gd.Database.FindDatabaseObject("SCIEPortThunderHawk",gd.EntityTemplateType,true));
        var oldMode = Game.NetWork.CommonLib.WorkType;
        var oldHooks = ModsManager.ModHooks;
        var oldAir = BlocksManager.Blocks[0];
        var oldRock = BlocksManager.Blocks[3];
        var oldTerritories = SubsystemBedrockBlockBehavior.Territories;
        try
        {
            ModsManager.ModHooks = new Dictionary<string,ModsManager.ModHook>();
            SubsystemBedrockBlockBehavior.Territories = new Dictionary<Guid,Territoriy>();
            BlocksManager.Blocks[0] = new AirBlock { BlockIndex=0, IsCollidable=false };
            BlocksManager.Blocks[3] = new GraniteBlock { BlockIndex=3, IsCollidable=true };
            var recorder = new SkyRecorder();
            ModsManager.RegisterHook("AttackBody",recorder);
            foreach (var role in new[] {Game.NetWork.WorkType.Local,Game.NetWork.WorkType.Server})
            using (var cells = new Terrain())
            {
                Game.NetWork.CommonLib.WorkType = role;
                int initialHits = recorder.Hits;
                cells.AllocateChunk(0,0).State = TerrainChunkState.Valid;
                var terrain = (SubsystemTerrain)FormatterServices.GetUninitializedObject(typeof(SubsystemTerrain));
                typeof(SubsystemTerrain).GetProperty("Terrain").SetValue(terrain,cells,null);
                var world = (WorldSettings)FormatterServices.GetUninitializedObject(typeof(WorldSettings));
                world.GameMode = GameMode.Challenging;
                var info = new SubsystemGameInfo { WorldSettings=world };
                typeof(SubsystemTerrain).GetProperty("SubsystemGameInfo").SetValue(terrain,info,null);
                var project = new Project();
                var players = new SubsystemPlayers();
                var time = new SubsystemTime();
                var bodies = new SubsystemBodies();
                foreach (var sys in new Subsystem[]{terrain,time,players,info,bodies})
                {
                    typeof(Subsystem).GetField("m_project",flags).SetValue(sys,project);
                    project.m_subsystems.Add(sys);
                }
                var bind = EntityBinder(project);
                var brain = (Component)Activator.CreateInstance(mod.GetType(values.GetValue<ValuesDictionary>("IslandAnimal").GetValue<string>("Class"),true));
                var bird = new ComponentCreature { ComponentHealth = new ComponentHealth{Health=1},
                    ComponentBody = new ComponentBody { Position=new Vector3(8,191,8), Rotation=Quaternion.Identity, BoxSize=new Vector3(.65f,.76f,1.08f) }};
                var motion = new ComponentLocomotion();
                bind(21,new Component[]{ bird,bird.ComponentHealth,bird.ComponentBody,motion,brain });
                typeof(Entity).GetField("m_valuesDictionary",flags).SetValue(bird.Entity,values);
                var visitor = new ComponentPlayer { ComponentHealth = new ComponentHealth{Health=1},
                    ComponentBody = new ComponentBody { Position=new Vector3(8,181,8), BoxSize=new Vector3(.6f,1.8f,.6f) }};
                bind(22,new Component[]{ visitor,visitor.ComponentHealth,visitor.ComponentBody });
                visitor.ComponentBody.m_subsystemBodies = bodies;
                players.m_componentPlayers.Add(visitor);
                brain.Load(values.GetValue<ValuesDictionary>("IslandAnimal"),null);
                Action<double> tick = now => { time.m_gameTime=now; ((IUpdateable)brain).Update(.1f); };
                Game.NetWork.CommonLib.WorkType = Game.NetWork.WorkType.Client;
                tick(0);
                Check(!motion.FlyOrder.HasValue,"client cannot drive island flight");
                Game.NetWork.CommonLib.WorkType = role;
                tick(1);
                tick(6.1);
                Check(motion.FlyOrder.Value.Y>0 && recorder.Hits==initialHits,"hawk telegraphs dive");
                tick(7.5);
                Check(motion.FlyOrder.Value.Y<-.9f,"hawk dives after warning");
                cells.SetCellValueFast(8,185,8,3);
                tick(7.6);
                Check(motion.FlyOrder.Value.Y>0 && recorder.Hits==initialHits,"solid cover cancels dive");
                cells.SetCellValueFast(8,185,8,0);
                tick(15);
                tick(16.4);
                bird.ComponentBody.Position=new Vector3(8,182.5f,8);
                tick(16.5);
                tick(16.6);
                Check(recorder.Hits==initialHits+1 && recorder.Victim==visitor.ComponentBody &&
                    motion.FlyOrder.Value.Y>0,"one contact per dive before climbing");
                bird.ComponentBody.Position=new Vector3(8,191,8);
                tick(25);
                visitor.ComponentBody.Position=new Vector3(8,100,8);
                tick(26.5);
                Check(motion.FlyOrder.Value.Y>0 && recorder.Hits==initialHits+1,"lost altitude cancels chase");
            }
        }
        finally
        {
            Game.NetWork.CommonLib.WorkType = oldMode;
            ModsManager.ModHooks = oldHooks;
            BlocksManager.Blocks[0] = oldAir;
            BlocksManager.Blocks[3] = oldRock;
            SubsystemBedrockBlockBehavior.Territories = oldTerritories;
        }
    }

    static void CheckYeti(GameDatabase gd, SubsystemCreatureSpawn spawn, Assembly mod)
    {
        var kind = spawn.m_creatureTypes.Single(t => t.Name == "SCIEPortYeti");
        Check(kind.SpawnLocationType == SpawnLocationType.Surface && kind.RandomSpawn && !kind.ConstantSpawn, "native surface lists");
        var values = new ValuesDictionary();
        values.PopulateFromDatabaseObject(gd.Database.FindDatabaseObject(kind.Name, gd.EntityTemplateType, true));
        var visual = values.GetValue<ValuesDictionary>("HumanModel");
        Check(visual.GetValue<string>("Class") == "SCIEPort.Features.Creatures.ComponentYetiModel" &&
            visual.GetValue<string>("ModelName") == "Models/Yeti" && visual.GetValue<string>("TextureOverride") == "Textures/Yeti",
            "yeti native biped and dedicated texture");
        var ai = values.GetValue<ValuesDictionary>("ChaseBehavior");
        Check(ai.GetValue<string>("Class") == typeof(ComponentChaseBehavior).FullName &&
            values.GetValue<ValuesDictionary>("Miner").GetValue<float>("AttackPower") == 4.5f, "native chase and melee");
        Check(values.GetValue<ValuesDictionary>("CreatureEggData").GetValue<int>("EggTypeIndex") == -1, "no stock egg");
        var sky = (SubsystemSky)FormatterServices.GetUninitializedObject(typeof(SubsystemSky));
        var terrain = (SubsystemTerrain)FormatterServices.GetUninitializedObject(typeof(SubsystemTerrain));
        spawn.m_subsystemSky = sky;
        spawn.m_subsystemTerrain = terrain;
        var time = new SubsystemTime();
        var bodies = new SubsystemBodies();
        var world = (WorldSettings)FormatterServices.GetUninitializedObject(typeof(WorldSettings));
        var project = (Project)FormatterServices.GetUninitializedObject(typeof(Project));
        const BindingFlags members = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        typeof(Project).GetField("m_subsystems", members).SetValue(project, new List<Subsystem> {
            new SubsystemGameInfo { WorldSettings = world }, new SubsystemPlayerStats(), sky, time,
            new SubsystemNoise(), new SubsystemPlayers(), bodies, terrain });
        var bind = EntityBinder(project);
        var model = (ComponentHumanModel)Activator.CreateInstance(mod.GetType(visual.GetValue<string>("Class"), true));
        var beast = new ComponentCreature();
        var chase = new ComponentChaseBehavior();
        bind(71, new Component[] { beast, new ComponentBody { Position = new Vector3(7.5f,110,7.5f),
            Rotation = Quaternion.Identity, BoxSize = values.GetValue<ValuesDictionary>("Body").GetValue<Vector3>("BoxSize") },
            new ComponentHealth { Health = 1 }, new ComponentSpawn(), new ComponentCreatureSounds(), model,
            new ComponentLocomotion(), new ComponentPathfinding(), new ComponentMiner(), chase });
        typeof(Entity).GetField("m_valuesDictionary", members).SetValue(beast.Entity, values);
        beast.Load(values.GetValue<ValuesDictionary>("Creature"), null);
        Check(beast.Category == CreatureCategory.LandPredator && beast.DisplayName == "雪怪", "yeti predator identity");
        model.m_componentCreature = beast;
        model.m_subsystemTime = time;
        chase.Load(ai, null);
        var visitor = new ComponentPlayer { ComponentBody = new ComponentBody { Position = new Vector3(7.5f,110,-6.5f),
            BoxSize = new Vector3(.5f,1.77f,.5f) }, ComponentHealth = new ComponentHealth { Health = 1 } };
        bind(72, new Component[] { visitor, visitor.ComponentBody, visitor.ComponentHealth });
        bodies.AddBody(visitor.ComponentBody);
        var prey = new ComponentCreature { Category = CreatureCategory.LandOther, ComponentBody = new ComponentBody
            { Position = new Vector3(8,110,8) }, ComponentHealth = new ComponentHealth { Health = 1 } };
        bind(73, new Component[] { prey, prey.ComponentBody, prey.ComponentHealth });
        bodies.AddBody(prey.ComponentBody);
        chase.m_range = chase.m_dayChaseRange;
        world.GameMode = GameMode.Harmless;
        Check(chase.FindTarget() == null, "harmless player and nearby animals left alone");
        world.GameMode = GameMode.Challenging;
        Check(chase.FindTarget() == visitor, "selects player without provocation");
        visitor.ComponentBody.Position = new Vector3(7.5f,110,-10.5f);
        Check(chase.FindTarget() == null, "18 blocks outside daylight range");
        chase.m_range = chase.m_nightChaseRange;
        Check(chase.FindTarget() == visitor, "18 blocks inside nighttime range");
        visitor.ComponentBody.Position = new Vector3(7.5f,110,6.2f);
        sky.SkyLightIntensity = 1f;
        for (int i = 0; i < 25 && chase.Target == null; i++) {
            time.m_gameTime += .4;
            chase.Update(.1f);
        }
        Check(chase.Target == visitor && chase.ImportanceLevel > 0 && chase.IsBodyInAttackRange(visitor.ComponentBody),
            "native chase activates unprovoked and recognizes a melee target");
        int hits = 0;
        for (int i = 0; i < 20; i++) {
            model.AttackOrder = true;
            model.Update(.05f);
            if (model.IsAttackHitMoment) hits++;
        }
        Check(hits == 2, "native hand animation produces two contact frames in one second");
        using (var map = new Terrain())
        {
            typeof(SubsystemTerrain).GetProperty("Terrain").SetValue(terrain, map, null);
            BlocksManager.Blocks[SnowBlock.Index] = new SnowBlock { IsCollidable = false };
            var chunk = map.AllocateChunk(0, 0);
            chunk.State = TerrainChunkState.Valid;
            Action<int,int,int> snow = (x,y,z) => {
                chunk.SetCellValueFast(x,y-1,z,Terrain.MakeBlockValue(GraniteBlock.Index));
                chunk.SetCellValueFast(x,y,z,Terrain.MakeBlockValue(SnowBlock.Index));
                chunk.SetShaftValueFast(x,z,Terrain.ReplaceTopHeight(Terrain.ReplaceTemperature(0,1),y));
            };
            var p = new Point3(7,110,7);
            Func<float> weight = () => kind.SpawnSuitabilityFunction(kind,p);
            snow(7,110,7);
            snow(0,110,7);
            snow(14,110,7);
            Check(weight() == 0f, "flat high snowfield rejected");
            snow(7,115,14);
            Check(spawn.ProcessSpawnPoint(p, SpawnLocationType.Surface) == p && weight() > 0f,
                "native surface candidate lies inside the thin snow layer");
            Game.NetWork.CommonLib.WorkType = Game.NetWork.WorkType.Server;
            Check(weight() > 0f, "host accepts snowy ridge");
            spawn.m_creatures.Add(beast, true);
            Check(weight() == 0f, "no duplicate nearby yeti");
            beast.ComponentBody.Position = new Vector3(55,110,7);
            Check(weight() > 0f, "spawn resumes beyond local radius");
            spawn.m_creatures.Clear();
            map.SeasonTemperature = 8;
            Check(weight() == 0f, "warm mountain rejected");
            map.SeasonTemperature = 0;
            chunk.SetCellValueFast(6,112,6,Terrain.MakeBlockValue(GraniteBlock.Index));
            Check(weight() == 0f, "occupied head space rejected");
            chunk.SetCellValueFast(6,112,6,0);
            chunk.SetShaftValueFast(7,7,Terrain.ReplaceTopHeight(0,116));
            Check(weight() == 0f, "covered snow cave rejected");
            snow(7,110,7);
            chunk.SetCellValueFast(7,110,7,0);
            Check(weight() == 0f, "no bare peak spawn");
            p = new Point3(7,71,7);
            snow(7,71,7);
            Check(weight() == 0f, "snowy lowland rejected");
            p = new Point3(0,110,7);
            Check(weight() == 0f, "unloaded half of footprint rejected");
            chunk.State = TerrainChunkState.InvalidContents1;
            Check(weight() == 0f, "unfinished terrain rejected");
        }
    }

    private static void CheckLargeWildlife(GameDatabase gd, Assembly mod)
    {
        const string prefix = "SCIEPort.Features.Creatures.";
        foreach (string species in new[] { "MossbackTurtle", "CloudwingRay" })
        {
            bool ray = species == "CloudwingRay";
            var values = new ValuesDictionary();
            values.PopulateFromDatabaseObject(gd.Database.FindDatabaseObject("SCIEPort" + species, gd.EntityTemplateType, true));
            var model = values.GetValue<ValuesDictionary>("LargeWildlifeModel");
            Check(model.GetValue<string>("Class") == prefix + "ComponentLargeWildlifeModel", species + " model binding");
            Check(model.GetValue<string>("ModelName") == "Models/" + species &&
                model.GetValue<string>("TextureOverride") == "Textures/LargeWildlife", species + " material and model");
            Check(values.GetValue<ValuesDictionary>("LargeWildlife").GetValue<string>("Class") == prefix + "Component" + species,
                species + " behavior binding");
            var movement = values.GetValue<ValuesDictionary>("Locomotion");
            Check(ray ? movement.GetValue<float>("FlySpeed") > 0 && movement.GetValue<float>("WalkSpeed") == 0
                : movement.GetValue<float>("FlySpeed") == 0 && movement.GetValue<float>("WalkSpeed") > 0, species + " locomotion");
            var category = values.GetValue<ValuesDictionary>("Creature").GetValue<CreatureCategory>("Category");
            Check(category == (ray ? CreatureCategory.Bird : CreatureCategory.LandOther), species + " neutral native category");
            var body = values.GetValue<ValuesDictionary>("Body");
            var box = body.GetValue<Vector3>("BoxSize");
            Check(ray ? box.X < 2f && box.Z > 2f : box.X > 2.3f && box.Y > 1.6f &&
                body.GetValue<float>("MaxSmoothRiseHeight") >= 1f, species + " contact body matches core anatomy");
        }

        var block = (Block)Activator.CreateInstance(mod.GetType(prefix + "LargeWildlifeSpawnBlock", true));
        int[] creative = block.GetCreativeValues().ToArray();
        Check(creative.SequenceEqual(new[] { Terrain.MakeBlockValue(891), Terrain.MakeBlockValue(891, 0, 1), Terrain.MakeBlockValue(891, 0, 2), Terrain.MakeBlockValue(891, 0, 3) }),
            "one block exposes the four wildlife variants");
        Check(block.GetDisplayName(null, creative[0]) != block.GetDisplayName(null, creative[1]), "distinct spawner labels");
        Check(block.GetDisplayName(null, creative[2]) == "雪怪生成器", "yeti spawner at 891/data2");
        Check(block.GetDisplayName(null, creative[3]) == "阿努比斯生成器", "Anubis at 891/data3");
        var modelClass = mod.GetType(prefix + "ComponentLargeWildlifeModel", true);
        Check(typeof(IDrawable).IsAssignableFrom(modelClass), "ray can queue a native shadow even outside creature frustum");
        var packet = (Game.NetWork.IPackage)Activator.CreateInstance(mod.GetType(prefix + "LargeWildlifePosePackage", true));
        var nativePackages = typeof(Game.NetWork.IPackage).Assembly.GetTypes()
            .Where(t => !t.IsAbstract && !t.IsInterface && typeof(Game.NetWork.IPackage).IsAssignableFrom(t))
            .Select(t => (Game.NetWork.IPackage)Activator.CreateInstance(t));
        Check(packet.ID == 230 && nativePackages.All(p => p.ID != packet.ID), "large wildlife distinct native packet ID");
        packet.Handle(null, null, true);

        const BindingFlags Flags = BindingFlags.Static | BindingFlags.NonPublic;
        var habitat = mod.GetType(prefix + "LargeWildlifeHabitat", true);
        var suitable = habitat.GetMethod("Suitable", Flags);
        var foothold = habitat.GetMethod("TurtleFooting", Flags);
        var perch = habitat.GetMethod("TryPerch", Flags);
        var air = habitat.GetMethod("TryFlightFloor", Flags);
        var spawn = habitat.GetMethod("SpawnPosition", Flags);
        BlocksManager.Blocks[AirBlock.Index] = new AirBlock { IsCollidable = false };
        BlocksManager.Blocks[GrassBlock.Index] = new GrassBlock { IsCollidable = true };
        BlocksManager.Blocks[GraniteBlock.Index] = new GraniteBlock { IsCollidable = true };
        BlocksManager.Blocks[WaterBlock.Index] = new WaterBlock { IsCollidable = false };

        using (var terrain = new Terrain())
        {
            var chunk = terrain.AllocateChunk(0, 0);
            chunk.State = TerrainChunkState.Valid;
            for (int x = 0; x < 16; x++)
            for (int z = 0; z < 16; z++)
            {
                bool wet = x >= 9;
                chunk.SetCellValueFast(x, wet ? 78 : 79, z, Terrain.MakeBlockValue(GrassBlock.Index));
                if (wet) chunk.SetCellValueFast(x, 79, z, Terrain.MakeBlockValue(WaterBlock.Index));
                int climate = Terrain.ReplaceHumidity(Terrain.ReplaceTemperature(0, 10), 9);
                chunk.SetShaftValueFast(x, z, Terrain.ReplaceTopHeight(climate, 79));
            }
            Point3 point = new Point3(6, 80, 7);
            var tiles = new object[] { terrain, new Vector3(8.5f, 80, 7.5f), true, 0 };
            Check((bool)suitable.Invoke(null, new object[] { terrain, false, point }), "turtle selects walkable wetland");
            Check((bool)foothold.Invoke(null, tiles) && (int)tiles[3] == 80, "broad turtle can step along one-block mixed bank");
            Check(!(bool)foothold.Invoke(null, new object[] { terrain, new Vector3(8.5f, 80, 7.5f), false, 0 }),
                "dry planting rejects water in shell footprint");
            for (int x = 9; x < 16; x++)
            for (int z = 0; z < 16; z++)
            {
                chunk.SetCellValueFast(x, 79, z, 0);
                chunk.SetCellValueFast(x, 78, z, 0);
                chunk.SetCellValueFast(x, 76, z, Terrain.MakeBlockValue(GrassBlock.Index));
                chunk.SetCellValueFast(x, 77, z, Terrain.MakeBlockValue(WaterBlock.Index));
            }
            Check(!(bool)suitable.Invoke(null, new object[] { terrain, false, point }), "turtle rejects a cliff separating the shore");
            Check(!(bool)foothold.Invoke(null, tiles), "wide shell cannot stride over a cliff");
        }

        using (var terrain = new Terrain())
        {
            var chunk = terrain.AllocateChunk(0, 0);
            chunk.State = TerrainChunkState.Valid;
            for (int x = 0; x < 16; x++)
            for (int z = 0; z < 16; z++)
            {
                chunk.SetCellValueFast(x, 79, z, Terrain.MakeBlockValue(GrassBlock.Index));
                chunk.SetShaftValueFast(x, z, Terrain.ReplaceTopHeight(Terrain.ReplaceHumidity(0, 8), 79));
            }
            Point3 point = new Point3(7, 80, 7);
            var center = new Vector3(7.5f, 80, 7.5f);
            var airArgs = new object[] { terrain, center, 0f };
            Check((bool)suitable.Invoke(null, new object[] { terrain, true, point }), "ray selects open highland");
            Check((bool)air.Invoke(null, airArgs) && (float)airArgs[2] == 80f, "ray corridor follows the highest sampled surface");
            Check((bool)perch.Invoke(null, new object[] { terrain, center, new Vector3() }), "ray lands in a clear wing footprint");
            Check(!(bool)air.Invoke(null, new object[] { terrain, new Vector3(15.5f, 82, 15.5f), 0f }), "ray avoids unloaded wingspan");
            Vector3 launch = (Vector3)spawn.Invoke(null, new object[] { point, true });
            Check(launch.Y == 87f && launch.X == 7.5f && launch.Z == 7.5f, "natural ray begins in air over selected land");
            chunk.SetCellValueFast(11, 80, 7, Terrain.MakeBlockValue(GraniteBlock.Index));
            chunk.SetShaftValueFast(11, 7, Terrain.ReplaceTopHeight(0, 80));
            Check(!(bool)perch.Invoke(null, new object[] { terrain, center, new Vector3() }), "ray rejects a wingtip obstruction");
        }
    }
}
