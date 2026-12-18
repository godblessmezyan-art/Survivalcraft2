#pragma warning disable CS1591

using System;
using Engine;
using Game;
using SCIEPort.Features.Creatures;
using GameEntitySystem;
using TemplatesDatabase;
using Random = Engine.Random;

namespace SCIEPort.Features.Chef
{
    public sealed class ComponentChef : ComponentBehavior, IUpdateable
    {
        private readonly ChefMeals meals = new ChefMeals();
        private readonly Random random = new Random();
        private ComponentCreature creature;
        private ComponentPathfinding path;
        private ComponentChaseBehavior chase;
        private ComponentOnFire fire;
        private SubsystemChef kitchen;
        private SubsystemTime time;
        private SubsystemTimeOfDay daylight;
        private Point3? workstation;
        private Vector3? destination;
        private double nextRoute;
        private double nextSync;
        private double nextStoveSearch;
        private double awakeUntil;
        private double nextRestCheck;
        private double nextRestSearch;
        private bool resting;

        internal Guid ResidentId { get; private set; }
        internal ComponentBody Body => creature.ComponentBody;
        internal bool Alive => IsAddedToProject && creature.ComponentHealth.Health > 0f;
        internal byte Pose { get; private set; }
        public override float ImportanceLevel => 6f;
        public UpdateOrder UpdateOrder => UpdateOrder.Default;

        public override void Load(ValuesDictionary values, IdToEntityMap idToEntityMap)
        {
            base.Load(values, idToEntityMap);
            kitchen = Project.FindSubsystem<SubsystemChef>(true);
            time = Project.FindSubsystem<SubsystemTime>(true);
            daylight = Project.FindSubsystem<SubsystemTimeOfDay>(true);
            creature = Entity.FindComponent<ComponentCreature>(true);
            chase = Entity.FindComponent<ComponentChaseBehavior>(true);
            fire = Entity.FindComponent<ComponentOnFire>(true);
            path = Entity.FindComponent<ComponentPathfinding>(true);
            ResidentId = values.GetValue("ResidentId", Guid.Empty);
            if (ResidentId == Guid.Empty) ResidentId = Guid.NewGuid();
            if (values.GetValue("HasStove", false)) workstation = values.GetValue<Point3>("Stove");
            nextStoveSearch = time.GameTime + random.Float(0f, 1f);
            Pose = (byte)MathUtils.Clamp(values.GetValue("Pose", 0), 0, 2);
            meals.Load(values.GetValue("Work", 0f), values.GetValue("Meals", ""));
            creature.ComponentHealth.Attacked += OnAttacked;
        }

        public override void Save(ValuesDictionary values, EntityToIdMap entityToIdMap)
        {
            base.Save(values, entityToIdMap);
            values.SetValue("ResidentId", ResidentId);
            values.SetValue("HasStove", workstation.HasValue);
            if (workstation.HasValue) values.SetValue("Stove", workstation.Value);
            values.SetValue("Pose", (int)Pose);
            meals.Save(out float progress, out string stock);
            values.SetValue("Work", progress);
            values.SetValue("Meals", stock);
        }

        public override void Dispose()
        {
            if (creature != null) creature.ComponentHealth.Attacked -= OnAttacked;
            base.Dispose();
        }

        private void OnAttacked(ComponentCreature attacker)
        {
            if (!SubsystemChef.Authority || !Alive || attacker == null || attacker == creature) return;
            awakeUntil = time.GameTime + 5;
            SetPose(0);
            if (attacker is ComponentPlayer || attacker.Entity.FindComponent<ComponentPlayer>(false) != null) return;
            // The inherited RunAwayBehavior takes priority over retaliation when badly hurt.
            if (creature.ComponentHealth.Health >= .33f &&
                Vector3.DistanceSquared(Body.Position, attacker.ComponentBody.Position) <= 6.25f)
                chase.Attack(attacker, 3.5f, 2f, false);
        }

        internal bool AssignStove(Point3 point)
        {
            if (!Alive || !kitchen.TryClaim(this, workstation, point)) return false;
            workstation = point;
            nextRoute = 0;
            destination = null;
            return true;
        }

        internal void ReceivePose(byte pose) => Pose = pose;

