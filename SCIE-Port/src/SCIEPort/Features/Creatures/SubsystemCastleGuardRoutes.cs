#pragma warning disable CS1591
using System;
using System.Collections.Generic;
using Engine;
using Game;
using Game.NetWork;
using GameEntitySystem;
using TemplatesDatabase;

namespace SCIEPort.Features.Creatures
{
    public sealed class SubsystemCastleGuardRoutes : Subsystem, IUpdateable
    {
        private readonly Dictionary<Entity, CastleGuardControls> controls = new Dictionary<Entity, CastleGuardControls>();
        private readonly Dictionary<Client, CastleGuardRoutePackage> requests = new Dictionary<Client, CastleGuardRoutePackage>();
        private readonly Queue<Client> waiting = new Queue<Client>();
        private readonly Queue<CastleGuardRoutePackage> replies = new Queue<CastleGuardRoutePackage>();
        private SubsystemTerrain terrain;
        public UpdateOrder UpdateOrder => UpdateOrder.Default;

        public override void Load(ValuesDictionary values)
        {
            base.Load(values);
            terrain = Project.FindSubsystem<SubsystemTerrain>(true);
        }

        internal void Enqueue(Client client, CastleGuardRoutePackage packet)
        {
            lock (waiting)
            {
                if (waiting.Count >= 32 || requests.ContainsKey(client)) return;
                requests.Add(client, packet);
                waiting.Enqueue(client);
            }
        }

        internal void EnqueueReply(CastleGuardRoutePackage packet)
        {
            lock (replies)
            {
                if (replies.Count < 16) replies.Enqueue(packet);
            }
        }

        public void Update(float dt)
        {
            if (CommonLib.WorkType == WorkType.Client)
            {
                lock (replies)
                    while (replies.Count > 0)
                    {
                        CastleGuardRoutePackage packet = replies.Dequeue();
                        foreach (CastleGuardControls hud in controls.Values)
                            hud.Receive(packet);
                    }
                return;
            }
            for (int i = 0; i < 4; i++)
            {
                Client client;
                CastleGuardRoutePackage packet;
                lock (waiting)
                {
                    if (waiting.Count == 0) return;
                    client = waiting.Dequeue();
                    packet = requests[client];
                    requests.Remove(client);
                }
                var player = client.PlayerData?.ComponentPlayer;
                if (!(Project is ProjectNet project) || player == null || !player.IsAddedToProject ||
                    client.State < ClientState.ProjectLoaded) continue;
                ComponentCastleGuard guard = null;
                project.FindEntityById(packet.GuardId, entity => guard = entity.FindComponent<ComponentCastleGuard>(false));
                byte result = SaveRoute(player, guard, packet);
                CommonLib.Net?.QueuePackage(new CastleGuardRoutePackage
                    { To = client, GuardId = packet.GuardId, Request = packet.Request, Action = result });
            }
        }

        internal byte SaveRoute(ComponentPlayer player, ComponentCastleGuard guard, CastleGuardRoutePackage packet)
        {
            if (CommonLib.WorkType == WorkType.Client || player == null || guard == null || !guard.Alive ||
                !player.IsAddedToProject || player.ComponentHealth.Health <= 0 || guard.Project != player.Project ||
                !guard.CanConfigure(player) || Vector3.DistanceSquared(player.ComponentBody.Position, guard.Position) > 192f * 192f)
                return CastleGuardRoutePackage.Denied;
            CastleGuardRoute route = CastleGuardRoute.Create(packet.First, packet.Second, packet.Stops);
            if (route == null || !NearGuard(guard, route.FirstCorner) || !NearGuard(guard, route.SecondCorner) ||
                !AllowedPoint(player, route.FirstCorner) || !AllowedPoint(player, route.SecondCorner))
                return CastleGuardRoutePackage.Invalid;
            foreach (Point3 stop in route.Stops)
                if (!AllowedPoint(player, stop)) return CastleGuardRoutePackage.Invalid;
            guard.ReplaceRoute(route);
            return CastleGuardRoutePackage.Saved;
        }

        private static bool NearGuard(ComponentCastleGuard guard, Point3 point)
            => Vector3.DistanceSquared(guard.Position, new Vector3(point.X + .5f, point.Y + 1f, point.Z + .5f)) <= 160f * 160f;

        private bool AllowedPoint(ComponentPlayer player, Point3 point)
            => TryFooting(terrain, point, out _) &&
               (!SubsystemBedrockBlockBehavior.CheckIsInTerritoriy(point.X, point.Z, out Territoriy territory) ||
                SubsystemBedrockBlockBehavior.AllowPlayerAction(player, territory));

        internal static bool TryFooting(SubsystemTerrain terrain, Point3 point, out Vector3 feet)
        {
            feet = Vector3.Zero;
            if (!CastleGuardRoute.IsGroundCell(point) || !LargeWildlifeHabitat.Ready(terrain.Terrain, point.X, point.Z))
                return false;
            for (int dy = 1; dy <= 3; dy++)
            {
                int value = terrain.Terrain.GetCellValue(point.X, point.Y + dy, point.Z);
                if (IsSolid(value) || BlocksManager.Blocks[Terrain.ExtractContents(value)] is FluidBlock) return false;
            }
            var floor = new Vector3(point.X + .5f, point.Y, point.Z + .5f);
            TerrainRaycastResult? hit = terrain.Raycast(floor + Vector3.UnitY * 1.05f, floor, false, true,
                (value, _) => IsSolid(value));
            if (!hit.HasValue || hit.Value.CellFace.Point != point) return false;
            feet = hit.Value.HitPoint(.015f);
            return true;
        }

        private static bool IsSolid(int value) => BlocksManager.Blocks[Terrain.ExtractContents(value)].IsCollidable_(value);

        internal void TickGui(ComponentGui gui)
        {
            ComponentPlayer player = gui.m_componentPlayer;
            if (player == null || CommonLib.WorkType != WorkType.Local && !player.PlayerData.IsMainPlayer) return;
            if (!controls.TryGetValue(player.Entity, out CastleGuardControls hud))
                controls.Add(player.Entity, hud = new CastleGuardControls(this, player, gui));
            hud.Tick();
        }

        internal void HandleInput(ComponentInput input, ComponentPlayer player)
        {
            if (controls.TryGetValue(player.Entity, out CastleGuardControls hud)) hud.HandleInput(input);
        }

        public override void OnEntityRemoved(Entity entity)
        {
            if (controls.TryGetValue(entity, out CastleGuardControls hud))
            {
                hud.Remove();
                controls.Remove(entity);
            }
        }

        public override void Dispose()
        {
            foreach (CastleGuardControls hud in controls.Values) hud.Remove();
            controls.Clear();
            lock (waiting) { waiting.Clear(); requests.Clear(); }
            lock (replies) replies.Clear();
            base.Dispose();
        }
    }
}
