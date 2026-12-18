#pragma warning disable CS1591

using System;
using System.Collections.Generic;
using Engine;
using Game;
using Game.NetWork;
using GameEntitySystem;
using SCIEPort.Features.Architecture;
using TemplatesDatabase;

namespace SCIEPort.Features.Chef
{
    public sealed class SubsystemChef : SubsystemBlockBehavior, IUpdateable
    {
        private static readonly Point3[] Sides =
        {
            new Point3(1, 0, 0), new Point3(0, 0, 1), new Point3(-1, 0, 0), new Point3(0, 0, -1)
        };

        private readonly Dictionary<Point3, Guid> claims = new Dictionary<Point3, Guid>();
        private readonly Queue<Request> requests = new Queue<Request>();
        private readonly HashSet<ComponentPlayer> pending = new HashSet<ComponentPlayer>();
        private readonly Dictionary<ComponentPlayer, double> nextRequest = new Dictionary<ComponentPlayer, double>();
        private readonly DynamicArray<ComponentBody> nearby = new DynamicArray<ComponentBody>();
        private SubsystemCreatureSpawn spawner;
        private SubsystemPickables pickables;
        private SubsystemTime time;
        private SubsystemBodies bodies;
        private SubsystemPlayers players;

        private struct Request
        {
            internal Client Client;
            internal ComponentPlayer Player;
            internal ChefPackage Packet;
        }

        internal static bool Authority => CommonLib.WorkType != WorkType.Client;
        public override int[] HandledBlocks => new[] { ChefContractBlock.Index };
        public UpdateOrder UpdateOrder => UpdateOrder.Default;

        public override void Load(ValuesDictionary values)
        {
            base.Load(values);
            spawner = Project.FindSubsystem<SubsystemCreatureSpawn>(true);
            pickables = Project.FindSubsystem<SubsystemPickables>(true);
            time = Project.FindSubsystem<SubsystemTime>(true);
            bodies = Project.FindSubsystem<SubsystemBodies>(true);
            players = Project.FindSubsystem<SubsystemPlayers>(true);
            ValuesDictionary saved = values.GetValue<ValuesDictionary>("StoveClaims", null);
            if (saved == null) return;
            foreach (var pair in saved)
            {
                if (!(pair.Value is ValuesDictionary row)) continue;
                Guid id = row.GetValue("ResidentId", Guid.Empty);
                Point3 point = row.GetValue("Point", new Point3(0, -1, 0));
                if (id != Guid.Empty && Valid(point) && !claims.ContainsKey(point)) claims.Add(point, id);
            }
        }

        public override void Save(ValuesDictionary values)
        {
            base.Save(values);
            var saved = new ValuesDictionary();
            foreach (var claim in claims)
            {
                var row = new ValuesDictionary();
                row.SetValue("ResidentId", claim.Value);
                row.SetValue("Point", claim.Key);
                saved.SetValue(claim.Value.ToString("N"), row);
            }
            values.SetValue("StoveClaims", saved);
        }

        public override void OnEntityRemoved(Entity entity)
        {
            var player = entity.FindComponent<ComponentPlayer>(false);
            if (player != null) nextRequest.Remove(player);
            ChefControls.Remove(entity);
            base.OnEntityRemoved(entity);
        }

        public override bool OnUse(Ray3 ray, ComponentMiner miner)
        {
            if (Terrain.ExtractContents(miner.ActiveBlockValue) != ChefContractBlock.Index || miner.ComponentPlayer == null)
                return false;
            if (!Authority || miner.ComponentPlayer.ComponentHealth.Health <= 0f) return true;

            Vector3 eye = miner.ComponentCreature.ComponentCreatureModel.EyePosition;
            float deviation = Vector3.DistanceSquared(eye, ray.Position);
            float length = ray.Direction.LengthSquared();
            if (!(deviation <= 64f) || !(length >= .5f && length <= 1.5f)) return true;
            TerrainRaycastResult? hit = miner.Raycast<TerrainRaycastResult>(ray, RaycastMode.Digging);
            if (!hit.HasValue || hit.Value.CellFace.Face != 4) return true;
            Point3 position = hit.Value.CellFace.Point + new Point3(0, 1, 0);
            if (!CanStand(position) || !ClearBodySpace(position) ||
                !Visible(eye, Center(position)) ||
                SubsystemBedrockBlockBehavior.CheckIsInTerritoriy(position.X, position.Z, out Territoriy territory) &&
                !SubsystemBedrockBlockBehavior.AllowPlayerAction(miner.ComponentPlayer, territory))
                return true;

            IInventory inventory = miner.Inventory;
            if (inventory == null || inventory.ActiveSlotIndex < 0 || inventory.GetSlotCount(inventory.ActiveSlotIndex) <= 0)
                return true;
            Vector3 spawn = Ground(position) + new Vector3(0f, .03f, 0f);
            Entity chef = spawner.SpawnCreature("SCIEPortChef", spawn, true);
            if (chef != null) miner.RemoveActiveTool(1);
            return true;
        }

