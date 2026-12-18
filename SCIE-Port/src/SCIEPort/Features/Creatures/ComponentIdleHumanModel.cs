#pragma warning disable CS1591
using Engine;
using Game;

namespace SCIEPort.Features.Creatures
{
    public abstract class ComponentIdleHumanModel : ComponentHumanModel
    {
        internal IdleMotion idle;
        protected virtual bool FreeHands => true;
        protected virtual bool LocalZUp => false;

        public override void Animate()
        {
            base.Animate();
            bool upright = m_componentCreature.ComponentHealth.Health > 0f && DeathPhase == 0f &&
                m_lieDownFactorModel == 0f && m_componentRider?.Mount == null;
            if (upright && !LocalZUp)
                SetBoneTransform(m_headBone.Index, Look(m_headAngles));

            if (idle.Sample(this, upright && FreeHands && m_punchFactor <= 0f && m_punchPhase < .01f &&
                m_aimHandAngle == 0f && !m_rowLeft && !m_rowRight))
                Pose();
        }

        internal static Matrix Look(Vector2 angles)
            => Matrix.CreateRotationX(MathUtils.Clamp(angles.Y, -.58f, .46f))
                * Matrix.CreateRotationY(MathUtils.Clamp(-angles.X, -.85f, .85f));

        protected abstract void Pose();
    }

    public sealed class ComponentMummyModel : ComponentIdleHumanModel
    {
        protected override void Pose()
        {
            float reach = idle.Pulse(0f, .72f, .87f, .66f);
            float follow = idle.Pulse(.41f, .64f, .71f, .62f);
            IdleMotion.Offset(this, m_hand1Bone.Index, Matrix.CreateRotationX(1.43f * reach));
            IdleMotion.Offset(this, m_hand2Bone.Index, Matrix.CreateRotationX(1.18f * follow));
        }
    }

    public sealed class ComponentPharaohModel : ComponentIdleHumanModel
    {
        protected override void Pose()
        {
            float decree = idle.Pulse(0f, .62f, .76f, .72f);
            float spread = idle.Pulse(.38f, .55f, .54f, .57f);
            IdleMotion.Offset(this, m_hand1Bone.Index, Matrix.CreateRotationZ(-.57f * spread)
                * Matrix.CreateRotationX(.48f * decree));
            IdleMotion.Offset(this, m_hand2Bone.Index, Matrix.CreateRotationZ(.72f * spread)
                * Matrix.CreateRotationX(2.12f * decree));
        }
    }

    public sealed class ComponentYetiModel : ComponentIdleHumanModel
    {
        // Its root already maps local Z onto world up.
        protected override bool LocalZUp => true;

        protected override void Pose()
        {
            float raise = idle.Pulse(0f, .4f, 1.07f, .51f);
            float left = idle.Pulse(.43f, .15f, .03f, .27f);
            float right = idle.Pulse(.96f, .15f, .03f, .27f);
            IdleMotion.Offset(this, m_hand1Bone.Index, Matrix.CreateRotationX(1.25f * raise)
                * Matrix.CreateRotationZ(-.19f * raise - .4f * left));
            IdleMotion.Offset(this, m_hand2Bone.Index, Matrix.CreateRotationX(1.25f * raise)
                * Matrix.CreateRotationZ(.19f * raise + .4f * right));
        }
    }
}
