#pragma warning disable CS1591
using Engine;
using Engine.Graphics;
using Game;

namespace SCIEPort.Features.Creatures
{
    public abstract class ComponentSmallMammalModel : ComponentFourLeggedModel
    {
        internal IdleMotion idle;

        public override void Animate()
        {
            base.Animate();
            if (m_componentCreature.ComponentHealth.Health <= 0f || DeathPhase > 0f) return;

            // Native X pitch followed by Z yaw assumes a Z-up parent. These three
            // parents are Y-up. Recover the native feed/butt pitch without changing AI gaze.
            Matrix native = GetBoneTransform(m_headBone.Index) ?? Matrix.Identity;
            float pitch = MathUtils.Atan2(native.M23, native.M33);
            float yaw = MathUtils.Clamp(MathUtils.Atan2(native.M12, native.M11), -.62f, .62f);
            if (idle.Sample(this, m_feedFactor == 0f && m_buttFactor == 0f))
                Pose(ref pitch, ref yaw);
            SetBoneTransform(m_headBone.Index, Matrix.CreateRotationX(pitch) * Matrix.CreateRotationY(yaw));
        }

        protected abstract void Pose(ref float pitch, ref float yaw);

        // Keep the rear paws planted while the front of the body rises or dips.
        protected void Rock(float angle)
        {
            Vector3 hip = m_leg3Bone.Transform.Translation;
            IdleMotion.Offset(this, m_bodyBone.Index, Matrix.CreateTranslation(-hip)
                * Matrix.CreateRotationX(angle) * Matrix.CreateTranslation(hip));
            Matrix counter = Matrix.CreateRotationX(-angle);
            IdleMotion.Offset(this, m_leg3Bone.Index, counter);
            IdleMotion.Offset(this, m_leg4Bone.Index, counter);
        }
    }

    public sealed class ComponentFoxModel : ComponentSmallMammalModel
    {
        protected override void Pose(ref float pitch, ref float yaw)
        {
            float stalk = idle.Pulse(0f, .47f, .93f, .52f);
            float sniff = idle.Pulse(.46f, .13f, .02f, .18f) + idle.Pulse(.88f, .12f, .02f, .19f);
            Rock(-.105f * stalk);
            IdleMotion.Offset(this, m_leg1Bone.Index, Matrix.CreateRotationX(.62f * stalk));
            IdleMotion.Offset(this, m_leg2Bone.Index, Matrix.CreateRotationX(.57f * stalk));
            pitch = MathUtils.Lerp(pitch, -.76f - .16f * sniff, stalk);
            yaw = MathUtils.Lerp(yaw, -.23f + .41f * idle.Pulse(.63f, .46f, .36f, .38f), stalk);
        }
    }

    public sealed class ComponentRabbitModel : ComponentSmallMammalModel
    {
        protected override void Pose(ref float pitch, ref float yaw)
        {
            float rise = idle.Pulse(0f, .29f, 1.16f, .38f);
            float twitch = idle.Pulse(.53f, .08f, 0f, .11f) + idle.Pulse(.80f, .08f, 0f, .11f);
            Rock(.51f * rise);
            Matrix tuck = Matrix.CreateRotationX(-.89f * rise + .15f * twitch);
            IdleMotion.Offset(this, m_leg1Bone.Index, tuck);
            IdleMotion.Offset(this, m_leg2Bone.Index, tuck);
            pitch = MathUtils.Lerp(pitch, -.38f + .09f * twitch, rise);
            yaw *= 1f - .5f * rise;
        }
    }

    public sealed class ComponentCatModel : ComponentSmallMammalModel
    {
        protected override void Pose(ref float pitch, ref float yaw)
        {
            float lift = idle.Pulse(0f, .39f, 1.19f, .38f);
            float wash = idle.Pulse(.38f, .24f, 0f, .24f) + idle.Pulse(.96f, .24f, 0f, .24f);
            IdleMotion.Offset(this, m_leg1Bone.Index, Matrix.CreateRotationX(1.33f * lift + .30f * wash)
                * Matrix.CreateRotationY(-.25f * lift));
            pitch = MathUtils.Lerp(pitch, -.55f - .31f * wash, lift);
            yaw = MathUtils.Lerp(yaw, .30f, lift);
        }
    }

    public sealed class ComponentChickenModel : ComponentBirdModel
    {
        private IdleMotion idle;
        private int neck, head, left, right, foot;
        private double feedingUntil;

        public override void SetModel(Model model)
        {
            base.SetModel(model);
            if (model == null) return;
            neck = model.FindBone("Neck").Index;
            head = model.FindBone("Head").Index;
            left = model.FindBone("Wing1").Index;
            right = model.FindBone("Wing2").Index;
            foot = model.FindBone("Leg2").Index;
        }

        public override void Update(float dt)
        {
            // The native bird consumes FeedOrder and finishes the rest of its peck cycle.
            if (FeedOrder) feedingUntil = m_subsystemTime.GameTime + .45;
            base.Update(dt);
        }

        public override void Animate()
        {
            base.Animate();
            if (!idle.Sample(this, m_subsystemTime.GameTime >= feedingUntil &&
                !m_componentCreature.ComponentLocomotion.LastFlyOrder.HasValue)) return;
            float scratch = idle.Pulse(0f, .16f, .04f, .18f) - .7f * idle.Pulse(.38f, .08f, 0f, .15f);
            float peck = idle.Pulse(.62f, .21f, .04f, .25f) + idle.Pulse(1.23f, .17f, .04f, .29f);
            float flutter = idle.Pulse(1.78f, .11f, .03f, .14f) + idle.Pulse(2.07f, .09f, 0f, .17f);
            IdleMotion.Offset(this, foot, Matrix.CreateRotationX(.79f * scratch));
            IdleMotion.Offset(this, neck, Matrix.CreateRotationX(-1.42f * peck));
            IdleMotion.Offset(this, head, Matrix.CreateRotationX(-.65f * peck));
            IdleMotion.Offset(this, left, Matrix.CreateRotationZ(-.53f * flutter));
            IdleMotion.Offset(this, right, Matrix.CreateRotationZ(.53f * flutter));
        }
    }
}