        internal static Point3 Cell(Vector3 p) => new Point3(Terrain.ToCell(p.X), Terrain.ToCell(p.Y), Terrain.ToCell(p.Z));
        internal static Vector3 Center(Point3 p) => new Vector3(p) + new Vector3(.5f);
        private static Vector3 Ground(Point3 p) => new Vector3(p) + new Vector3(.5f, 0f, .5f);
        private static bool Valid(Point3 p) => p.Y > 0 && p.Y < 254 &&
            p.X >= -16777216 && p.X <= 16777216 && p.Z >= -16777216 && p.Z <= 16777216;

        internal bool IsReady(Point3 p) => Valid(p) &&
            SubsystemTerrain.Terrain.GetChunkAtCell(p.X, p.Z)?.State >= TerrainChunkState.InvalidLight;

        private Block BlockAt(Point3 p)
            => BlocksManager.Blocks[SubsystemTerrain.Terrain.GetCellContents(p.X, p.Y, p.Z)];

        internal bool IsStove(Point3 p)
        {
            if (!IsReady(p)) return false;
            Block block = BlockAt(p);
            return block is FurnaceBlock || block is LitFurnaceBlock || block is AzureStoveBlock;
        }

        private bool CanStand(Point3 p)
            => IsReady(p) && IsPassable(p) && IsPassable(p + new Point3(0, 1, 0)) &&
                BlockAt(p - new Point3(0, 1, 0)).IsCollidable;

        private bool IsPassable(Point3 p)
        {
            Block block = BlockAt(p);
            return !block.IsCollidable && !(block is FluidBlock) && !(block is FireBlock);
        }

        private bool ClearBodySpace(Point3 p)
        {
            Vector3 location = Ground(p);
            nearby.Clear();
            bodies.FindBodiesAroundPoint(new Vector2(location.X, location.Z), 1f, nearby);
            var bounds = new BoundingBox(location - new Vector3(.32f, 0f, .32f),
                location + new Vector3(.32f, 1.96f, .32f));
            foreach (ComponentBody body in nearby)
                if (bounds.Intersection(body.BoundingBox)) return false;
            return true;
        }

        private bool Visible(Vector3 start, Vector3 end)
            => !SubsystemTerrain.Raycast(start, end, false, true,
                (value, distance) => BlocksManager.Blocks[Terrain.ExtractContents(value)].IsCollidable).HasValue;

        internal bool TryGetWorkPosition(Point3 stove, Vector3 origin, out Vector3 position)
        {
            position = default;
            if (!IsStove(stove)) return false;
            float best = float.PositiveInfinity;
            foreach (Point3 side in Sides)
            {
                Point3 feet = stove + side;
                if (!TryWorkFooting(feet, stove.Y, out Vector3 candidate) &&
                    !TryWorkFooting(feet + new Point3(0, 1, 0), stove.Y, out candidate)) continue;
                float distance = Vector3.DistanceSquared(origin, candidate);
                if (!Visible(origin + new Vector3(0f, .9f, 0f), candidate + new Vector3(0f, .9f, 0f)))
                    distance += 32f;
                if (distance >= best) continue;
                best = distance;
                position = candidate;
            }
            return !float.IsPositiveInfinity(best);
        }

        private bool TryWorkFooting(Point3 feet, int stoveY, out Vector3 position)
            => TryFooting(feet, out position) && MathUtils.Abs(position.Y - stoveY) <= .65f;

