#pragma warning disable CS1591
using Engine;
using Game;
using Game.NetWork;
using GameEntitySystem;
using SCIEPort.Features.AbyssReaper;
using SCIEPort.Features.Targeting;
using TemplatesDatabase;

namespace SCIEPort.Features.Creatures
{
    public sealed class ComponentRoyalGuardDuty : Component, IUpdateable
    {
        private const float DetectionRange = 8f;
        private const float PostTolerance = .18f;
        private const float StrikeRange = 1.95f;
        private const double StrikeDelay = .23;
        private const double StrikeCooldown = .86;
        private const float StrikePower = 14f;
        private readonly DynamicArray<ComponentBody> nearby = new DynamicArray<ComponentBody>();
        private ComponentRoyalGuardModel model;
        private ComponentCreature guard, enemy, windingUp, unreachable;
        private ComponentBody body;
        private ComponentPathfinding path;
        private SubsystemBodies bodies;
        private SubsystemTime time;
        private SubsystemTerrain terrain;
        private SubsystemAbyssReaper abyss;
        private ComponentCastleGuard patrol;
        private SubsystemRoyalArrows arrows;
        private SubsystemPlayers players;
        private Vector3 post;
        private Quaternion postRotation;
        private bool postSaved, returning;
        private double nextScan, nextRoute, strikeAt, nextStrike, lastProgress, retryEnemyAt;
        private Vector3 lastPosition;
        private double nextStopAt, patrolProgressTime;
        private Vector3 lastPatrolPosition;

        public UpdateOrder UpdateOrder => UpdateOrder.Default;
        internal bool OnPost => enemy == null && !returning && AtPost();

        public override void Load(ValuesDictionary values, IdToEntityMap map)
        {
            base.Load(values, map);
            guard = Entity.FindComponent<ComponentCreature>(true);
            model = Entity.FindComponent<ComponentRoyalGuardModel>(true);
            body = Entity.FindComponent<ComponentBody>(true);
            path = Entity.FindComponent<ComponentPathfinding>(true);
            bodies = Project.FindSubsystem<SubsystemBodies>(true);
            time = Project.FindSubsystem<SubsystemTime>(true);
            terrain = Project.FindSubsystem<SubsystemTerrain>(true);
            abyss = Project.FindSubsystem<SubsystemAbyssReaper>(false);
            patrol = Entity.FindComponent<ComponentCastleGuard>(false);
            if (values.GetValue("Ranged", false)) arrows = Project.FindSubsystem<SubsystemRoyalArrows>(true);
            if (patrol != null) players = Project.FindSubsystem<SubsystemPlayers>(true);
            postSaved = values.GetValue("PostSaved", false);
            if (postSaved)
            {
                post = values.GetValue<Vector3>("PostPosition");
                postRotation = values.GetValue<Quaternion>("PostRotation");
            }
        }

        public override void OnEntityAdded()
        {
            base.OnEntityAdded();
            if (!postSaved)
            {
                post = body.Position;
                postRotation = body.Rotation;
                postSaved = true;
            }
            returning = !AtPost();
        }

        public override void Save(ValuesDictionary values, EntityToIdMap map)
        {
            base.Save(values, map);
            values.SetValue("PostSaved", postSaved);
            if (!postSaved) return;
            values.SetValue("PostPosition", post);
            values.SetValue("PostRotation", postRotation);
        }

        public void Update(float dt)
        {
            if (CommonLib.WorkType == WorkType.Client || guard.ComponentHealth.Health <= 0f) return;
            double now = time.GameTime;
            CastleGuardRoute route = patrol?.Route;
            if (enemy != null && (!IsEnemy(enemy) || route != null && !route.Contains(body.Position) ||
                arrows != null && !AtPost())) EndPursuit();
            if (enemy != null)
            {
                if (arrows == null) Engage(now);
                else ShootFromPost(now);
                return;
            }

            if (route != null)
            {
                if (route.Contains(body.Position) && now >= nextScan)
                {
                    nextScan = now + .50;
                    PickEnemy(now);
                }
                if (enemy == null) Patrol(route, now);
                return;
            }

            if (!AtPost())
            {
                returning = true;
                Navigate(post, .72f, PostTolerance, null, now);
                return;
            }
            if (returning)
            {
                StopPath();
                body.Rotation = postRotation;
                Vector3 velocity = body.Velocity;
                body.Velocity = new Vector3(0f, velocity.Y, 0f);
                returning = false;
            }
            if (patrol != null || now < nextScan) return;
            nextScan = now + .30;
            PickEnemy(now);
        }

