using Engine;
using Game;
using Game.NetWork;
using GameEntitySystem;
using TemplatesDatabase;

namespace SCIEPort.Features.Pyramid
{
    /// <summary>Choose opponents by identity. Native chase still owns pathfinding, melee and attack packets.</summary>
    public sealed class ComponentPyramidChase : ComponentChaseBehavior, IUpdateable
    {
        private SubsystemTerrain terrain;
        private ComponentBehaviorSelector selector;
        private double nextScan, lastSeen;
        private float auraDelta;
        internal double SnareReady, CurseReady, VerdictReady;

        /// <inheritdoc/>
        public override void Load(ValuesDictionary values, IdToEntityMap map)
        {
            base.Load(values, map);
            terrain = Project.FindSubsystem<SubsystemTerrain>(true);
            selector = Entity.FindComponent<ComponentBehaviorSelector>(true);
            // The native collision and retaliation delegates read these fields at event time.
            m_chaseOnTouchProbability = m_chaseWhenAttackedProbability = 0f;
        }

        /// <inheritdoc/>
        public override void OnEntityAdded()
        {
            base.OnEntityAdded();
            m_componentCreature.ComponentHealth.Attacked += Retaliate;
        }

        /// <inheritdoc/>
        public override void OnEntityRemoved()
        {
            m_componentCreature.ComponentHealth.Attacked -= Retaliate;
            ApplyAura(false);
            base.OnEntityRemoved();
        }

        private void Retaliate(ComponentCreature attacker)
        {
            if (CommonLib.WorkType == WorkType.Client || selector.IsDisableBehavior ||
                !PyramidGuardianSkills.Alive(m_componentCreature) || !CanHunt(attacker) ||
                Vector3.DistanceSquared(m_componentCreature.ComponentBody.Position, attacker.ComponentBody.Position) > 30f * 30f)
                return;
            lastSeen = m_subsystemTime.GameTime;
            m_targetUnsuitableTime = 0f;
            Attack(attacker, 30f, m_dayChaseTime, true);
        }

        void IUpdateable.Update(float dt)
        {
            if (CommonLib.WorkType != WorkType.Client)
            {
                // Suppress the second, category-based native search, including its three-second delay.
                m_autoChaseSuppressionTime = dt + 1f;
                if (selector.IsDisableBehavior || !PyramidGuardianSkills.Alive(m_componentCreature))
                {
                    ApplyAura(false);
                    ClearTarget();
                }
                else
                {
                    if (Target != null && !CanHunt(Target)) ClearTarget();
                    double now = m_subsystemTime.GameTime;
                    if (now >= nextScan)
                    {
                        nextScan = now + .3;
                        Search(now);
                    }
                }
            }
            base.Update(dt);
        }

        private bool CanHunt(ComponentCreature candidate) =>
            PyramidGuardianSkills.IsEnemy(candidate, Project) && candidate.ComponentCreatureModel != null;

        private void ClearTarget()
        {
            m_target = null;
            m_importanceLevel = 0f;
            IsAttack = false;
        }

        private void Search(double now)
        {
            Vector3 origin = m_componentCreature.ComponentBody.Position;
            float range = m_dayChaseRange; // Both templates have the same day and night ranges.
            float best = range * range;
            ComponentCreature nearest = null;
            bool inAura = false;
            bool mummy = Entity.ValuesDictionary.DatabaseObject.Name == PyramidGuardianSkills.Mummy;
            m_componentBodies.Clear();
            m_subsystemBodies.FindBodiesAroundPoint(origin.XZ, range, m_componentBodies);
            foreach (ComponentBody body in m_componentBodies)
            {
                var candidate = body.Entity.FindComponent<ComponentCreature>(false);
                if (candidate == null || candidate.ComponentBody != body || candidate == m_componentCreature) continue;
                float distance = Vector3.DistanceSquared(origin, body.Position);
                if (mummy && distance <= PyramidGuardianSkills.AuraRadius * PyramidGuardianSkills.AuraRadius &&
                    body.Entity.ValuesDictionary?.DatabaseObject?.Name == PyramidGuardianSkills.Pharaoh &&
                    PyramidGuardianSkills.Alive(candidate))
                    inAura = true;
                if (distance > range * range || !CanHunt(candidate)) continue;
                // Prefer the current victim at similar distances. Don't acquire through floors or walls.
                float score = candidate == Target ? distance * .7f : distance;
                if (score >= best || terrain.Raycast(origin + Vector3.UnitY * 1.4f, body.BoundingBox.Center(), false, true,
                    (value, _) => BlocksManager.Blocks[Terrain.ExtractContents(value)].IsCollidable_(value)).HasValue) continue;
                nearest = candidate;
                best = score;
            }
            ApplyAura(inAura);
            if (nearest != null)
            {
                lastSeen = now;
                if (nearest != Target || m_importanceLevel <= 0f)
                {
                    m_targetUnsuitableTime = 0f;
                    Attack(nearest, range + 6f, m_dayChaseTime, true);
                }
            }
            else if (Target != null && now - lastSeen > 3) ClearTarget();
        }

        private void ApplyAura(bool active)
        {
            if (!active && auraDelta == 0f) return;
            if (auraDelta != 0f) m_componentMiner.AttackPower -= auraDelta;
            auraDelta = active ? m_componentMiner.AttackPower * PyramidGuardianSkills.AuraBonus : 0f;
            m_componentMiner.AttackPower += auraDelta;
        }
    }
}
