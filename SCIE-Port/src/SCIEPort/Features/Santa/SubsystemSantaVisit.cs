#pragma warning disable CS1591
using System;
using System.Collections.Generic;
using Engine;
using Game;
using Game.NetWork;
using GameEntitySystem;
using SCIEPort.Features.Scenery;
using TemplatesDatabase;

namespace SCIEPort.Features.Santa
{
    public sealed partial class SubsystemSantaVisit : SubsystemBlockBehavior, IUpdateable, IDrawable
    {
        internal const string GuestTemplate = "SCIEPortWinterSanta", SleighTemplate = "SCIEPortWinterSleigh";
        private const float GiftReach = 6.5f;
        private readonly System.Random random = new System.Random();
        private readonly Queue<(Client Client, ComponentPlayer Player, SantaVisitPackage Request)> requests =
            new Queue<(Client, ComponentPlayer, SantaVisitPackage)>();
        private readonly HashSet<ComponentPlayer> queued = new HashSet<ComponentPlayer>();
        private readonly DynamicArray<ComponentBody> nearby = new DynamicArray<ComponentBody>();
        private SubsystemTerrain terrain;
        private SubsystemBodies bodies;
        private SubsystemGameInfo info;
        private SubsystemSeasons seasons;
        private SubsystemPlayers players;
        private ComponentSantaGuest guest;
        private double nextVisit, nextSearch;

        internal static bool IsAuthority => CommonLib.WorkType != WorkType.Client;
        internal ComponentWinterSleigh Cargo { get; private set; }
        public override int[] HandledBlocks => new[] { SantaEggBlock.Index, ChristmasPresentBlock.Index, ChristmasStockingBlock.Index };
        // The seat manager captures driver input at -5, before the native player at 0.
        public UpdateOrder UpdateOrder => (UpdateOrder)(-4);

        public override void Load(ValuesDictionary values)
        {
            base.Load(values);
            terrain = Project.FindSubsystem<SubsystemTerrain>(true);
            bodies = Project.FindSubsystem<SubsystemBodies>(true);
            info = Project.FindSubsystem<SubsystemGameInfo>(true);
            seasons = Project.FindSubsystem<SubsystemSeasons>(true);
            players = Project.FindSubsystem<SubsystemPlayers>(true);
            nextVisit = values.GetValue("NextVisit", 0d);
        }

        public override void Save(ValuesDictionary values)
        {
            base.Save(values);
            values.SetValue("NextVisit", nextVisit);
        }

        public override void Dispose()
        {
            ClearChristmas();
            SantaSuitRenderer.Reset();
            base.Dispose();
        }

        public override void OnEntityAdded(Entity entity)
        {
            base.OnEntityAdded(entity);
            var cart = entity.FindComponent<ComponentWinterSleigh>(false);
            if (cart != null) Cargo = cart;
            var visitor = entity.FindComponent<ComponentSantaGuest>(false);
            if (visitor != null) guest = visitor;
        }

        public override void OnEntityRemoved(Entity entity)
        {
            ComponentPlayer player = entity.FindComponent<ComponentPlayer>(false);
            if (player != null) sleepers.Remove(player);
            SantaCargoWidget.Remove(entity);
            if (Cargo?.Entity == entity) Cargo = null;
            if (guest?.Entity == entity) guest = null;
            base.OnEntityRemoved(entity);
        }

        public override bool OnUse(Ray3 ray, ComponentMiner miner)
        {
            if (Terrain.ExtractContents(miner.ActiveBlockValue) != SantaEggBlock.Index) return false;
            ComponentPlayer player = miner.ComponentPlayer;
            if (!IsAuthority || player == null || player.ComponentHealth.Health <= 0f ||
                info.WorldSettings.GameMode != GameMode.Creative) return true;
            if (Cargo != null)
            {
                player.ComponentGui?.DisplaySmallMessage("已有雪橇", Color.White, false, false);
                return true;
            }
            TerrainRaycastResult? hit = miner.Raycast<TerrainRaycastResult>(ray, RaycastMode.Digging);
            if (!hit.HasValue || hit.Value.CellFace.Face != 4 ||
                !TryLanding(hit.Value.CellFace.Point, out Vector3 landing))
            {
                player.ComponentGui?.DisplaySmallMessage("雪橇需要平坦空地", Color.White, false, false);
                return true;
            }
            StartVisit(landing, ray.Direction.Z >= 0f ? Vector3.UnitZ : -Vector3.UnitZ, false);
            return true;
        }

