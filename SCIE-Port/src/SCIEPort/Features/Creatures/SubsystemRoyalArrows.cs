#pragma warning disable CS1591
using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;
using Game;
using Game.NetWork;
using GameEntitySystem;
using SCIEPort.Features.AbyssReaper;
using SCIEPort.Features.Targeting;
using TemplatesDatabase;

namespace SCIEPort.Features.Creatures
{
    public sealed class SubsystemRoyalArrows : Subsystem, IUpdateable, IDrawable
    {
        internal const float Range = 20f;
        internal const double DrawDuration = .62;
        private const int MaxArrows = 48;
        private const float FlightDuration = 1.35f;
        private const float LaunchSpeed = 22f;
        private const float NearRange = 1.25f;
        private static readonly int[] orders = { 10 };
        private static readonly Vector3 gravity = new Vector3(0f, -10f, 0f);
        private static readonly int arrowValue = Terrain.MakeBlockValue(ArrowBlock.Index, 0,
            ArrowBlock.SetArrowType(0, ArrowBlock.ArrowType.IronArrow));
        private readonly List<Flight> flights = new List<Flight>(MaxArrows);
        private readonly Queue<RoyalArcherShotPackage> incoming = new Queue<RoyalArcherShotPackage>();
        private readonly PrimitivesRenderer3D renderer = new PrimitivesRenderer3D();
        private readonly DrawBlockEnvironmentData environment = new DrawBlockEnvironmentData();
        private SubsystemTerrain terrain;
        private SubsystemBodies bodies;
        private SubsystemAudio audio;
        private SubsystemAbyssReaper abyss;

        private struct Flight
        {
            internal ComponentCreature Owner;
            internal Vector3 Position, Velocity;
            internal float Remaining;
        }

        public int[] DrawOrders => orders;
        public UpdateOrder UpdateOrder => UpdateOrder.Default;

        public override void Load(ValuesDictionary values)
        {
            base.Load(values);
            terrain = Project.FindSubsystem<SubsystemTerrain>(true);
            bodies = Project.FindSubsystem<SubsystemBodies>(true);
            audio = Project.FindSubsystem<SubsystemAudio>(true);
            abyss = Project.FindSubsystem<SubsystemAbyssReaper>(false);
            environment.SubsystemTerrain = terrain;
        }

        private static Vector3 Eye(ComponentCreature archer) => archer.ComponentBody.Position + new Vector3(0f, 1.64f, 0f);

        private static bool Solid(int value) => BlocksManager.Blocks[Terrain.ExtractContents(value)].IsCollidable_(value);

        internal bool CanAim(ComponentCreature archer, ComponentBody target)
        {
            Vector3 origin = Eye(archer), aim = target.BoundingBox.Center();
            Vector3 delta = aim - origin;
            float distance = delta.LengthSquared();
            if (delta.XZ.LengthSquared() < NearRange * NearRange || distance > Range * Range) return false;
            if (terrain.Raycast(origin, aim, false, true, (value, _) => Solid(value)).HasValue) return false;
            var body = bodies.Raycast(origin, aim, .11f, (bodyHit, _) => bodyHit != archer.ComponentBody);
            return !body.HasValue || body.Value.ComponentBody == target;
        }

        internal bool TryShoot(ComponentCreature archer, ComponentBody target)
        {
            if (CommonLib.WorkType == WorkType.Client || flights.Count >= MaxArrows || !CanAim(archer, target) ||
                !CanDamage(archer, target)) return false;
            Vector3 origin = Eye(archer), aim = target.BoundingBox.Center();
            Vector3 start = origin + .57f * Vector3.Normalize(aim - origin);
            // Check the short exit segment separately, including any entity that stepped in front of the bow.
            if (terrain.Raycast(origin, start, false, true, (value, _) => Solid(value)).HasValue ||
                bodies.Raycast(origin, start, .10f, (hit, _) => hit != archer.ComponentBody).HasValue) return false;
            Vector3 velocity = LaunchVelocity(start, aim, target.Velocity);
            if (!ValidFlight(start, velocity)) return false;
            Add(archer, start, velocity);
            ApplyPose(archer, RoyalArcherShotPackage.Release, 0);
            Send(archer, RoyalArcherShotPackage.Release, start, velocity, 0);
            return true;
        }

        internal static Vector3 LaunchVelocity(Vector3 start, Vector3 aim, Vector3 movement)
        {
            float time = MathUtils.Clamp((aim - start).Length() / LaunchSpeed, .08f, .94f);
            Vector2 lead = movement.XZ;
            float speed = lead.Length();
            if (speed > 5f) lead *= 5f / speed;
            return (aim - start) / time + new Vector3(lead.X, 0f, lead.Y) - gravity * (.5f * time);
        }

        internal void Pose(ComponentCreature archer, byte action, ComponentBody target = null)
        {
            float pitch = 0;
            if (target != null)
            {
                Vector3 delta = target.BoundingBox.Center() - Eye(archer);
                pitch = MathUtils.Clamp(MathUtils.Atan2(delta.Y, delta.XZ.Length()), -.95f, .95f);
            }
            ApplyPose(archer, action, pitch);
            Send(archer, action, Vector3.Zero, Vector3.Zero, pitch);
        }

        private static void ApplyPose(ComponentCreature archer, byte action, float pitch)
            => archer?.Entity.FindComponent<ComponentRoyalGuardModel>(false)?.SetArcheryPose(action, pitch);

        private static void Send(ComponentCreature archer, byte action, Vector3 position, Vector3 velocity, float pitch)
        {
            if (CommonLib.WorkType == WorkType.Server && archer.Entity.EntityId != 0)
                CommonLib.Net?.QueuePackage(new RoyalArcherShotPackage
                {
                    ArcherId = archer.Entity.EntityId, Action = action, Position = position, Velocity = velocity, Pitch = pitch
                });
        }