        private void SetPose(byte pose)
        {
            if (Pose == pose && time.GameTime < nextSync) return;
            Pose = pose;
            nextSync = time.GameTime + 9 + random.Float(0f, 2f);
            kitchen.SendPose(this);
        }

        internal byte Take(ComponentPlayer player)
        {
            if (meals.Count == 0) return ChefPackage.Empty;
            int value = Terrain.MakeBlockValue(ChefMeals.Contents(meals.Peek));
            IInventory inventory = player.ComponentMiner.Inventory;
            if (inventory == null || ComponentInventoryBase.AcquireItems(inventory, value, 1) != 0)
                return ChefPackage.Full;
            meals.Take();
            return ChefPackage.Taken;
        }

        public void Update(float dt)
        {
            if (!SubsystemChef.Authority || !IsAddedToProject) return;
            if (creature.ComponentHealth.Health <= 0f)
            {
                if (workstation.HasValue)
                {
                    kitchen.Release(ResidentId, workstation.Value);
                    workstation = null;
                }
                while (meals.Count > 0)
                {
                    int value = Terrain.MakeBlockValue(ChefMeals.Contents(meals.Peek));
                    kitchen.Drop(value, Body.Position + new Vector3(0f, .5f, 0f));
                    meals.Take();
                }
                return;
            }

            if (!IsActive)
            {
                destination = null;
                SetPose(0);
                return;
            }

            if (workstation.HasValue && kitchen.IsReady(workstation.Value) && !kitchen.IsStove(workstation.Value))
            {
                kitchen.Release(ResidentId, workstation.Value);
                workstation = null;
                StopRoute();
                nextStoveSearch = time.GameTime;
            }
            bool night = Creatures.ArthropodHabitat.IsNight(daylight.TimeOfDay);
            if (night != resting)
            {
                resting = night;
                StopRoute();
                nextRestSearch = nextRestCheck = nextRoute = 0;
            }
            if (night)
            {
                Rest();
                return;
            }
            if (!workstation.HasValue && time.GameTime >= nextStoveSearch)
            {
                nextStoveSearch = time.GameTime + random.Float(5f, 8f);
                Point3? closest = kitchen.FindStove(this);
                if (closest.HasValue) AssignStove(closest.Value);
            }

            if (!workstation.HasValue)
            {
                SetPose(0);
                StopRoute();
                return;
            }

            Point3 stove = workstation.Value;
            if (kitchen.TryGetWorkPosition(stove, Body.Position, out Vector3 spot))
            {
                Vector3 offset = spot - Body.Position;
                if (offset.XZ.LengthSquared() <= .48f * .48f && MathUtils.Abs(offset.Y) <= .22f &&
                    Body.StandingOnValue.HasValue && Body.ImmersionFactor <= 0f)
                {
                    StopRoute();
                    Vector3 direction = SubsystemChef.Center(stove) - Body.Position;
                    float turn = MathUtils.Atan2(Vector3.Dot(Body.Matrix.Right, direction),
                        Vector3.Dot(Body.Matrix.Forward, direction));
                    creature.ComponentLocomotion.TurnOrder = new Vector2(
                        MathUtils.Clamp(turn, -.4f, .4f), 0f);
                    creature.ComponentCreatureModel.LookAtOrder = SubsystemChef.Center(stove);
                    if (meals.Count < ChefMeals.Capacity)
                    {
                        meals.Work(dt, () => random.Int(0, 2));
                        SetPose(2);
                        return;
                    }
                }
                else Route(spot);
            }
            else StopRoute();
            SetPose(0);
        }

