using System.Collections.Generic;
using Engine;
using Game;
using Game.NetWork;
using GameEntitySystem;

namespace SCIEPort.Features.Pyramid
{
    /// <summary>Delayed effects belong to the world, cooldowns to the individual guardian.</summary>
    internal sealed class PyramidGuardianSkills
    {
        internal const string Mummy = "SCIEPortMummy", Pharaoh = "SCIEPortPharaoh";
        internal const float MummyMeleeBonus = 4f, PharaohMeleeBonus = 6f;
        internal const float SnareStun = .7f;
        internal const double SnareCooldown = 8;
        internal const float CursePower = 7f;
        internal const int CurseTicks = 3;
        internal const double CurseInterval = 2, CurseCooldown = 10;
        internal const float VerdictPower = 25f, VerdictEdge = 10f, VerdictRadius = 4f;
        internal const double VerdictDelay = .8, VerdictCooldown = 14;
        internal const float AuraBonus = .2f, AuraRadius = 12f;

        private sealed class Curse
        {
            internal ComponentCreature Caster;
            internal int Ticks;
            internal double Next;
        }

        private struct Verdict
        {
            internal ComponentCreature Caster;
            internal Vector3 Center;
            internal double At;
        }

        private readonly Project project;
        private readonly SubsystemTime time;
        private readonly SubsystemBodies bodies;
        private readonly DynamicArray<ComponentBody> nearby = new DynamicArray<ComponentBody>();
        private readonly Dictionary<ComponentCreature, Curse> curses = new Dictionary<ComponentCreature, Curse>();
        private readonly List<Verdict> verdicts = new List<Verdict>();
        private readonly List<ComponentCreature> stale = new List<ComponentCreature>();

        internal PyramidGuardianSkills(Project project)
        {
            this.project = project;
            time = project.FindSubsystem<SubsystemTime>(true);
            bodies = project.FindSubsystem<SubsystemBodies>(true);
        }

        private static bool Guardian(Entity entity)
        {
            string name = entity?.ValuesDictionary?.DatabaseObject?.Name;
            return name == Mummy || name == Pharaoh;
        }

        internal static bool FriendlyHit(ComponentCreature attacker, Entity target)
            => Guardian(attacker?.Entity) && Guardian(target);

        internal static bool Alive(ComponentCreature creature)
            => creature != null && creature.IsAddedToProject && creature.ComponentHealth?.Health > 0f;

        internal static bool IsEnemy(ComponentCreature creature, Project project)
            => Alive(creature) && creature.Project == project && creature.ComponentBody != null && !Guardian(creature.Entity) &&
               (!(creature is ComponentPlayer) || project.FindSubsystem<SubsystemGameInfo>(true).WorldSettings.GameMode != GameMode.Harmless);

        internal static void OnAttackBody(ComponentBody target, ComponentCreature attacker, ref float attackPower, bool isMeleeAttack)
        {
            if (!isMeleeAttack || attackPower <= 0f || !Guardian(attacker?.Entity) || !Alive(attacker)) return;
            var victim = target?.Entity.FindComponent<ComponentCreature>(false);
            if (!IsEnemy(victim, attacker.Project)) return;
            bool mummy = attacker.Entity.ValuesDictionary.DatabaseObject.Name == Mummy;
            attackPower += mummy ? MummyMeleeBonus : PharaohMeleeBonus;
            if (CommonLib.WorkType == WorkType.Client) return;
            attacker.Project.FindSubsystem<SubsystemPyramid>(false)?.Skills?.Trigger(attacker, victim, mummy);
        }

        private void Trigger(ComponentCreature attacker, ComponentCreature victim, bool mummy)
        {
            double now = time.GameTime;
            var chase = attacker.Entity.FindComponent<ComponentPyramidChase>(true);
            if (mummy)
            {
                if (now < chase.SnareReady) return;
                chase.SnareReady = now + SnareCooldown;
                ComponentLocomotion move = victim.ComponentLocomotion;
                if (move != null) move.StunTime = MathUtils.Max(move.StunTime, SnareStun);
                return;
            }
            if (now >= chase.CurseReady)
            {
                chase.CurseReady = now + CurseCooldown;
                curses[victim] = new Curse { Caster = attacker, Ticks = CurseTicks, Next = now + CurseInterval };
            }
            if (now >= chase.VerdictReady)
            {
                chase.VerdictReady = now + VerdictCooldown;
                verdicts.Add(new Verdict { Caster = attacker, Center = victim.ComponentBody.BoundingBox.Center(), At = now + VerdictDelay });
                if (verdicts.Count > 6) verdicts.RemoveAt(0);
            }
        }

        internal void Update()
        {
            double now = time.GameTime;
            if (curses.Count > 0) TickCurses(now);
            if (verdicts.Count > 0) TickVerdicts(now);
        }

        private void TickCurses(double now)
        {
            foreach (KeyValuePair<ComponentCreature, Curse> pair in curses)
            {
                ComponentCreature victim = pair.Key;
                Curse curse = pair.Value;
                while (curse.Ticks > 0 && now >= curse.Next && IsEnemy(victim, project))
                {
                    curse.Ticks--;
                    curse.Next += CurseInterval;
                    ComponentHealth health = victim.ComponentHealth;
                    health.Injure(CursePower / MathUtils.Max(health.AttackResilience, .001f),
                        curse.Caster.IsAddedToProject ? curse.Caster : null, false, "法老诅咒");
                }
                if (curse.Ticks <= 0 || !IsEnemy(victim, project)) stale.Add(victim);
            }
            foreach (ComponentCreature victim in stale) curses.Remove(victim);
            stale.Clear();
        }

        private void TickVerdicts(double now)
        {
            for (int i = verdicts.Count - 1; i >= 0; i--)
            {
                Verdict verdict = verdicts[i];
                if (now < verdict.At) continue;
                verdicts.RemoveAt(i);
                if (!Alive(verdict.Caster)) continue;
                bodies.FindBodiesAroundPoint(verdict.Center.XZ, VerdictRadius, nearby);
                foreach (ComponentBody body in nearby)
                {
                    var victim = body.Entity.FindComponent<ComponentCreature>(false);
                    if (!IsEnemy(victim, project) || victim.ComponentBody != body) continue;
                    Vector3 center = body.BoundingBox.Center();
                    float distance = Vector3.Distance(verdict.Center, center);
                    if (distance > VerdictRadius) continue;
                    float power = MathUtils.Lerp(VerdictPower, VerdictEdge, distance / VerdictRadius);
                    ComponentMiner.AttackBody(body, verdict.Caster, center, Vector3.UnitY, power, false);
                }
                nearby.Clear();
            }
        }
    }
}