        public void Update(float dt)
        {
            UpdateRibbons(dt);
            if (Cargo != null) UpdatePlayerControls(Cargo, dt);
            if (!IsAuthority) return;
            UpdateStockings();
            double now = info.TotalElapsedGameTime;
            if (Cargo == null)
            {
                if (guest != null && guest.IsAddedToProject) Project.RemoveEntity(guest.Entity, true);
                Search(now);
            }
            else AdvanceVisit(Cargo, now);
            for (int i = 0; i < 12; i++)
            {
                (Client Client, ComponentPlayer Player, SantaVisitPackage Request) entry;
                lock (requests)
                {
                    if (requests.Count == 0) break;
                    entry = requests.Dequeue();
                    queued.Remove(entry.Player);
                }
                if (ReferenceEquals(entry.Client.PlayerData?.ComponentPlayer, entry.Player) &&
                    Cargo?.Entity.EntityId == entry.Request.EntityId)
                    Collect(entry.Player, Cargo, entry.Request.Slot, entry.Request.ExpectedValue, entry.Client);
            }
        }

        private void UpdatePlayerControls(ComponentWinterSleigh cart, float dt)
        {
            bool settled = cart.Stage == ComponentWinterSleigh.Parked && IsSettled(cart);
            cart.SetPhysics(settled);
            foreach (ComponentPlayer player in players.ComponentPlayers)
            {
                if (player.ComponentInput == null || !IsLocalPlayer(player))
                    continue;
                SantaCargoWidget.HandleInput(player.ComponentInput, cart, settled);
                if (!cart.CanDrive(player)) continue;
                bool acceptInput = player.ComponentGui?.ModalPanelWidget == null && player.ComponentInput.AllowHandleInput;
                int lift = acceptInput ? SantaCargoWidget.LiftOrder(player) : 0;
                if (acceptInput && lift == 0 && cart.Seats.DriverJump) lift = 1;
                cart.Drive(acceptInput ? cart.Seats.DriverMove : Vector3.Zero, lift, true, settled, dt, this);
            }
            if (!cart.IsParked || settled || cart.HasDriver) return;
            // The first attached player owns native parent-body integration. With only a
            // passenger aboard that peer runs the automatic descent, with no pilot input.
            var firstRider = cart.Body.ChildBodies.Count > 0 ? cart.Body.ChildBodies[0].Player : null;
            if (firstRider != null ? IsLocalPlayer(firstRider) : IsAuthority)
                cart.Drive(Vector3.Zero, 0, false, false, dt, this);
        }

        private static bool IsLocalPlayer(ComponentPlayer player)
            => CommonLib.WorkType == WorkType.Local || player.PlayerData.IsMainPlayer;

        private void Search(double now)
        {
            if (now < nextVisit || now < nextSearch) return;
            nextSearch = now + 20d;
            bool winter = seasons.Season == Season.Winter;
            if (random.NextDouble() >= (winter ? .15 : .02) || players.ComponentPlayers.Count == 0) return;
            ComponentPlayer player = players.ComponentPlayers[random.Next(players.ComponentPlayers.Count)];
            if (player.ComponentHealth.Health <= 0f || player.ComponentBody.ImmersionFactor > .5f) return;
            Vector3 center = player.ComponentBody.Position;
            if (IslandHabitat.Near(terrain, center, out ScenerySite island))
            {
                int x = island.X + SceneryRules.RunwayX;
                for (int offset = 0; offset <= 12; offset += 6)
                {
                    int z = island.Z + offset - 6;
                    if ((new Vector2(x+.5f,z+.5f) - center.XZ).LengthSquared() >= 36 &&
                        TryVisitAt(x,z,island.DisplayY - 2)) return;
                }
            }
            for (int i = 0; i < 12; i++)
            {
                float angle = (float)(random.NextDouble() * 2d * Math.PI);
                float radius = random.Next(16, 38);
                int x = Terrain.ToCell(center.X + radius * MathUtils.Cos(angle));
                int z = Terrain.ToCell(center.Z + radius * MathUtils.Sin(angle));
                if (TryVisitAt(x, z, 0)) return;
            }
        }

