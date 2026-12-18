#pragma warning disable CS1591
using System;
using System.Collections.Generic;
using Engine;
using Game;
using SCIEPort.Features.Creatures;
using Game.NetWork;
using GameEntitySystem;
using TemplatesDatabase;

namespace SCIEPort.Features.Santa
{
    public sealed class ComponentSantaGuest : Component, IUpdateable
    {
        private readonly Dictionary<ComponentPlayer, double> attackers = new Dictionary<ComponentPlayer, double>();
        private SubsystemSantaVisit visit;
        private SubsystemTime time;
        private SubsystemProjectiles projectiles;
        private ComponentCreature creature;
        private ComponentPathfinding path;
        private ComponentInventory inventory;
        private ComponentPlayer windingUp, routedTarget;
        private double deliverAt, nextAttack, nextRoute, lastProgress;
        private Vector3 lastPosition;
        private double nextAmble;
        private bool atFront;

        public UpdateOrder UpdateOrder => UpdateOrder.Default;
        internal ComponentBody Body => creature.ComponentBody;
        internal ComponentRider Rider { get; private set; }
        internal bool Alive => IsAddedToProject && creature.ComponentHealth.Health > 0f;
        internal bool UsesSnowballs { get; private set; }

        public override void Load(ValuesDictionary values, IdToEntityMap map)
        {
            base.Load(values, map);
            visit = Project.FindSubsystem<SubsystemSantaVisit>(true);
            time = Project.FindSubsystem<SubsystemTime>(true);
            projectiles = Project.FindSubsystem<SubsystemProjectiles>(true);
            creature = Entity.FindComponent<ComponentCreature>(true);
            path = Entity.FindComponent<ComponentPathfinding>(true);
            Rider = Entity.FindComponent<ComponentRider>(true);
            inventory = Entity.FindComponent<ComponentInventory>(true);
            UsesSnowballs = values.GetValue("UsesSnowballs", false);
            creature.ComponentHealth.Attacked += OnAttacked;
        }

        public override void Save(ValuesDictionary values, EntityToIdMap map)
        {
            base.Save(values, map);
            values.SetValue("UsesSnowballs", UsesSnowballs);
        }

        public override void OnEntityRemoved()
        {
            creature.ComponentHealth.Attacked -= OnAttacked;
            base.OnEntityRemoved();
        }

        internal void Equip(bool snowballs)
        {
            UsesSnowballs = snowballs;
            inventory.AddSlotItems(0, Terrain.MakeBlockValue(snowballs ? SnowballBlock.Index : StickBlock.Index), 1);
        }

        private void OnAttacked(ComponentCreature attacker)
        {
            if (SubsystemSantaVisit.IsAuthority && attacker is ComponentPlayer player && AllowsNewTarget(player))
                attackers[player] = time.GameTime + 25d;
        }

        private bool AllowsNewTarget(ComponentPlayer player)
            => Alive && visit.Cargo?.IsParked == true && player.IsAddedToProject && player.ComponentHealth.Health > 0f
            && Vector3.DistanceSquared(visit.Cargo.Landing, player.ComponentBody.Position) <= 24f * 24f;

        internal bool AllowsTarget(ComponentBody target)
        {
            ComponentPlayer player = target?.Entity.FindComponent<ComponentPlayer>(false);
            return player != null && AllowsNewTarget(player) && attackers.TryGetValue(player, out double expires) && expires >= time.GameTime;
        }