        private bool AtPost()
        {
            Vector3 delta = body.Position - post;
            return delta.XZ.LengthSquared() <= PostTolerance * PostTolerance && MathUtils.Abs(delta.Y) < .45f;
        }

        private bool IsEnemy(ComponentCreature candidate)
        {
            if (candidate == null || !candidate.IsAddedToProject || candidate.ComponentBody == null
                || candidate.ComponentBody.ImmersionFactor > .65f) return false;
            return CreatureTargetRules.IsHostile((int)candidate.Category, candidate is ComponentPlayer, candidate == guard,
                candidate.ComponentHealth.Health <= 0f, false)
                && !VoidSpaceDamage.IsPlayerCarrier(candidate.ComponentBody)
                && abyss?.Death?.IsFriendly(candidate) != true
                && (patrol == null || patrol.Route?.Contains(candidate.ComponentBody.Position) == true);
        }

        private void PickEnemy(double now)
        {
            float radius = arrows != null ? SubsystemRoyalArrows.Range : patrol == null ? DetectionRange : 24f;
            float bestScore = float.PositiveInfinity;
            ComponentCreature best = null;
            Scan(body.Position.XZ, radius, null, now, ref best, ref bestScore);
            if (patrol?.Route is CastleGuardRoute route)
            {
                int checkedPlayers = 0;
                foreach (ComponentPlayer player in players.ComponentPlayers)
                {
                    if (!player.IsAddedToProject || player.ComponentHealth.Health <= 0 ||
                        !route.Contains(player.ComponentBody.Position) ||
                        Vector3.DistanceSquared(player.ComponentBody.Position, body.Position) > 48f * 48f) continue;
                    Scan(player.ComponentBody.Position.XZ, 8f, player, now, ref best, ref bestScore);
                    if (++checkedPlayers == 8) break;
                }
            }
            if (best == null) return;
            enemy = best;
            unreachable = null;
            lastPosition = body.Position;
            lastProgress = now;
            nextRoute = now;
            model.InterruptBow();
        }

        private void Scan(Vector2 center, float radius, ComponentPlayer protectedPlayer, double now,
            ref ComponentCreature best, ref float bestScore)
        {
            nearby.Clear();
            bodies.FindBodiesAroundPoint(center, radius, nearby);
            foreach (ComponentBody candidateBody in nearby)
            {
                var candidate = candidateBody.Entity.FindComponent<ComponentCreature>(false);
                if (!IsEnemy(candidate) || candidate.ComponentBody != candidateBody
                    || (candidate == unreachable && now < retryEnemyAt)) continue;
                Vector3 delta = candidateBody.Position - body.Position;
                float distance = delta.LengthSquared();
                bool threateningPlayer = patrol != null &&
                    candidate.Entity.FindComponent<ComponentChaseBehavior>(false)?.Target is ComponentPlayer victim &&
                    patrol.Route.Contains(victim.ComponentBody.Position);
                if (protectedPlayer == null)
                {
                    if (distance > radius * radius) continue;
                    if (arrows != null)
                    {
                        if (!arrows.CanAim(guard, candidateBody)) continue;
                    }
                    else if ((patrol == null && MathUtils.Abs(delta.Y) > 2.5f) || !Visible(candidateBody)) continue;
                }
                else if (!threateningPlayer || distance > 48f * 48f ||
                    Vector3.DistanceSquared(candidateBody.Position, protectedPlayer.ComponentBody.Position) > radius * radius)
                    continue;
                float score = threateningPlayer ? distance : distance + (patrol == null ? 0 : 48f * 48f);
                if (score >= bestScore) continue;
                best = candidate;
                bestScore = score;
            }
            nearby.Clear();
        }

        internal void ResetPatrol()
        {
            EndPursuit();
            nextStopAt = 0;
            patrolProgressTime = time.GameTime;
            lastPatrolPosition = body.Position;
        }

        private void Patrol(CastleGuardRoute route, double now)
        {
            if (now < nextStopAt) return;
            Point3 stop = route.Stops[patrol.NextStop];
            if ((body.Position - lastPatrolPosition).LengthSquared() > .20f * .20f)
            {
                lastPatrolPosition = body.Position;
                patrolProgressTime = now;
            }
            bool valid = SubsystemCastleGuardRoutes.TryFooting(terrain, stop, out Vector3 feet);
            bool arrived = valid && (body.Position - feet).LengthSquared() <= .65f * .65f;
            if (arrived || now - patrolProgressTime > 6)
            {
                StopPath();
                patrol.AdvanceStop();
                nextRoute = 0;
                nextStopAt = now + (arrived ? .55 : .25);
                patrolProgressTime = now;
                return;
            }
            if (valid) Navigate(feet, .67f, .48f, null, now);
            else StopPath();
        }

