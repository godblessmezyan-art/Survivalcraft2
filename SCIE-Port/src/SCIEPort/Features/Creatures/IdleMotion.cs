using Engine;
using Game;

namespace SCIEPort.Features.Creatures
{
    // Per-model presentation clock. Reading GameTime keeps both camera passes identical.
    // An interruption discards the gesture so the next stop starts from the bind pose.
    internal struct IdleMotion
    {
        private double start;
        private float time;

        internal bool Sample(ComponentCreatureModel model, bool available, bool landed = false)
        {
            var creature = model.m_componentCreature;
            var body = creature.ComponentBody;
            if (!available || creature.ComponentHealth.Health <= 0f || model.DeathPhase > 0f ||
                model.AttackOrder || model.LastAttackOrder || model.FeedOrder || model.HeadShakeOrder > 0f ||
                model.m_injuryColorFactor > 0f || body.ParentBody != null || body.ImmersionFactor > .2f ||
                body.Velocity.LengthSquared() > .0225f ||
                !(landed || body.StandingOnValue.HasValue || body.StandingOnBody != null))
            {
                start = 0;
                return false;
            }

            double now = model.m_subsystemTime.GameTime;
            if (start == 0 || now - start >= 2.6)
            {
                // Offset consecutive spawns without drawing from the gameplay random stream.
                int id = model.Entity?.EntityId ?? 0;
                if (id == 0) id = model.GetHashCode();
                int seed = unchecked(id * 40503 + (int)now * 7919) & 65535;
                start = now + (start == 0 ? .55 : 2.5) + seed * (2.3 / 65536);
            }
            time = (float)(now - start);
            return time >= 0f;
        }

        internal float Pulse(float begin, float rise, float hold, float fall)
        {
            float age = time - begin;
            float t = MathUtils.Saturate(MathUtils.Min(age / rise, (rise + hold + fall - age) / fall));
            return t * t * (3f - 2f * t);
        }

        internal static void Offset(ComponentCreatureModel model, int bone, Matrix local)
            => model.SetBoneTransform(bone, local * (model.GetBoneTransform(bone) ?? Matrix.Identity));
    }
}
