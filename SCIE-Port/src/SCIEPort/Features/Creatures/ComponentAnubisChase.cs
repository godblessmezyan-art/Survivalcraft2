#pragma warning disable CS1591
using Engine;
using Game;
using Game.NetWork;
using GameEntitySystem;
using TemplatesDatabase;

namespace SCIEPort.Features.Creatures
{
    // Native pursuit and melee share the same target as the two spells.
    public sealed class ComponentAnubisChase : ComponentChaseBehavior, IUpdateable
    {
        internal const byte Pulse = 0, Charge = 1, Mark = 2, Fire = 3, Strike = 4, Stop = 5, Rage = 6, Cancel = 7;
        internal const float Radius = 3.35f;
        internal const float PursuitRange = 36f;
        internal const double ChargeTime = .8, MarkTime = 1.35;
        private SubsystemAnubis world;
        private ComponentBehaviorSelector selector;
        private double nextSearch, lastSeen, ready, nextPulse, nextDuatAttempt;
        private bool alternate, enraged;
        internal bool DuatOpened;
        private uint sequence, accepted;
        internal byte Spell;
        internal Vector3 Point;
        internal double ReleaseAt, EngagedUntil, ImpactUntil;
        private float remoteHealth;
        internal float Fraction => CommonLib.WorkType == WorkType.Client && accepted != 0
            ? remoteHealth : MathUtils.Saturate(m_componentCreature.ComponentHealth.Health);
        internal bool Alive => IsAddedToProject && m_componentCreature.ComponentHealth.Health > 0f;
        internal Vector3 Position => m_componentCreature.ComponentBody.Position;
        internal Vector3 Origin => Position + Vector3.UnitY * 1.69f;

        // These two domain executions pass normalized health directly to Injure.
        // Replay at most a tenth of the boss's life. The strict comparison terminates re-entry.
        internal static bool LimitExecution(ComponentHealth health, float amount, ComponentCreature attacker,
            bool ignoreInvulnerability, string cause)
        {
            const float limit = .1f;
            if (!(amount > limit) || (cause != "死亡领域" && cause != "阿比斯·虚夜湮灭") ||
                (health?.Entity?.FindComponent<ComponentAnubisChase>(false) == null &&
                 health?.Entity?.FindComponent<ComponentAmmitChase>(false) == null)) return false;
            if (CommonLib.WorkType != WorkType.Client)
                health.Injure(limit, attacker, ignoreInvulnerability, cause);
            return true;
        }

        public override void Load(ValuesDictionary values, IdToEntityMap map)
        {
            base.Load(values, map);
            selector = Entity.FindComponent<ComponentBehaviorSelector>(true);
            world = Project.FindSubsystem<SubsystemAnubis>(true);
            enraged = values.GetValue("Enraged", false);
            DuatOpened = values.GetValue("DuatOpened", false);
        }

        public override void Save(ValuesDictionary values, EntityToIdMap map)
        {
            base.Save(values, map);
            values.SetValue("Enraged", enraged);
            values.SetValue("DuatOpened", DuatOpened);
        }

        public override void OnEntityAdded()
        {
            base.OnEntityAdded();
            ComponentSpawn spawn = Entity.FindComponent<ComponentSpawn>(false);
            if (spawn != null) spawn.AutoDespawn = false;
            world.Bosses.Add(this);
            m_componentCreature.ComponentHealth.Attacked += Retaliate;
        }

        public override void OnEntityRemoved()
        {
            m_componentCreature.ComponentHealth.Attacked -= Retaliate;
            world.Forget(this);
            base.OnEntityRemoved();
        }

        private void Retaliate(ComponentCreature attacker)
        {
            if (CommonLib.WorkType == WorkType.Client || !Alive || selector.IsDisableBehavior ||
                !world.Hostile || !world.IsLivingTarget(attacker, m_componentCreature) ||
                (world.InArena(this) && !world.ArenaParticipant(attacker as ComponentPlayer)) ||
                !world.SameDuatRealm(this, attacker) || attacker.ComponentCreatureModel == null ||
                Vector3.DistanceSquared(Position, attacker.ComponentBody.Position) > PursuitRange * PursuitRange ||
                !world.Clear(Origin, attacker.ComponentBody.BoundingBox.Center())) return;
            Engage(attacker, m_subsystemTime.GameTime);
        }