        internal void Receive(RoyalArcherShotPackage packet)
        {
            lock (incoming)
                if (incoming.Count < MaxArrows * 3) incoming.Enqueue(packet);
        }

        private void ConsumeMessages()
        {
            if (!(Project is ProjectNet net)) return;
            lock (incoming)
            {
                while (incoming.Count > 0)
                {
                    RoyalArcherShotPackage packet = incoming.Dequeue();
                    ComponentCreature archer = null;
                    net.FindEntityById(packet.ArcherId, e => archer = e.FindComponent<ComponentCreature>(false));
                    if (packet.Action == RoyalArcherShotPackage.Draw && !(MathUtils.Abs(packet.Pitch) <= .96f)) continue;
                    ApplyPose(archer, packet.Action, packet.Pitch);
                    if (packet.Action == RoyalArcherShotPackage.Release && flights.Count < MaxArrows &&
                        ValidFlight(packet.Position, packet.Velocity))
                        Add(archer, packet.Position, packet.Velocity);
                }
            }
        }

        private void Add(ComponentCreature archer, Vector3 position, Vector3 velocity)
        {
            flights.Add(new Flight { Owner = archer, Position = position, Velocity = velocity, Remaining = FlightDuration });
            audio?.PlaySound("Audio/Bow", .8f, 0f, position, 5f, true);
        }

        private static bool ValidFlight(Vector3 position, Vector3 velocity)
        {
            float speedSquared = velocity.LengthSquared();
            return MathUtils.Abs(position.X) < 8000030 && MathUtils.Abs(position.Z) < 8000030 &&
                position.Y >= 0 && position.Y <= 256 && speedSquared >= 9 && speedSquared <= 45f * 45f &&
                velocity.XZ.LengthSquared() >= 4f;
        }

        public void Update(float dt)
        {
            if (CommonLib.WorkType == WorkType.Client) ConsumeMessages();
            if (dt <= 0) return;
            float step = MathUtils.Min(dt, .1f);
            for (int i = flights.Count - 1; i >= 0; i--)
            {
                Flight flight = flights[i];
                if (Step(ref flight, step)) flights[i] = flight;
                else flights.RemoveAt(i);
            }
        }

        private bool Step(ref Flight flight, float dt)
        {
            if (flight.Remaining <= 0) return false;
            Vector3 start = flight.Position;
            Vector3 finish = start + flight.Velocity * dt + gravity * (.5f * dt * dt);
            if (!LargeWildlifeHabitat.Ready(terrain.Terrain, Terrain.ToCell(start.X), Terrain.ToCell(start.Z)) ||
                !LargeWildlifeHabitat.Ready(terrain.Terrain, Terrain.ToCell(finish.X), Terrain.ToCell(finish.Z))) return false;
            var wall = terrain.Raycast(start, finish, false, true, (value, _) => Solid(value));
            ComponentBody owner = flight.Owner?.ComponentBody;
            var body = bodies.Raycast(start, finish, .11f, (hit, _) => hit != owner);
            if (wall.HasValue || body.HasValue)
            {
                if (CommonLib.WorkType != WorkType.Client && body.HasValue &&
                    (!wall.HasValue || body.Value.Distance < wall.Value.Distance))
                {
                    ComponentBody hit = body.Value.ComponentBody;
                    if (CanDamage(flight.Owner, hit))
                    {
                        ComponentHealth health = hit.Entity.FindComponent<ComponentHealth>(true);
                        float power = BlocksManager.Blocks[ArrowBlock.Index].GetProjectilePower(arrowValue);
                        health.Injure(power / MathUtils.Max(health.AttackResilience, .001f), flight.Owner, false, "皇家弓箭手");
                    }
                }
                return false;
            }
            flight.Position = finish;
            flight.Velocity += gravity * dt;
            flight.Remaining -= dt;
            return finish.Y >= 0 && finish.Y <= 256;
        }

        private bool CanDamage(ComponentCreature archer, ComponentBody target)
        {
            ComponentCreature victim = target?.Entity.FindComponent<ComponentCreature>(false);
            return archer?.IsAddedToProject == true && victim?.IsAddedToProject == true &&
                CreatureTargetRules.IsHostile((int)victim.Category, victim is ComponentPlayer, victim == archer,
                    victim.ComponentHealth.Health <= 0f, false) &&
                !VoidSpaceDamage.IsPlayerCarrier(target) && abyss?.Death?.IsFriendly(victim) != true;
        }

        public void Draw(Camera camera, int drawOrder)
        {
            if (flights.Count == 0) return;
            Block block = BlocksManager.Blocks[ArrowBlock.Index];
            foreach (Flight flight in flights)
            {
                Vector3 position = flight.Position;
                if (Vector3.DistanceSquared(camera.ViewPosition, position) > 64f * 64f ||
                    !camera.ViewFrustum.Intersection(new BoundingSphere(position, .35f))) continue;
                int y = Terrain.ToCell(position.Y);
                if (y < 0 || y > 255) continue;
                environment.Light = terrain.Terrain.GetCellLightFast(Terrain.ToCell(position.X), y, Terrain.ToCell(position.Z));
                environment.InWorldMatrix.Translation = position;
                SubsystemProjectiles.CalculateVelocityAlignMatrix(block, position, flight.Velocity, out Matrix matrix);
                block.DrawBlock(renderer, arrowValue, Color.White, .30f, ref matrix, environment);
            }
            renderer.Flush(camera.ViewProjectionMatrix);
        }

        public override void Dispose()
        {
            flights.Clear();
            lock (incoming) incoming.Clear();
            base.Dispose();
        }
    }
}