        private void Engage(double now)
        {
            ComponentBody target = enemy.ComponentBody;
            Vector3 delta = target.Position - body.Position;
            float reach = patrol == null ? StrikeRange : 2.7f;
            bool canStrike = delta.XZ.LengthSquared() <= reach * reach
                && MathUtils.Abs(delta.Y) <= 1.25f && Visible(target);
            if (canStrike)
            {
                lastProgress = now;
                StopPath();
                if (delta.XZ.LengthSquared() > .001f)
                    body.Rotation = Quaternion.CreateFromAxisAngle(Vector3.UnitY, MathUtils.Atan2(-delta.X, -delta.Z));
            }
            else if ((body.Position - lastPosition).LengthSquared() > .18f * .18f)
            {
                lastProgress = now;
                lastPosition = body.Position;
            }
            if (windingUp != null && now >= strikeAt)
            {
                ComponentCreature swingTarget = windingUp;
                windingUp = null;
                if (swingTarget == enemy && canStrike)
                {
                    ComponentHealth health = enemy.ComponentHealth;
                    float power = patrol == null ? StrikePower : 16f;
                    health.Injure(power / MathUtils.Max(health.AttackResilience, .001f), guard, false,
                        patrol == null ? "皇家禁卫军" : "城堡巡逻禁卫军");
                    if (!IsEnemy(enemy))
                    {
                        EndPursuit();
                        return;
                    }
                }
            }
            if (canStrike)
            {
                if (now < nextStrike) return;
                windingUp = enemy;
                strikeAt = now + StrikeDelay;
                nextStrike = now + StrikeCooldown;
                model.BeginStrike();
                if (CommonLib.WorkType == WorkType.Server)
                    CommonLib.Net?.QueuePackage(new RoyalGuardStrikePackage { EntityId = Entity.EntityId });
                return;
            }
            if (now - lastProgress >= 5.0)
            {
                unreachable = enemy;
                retryEnemyAt = now + 12.0;
                EndPursuit();
                return;
            }
            Navigate(target.Position, .92f, 1.15f, target, now);
        }

        private void ShootFromPost(double now)
        {
            ComponentBody target = enemy.ComponentBody;
            if (!arrows.CanAim(guard, target))
            {
                EndPursuit();
                body.Rotation = postRotation;
                return;
            }
            Vector3 delta = target.Position - body.Position;
            body.Rotation = Quaternion.CreateFromAxisAngle(Vector3.UnitY, MathUtils.Atan2(-delta.X, -delta.Z));
            if (windingUp != null)
            {
                if (now < strikeAt) return;
                windingUp = null;
                nextStrike = now + 1.05;
                if (!arrows.TryShoot(guard, target)) arrows.Pose(guard, RoyalArcherShotPackage.Cancel);
            }
            else if (now >= nextStrike)
            {
                windingUp = enemy;
                strikeAt = now + SubsystemRoyalArrows.DrawDuration;
                arrows.Pose(guard, RoyalArcherShotPackage.Draw, target);
            }
        }

        private bool Visible(ComponentBody target)
            => !terrain.Raycast(body.Position + new Vector3(0f, 1.2f, 0f), target.BoundingBox.Center(), false, true,
                (value, _) => BlocksManager.Blocks[Terrain.ExtractContents(value)].IsCollidable_(value)).HasValue;

        private void Navigate(Vector3 destination, float speed, float range, ComponentBody target, double now)
        {
            if (now < nextRoute) return;
            bool stuck = path.IsStuck;
            nextRoute = now + (stuck ? 1.25 : .38);
            if (stuck)
                path.Stop();
            if (!path.Destination.HasValue || (path.Destination.Value - destination).LengthSquared() > .55f * .55f)
                path.SetDestination(destination, speed, range, 384, false, false, true, target);
        }

        private void StopPath()
        {
            if (path.Destination.HasValue) path.Stop();
            guard.ComponentLocomotion.WalkOrder = null;
            guard.ComponentLocomotion.TurnOrder = Vector2.Zero;
        }

        private void EndPursuit()
        {
            if (windingUp != null) arrows?.Pose(guard, RoyalArcherShotPackage.Cancel);
            enemy = null;
            windingUp = null;
            nextRoute = 0;
            nextScan = time.GameTime + .30;
            patrolProgressTime = time.GameTime;
            lastPatrolPosition = body.Position;
            StopPath();
            returning = true;
        }
    }
}