        void IUpdateable.Update(float dt)
        {
            double now = m_subsystemTime.GameTime;
            if (CommonLib.WorkType != WorkType.Client)
            {
                m_autoChaseSuppressionTime = dt + 1f;
                // Resolve a new transfer before any search can reacquire an overworld target.
                if (Alive && !selector.IsDisableBehavior && world.Hostile && !world.IsBossTransit(this) &&
                    Fraction <= .5f) UpdateDuatThreshold(now);
                if (!Alive || selector.IsDisableBehavior || !world.Hostile)
                    Disengage();
                else if (world.IsBossTransit(this))
                {
                    EngagedUntil = now + 2;
                    Spell = 0;
                }
                else
                {
                    if (Target != null && !CanPursue(Target))
                        Disengage();
                    if (now >= nextSearch)
                    {
                        nextSearch = now + .25;
                        Search(now);
                    }
                    if (Target != null) Fight(now);
                    else if (EngagedUntil > 0) Disengage();
                }
            }
            base.Update(dt);
            if (m_componentCreatureModel is ComponentAnubisModel model)
                model.Casting = Spell == 0 || now > ReleaseAt ? 0 :
                    MathUtils.Saturate(Progress(now) * 3f) * MathUtils.Saturate((float)(ReleaseAt - now) * 7);
        }

        internal float Progress(double now) =>
            MathUtils.Saturate(1f - (float)((ReleaseAt - now) / (Spell == Mark ? MarkTime : ChargeTime)));

        private bool CanPursue(ComponentCreature target)
        {
            if (!world.IsLivingTarget(target, m_componentCreature) || !world.SameDuatRealm(this, target)) return false;
            if (world.InArena(this)) return world.ArenaParticipant(target as ComponentPlayer);
            return Vector3.DistanceSquared(Position, target.ComponentBody.Position) <= PursuitRange * PursuitRange;
        }

        private void Search(double now)
        {
            if (world.InArena(this))
            {
                ComponentPlayer player = world.ArenaTarget(this);
                if (player != null) Engage(player, now);
                else Disengage();
                return;
            }
            ComponentCreature nearest = null;
            float best = float.MaxValue;
            m_componentBodies.Clear();
            m_subsystemBodies.FindBodiesAroundPoint(Position.XZ, PursuitRange, m_componentBodies);
            foreach (ComponentBody body in m_componentBodies)
            {
                var candidate = body.Entity.FindComponent<ComponentCreature>(false);
                if (!world.IsLivingTarget(candidate, m_componentCreature) ||
                    !world.SameDuatRealm(this, candidate) || candidate.ComponentBody != body ||
                    candidate.ComponentCreatureModel == null) continue;
                float distance = Vector3.DistanceSquared(Position, body.Position);
                float range = candidate == Target ? PursuitRange : m_dayChaseRange;
                float score = candidate == Target ? distance * .7f : distance;
                if (distance > range * range || score >= best || !world.Clear(Origin, body.BoundingBox.Center())) continue;
                nearest = candidate;
                best = score;
            }
            m_componentBodies.Clear();
            if (nearest == null)
            {
                if (now - lastSeen > 2) Disengage();
                return;
            }
            Engage(nearest, now);
        }

        private void Engage(ComponentCreature target, double now)
        {
            lastSeen = now;
            // Open the bar on acquisition, including a hit between AI ticks. Repeated
            // hits must not postpone a spell or restart the native pathfinder.
            if (EngagedUntil == 0)
            {
                ready = now + .65;
                nextPulse = 0;
            }
            EngagedUntil = now + 2;
            if (target == Target && m_importanceLevel > 0f)
            {
                m_chaseTime = m_dayChaseTime;
                return;
            }
            m_targetUnsuitableTime = 0f;
            Attack(target, world.InArena(this) ? SubsystemAnubis.ArenaRange : PursuitRange, m_dayChaseTime, true);
        }

        private void Disengage()
        {
            if (EngagedUntil > 0) Emit(Stop, Vector3.Zero);
            m_target = null;
            m_importanceLevel = 0f;
            IsAttack = false;
            Spell = 0;
            EngagedUntil = 0;
            nextPulse = 0;
            alternate = false;
        }

