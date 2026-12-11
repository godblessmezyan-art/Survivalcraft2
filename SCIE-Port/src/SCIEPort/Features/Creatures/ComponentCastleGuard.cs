#pragma warning disable CS1591
using System;
using Engine;
using Game;
using Game.NetWork;
using GameEntitySystem;
using TemplatesDatabase;

namespace SCIEPort.Features.Creatures
{
    internal sealed class CastleGuardRoute
    {
        internal const int MaxStops = 12;
        private const int MaxCoordinate = 8000000;
        private readonly Point3 min, max;
        internal readonly Point3 FirstCorner, SecondCorner;
        internal readonly Point3[] Stops;

        private CastleGuardRoute(Point3 first, Point3 second, Point3[] stops)
        {
            FirstCorner = first;
            SecondCorner = second;
            min = new Point3(Math.Min(first.X, second.X), Math.Min(first.Y, second.Y), Math.Min(first.Z, second.Z));
            max = new Point3(Math.Max(first.X, second.X), Math.Max(first.Y, second.Y), Math.Max(first.Z, second.Z));
            Stops = (Point3[])stops.Clone();
        }

        internal static bool IsGroundCell(Point3 point)
            => point.X >= -MaxCoordinate && point.X <= MaxCoordinate &&
               point.Z >= -MaxCoordinate && point.Z <= MaxCoordinate && point.Y >= 0 && point.Y <= 252;

        internal static CastleGuardRoute Create(Point3 first, Point3 second, Point3[] stops)
        {
            if (!IsGroundCell(first) || !IsGroundCell(second) || stops == null || stops.Length < 2 || stops.Length > MaxStops)
                return null;
            var route = new CastleGuardRoute(first, second, stops);
            int width = route.max.X - route.min.X, depth = route.max.Z - route.min.Z;
            if (width < 1 || depth < 1 || width >= 128 || depth >= 128 || route.max.Y - route.min.Y >= 64)
                return null;
            for (int i = 0; i < stops.Length; i++)
            {
                Point3 stop = stops[i];
                if (!IsGroundCell(stop) || !route.Contains(new Vector3(stop.X + .5f, stop.Y + 1f, stop.Z + .5f)))
                    return null;
                for (int j = 0; j < i; j++)
                    if (stops[j] == stop) return null;
            }
            return route;
        }

        internal bool Contains(Vector3 feet)
            => feet.X >= min.X && feet.X < max.X + 1f && feet.Z >= min.Z && feet.Z < max.Z + 1f &&
               feet.Y >= min.Y && feet.Y < max.Y + 4f;
    }

    public sealed class ComponentCastleGuard : Component
    {
        private ComponentRoyalGuardDuty duty;
        private ComponentCreature creature;
        internal Guid Creator { get; private set; }
        internal CastleGuardRoute Route { get; private set; }
        internal int NextStop { get; private set; }
        internal Vector3 Position => creature.ComponentBody.Position;
        internal bool Alive => IsAddedToProject && creature.ComponentHealth.Health > 0;

        public override void Load(ValuesDictionary values, IdToEntityMap map)
        {
            base.Load(values, map);
            duty = Entity.FindComponent<ComponentRoyalGuardDuty>(true);
            creature = Entity.FindComponent<ComponentCreature>(true);
            Creator = values.GetValue("Creator", Guid.Empty);
            var saved = values.GetValue<ValuesDictionary>("Patrol", null);
            if (saved == null) return;
            int count = saved.GetValue("Count", 0);
            if (count < 2 || count > CastleGuardRoute.MaxStops) return;
            var invalid = new Point3(0, -1, 0);
            var stops = new Point3[count];
            for (int i = 0; i < count; i++)
                stops[i] = saved.GetValue("Stop" + i, invalid);
            Route = CastleGuardRoute.Create(saved.GetValue("First", invalid), saved.GetValue("Second", invalid), stops);
            if (Route != null) NextStop = MathUtils.Clamp(saved.GetValue("Next", 0), 0, count - 1);
        }

        public override void Save(ValuesDictionary values, EntityToIdMap map)
        {
            base.Save(values, map);
            values.SetValue("Creator", Creator);
            CastleGuardRoute route = Route;
            if (route == null) return;
            var saved = new ValuesDictionary();
            saved.SetValue("First", route.FirstCorner);
            saved.SetValue("Second", route.SecondCorner);
            saved.SetValue("Count", route.Stops.Length);
            saved.SetValue("Next", NextStop);
            for (int i = 0; i < route.Stops.Length; i++)
                saved.SetValue("Stop" + i, route.Stops[i]);
            values.SetValue("Patrol", saved);
        }

        internal void AssignCreator(Guid creator) => Creator = creator;

        internal bool CanConfigure(ComponentPlayer player)
            => Creator != Guid.Empty && player.PlayerGuid == Creator ||
               CommonLib.WorkType != WorkType.Client && player.PlayerData.IsMainPlayer;

        internal void ReplaceRoute(CastleGuardRoute route)
        {
            Route = route;
            NextStop = 0;
            duty.ResetPatrol();
        }

        internal void AdvanceStop() => NextStop = (NextStop + 1) % Route.Stops.Length;
    }
}
