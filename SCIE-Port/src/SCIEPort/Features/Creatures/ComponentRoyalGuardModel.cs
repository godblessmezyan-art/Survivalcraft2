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
        private const double BowReleaseDuration = .46;
        private const float DefenseReach = 2.4f;
        private const double BraceDuration = .95;
        private static readonly Vector3 DrawingArmAxis = new Vector3(.5147025f, 0f, -.8573688f);
        private static readonly Vector3 DrawingForearmAxis = new Vector3(-.5487389f, 0f, .8359938f);
        private SubsystemPlayers players;
        private SubsystemTerrain terrain;
        private bool greeted;
        private double nextCheck;
        private double bowStarted = double.NegativeInfinity;
        private double bowReleased = double.NegativeInfinity, nextBowSync, bowExpires;
        private float releasedWeight;
        private double braceStarted, braceUntil, strikeStarted = double.NegativeInfinity;
        private float gaitPhase, gaitStrength;
        private ComponentRoyalGuardDuty duty;
        private int torso, head, armLeft, armRight, forearmRight, cape, legLeft, legRight, spear = -1;
        private int archerBow = -1, stringUpper, stringLower;
        private double drawStarted = double.NegativeInfinity, drawEnded = double.NegativeInfinity;
        private float archeryPitch, lastDraw;

        private IdleMotion idle;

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
            spear = archerBow = -1;
            if (model == null) return;
            torso = model.FindBone("Torso").Index;
            head = model.FindBone("Head").Index;
            armLeft = model.FindBone("ArmL").Index;
            armRight = model.FindBone("ArmR").Index;
            forearmRight = model.FindBone("ForearmR").Index;
            cape = model.FindBone("Cape").Index;
            legLeft = model.FindBone("LegL").Index;
            legRight = model.FindBone("LegR").Index;
            spear = model.FindBone("Spear", false)?.Index ?? -1;
            archerBow = model.FindBone("Bow", false)?.Index ?? -1;
            if (archerBow >= 0)
            {
                stringUpper = model.FindBone("StringUpper").Index;
                stringLower = model.FindBone("StringLower").Index;
            }
        }

        public override void Update(float dt)
        {
            base.Update(dt);
            float speed = m_componentCreature.ComponentBody.Velocity.XZ.Length();
            gaitPhase = MathUtils.Remainder(gaitPhase + speed * dt * 4.8f, MathUtils.PI * 2f);
            gaitStrength = MathUtils.Lerp(gaitStrength, MathUtils.Saturate(speed / 2.2f), MathUtils.Saturate(12f * dt));
            if (spear >= 0 || archerBow >= 0) return;
            double now = m_subsystemTime.GameTime;
            if (CommonLib.WorkType == WorkType.Client)
            {
                if (greeted && now >= bowExpires) SetBow(false, now);
                return;
            }
            if (speed > .2f || m_componentCreature.ComponentHealth.Health <= 0f ||
                now < braceUntil || duty?.OnPost == false)
            {
                InterruptBow();
                return;
            }
            if (now < nextCheck) return;
            nextCheck = now + .15;

            Vector3 position = m_componentCreature.ComponentBody.Position;
            if (greeted)
            {
                foreach (ComponentPlayer player in players.ComponentPlayers)
                {
                    if (!Nearby(player, position, LeaveDistance)) continue;
                    if (now >= nextBowSync) SyncBow(now);
                    return;
                }
                SetBow(false, now);
                SyncBow(now);
                return;
            }

            foreach (ComponentPlayer player in players.ComponentPlayers)
            {
                if (!Nearby(player, position, EnterDistance)) continue;
                Vector3 chest = position + new Vector3(0f, 1.40f, 0f);
                Vector3 visitor = player.ComponentBody.Position + new Vector3(0f, 1.30f, 0f);
                if (!ClearLine(chest, visitor)) continue;
                SetBow(true, now);
                SyncBow(now);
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
        {
            var model = target?.Entity?.FindComponent<ComponentRoyalGuardModel>(false);
            return IsAnimal(attacker) && model != null && model.archerBow < 0 &&
                model.m_componentCreature.ComponentHealth.Health > 0f;
        }

        private static bool IsAnimal(ComponentCreature attacker)
            => attacker != null && !(attacker is ComponentPlayer) && attacker.ComponentHealth?.Health > 0f;

        private bool ClearLine(Vector3 start, Vector3 end)
            => !terrain.Raycast(start, end, false, true,
                (value, _) => BlocksManager.Blocks[Terrain.ExtractContents(value)].IsCollidable_(value)).HasValue;

        private void OnAttacked(ComponentCreature attacker)
        {
            if (archerBow >= 0 || !IsAnimal(attacker) || attacker == m_componentCreature ||
                m_componentCreature.ComponentHealth.Health <= 0f) return;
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
            bool wasGreeting = greeted;
            greeted = false;
            bowStarted = double.NegativeInfinity;
            bowReleased = double.NegativeInfinity;
            if (wasGreeting) SyncBow(m_subsystemTime.GameTime);
        }

        internal void BeginStrike()
        {
            if (m_componentCreature.ComponentHealth.Health <= 0f) return;
            InterruptBow();
            strikeStarted = m_subsystemTime.GameTime;
        }

        internal void SetArcheryPose(byte action, float pitch)
        {
            if (archerBow < 0) return;
            double now = m_subsystemTime.GameTime;
            if (action == RoyalArcherShotPackage.Draw)
            {
                drawStarted = now;
                archeryPitch = pitch;
            }
            else
            {
                lastDraw = DrawWeight(now);
                drawStarted = double.NegativeInfinity;
                drawEnded = now;
            }
        }

        private float DrawWeight(double now)
        {
            if (double.IsNegativeInfinity(drawStarted))
                return lastDraw * (1f - Ease((float)((now - drawEnded) / .25)));
            float age = (float)(now - drawStarted);
            return Ease(age / (float)SubsystemRoyalArrows.DrawDuration) * Ease((1.05f - age) / .22f);
        }

        private void AimBow(float amount, float step)
        {
            float raised = Ease(amount * 1.5f);
            float pitch = archeryPitch * raised;
            SetBoneTransform(torso, Matrix.CreateRotationX(pitch));
            SetBoneTransform(armLeft, Matrix.CreateRotationZ(.62f * raised) * Matrix.CreateRotationX(1.31f * raised - .12f * step));
            // The end poses close the anchored right glove around the nock in the authored bind pose.
            SetBoneTransform(armRight, Matrix.CreateFromAxisAngle(DrawingArmAxis, 2.2636f * raised) *
                Matrix.CreateRotationX(.16f * step * (1f - raised)));
            SetBoneTransform(forearmRight, Matrix.CreateFromAxisAngle(DrawingForearmAxis, 1.6631f * raised));
            SetBoneTransform(archerBow, Matrix.CreateRotationX(-1.31f * raised + .12f * step) * Matrix.CreateRotationZ(-.62f * raised));
            float pull = .28f * amount;
            float lengthRatio = MathUtils.Sqrt(.53f * .53f + pull * pull) / .53f;
            float bend = MathUtils.Atan2(pull, .53f);
            Matrix stretch = Matrix.CreateScale(1f, lengthRatio, 1f);
            SetBoneTransform(stringUpper, stretch * Matrix.CreateRotationX(-bend));
            SetBoneTransform(stringLower, stretch * Matrix.CreateRotationX(bend));
        }

        internal void ReceiveBow(bool active)
        {
            double now = m_subsystemTime.GameTime;
            bowExpires = now + 6;
            SetBow(active && m_componentCreature.ComponentHealth.Health > 0f, now);
        }

        private void SetBow(bool active, double now)
        {
            if (greeted == active) return;
            if (!active)
            {
                releasedWeight = BowWeight(now);
                bowReleased = now;
            }
            greeted = active;
            bowStarted = active ? now : double.NegativeInfinity;
        }

        private float BowWeight(double now) => greeted
            ? Ease((float)((now - bowStarted) / .69))
            : releasedWeight * (1f - Ease((float)((now - bowReleased) / BowReleaseDuration)));

        private void SyncBow(double now)
        {
            nextBowSync = now + 2;
            if (CommonLib.WorkType == WorkType.Server)
                CommonLib.Net?.QueuePackage(new RoyalGuardBowPackage { EntityId = Entity.EntityId, IsBowing = greeted });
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
            float live = 1f - DeathPhase;
            float bend = live * BowWeight(now);
            float lift = Ease(1.8f * bend);
            float hand = Ease(1.45f * bend);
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
            if (spear >= 0)
            {
                SetBoneTransform(armLeft, Matrix.CreateRotationX(.45f * brace + .36f * swing - .14f * step));
                SetBoneTransform(armRight, Matrix.CreateRotationX(.82f * swing - .27f * drawBack + .24f * step));
                SetBoneTransform(forearmRight, Matrix.CreateRotationX(-.30f * swing + .32f * drawBack));
                SetBoneTransform(spear, Matrix.CreateRotationX(-1.86f * swing - .62f * drawBack - .19f * step));
            }
            else if (archerBow >= 0 && swingTime >= .56f) AimBow(live * DrawWeight(now), step);

            if (!idle.Sample(this, gaitStrength < .06f && !greeted && bend <= 0f && now >= braceUntil &&
                swingTime >= .56f && now - drawStarted >= 1.05 && now - drawEnded >= .25)) return;
            if (spear >= 0)
            {
                // Re-seat the shaft in the guard's grip; keep its point upright.
                float reset = idle.Pulse(0f, .43f, .27f, .41f);
                IdleMotion.Offset(this, forearmRight, Matrix.CreateRotationX(.32f * reset));
                IdleMotion.Offset(this, spear, Matrix.CreateRotationX(-.32f * reset));
            }
            else if (archerBow >= 0)
            {
                float inspect = idle.Pulse(0f, .61f, .69f, .57f);
                IdleMotion.Offset(this, armLeft, Matrix.CreateRotationX(.56f * inspect));
                IdleMotion.Offset(this, archerBow, Matrix.CreateRotationX(-.56f * inspect)
                    * Matrix.CreateRotationY(.53f * inspect));
                IdleMotion.Offset(this, head, Matrix.CreateRotationX(-.29f * inspect) * Matrix.CreateRotationY(.32f * inspect));
            }
            else
            {
                float watch = idle.Pulse(0f, .58f, .31f, .63f) - .61f * idle.Pulse(1.52f, .36f, .09f, .48f);
                IdleMotion.Offset(this, torso, Matrix.CreateRotationY(.35f * watch));
                IdleMotion.Offset(this, cape, Matrix.CreateRotationX(-.17f * MathUtils.Abs(watch)));
            }
        }
    }
}