        private void UpdateDuatThreshold(double now)
        {
            if (!enraged)
            {
                enraged = true;
                Emit(Rage, Origin);
            }
            if (DuatOpened || now < nextDuatAttempt) return;
            nextDuatAttempt = now + 1.0;
            if (world.TryOpenDuat(this)) DuatOpened = true;
        }

        private void Fight(double now)
        {
            EngagedUntil = now + 2;
            if (CommonLib.WorkType == WorkType.Server && now >= nextPulse)
            {
                Emit(Pulse, Vector3.Zero);
                nextPulse = now + .5;
            }
            if (Spell != 0)
            {
                if (now < ReleaseAt) return;
                // Keep the telegraphed point fixed even if the target moves.
                byte action = Spell == Mark ? Strike : Fire;
                Spell = 0;
                if (world.Clear(Origin, Point) && (action == Strike || Vector3.DistanceSquared(Origin, Point) > .04f))
                    Emit(action, Point);
                else Emit(Cancel, Vector3.Zero);
                ready = now + (enraged ? 1.45 : 2.35);
                return;
            }
            if (now < ready || now - lastSeen > .3) return;
            if (world.InArena(this) && Vector3.DistanceSquared(Position, Target.ComponentBody.Position) > 32f * 32f) return;
            bool mark = alternate || Vector3.DistanceSquared(Position, Target.ComponentBody.Position) < 4f * 4f;
            Vector3 point = mark ? Target.ComponentBody.Position + Vector3.UnitY * .12f : Target.ComponentBody.BoundingBox.Center();
            if (!world.Clear(Origin, point)) return;
            alternate = !mark;
            Emit(mark ? Mark : Charge, point);
        }

        internal void ClearSpellsForDuat()
        {
            m_target = null;
            m_importanceLevel = 0f;
            IsAttack = false;
            Spell = 0;
            ReleaseAt = 0;
            Point = Vector3.Zero;
            if (m_subsystemTime != null) EngagedUntil = m_subsystemTime.GameTime + 2;
        }

        internal void EnterDuatArena(double now)
        {
            m_target = null;
            m_importanceLevel = 0f;
            IsAttack = false;
            Spell = 0;
            EngagedUntil = now + 2;
            nextPulse = 0;
            alternate = false;
            lastSeen = 0;
            ready = now + 1.2;
            nextSearch = now + .3;
        }

        internal void ResetAfterDuatAbort()
        {
            m_target = null;
            m_importanceLevel = 0f;
            IsAttack = false;
            Spell = 0;
            EngagedUntil = 0;
            nextPulse = 0;
            alternate = false;
            enraged = false;
            DuatOpened = false;
            ready = m_subsystemTime.GameTime + .6;
            nextSearch = m_subsystemTime.GameTime;
        }

        private void Emit(byte action, Vector3 point)
        {
            uint serial = ++sequence;
            Apply(serial, action, point, Fraction, Origin);
            if (CommonLib.WorkType == WorkType.Server && Entity.EntityId != 0)
                CommonLib.Net?.QueuePackage(new AnubisPackage
                {
                    Boss = Entity.EntityId, Serial = serial, Action = action, Point = point, Health = Fraction, Origin = Origin
                });
        }

        internal void Apply(uint serial, byte action, Vector3 point, float health, Vector3 origin)
        {
            if (serial <= accepted || !Alive) return;
            accepted = serial;
            double now = m_subsystemTime.GameTime;
            remoteHealth = health;
            EngagedUntil = action == Stop ? 0 : now + 2;
            if (action == Pulse) return;
            if (action == Rage)
            {
                world.Burst(this, serial, point, true);
                return;
            }
            Spell = 0;
            Point = point;
            if (action == Charge || action == Mark)
            {
                Spell = action;
                ReleaseAt = now + (action == Mark ? MarkTime : ChargeTime);
            }
            else if (action == Fire)
                world.Launch(this, origin, point, health <= .5f);
            else if (action == Strike)
            {
                ImpactUntil = now + .42;
                world.Burst(this, serial, point, false);
            }
        }
    }
}
