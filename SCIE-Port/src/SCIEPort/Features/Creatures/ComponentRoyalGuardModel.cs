#pragma warning disable CS1591
using Engine;
using Engine.Graphics;
using Game;
using Game.NetWork;
using GameEntitySystem;
using TemplatesDatabase;

namespace SCIEPort.Features.Creatures
{
    public sealed class ComponentRoyalGuardModel : ComponentCreatureModel
    {
        private const float EnterDistance = 2.5f;
        private const float LeaveDistance = 3.25f;
        private const double BowDuration = 1.66;
        private const float DefenseReach = 2.4f;
        private const double BraceDuration = .95;
        private SubsystemPlayers players;
        private SubsystemTerrain terrain;
        private bool greeted;
        private double nextCheck;
        private double bowStarted = double.NegativeInfinity;
        private double braceStarted, braceUntil, strikeStarted = double.NegativeInfinity;
        private float gaitPhase, gaitStrength;
        private ComponentRoyalGuardDuty duty;
        private int torso, head, armLeft, armRight, forearmRight, cape, legLeft, legRight;

        public override void Load(ValuesDictionary values, IdToEntityMap map)
        {
            base.Load(values, map);
            players = Project.FindSubsystem<SubsystemPlayers>(true);
            terrain = Project.FindSubsystem<SubsystemTerrain>(true);
            duty = Entity.FindComponent<ComponentRoyalGuardDuty>(true);
        }

        public override void OnEntityAdded()
        {
            base.OnEntityAdded();
            m_componentCreature.ComponentHealth.Attacked += OnAttacked;
        }

        public override void OnEntityRemoved()
        {
            m_componentCreature.ComponentHealth.Attacked -= OnAttacked;
            base.OnEntityRemoved();
        }

        public override void SetModel(Model model)
        {
            base.SetModel(model);
            if (model == null) return;
            torso = model.FindBone("Torso").Index;
            head = model.FindBone("Head").Index;
            armLeft = model.FindBone("ArmL").Index;
            armRight = model.FindBone("ArmR").Index;
            forearmRight = model.FindBone("ForearmR").Index;
            cape = model.FindBone("Cape").Index;
            legLeft = model.FindBone("LegL").Index;
            legRight = model.FindBone("LegR").Index;
        }

        public override void Update(float dt)
        {
            base.Update(dt);
            float speed = m_componentCreature.ComponentBody.Velocity.XZ.Length();
            if (speed > .2f) InterruptBow();
            gaitPhase = MathUtils.Remainder(gaitPhase + speed * dt * 4.8f, MathUtils.PI * 2f);
            gaitStrength = MathUtils.Lerp(gaitStrength, MathUtils.Saturate(speed / 2.2f), MathUtils.Saturate(12f * dt));
            if (CommonLib.WorkType == WorkType.Client || m_componentCreature.ComponentHealth.Health <= 0f) return;
            double now = m_subsystemTime.GameTime;
            if (now < braceUntil || duty?.OnPost == false) return;
            if (now < nextCheck) return;
            nextCheck = now + .15;

            Vector3 position = m_componentCreature.ComponentBody.Position;
            if (greeted)
            {
                foreach (ComponentPlayer player in players.ComponentPlayers)
                    if (Nearby(player, position, LeaveDistance)) return;
                greeted = false;
            }
            if (now - bowStarted < BowDuration) return;

            foreach (ComponentPlayer player in players.ComponentPlayers)
            {
                if (!Nearby(player, position, EnterDistance)) continue;
                Vector3 chest = position + new Vector3(0f, 1.40f, 0f);
                Vector3 visitor = player.ComponentBody.Position + new Vector3(0f, 1.30f, 0f);
                if (!ClearLine(chest, visitor)) continue;
                greeted = true;
                BeginBow();
                if (CommonLib.WorkType == WorkType.Server)
                    CommonLib.Net?.QueuePackage(new RoyalGuardBowPackage { EntityId = Entity.EntityId });
                break;
            }
        }

        private static bool Nearby(ComponentPlayer player, Vector3 guard, float radius)
        {
            if (player.ComponentHealth.Health <= 0f) return false;
            Vector3 delta = player.ComponentBody.Position - guard;
            return MathUtils.Abs(delta.Y) <= .9f && delta.XZ.LengthSquared() <= radius * radius;
        }