        private bool TryFooting(Point3 feet, out Vector3 position)
        {
            position = default;
            if (!CanStand(feet)) return false;
            Vector3 center = Ground(feet);
            var hit = SubsystemTerrain.Raycast(center + Vector3.UnitY * .04f, center - Vector3.UnitY,
                false, true, (value, _) => BlocksManager.Blocks[Terrain.ExtractContents(value)].IsCollidable_(value));
            if (!hit.HasValue || hit.Value.CellFace.Face != 4 ||
                hit.Value.CellFace.Point != feet - new Point3(0, 1, 0)) return false;
            position = hit.Value.HitPoint(.015f);
            return true;
        }

        internal Point3? FindStove(ComponentChef chef)
        {
            Point3 origin = Cell(chef.Body.Position);
            Point3? nearest = null;
            float best = 64.01f;
            for (int z = -8; z <= 8; z++)
            for (int x = -8; x <= 8; x++)
            for (int y = -8; y <= 8; y++)
            {
                float distance = x * x + y * y + z * z;
                var point = origin + new Point3(x, y, z);
                if (distance >= best || claims.ContainsKey(point) || !TryGetWorkPosition(point, chef.Body.Position, out _))
                    continue;
                best = distance;
                nearest = point;
            }
            return nearest;
        }

        internal bool TryClaim(ComponentChef chef, Point3? old, Point3 point)
        {
            if (!TryGetWorkPosition(point, chef.Body.Position, out _) ||
                claims.TryGetValue(point, out Guid holder) && holder != chef.ResidentId) return false;
            if (old.HasValue && old.Value != point) Release(chef.ResidentId, old.Value);
            claims[point] = chef.ResidentId;
            return true;
        }

        internal void Release(Guid resident, Point3 point)
        {
            if (claims.TryGetValue(point, out Guid holder) && resident == holder) claims.Remove(point);
        }

        private bool Hot(Point3 p)
        {
            int value = SubsystemTerrain.Terrain.GetCellValue(p.X, p.Y, p.Z);
            int contents = Terrain.ExtractContents(value);
            return contents == FireBlock.Index || contents == MagmaBlock.Index ||
                contents == CampfireBlock.Index && Terrain.ExtractData(value) > 0;
        }

        private bool RestFloor(Point3 feet, out Vector3 position)
        {
            Point3 support = feet - new Point3(0, 1, 0);
            return TryFooting(feet, out position) && !IsStove(support) && !Hot(support) && !Hot(feet);
        }

        internal bool TryRestDirection(Vector3 location, Vector3 forward, out Vector3 direction)
        {
            direction = default;
            // A bottom slab shares the body's cell. Start the clearance test above its collision surface.
            Point3 feet = Cell(location + new Vector3(0f, .04f, 0f));
            if (!IsReady(feet)) return false;
            if (BlockAt(feet).IsCollidable) feet += new Point3(0, 1, 0);
            if (!RestFloor(feet, out Vector3 center) || MathUtils.Abs(center.Y - location.Y) > .12f) return false;
            foreach (Point3 side in Sides)
            {
                Point3 adjacent = feet + side;
                if (!IsReady(adjacent) || Hot(adjacent) || Hot(adjacent - new Point3(0, 1, 0))) return false;
            }
            float best = -1f;
            // The lying model extends about one block on either side of its upright body.
            for (int i = 0; i < 2; i++)
            {
                Point3 side = Sides[i];
                var turn = new Vector3(side);
                float alignment = Vector3.Dot(forward, turn);
                if (MathUtils.Abs(alignment) <= best ||
                    !RestFloor(feet + side, out Vector3 front) || MathUtils.Abs(front.Y - center.Y) > .1f ||
                    !RestFloor(feet - side, out Vector3 back) || MathUtils.Abs(back.Y - center.Y) > .1f) continue;
                direction = alignment < 0f ? -turn : turn;
                best = MathUtils.Abs(alignment);
            }
            return best >= 0f;
        }

