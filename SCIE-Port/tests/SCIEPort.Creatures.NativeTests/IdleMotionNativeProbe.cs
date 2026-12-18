using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using Engine;
using Engine.Graphics;
using Engine.Media;
using Game;
using Game.NetWork;
using GameEntitySystem;
using TemplatesDatabase;

public static class IdleMotionNativeProbe
{
    const BindingFlags Members = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
    static readonly Dictionary<string, string> Motions = new Dictionary<string, string>
    {
        {"Fox", "Leg1"}, {"Rabbit", "Leg1"}, {"Cat", "Leg1"}, {"Chicken", "Wing2"},
        {"Chef", "Hand2"}, {"WinterSanta", "Hand1"}, {"Mummy", "Hand1"}, {"Pharaoh", "Hand2"},
        {"Yeti", "Hand1"}, {"RoyalGuard", "Torso"}, {"CastleGuard", "ForearmR"}, {"RoyalArcher", "ArmL"},
        {"MossbackTurtle", "Tail"}, {"CloudwingRay", "WingTipL"}, {"SandScorpion", "Tail3"},
        {"FiddlerCrab", "ClawR"}, {"Cerberus", "Jaw"}, {"NightmareKnight", "SwordArm"},
        {"BoneDragon_Saddled", "WingL"}
    };

    static T Shell<T>()
    {
        var value = (T)FormatterServices.GetUninitializedObject(typeof(T));
        GC.SuppressFinalize(value);
        return value;
    }

    static void Require(bool ok, string message)
    {
        if (!ok) throw new Exception("Creature motion: " + message);
    }

    public static void Run(GameDatabase gd, Assembly mod, string assets)
    {
        var original = CommonLib.WorkType;
        try
        {
            foreach (var role in new[] { WorkType.Local, WorkType.Server, WorkType.Client })
            {
                CommonLib.WorkType = role;
                var signatures = new HashSet<string>();
                foreach (var pair in Motions)
                {
                    try
                    {
                        string signature = Inspect(gd, mod, assets, pair.Key, pair.Value, 41);
                        Require(signatures.Add(signature), "duplicated trajectory");
                        if (pair.Key == "Cat")
                            Require(signature != Inspect(gd, mod, assets, pair.Key, pair.Value, 42), "synchronized cats");
                    }
                    catch (Exception ex) { throw new Exception(role + " " + pair.Key + ": " + ex, ex); }
                }
                Console.WriteLine("Idle motion " + role + ": " + signatures.Count + " distinct non-head trajectories");
            }
        }
        finally { CommonLib.WorkType = original; }
    }