        private void Rest()
        {
            double now = time.GameTime;
            if (creature.ComponentHealth.HealthChange < 0f) awakeUntil = now + 5;
            bool grounded = Body.StandingOnValue.HasValue && Body.StandingOnBody == null && Body.ImmersionFactor <= 0f;
            bool still = Body.Velocity.LengthSquared() < .04f;
            bool safe = grounded && !fire.IsOnFire && !fire.TouchesFire && now >= awakeUntil;
            if (now < nextRestCheck)
            {
                if (!safe || !still) SetPose(0);
                return;
            }
            nextRestCheck = now + .25;
            if (grounded && kitchen.TryRestDirection(Body.Position, Body.Matrix.Forward, out Vector3 direction))
            {
                StopRoute();
                if (!safe || !still)
                {
                    SetPose(0);
                    return;
                }
                if (Vector3.Dot(direction, Body.Matrix.Forward) < .999f)
                    Body.Rotation = Quaternion.CreateFromAxisAngle(Vector3.UnitY, MathUtils.Atan2(-direction.X, -direction.Z));
                nextRestCheck = now + .5;
                SetPose(1);
                return;
            }

            SetPose(0);
            if (now >= nextRestSearch)
            {
                nextRestSearch = now + 2;
                if (kitchen.FindRestPosition(Body.Position, out Vector3 spot)) Route(spot);
                else StopRoute();
            }
        }

        private void Route(Vector3 spot)
        {
            if (destination.HasValue && time.GameTime < nextRoute) return;
            if (path.Destination.HasValue && !path.IsStuck && destination == spot) return;
            if (path.IsStuck) path.Stop();
            destination = spot;
            nextRoute = time.GameTime + 2;
            path.SetDestination(spot, .63f, .28f, 180, false, false, true, null);
        }

        private void StopRoute()
        {
            if (path.Destination.HasValue) path.Stop();
            destination = null;
        }
    }

    public sealed class ComponentChefModel : ComponentIdleHumanModel
    {
        private ComponentChef chef;
        private float sleep;
        private float stir;
        private float phase;

        protected override bool FreeHands => chef.Pose == 0 && sleep <= 0f && stir <= 0f;

        protected override void Pose()
        {
            float lift = idle.Pulse(0f, .38f, 1.1f, .46f);
            float dust = idle.Pulse(.45f, .13f, 0f, .21f) + idle.Pulse(.91f, .13f, 0f, .21f);
            IdleMotion.Offset(this, m_hand1Bone.Index, Matrix.CreateRotationX(.92f * lift)
                * Matrix.CreateRotationY(-.39f * lift));
            IdleMotion.Offset(this, m_hand2Bone.Index, Matrix.CreateRotationX(1.27f * lift - .21f * dust)
                * Matrix.CreateRotationY(.27f * lift + .22f * dust));
        }

        public override void Load(ValuesDictionary values, IdToEntityMap idToEntityMap)
        {
            base.Load(values, idToEntityMap);
            chef = Entity.FindComponent<ComponentChef>(true);
        }

        public override void Update(float dt)
        {
            base.Update(dt);
            sleep = Approach(sleep, chef.Pose == 1 && chef.Alive ? 1f : 0f, 3f * dt);
            stir = Approach(stir, chef.Pose == 2 && chef.Alive ? 1f : 0f, 5f * dt);
            phase = MathUtils.Remainder(phase + 4.9f * dt, 6.283185f);
        }

        public override void Animate()
        {
            float original = m_lieDownFactorModel;
            m_lieDownFactorModel = Math.Max(original, sleep);
            try { base.Animate(); }
            finally { m_lieDownFactorModel = original; }
            if (!chef.Alive) return;
            if (sleep > 0f)
            {
                // The chef's hat extends .21 blocks behind the head. Lift only the rendered model.
                Matrix body = GetBoneTransform(m_bodyBone.Index) ?? Matrix.Identity;
                float breath = .006f * MathUtils.Sin((float)(m_subsystemTime.GameTime % 4) * MathUtils.PI / 2f);
                body.Translation += Vector3.UnitY * ((.16f + breath) * sleep);
                SetBoneTransform(m_bodyBone.Index, body);
                return;
            }
            if (stir <= 0f) return;
            SetBoneTransform(m_hand1Bone.Index, Matrix.CreateRotationY(.15f * stir) *
                Matrix.CreateRotationX(m_handAngles1.X - .65f * stir));
            SetBoneTransform(m_hand2Bone.Index, Matrix.CreateRotationY((.24f + .24f * MathUtils.Cos(phase)) * stir) *
                Matrix.CreateRotationX(m_handAngles2.X - (.88f + .16f * MathUtils.Sin(phase)) * stir));
        }

        private static float Approach(float current, float target, float by)
            => current + MathUtils.Clamp(target - current, -by, by);
    }
}