        internal bool FindRestPosition(Vector3 location, out Vector3 spot)
        {
            spot = default;
            Point3 origin = Cell(location + new Vector3(0f, .04f, 0f));
            for (int radius = 1; radius <= 2; radius++)
            for (int x = -radius; x <= radius; x++)
            for (int z = -radius; z <= radius; z++)
            {
                if (Math.Abs(x) + Math.Abs(z) != radius) continue;
                var offset = new Point3(x, 0, z);
                Point3 feet = origin + offset;
                if (!RestFloor(feet, out Vector3 candidate) &&
                    !RestFloor(feet + new Point3(0, 1, 0), out candidate)) continue;
                if (MathUtils.Abs(candidate.Y - location.Y) > .65f ||
                    !TryRestDirection(candidate, new Vector3(offset), out _) ||
                    !Visible(location + Vector3.UnitY, candidate + Vector3.UnitY)) continue;
                spot = candidate;
                return true;
            }
            return false;
        }

        internal void Drop(int value, Vector3 position) => pickables.AddPickable(value, 1, position, null, null);

        internal void SendPose(ComponentChef chef)
        {
            if (CommonLib.WorkType == WorkType.Server && chef.Entity.EntityId != 0)
                CommonLib.Net?.QueuePackage(new ChefPackage { Action = ChefPackage.Pose, ChefId = chef.Entity.EntityId, State = chef.Pose });
        }

        internal void Enqueue(Client client, ComponentPlayer player, ChefPackage packet)
        {
            lock (requests)
            {
                if (requests.Count >= 64 || !pending.Add(player)) return;
                requests.Enqueue(new Request { Client = client, Player = player, Packet = packet });
            }
        }

        public void Update(float dt)
        {
            if (!Authority) return;
            for (int i = 0; i < 8; i++)
            {
                Request request;
                lock (requests)
                {
                    if (requests.Count == 0) return;
                    request = requests.Dequeue();
                    pending.Remove(request.Player);
                }
                if (!ReferenceEquals(request.Client.PlayerData?.ComponentPlayer, request.Player) ||
                    !request.Player.IsAddedToProject ||
                    nextRequest.TryGetValue(request.Player, out double next) && next > time.GameTime) continue;
                nextRequest[request.Player] = time.GameTime + .4;
                ComponentChef chef = FindNearby(request.Player, request.Packet.ChefId);
                byte result = Execute(request.Player, chef, request.Packet.Action, request.Packet.Point);
                CommonLib.Net?.QueuePackage(new ChefPackage { To = request.Client, Action = ChefPackage.Reply, State = result });
            }
        }

        private ComponentChef FindNearby(ComponentPlayer player, ushort id)
        {
            Vector3 position = player.ComponentBody.Position;
            nearby.Clear();
            bodies.FindBodiesAroundPoint(new Vector2(position.X, position.Z), 16f, nearby);
            foreach (ComponentBody body in nearby)
                if (body.Entity.EntityId == id) return body.Entity.FindComponent<ComponentChef>(false);
            return null;
        }

        internal byte Execute(ComponentPlayer player, ComponentChef chef, byte action, Point3 point)
        {
            if (!Authority || player == null || !player.IsAddedToProject || player.ComponentHealth.Health <= 0f ||
                chef == null || !chef.Alive) return ChefPackage.Unavailable;
            Vector3 eye = player.ComponentCreatureModel.EyePosition;
            Vector3 target = chef.Body.Position + new Vector3(0f, .85f, 0f);
            if (action == ChefPackage.Collect)
            {
                if (Vector3.DistanceSquared(eye, target) > 32f || !Visible(eye, target)) return ChefPackage.Unavailable;
                return chef.Take(player);
            }
            if (action != ChefPackage.Bind || !IsReady(point) || Vector3.DistanceSquared(eye, Center(point)) > 32f ||
                Vector3.DistanceSquared(target, Center(point)) > 225f ||
                SubsystemTerrain.Raycast(eye, Center(point), true, true,
                    (value, distance) => BlocksManager.Blocks[Terrain.ExtractContents(value)].IsCollidable)?.CellFace.Point != point)
                return ChefPackage.Unavailable;
            return chef.AssignStove(point) ? ChefPackage.Bound : ChefPackage.StoveBusy;
        }

        internal void ShowReply(byte status)
        {
            foreach (ComponentPlayer player in players.ComponentPlayers)
            {
                if (!player.PlayerData.IsMainPlayer) continue;
                ChefControls.ShowReply(player, status);
                return;
            }
        }
    }
}