        private bool TryVisitAt(int x, int z, int islandDeck)
        {
            if (!TryVisitLanding(x,z,islandDeck,out Vector3 landing)) return false;
            Vector3 forward = random.Next(2) == 0 ? Vector3.UnitZ : -Vector3.UnitZ;
            if (!FlightClear(landing, forward)) return false;
            StartVisit(landing, forward, true);
            return true;
        }

        private bool TryVisitLanding(int x, int z, int islandDeck, out Vector3 landing)
        {
            landing = default;
            if (Cargo != null || !Loaded(x, z)) return false;
            Terrain map = terrain.Terrain;
            int top = map.GetTopHeight(x, z);
            if (top <= 4 || top >= 239) return false;
            if (islandDeck != 0)
            {
                if (top != islandDeck || map.GetCellContents(x,top,z) != CloudTurfBlock.Index) return false;
            }
            else if (map.GetCellContents(x,top,z) != SnowBlock.Index ||
                seasons.Season != Season.Winter && map.GetTemperature(x,z) > 4) return false;
            var upper = new Vector3(x + .5f, top + 1.05f, z + .5f);
            var hit = terrain.Raycast(upper, upper - Vector3.UnitY * 2f, false, true, (v, _) => IsSolid(v));
            if (!hit.HasValue) return false;
            landing = hit.Value.HitPoint(.045f);
            return LandingClear(landing, true);
        }

        private bool TryLanding(Point3 ground, out Vector3 landing)
        {
            landing = default;
            if (ground.Y < 1 || ground.Y > 250 || !Loaded(ground.X, ground.Z)) return false;
            Vector3 center = new Vector3(ground) + new Vector3(.5f, 0f, .5f);
            var hit = terrain.Raycast(center + Vector3.UnitY * 1.05f, center, false, true, (v, _) => IsSolid(v));
            if (!hit.HasValue || hit.Value.CellFace.Point != ground || hit.Value.CellFace.Face != 4) return false;
            landing = hit.Value.HitPoint(.045f);
            return LandingClear(landing, false);
        }

        private void StartVisit(Vector3 landing, Vector3 forward, bool flyIn)
        {
            Entity sleighEntity = DatabaseManager.CreateEntity(Project, SleighTemplate, true);
            Entity santaEntity = DatabaseManager.CreateEntity(Project, GuestTemplate, true);
            var cart = sleighEntity.FindComponent<ComponentWinterSleigh>(true);
            var santa = santaEntity.FindComponent<ComponentSantaGuest>(true);
            cart.Landing = landing;
            cart.Forward = forward;
            cart.Stage = flyIn ? ComponentWinterSleigh.Approaching : ComponentWinterSleigh.Parked;
            cart.StageStarted = info.TotalElapsedGameTime;
            cart.Body.Position = flyIn ? cart.PositionAt(0f, false) : landing;
            cart.Body.Rotation = Quaternion.CreateFromAxisAngle(Vector3.UnitY, forward.Z > 0f ? MathUtils.PI : 0f);
            santa.Body.Position = flyIn
                ? cart.Body.Position + Vector3.Transform(cart.Mount.MountOffset, cart.Body.Rotation)
                : cart.CampSpot;
            santa.Body.Rotation = cart.Body.Rotation;
            cart.Inventory.Seed(random);
            santa.Equip(random.Next(2) == 0);
            Project.AddEntity(sleighEntity);
            Project.AddEntity(santaEntity);
            if (flyIn) Mount(santa.Rider, cart.Mount);
            cart.Present(SantaVisitPackage.Arrive);
            SendPresentation(sleighEntity, SantaVisitPackage.Arrive);
            if (!flyIn) Park(cart, cart.StageStarted);
        }