        internal static bool HasAnimalArmor(ComponentBody target, ComponentCreature attacker)
            => IsAnimal(attacker) &&
                target?.Entity?.FindComponent<ComponentRoyalGuardModel>(false)?.m_componentCreature.ComponentHealth.Health > 0f;

        private static bool IsAnimal(ComponentCreature attacker)
            => attacker != null && !(attacker is ComponentPlayer) && attacker.ComponentHealth?.Health > 0f;

        private bool ClearLine(Vector3 start, Vector3 end)
            => !terrain.Raycast(start, end, false, true,
                (value, _) => BlocksManager.Blocks[Terrain.ExtractContents(value)].IsCollidable_(value)).HasValue;

        private void OnAttacked(ComponentCreature attacker)
        {
            if (!IsAnimal(attacker) || attacker == m_componentCreature || m_componentCreature.ComponentHealth.Health <= 0f) return;
            Vector3 delta = attacker.ComponentBody.Position - m_componentCreature.ComponentBody.Position;
            if (MathUtils.Abs(delta.Y) > 1.3f || delta.XZ.LengthSquared() > DefenseReach * DefenseReach) return;
            double now = m_subsystemTime.GameTime;
            if (now >= braceUntil)
                braceStarted = now;
            braceUntil = now + BraceDuration;
            InterruptBow();
        }

        internal void InterruptBow()
        {
            if (m_subsystemTime.GameTime - bowStarted < BowDuration) greeted = false;
            bowStarted = double.NegativeInfinity;
        }

        internal void BeginStrike()
        {
            if (m_componentCreature.ComponentHealth.Health <= 0f) return;
            InterruptBow();
            strikeStarted = m_subsystemTime.GameTime;
        }

        internal void BeginBow()
        {
            double now = m_subsystemTime.GameTime;
            if (now >= braceUntil && now - bowStarted >= BowDuration && m_componentCreature.ComponentHealth.Health > 0f)
                bowStarted = now;
        }

        private static float Ease(float value)
        {
            float t = MathUtils.Saturate(value);
            return t * t * (3f - 2f * t);
        }

        public override void Animate()
        {
            base.Animate();
            if (Model == null) return;
            ComponentBody body = m_componentCreature.ComponentBody;
            double now = m_subsystemTime.GameTime;
            float t = (float)(now - bowStarted);
            float live = 1f - DeathPhase;
            float lift = live * Ease(t / .25f) * Ease((1.66f - t) / .30f);
            float hand = live * Ease((t - .20f) / .27f) * Ease((1.46f - t) / .38f);
            float bend = live * Ease((t - .23f) / .46f) * Ease((1.51f - t) / .62f);
            float yaw = body.Rotation.ToYawPitchRoll().X;
            float swingTime = (float)(now - strikeStarted);
            float swing = live * Ease(swingTime / .23f) * Ease((.56f - swingTime) / .30f);
            float drawBack = live * Ease(swingTime / .15f) * Ease((.23f - swingTime) / .08f);
            float brace = live * (1f - swing) * Ease((float)((now - braceStarted) / .18))
                * Ease((float)((braceUntil - now) / .28));
            float step = live * .38f * gaitStrength * MathUtils.Sin(gaitPhase);
            SetBoneTransform(Model.RootBone.Index,
                Matrix.CreateRotationZ(DeathPhase * 1.50f) * Matrix.CreateRotationY(yaw)
                * Matrix.CreateTranslation(body.Position));
            SetBoneTransform(torso, Matrix.CreateRotationX(-.61f * bend - .11f * brace - .17f * swing)
                * Matrix.CreateRotationY(-.23f * swing + .18f * drawBack));
            SetBoneTransform(head, Matrix.CreateRotationX(-.14f * bend));
            SetBoneTransform(armLeft, Matrix.CreateRotationX(-.18f * bend + .42f * brace - .32f * swing - .65f * step));
            SetBoneTransform(armRight, Matrix.CreateRotationX(.96f * lift + .98f * brace + 1.42f * swing - .46f * drawBack + .65f * step));
            SetBoneTransform(forearmRight, Matrix.CreateRotationZ(-1.98f * hand - .82f * brace - .23f * swing)
                * Matrix.CreateRotationX(-1.56f * hand + .64f * brace + .20f * swing + .92f * drawBack));
            SetBoneTransform(legLeft, Matrix.CreateRotationX(step));
            SetBoneTransform(legRight, Matrix.CreateRotationX(-step));
            SetBoneTransform(cape, Matrix.CreateRotationX(.48f * bend - .20f * gaitStrength));
        }
    }
}
