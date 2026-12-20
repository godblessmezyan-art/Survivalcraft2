#pragma warning disable CS1591
using Engine;
using Engine.Graphics;
using Game;
using Game.NetWork;
using GameEntitySystem;
using TemplatesDatabase;

namespace SCIEPort.Features.Creatures
{
    public sealed class ComponentAmmitChase : ComponentChaseBehavior, IUpdateable
    {
        private SubsystemAnubis world;
        private ComponentBehaviorSelector selector;
        internal bool Alive => IsAddedToProject && m_componentCreature.ComponentHealth.Health > 0f;
        internal float Fraction => MathUtils.Saturate(m_componentCreature.ComponentHealth.Health);
        internal Vector3 Position => m_componentCreature.ComponentBody.Position;

        public override void Load(ValuesDictionary values, IdToEntityMap map)
        {
            base.Load(values, map);
            world = Project.FindSubsystem<SubsystemAnubis>(true);
            selector = Entity.FindComponent<ComponentBehaviorSelector>(true);
        }

        public override void OnEntityAdded()
        {
            base.OnEntityAdded();
            world.ammits.Add(this);
        }

        public override void OnEntityRemoved()
        {
            world.ForgetAmmit(this);
            base.OnEntityRemoved();
        }

        void IUpdateable.Update(float dt)
        {
            if (!IsAddedToProject) return;
            if (CommonLib.WorkType != WorkType.Client)
            {
                m_autoChaseSuppressionTime = dt + 1f;
                ComponentPlayer player = !selector.IsDisableBehavior && m_componentCreature.ComponentHealth.Health > 0f
                    ? world.AmmitTarget(this) : null;
                if (player == null)
                {
                    m_target = null;
                    m_importanceLevel = 0f;
                    IsAttack = false;
                }
                else if (player != Target || m_importanceLevel <= 0f)
                {
                    m_targetUnsuitableTime = 0f;
                    Attack(player, SubsystemAnubis.ArenaRange, m_dayChaseTime, true);
                }
                else m_chaseTime = m_dayChaseTime;
            }
            // Native hit timing, miner raycast and the ID 17 attack animation stay in sync.
            base.Update(dt);
        }
    }

    public sealed class ComponentAmmitModel : ComponentFourLeggedModel
    {
        private int jaw;
        private IdleMotion idle;

        public override void SetModel(Model model)
        {
            base.SetModel(model);
            if (model != null) jaw = model.FindBone("Jaw").Index;
        }

        public override void Animate()
        {
            base.Animate();
            if (DeathPhase > 0 || m_componentCreature.ComponentHealth.Health <= 0)
            {
                SetBoneTransform(jaw, Matrix.Identity);
                return;
            }
            // Y-up rig. Raise the snout and open the lower jaw before the native
            // hit moment at phase .5, then snap shut and follow through.
            Matrix gaze = GetBoneTransform(m_headBone.Index) ?? Matrix.Identity;
            float yaw = MathUtils.Clamp(MathUtils.Atan2(gaze.M12, gaze.M11), -.55f, .55f);
            float pitch = MathUtils.Clamp(MathUtils.Atan2(gaze.M23, gaze.M33), -.25f, .28f);
            float open = MathUtils.Saturate(MathUtils.Min(m_buttPhase * 4f, (.5f - m_buttPhase) * 7f)) * m_buttFactor;
            pitch = MathUtils.Lerp(pitch, .18f * open - .12f, m_buttFactor);
            if (idle.Sample(this, m_buttFactor == 0f))
            {
                float growl = idle.Pulse(0f, .5f, .42f, .5f);
                pitch += .17f * growl;
                open = .38f * growl;
            }
            SetBoneTransform(m_headBone.Index, Matrix.CreateRotationX(pitch) * Matrix.CreateRotationY(yaw));
            SetBoneTransform(jaw, Matrix.CreateRotationX(-.46f * open));
        }
    }
}