        private void AdvanceVisit(ComponentWinterSleigh cart, double now)
        {
            float elapsed = (float)(now - cart.StageStarted);
            if (cart.Stage == ComponentWinterSleigh.Approaching || cart.Stage == ComponentWinterSleigh.Departing)
            {
                bool leaving = cart.Stage == ComponentWinterSleigh.Departing;
                if (HasPlayerPassenger(cart))
                {
                    // A native mount request can arrive during the same update as liftoff.
                    // Finish dismounting that passenger at the landing point.
                    cart.Body.Position = cart.Landing;
                    cart.Body.Velocity = Vector3.Zero;
                    if (!leaving)
                    {
                        Park(cart, now);
                        return;
                    }
                    cart.Stage = ComponentWinterSleigh.Boarding;
                    cart.StageStarted = now;
                    DismountPassengers(cart);
                    return;
                }
                float fraction = MathUtils.Saturate(elapsed / ComponentWinterSleigh.FlightSeconds);
                Vector3 next = cart.PositionAt(fraction, leaving);
                if (!ClearBody(next) || fraction >= 1f && leaving)
                {
                    EndVisit(cart, now);
                    return;
                }
                cart.Body.Velocity = Vector3.Zero;
                cart.Body.Position = next;
                if (guest?.Alive == true && guest.Rider.Mount == null &&
                    Vector3.DistanceSquared(guest.Body.Position, next) <= 7f)
                    Mount(guest.Rider, cart.Mount);
                if (fraction < 1f) return;
                Park(cart, now);
                return;
            }

            if (cart.Stage == ComponentWinterSleigh.Parked)
            {
                if (guest?.Rider.Mount == cart.Mount) Dismount(guest.Rider);
                if (elapsed < ComponentWinterSleigh.VisitSeconds) return;
                if (!IsSettled(cart))
                {
                    if (!cart.Recall)
                    {
                        cart.Present(SantaVisitPackage.Recall);
                        SendPresentation(cart.Entity, SantaVisitPackage.Recall);
                    }
                    return;
                }
                cart.Landing = cart.Body.Position;
                cart.Body.Velocity = Vector3.Zero;
                cart.Stage = ComponentWinterSleigh.Boarding;
                cart.StageStarted = now;
                cart.Present(SantaVisitPackage.Depart);
                SendPresentation(cart.Entity, SantaVisitPackage.Depart);
                return;
            }
            if (DismountPassengers(cart)) return;
            if (elapsed < 1.1f) return;
            if (guest?.Alive == true && guest.Rider.Mount != cart.Mount)
            {
                if (Vector3.DistanceSquared(guest.Body.Position, cart.CampSpot) <= 4.5f &&
                    ClearSight(guest.Body.Position + Vector3.UnitY, cart.Landing + Vector3.UnitY))
                {
                    guest.Stop();
                    Mount(guest.Rider, cart.Mount);
                    return;
                }
                if (elapsed < 12f)
                {
                    guest.ReturnToSleigh(cart.CampSpot);
                    return;
                }
                Project.RemoveEntity(guest.Entity, true);
            }
            cart.Landing = cart.Body.Position + Vector3.UnitY * .045f;
            cart.Forward = cart.Body.Matrix.Forward.Z >= 0f ? Vector3.UnitZ : -Vector3.UnitZ;
            if (!FlightClear(cart.Landing, cart.Forward))
            {
                EndVisit(cart, now);
                return;
            }
            cart.Body.Rotation = Quaternion.CreateFromAxisAngle(Vector3.UnitY,
                cart.Forward.Z > 0f ? MathUtils.PI : 0f);
            cart.Stage = ComponentWinterSleigh.Departing;
            cart.StageStarted = now;
        }

        private void Park(ComponentWinterSleigh cart, double now)
        {
            if (guest?.Rider.Mount == cart.Mount) Dismount(guest.Rider);
            cart.Stage = ComponentWinterSleigh.Parked;
            cart.StageStarted = now;
            cart.Present(SantaVisitPackage.Land);
            SendPresentation(cart.Entity, SantaVisitPackage.Land);
        }

        private void EndVisit(ComponentWinterSleigh cart, double now)
        {
            if (guest?.IsAddedToProject == true) Project.RemoveEntity(guest.Entity, true);
            Project.RemoveEntity(cart.Entity, true);
            nextVisit = now + 2400d * Math.Max(.1f, info.WorldSettings.DaySpeed);
        }

        private static void Mount(ComponentRider rider, ComponentMount mount)
        {
            if (CommonLib.WorkType == WorkType.Local) rider.StartNetMounting(mount);
            else rider.StartMounting(mount);
        }