        public void Update(float dt)
        {
            if (!SubsystemSantaVisit.IsAuthority || !Alive || visit.Cargo?.IsParked != true || Rider.Mount != null) return;
            double now = time.GameTime;
            ComponentPlayer closest = null;
            float nearest = float.PositiveInfinity;
            foreach (var entry in attackers)
            {
                if (entry.Value < now || !AllowsNewTarget(entry.Key)) continue;
                float distance = Vector3.DistanceSquared(Body.Position, entry.Key.ComponentBody.Position);
                if (distance < nearest) { closest = entry.Key; nearest = distance; }
            }
            if (closest == null)
            {
                if (attackers.Count > 0) attackers.Clear();
                windingUp = routedTarget = null;
                if (Vector3.DistanceSquared(Body.Position, visit.Cargo.CampSpot) > 4f)
                    Navigate(visit.Cargo.CampSpot, .55f, 1f, null, now);
                else if (now >= nextAmble && !path.Destination.HasValue)
                {
                    atFront = !atFront;
                    nextAmble = now + 8d;
                    Vector3 point = visit.Cargo.CampSpot + (atFront ? .9f : -.9f) * visit.Cargo.Forward;
                    Navigate(point, .36f, .4f, null, now);
                }
                return;
            }
            if (closest != routedTarget)
            {
                routedTarget = closest;
                lastPosition = Body.Position;
                lastProgress = now;
            }
            ComponentBody target = closest.ComponentBody;
            Vector3 offset = target.BoundingBox.Center() - Body.BoundingBox.Center();
            float range = UsesSnowballs ? 10f : 1.85f;
            bool canAttack = offset.LengthSquared() <= range * range && visit.ClearSight(
                creature.ComponentCreatureModel.EyePosition, target.BoundingBox.Center());
            if (windingUp != null && now >= deliverAt)
            {
                if (windingUp == closest && canAttack) Deliver(target, offset);
                windingUp = null;
            }
            if (canAttack)
            {
                Stop();
                if (offset.XZ.LengthSquared() > .001f)
                    Body.Rotation = Quaternion.CreateFromAxisAngle(Vector3.UnitY, MathUtils.Atan2(-offset.X, -offset.Z));
                lastProgress = now;
                if (now < nextAttack) return;
                windingUp = closest;
                deliverAt = now + .45;
                nextAttack = now + (UsesSnowballs ? 1.65 : 1.2);
                Entity.FindComponent<ComponentSantaModel>(true).BeginAttack(UsesSnowballs);
                visit.SendPresentation(Entity, UsesSnowballs ? SantaVisitPackage.Throw : SantaVisitPackage.Swing);
                return;
            }
            if (Vector3.DistanceSquared(lastPosition, Body.Position) >= .18f * .18f)
            {
                lastProgress = now;
                lastPosition = Body.Position;
            }
            if (now - lastProgress > 5d)
            {
                attackers.Remove(closest);
                windingUp = routedTarget = null;
                Stop();
                return;
            }
            Navigate(target.Position, .9f, UsesSnowballs ? 5f : 1.15f, target, now);
        }

        private void Deliver(ComponentBody target, Vector3 offset)
        {
            if (UsesSnowballs)
            {
                Vector3 origin = creature.ComponentCreatureModel.EyePosition + Body.Matrix.Right * .16f;
                Vector3 aim = target.BoundingBox.Center() - origin;
                float distance = aim.Length();
                if (distance < .2f) return;
                const float speed = 18f;
                aim.Y += 5f * (distance / speed) * (distance / speed);
                Projectile ball = projectiles.FireProjectile(Terrain.MakeBlockValue(SnowballBlock.Index), origin,
                    speed * Vector3.Normalize(aim), Vector3.Zero, creature);
                if (ball != null) ball.ProjectileStoppedAction = ProjectileStoppedAction.Disappear;
            }
            else
                ComponentMiner.AttackBody(target, creature, target.BoundingBox.Center(),
                    offset.LengthSquared() > .001f ? Vector3.Normalize(offset) : Body.Matrix.Forward, 13f, true);
        }

        private void Navigate(Vector3 destination, float speed, float range, ComponentBody target, double now)
        {
            if (now < nextRoute) return;
            nextRoute = now + .45;
            if (path.IsStuck) path.Stop();
            if (!path.Destination.HasValue || Vector3.DistanceSquared(path.Destination.Value, destination) > .7f * .7f)
                path.SetDestination(destination, speed, range, 384, false, false, true, target);
        }

