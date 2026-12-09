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
        private SubsystemPlayers players;
        private SubsystemTerrain terrain;
        private bool greeted;
        private double nextCheck;
        private double bowStarted = double.NegativeInfinity;
        private int torso, head, armLeft, armRight, forearmRight, cape;

        public override void Load(ValuesDictionary values, IdToEntityMap map)
        {
            base.Load(values, map);
            players = Project.FindSubsystem<SubsystemPlayers>(true);
            terrain = Project.FindSubsystem<SubsystemTerrain>(true);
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
        }

        public override void Update(float dt)
        {
            base.Update(dt);
            if (CommonLib.WorkType == WorkType.Client || m_componentCreature.ComponentHealth.Health <= 0f) return;
            double now = m_subsystemTime.GameTime;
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
                if (terrain.Raycast(chest, visitor, false, true,
                    (value, _) => BlocksManager.Blocks[Terrain.ExtractContents(value)].IsCollidable_(value)).HasValue)
                    continue;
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

        internal void BeginBow()
        {
            double now = m_subsystemTime.GameTime;
            if (now - bowStarted >= BowDuration && m_componentCreature.ComponentHealth.Health > 0f)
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
            float t = (float)(m_subsystemTime.GameTime - bowStarted);
            float live = 1f - DeathPhase;
            float lift = live * Ease(t / .25f) * Ease((1.66f - t) / .30f);
            float hand = live * Ease((t - .20f) / .27f) * Ease((1.46f - t) / .38f);
            float bend = live * Ease((t - .23f) / .46f) * Ease((1.51f - t) / .62f);
            float yaw = body.Rotation.ToYawPitchRoll().X;
            SetBoneTransform(Model.RootBone.Index,
                Matrix.CreateRotationZ(DeathPhase * 1.50f) * Matrix.CreateRotationY(yaw)
                * Matrix.CreateTranslation(body.Position));
            SetBoneTransform(torso, Matrix.CreateRotationX(-.61f * bend));
            SetBoneTransform(head, Matrix.CreateRotationX(-.14f * bend));
            SetBoneTransform(armLeft, Matrix.CreateRotationX(-.18f * bend));
            SetBoneTransform(armRight, Matrix.CreateRotationX(.96f * lift));
            SetBoneTransform(forearmRight, Matrix.CreateRotationZ(-1.98f * hand) * Matrix.CreateRotationX(-1.56f * hand));
            SetBoneTransform(cape, Matrix.CreateRotationX(.48f * bend));
        }
    }
}