        private static void Dismount(ComponentRider rider)
        {
            // The native dismount animation must finish before the cart starts to climb.
            if (rider.m_isAnimating) return;
            if (CommonLib.WorkType == WorkType.Local) rider.StartNetDismounting();
            else rider.StartDismounting();
        }

        private static bool HasPlayerPassenger(ComponentWinterSleigh cart)
        {
            foreach (ComponentBody child in cart.Body.ChildBodies)
                if (child.Entity.FindComponent<ComponentPlayer>(false) != null) return true;
            return false;
        }

        private static bool DismountPassengers(ComponentWinterSleigh cart)
        {
            bool pending = false;
            foreach (ComponentBody child in cart.Body.ChildBodies)
            {
                ComponentPlayer player = child.Entity.FindComponent<ComponentPlayer>(false);
                ComponentRider rider = player?.Entity.FindComponent<ComponentRider>(false);
                if (rider == null) continue;
                pending = true;
                Dismount(rider);
            }
            return pending;
        }

        private bool LandingClear(Vector3 position, bool flyIn)
        {
            if (!ClearBody(position)) return false;
            // Checked floor extends past the cart on its east side for the guest's camp spot.
            for (int dx = flyIn ? -3 : -1; dx <= 3; dx++)
            for (int dz = -2; dz <= 2; dz++)
            {
                Vector3 floor = position + new Vector3(dx, 0f, dz);
                if (!terrain.Raycast(floor + Vector3.UnitY * .22f, floor - Vector3.UnitY * .48f,
                    false, true, (v, _) => IsSolid(v)).HasValue) return false;
                for (int y = 0; y <= 1; y++)
                    if (!Open(Terrain.ToCell(floor.X), Terrain.ToCell(floor.Y + .87f) + y, Terrain.ToCell(floor.Z))) return false;
            }
            int head = Terrain.ToCell(position.Y + 2.05f);
            int campZ = Terrain.ToCell(position.Z);
            if (!Open(Terrain.ToCell(position.X + 1.85f), head, campZ) ||
                !Open(Terrain.ToCell(position.X + 2.75f), head, campZ)) return false;
            nearby.Clear();
            bodies.FindBodiesAroundPoint(position.XZ, 4f, nearby);
            var bounds = new BoundingBox(position - new Vector3(1.1f, 0f, 2f), position + new Vector3(1.1f, 2.2f, 2f));
            var camp = new BoundingBox(position + new Vector3(1.85f, 0f, -.35f),
                position + new Vector3(2.75f, 2.06f, .35f));
            foreach (ComponentBody body in nearby)
                if (body.BoundingBox.Intersection(bounds) || body.BoundingBox.Intersection(camp)) return false;
            return true;
        }

        private bool FlightClear(Vector3 landing, Vector3 forward)
        {
            for (int i = -23; i <= 23; i++)
            {
                float height = ComponentWinterSleigh.Height * Math.Abs(i) / ComponentWinterSleigh.Run;
                if (!ClearBody(landing + forward * i + Vector3.UnitY * height)) return false;
            }
            return true;
        }

        private bool ClearBody(Vector3 position) => ClearBody(position, new Vector3(1.64f, 2.65f, 3.92f));

        internal bool ClearBody(Vector3 position, Vector3 size)
        {
            int minX = Terrain.ToCell(position.X - .5f * size.X), maxX = Terrain.ToCell(position.X + .5f * size.X);
            int minY = Terrain.ToCell(position.Y), maxY = Terrain.ToCell(position.Y + size.Y);
            int minZ = Terrain.ToCell(position.Z - .5f * size.Z), maxZ = Terrain.ToCell(position.Z + .5f * size.Z);
            for (int x = minX; x <= maxX; x++)
            for (int z = minZ; z <= maxZ; z++)
            for (int y = minY; y <= maxY; y++)
            {
                if (y < 1 || y > 254 || !Loaded(x, z)) return false;
                int value = terrain.Terrain.GetCellValue(x, y, z);
                Block block = BlocksManager.Blocks[Terrain.ExtractContents(value)];
                if (block is FluidBlock || block is FireBlock) return false;
                if (!block.IsCollidable_(value)) continue;
                foreach (BoundingBox box in block.GetCustomCollisionBoxes(terrain, value))
                    if (box.Max.Y + y > position.Y + .006f) return false;
            }
            return true;
        }