        internal void Stop()
        {
            if (path.Destination.HasValue) path.Stop();
            creature.ComponentLocomotion.WalkOrder = null;
            creature.ComponentLocomotion.TurnOrder = Vector2.Zero;
        }

        internal void ReturnToSleigh(Vector3 destination)
            => Navigate(destination, .9f, .85f, null, time.GameTime);
    }

    public sealed class ComponentSantaModel : ComponentIdleHumanModel
    {
        private double attackStarted = double.NegativeInfinity;
        private bool throwing;

        protected override bool FreeHands => m_subsystemTime.GameTime - attackStarted >= .76;

        protected override void Pose()
        {
            float lift = idle.Pulse(0f, .47f, 1.03f, .46f);
            float wave = idle.Pulse(.42f, .23f, 0f, .24f) + idle.Pulse(.97f, .23f, 0f, .24f);
            IdleMotion.Offset(this, m_hand1Bone.Index, Matrix.CreateRotationX(2.42f * lift)
                * Matrix.CreateRotationZ(.31f * lift + .51f * wave));
        }

        internal void BeginAttack(bool snowball)
        {
            throwing = snowball;
            attackStarted = m_subsystemTime.GameTime;
        }

        public override void Animate()
        {
            base.Animate();
            double age = m_subsystemTime.GameTime - attackStarted;
            if (age < 0 || age >= .76 || m_hand2Bone == null || m_componentCreature.ComponentHealth.Health <= 0f) return;
            float raise = MathUtils.Saturate((float)age / .45f);
            float recovery = MathUtils.Saturate(((float)age - .45f) / .31f);
            float angle = age < .45 ? -1.8f * raise : MathUtils.Lerp(.8f, 0f, recovery);
            SetBoneTransform(m_hand2Bone.Index, Matrix.CreateRotationY(throwing ? -.23f : -.62f) * Matrix.CreateRotationX(angle));
        }

        internal static bool AnimateSeat(ComponentCreatureModel model)
        {
            if (!(model is ComponentHumanModel human) || human.m_bodyBone == null || human.m_headBone == null ||
                human.m_leg1Bone == null || human.m_leg2Bone == null || human.m_hand1Bone == null || human.m_hand2Bone == null)
                return false;
            var cart = human.m_componentRider?.Mount?.Entity.FindComponent<ComponentWinterSleigh>(false);
            if (cart == null || human.m_componentCreature.ComponentHealth.Health <= 0f) return false;
            var body = human.m_componentCreature.ComponentBody;
            var look = human.m_componentCreature.ComponentLocomotion.LookAngles;
            human.SetBoneTransform(human.m_bodyBone.Index,
                Matrix.CreateFromQuaternion(cart.Body.Rotation) * Matrix.CreateTranslation(body.Position));
            human.SetBoneTransform(human.m_headBone.Index,
                human is ComponentSantaModel ? Look(look) :
                Matrix.CreateRotationX(MathUtils.Clamp(look.Y, -.55f, .55f)) * Matrix.CreateRotationZ(MathUtils.Clamp(look.X, -1f, 1f)));
            human.SetBoneTransform(human.m_leg1Bone.Index, Matrix.CreateRotationY(.13f) * Matrix.CreateRotationX(1.12f));
            human.SetBoneTransform(human.m_leg2Bone.Index, Matrix.CreateRotationY(-.13f) * Matrix.CreateRotationX(1.12f));
            human.SetBoneTransform(human.m_hand1Bone.Index, Matrix.CreateRotationX(.44f));
            human.SetBoneTransform(human.m_hand2Bone.Index, Matrix.CreateRotationX(.44f));
            return true;
        }
    }

    public sealed class ComponentSantaEquipment : ComponentInventory
    {
        public override void DropAllItems(Vector3 position) { }
    }
}