    static string Inspect(GameDatabase gd, Assembly mod, string assets, string name, string joint, ushort id)
    {
        var values = new ValuesDictionary();
        values.PopulateFromDatabaseObject(gd.Database.FindDatabaseObject("SCIEPort" + name, gd.EntityTemplateType, true));
        var visual = values.Values.OfType<ValuesDictionary>().Single(v =>
            v.GetValue<string>("ModelName", "").StartsWith("Models/"));
        string path = visual.GetValue<string>("ModelName");
        var model = (ComponentCreatureModel)Activator.CreateInstance(mod.GetType(visual.GetValue<string>("Class"), true));
        var body = new ComponentBody { Rotation = Quaternion.Identity, StandingOnValue = 3,
            BoxSize = values.GetValue<ValuesDictionary>("Body").GetValue<Vector3>("BoxSize") };
        var creature = new ComponentCreature { ComponentBody = body, ComponentCreatureModel = model,
            ComponentHealth = new ComponentHealth { Health = 1 }, ComponentSpawn = new ComponentSpawn(),
            ComponentLocomotion = new ComponentLocomotion { LookAngles = new Vector2(.7f, .12f) } };
        creature.ComponentHealth.m_componentCreature = creature;
        var info = new SubsystemGameInfo { WorldSettings = Shell<WorldSettings>() };
        info.WorldSettings.TimeOfDayMode = TimeOfDayMode.Night;
        var clock = new SubsystemTime();
        var project = Shell<Project>();
        var subsystems = new List<Subsystem> { clock, info, new SubsystemTimeOfDay { m_subsystemGameInfo = info },
            new SubsystemPlayers(), Shell<SubsystemTerrain>(), Shell<SubsystemSky>(), Shell<SubsystemAudio>(),
            Shell<SubsystemParticles>(), Shell<SubsystemShadows>(), Shell<SubsystemModelsRenderer>(),
            Shell<SubsystemSoundMaterials>(), Shell<SubsystemNoise>() };
        typeof(Project).GetField("m_subsystems", Members).SetValue(project, subsystems);
        var entity = Shell<Entity>();
        entity.EntityId = id;
        typeof(Entity).GetField("m_project", Members).SetValue(entity, project);
        typeof(Entity).GetField("m_isAddedToProject", Members).SetValue(entity, true);
        var components = new List<Component> { creature, body, creature.ComponentSpawn, model,
            creature.ComponentLocomotion, creature.ComponentHealth };
        foreach (var extra in new[] { "Chef.ComponentChef", "Creatures.ComponentRoyalGuardDuty" })
            components.Add((Component)Activator.CreateInstance(mod.GetType("SCIEPort.Features." + extra, true)));
        typeof(Entity).GetField("m_components", Members).SetValue(entity, components);
        foreach (var c in components) c.m_entity = entity;
        if (name == "Chef")
        {
            var chef = components.Single(c => c.GetType().Name == "ComponentChef");
            chef.GetType().GetField("creature", Members).SetValue(chef, creature);
        }

        var rig = new Model();
        using (var file = File.OpenRead(Path.Combine(assets, path + ".dae")))
            foreach (var b in ModelData.Load(file).Bones)
                rig.NewBone(b.Name, b.Transform, b.ParentBoneIndex < 0 ? null : rig.Bones[b.ParentBoneIndex]);
        var cache = (IDictionary)typeof(ContentManager).GetField("Caches", BindingFlags.NonPublic |
            BindingFlags.Public | BindingFlags.Static).GetValue(null);
        visual.SetValue("TextureOverride", "");
        cache.Add(path, new List<object> { rig });
        try { model.Load(visual, null); }
        finally { cache.Remove(path); }

        int index = rig.FindBone(joint).Index;
        if (model is ComponentBirdModel) ((ComponentBirdModel)model).FlyPhase = 1f;
        if (name == "CloudwingRay") model.Update(.2f);
        var human = model as ComponentHumanModel;
        if (human != null) human.m_headAngles = creature.ComponentLocomotion.LookAngles;
        // Hold native interpolation fixed to measure only the added gesture on the same pose.
        var signature = new List<int>();
        Matrix rest = Matrix.Identity;
        int active = 0, returns = 0;
        bool moving = false;
        for (int i = 0; i <= 240; i++)
        {
            clock.m_gameTime = 10 + i * .05;
            if (name != "RoyalGuard") model.Update(.05f);
            model.Animate();
            var pose = model.GetBoneTransform(index).Value;
            if (i == 10)
            {
                rest = pose;
                if (human != null || (model is ComponentFourLeggedModel && name != "Cerberus"))
                {
                    Matrix head = model.GetBoneTransform(rig.FindBone("Head").Index).Value;
                    Vector3 right = Vector3.TransformNormal(head.Right, rig.RootBone.Transform);
                    Require(Math.Abs(right.Y) < .001f && Math.Abs(right.Z) > .40f, "yaw became roll or was frozen");
                }
            }
            if (i < 10) continue;
            float delta = Difference(pose, rest);
            Require(!float.IsNaN(delta) && delta < 6f, "invalid transform");
            signature.Add((int)(1000 * delta));
            if (delta > .08f) { active++; moving = true; }
            if (moving && delta < .0001f) { returns++; moving = false; }
            Require(!model.IsAttackHitMoment && body.Position == Vector3.Zero && body.Velocity == Vector3.Zero &&
                creature.ComponentLocomotion.LookAngles == new Vector2(.7f, .12f), "changed gameplay state");
        }
        Require(active >= 3 && returns >= 1, "missing motion or recovery: " + active + "/" + returns);

        // Interrupt a visible gesture, then stop again. Do not resume halfway through the gesture.
        for (int i = 0; i < 180; i++)
        {
            clock.m_gameTime += .05;
            model.Animate();
            if (Difference(model.GetBoneTransform(index).Value, rest) <= .08f) continue;
            body.Velocity = Vector3.UnitX;
            model.Animate();
            Require(Difference(model.GetBoneTransform(index).Value, rest) < .002f, "walk overlap");
            body.Velocity = Vector3.Zero;
            model.Animate();
            Require(Difference(model.GetBoneTransform(index).Value, rest) < .002f, "stale pose");
            break;
        }
        model.AttackOrder = true;
        for (int i = 0; i < 120; i++)
        {
            clock.m_gameTime += .05;
            model.Animate();
            Require(Difference(model.GetBoneTransform(index).Value, rest) < .002f, "attack overlap");
        }
        model.Dispose();
        return string.Join(",", signature);
    }

    static float Difference(Matrix a, Matrix b)
    {
        return (a.Right-b.Right).Length() + (a.Up-b.Up).Length() + (a.Forward-b.Forward).Length();
    }
}