        private bool Loaded(int x, int z) => terrain.Terrain.GetChunkAtCell(x, z)?.State >= TerrainChunkState.InvalidLight;

        internal bool FootprintLoaded(Vector3 position, Vector3 size)
        {
            int minX = Terrain.ToCell(position.X - .5f * size.X), maxX = Terrain.ToCell(position.X + .5f * size.X);
            int minZ = Terrain.ToCell(position.Z - .5f * size.Z), maxZ = Terrain.ToCell(position.Z + .5f * size.Z);
            return Loaded(minX, minZ) && Loaded(minX, maxZ) && Loaded(maxX, minZ) && Loaded(maxX, maxZ);
        }

        internal bool IsSettled(ComponentWinterSleigh cart)
        {
            ComponentBody body = cart.Body;
            if (MathUtils.Abs(body.Velocity.Y) > .35f) return false;
            if (body.StandingOnValue.HasValue || body.StandingOnBody != null) return true;
            // Native collision can skip resting contact while interpolating a remote body's pose.
            Vector3 radius = body.BoxSize * .39f;
            return NearFloor(body.Position) ||
                NearFloor(body.Position + new Vector3(radius.X, 0f, radius.Z)) ||
                NearFloor(body.Position + new Vector3(radius.X, 0f, -radius.Z)) ||
                NearFloor(body.Position + new Vector3(-radius.X, 0f, radius.Z)) ||
                NearFloor(body.Position + new Vector3(-radius.X, 0f, -radius.Z));
        }

        private bool NearFloor(Vector3 from)
            => terrain.Raycast(from + Vector3.UnitY * .02f, from - Vector3.UnitY * .11f,
                false, true, (v, _) => IsSolid(v)).HasValue;

        private bool Open(int x, int y, int z)
        {
            if (y < 1 || y > 254 || !Loaded(x, z)) return false;
            Block block = BlocksManager.Blocks[terrain.Terrain.GetCellContents(x, y, z)];
            return !block.IsCollidable && !(block is FluidBlock) && !(block is FireBlock);
        }

        private static bool IsSolid(int value) => BlocksManager.Blocks[Terrain.ExtractContents(value)].IsCollidable_(value);

        internal bool ClearSight(Vector3 from, Vector3 to)
            => !terrain.Raycast(from, to, false, true, (v, _) => IsSolid(v)).HasValue;

        internal bool CanOpen(ComponentPlayer player, ComponentWinterSleigh cart)
            => cart?.IsParked == true && player?.IsAddedToProject == true && cart.Project == player.Project &&
            player.ComponentHealth.Health > 0f
            && Vector3.DistanceSquared(player.ComponentBody.Position, cart.Body.Position) <= GiftReach * GiftReach
            && (player.ComponentRider?.Mount == cart.Mount ||
                ClearSight(player.ComponentCreatureModel.EyePosition, cart.Body.Position + Vector3.UnitY * .9f));

        internal void Enqueue(Client client, ComponentPlayer player, SantaVisitPackage request)
        {
            lock (requests)
            {
                if (requests.Count < 32 && queued.Add(player)) requests.Enqueue((client, player, request));
            }
        }

        internal void Collect(ComponentPlayer player, ComponentWinterSleigh cart, byte slot, int value, Client client = null)
        {
            if (!IsAuthority || slot >= 16 || !CanOpen(player, cart) || player.ComponentMiner.Inventory == null) return;
            if (cart.Inventory.MoveGift(player.ComponentMiner.Inventory, slot, value)) return;
            if (client == null) ShowFull(player);
            else SendPresentation(player.Entity, SantaVisitPackage.Full, client);
        }

        internal static void ShowFull(ComponentPlayer player)
            => player?.ComponentGui.DisplaySmallMessage("背包已满", Color.White, false, false);

        internal void SendPresentation(Entity entity, byte action, Client recipient = null)
        {
            if (CommonLib.WorkType == WorkType.Server && entity.EntityId != 0)
                CommonLib.Net?.QueuePackage(new SantaVisitPackage { EntityId = entity.EntityId, Action = action, To = recipient });
        }
    }
}
