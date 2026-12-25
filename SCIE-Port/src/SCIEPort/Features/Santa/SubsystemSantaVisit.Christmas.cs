#pragma warning disable CS1591
using System;
using System.Collections.Generic;
using Engine;
using Game;
using Game.NetWork;
using SCIEPort.Features.Home;

namespace SCIEPort.Features.Santa
{
    public sealed partial class SubsystemSantaVisit
    {
        // The source player and the start time are observed on the host, never supplied by a request.
        private sealed class SleepCycle
        {
            internal ComponentPlayer Player;
            internal double Started;
            internal Point3 Bed;
            internal bool Rested;
            internal int Cursor;
        }

        private const int Radius = 12, Side = 2 * Radius + 1, Volume = Side * Side * Side;
        private readonly Dictionary<ComponentPlayer, SleepCycle> sleepers = new Dictionary<ComponentPlayer, SleepCycle>();
        private readonly Queue<SleepCycle> wakes = new Queue<SleepCycle>();
        private readonly Dictionary<Point3, double> refreshed = new Dictionary<Point3, double>();
        private bool halted;
        private int opened;

        private static bool Allowed(ComponentPlayer player, Point3 p)
            => !SubsystemBedrockBlockBehavior.CheckIsInTerritoriy(p.X, p.Z, out Territoriy region)
                || SubsystemBedrockBlockBehavior.AllowPlayerAction(player, region);

        private int Signature(Point3 p) => Terrain.ReplaceLight(terrain.Terrain.GetCellValue(p.X, p.Y, p.Z), 0);

        private bool Commit(Point3 p, int before, int after, ComponentMiner miner)
        {
            if (halted || !IsAuthority || before == after || !HomeSeatRules.Valid(p) || !Loaded(p.X, p.Z)) return false;
            var result = HomeCellTransaction.Apply(() => Signature(p),
                v => terrain.ChangeCell(p.X, p.Y, p.Z, v, true, miner), before, after, out Exception error);
            if (result == HomeCellTransaction.Result.RollbackFailed) halted = true;
            if (error != null) Log.Error("[SCIEPort] Christmas interaction " + p + " " + result + ": " + error);
            return result == HomeCellTransaction.Result.Applied;
        }

        public override bool OnInteract(TerrainRaycastResult hit, ComponentMiner miner)
        {
            // Native InteractEvent.Start replays the tap on the server with its owning miner.
            Point3 p = hit.CellFace.Point;
            if (!HomeSeatRules.Valid(p) || !Loaded(p.X, p.Z)) return false;
            int before = Signature(p), id = Terrain.ExtractContents(before);
            bool gift = id == ChristmasPresentBlock.Index;
            if (!gift && id != ChristmasStockingBlock.Index) return false;
            if (!IsAuthority || halted || opened >= 8) return true;
            ComponentPlayer player = miner?.ComponentPlayer;
            if (player == null || !player.IsAddedToProject || player.Project != Project || player.ComponentHealth.Health <= 0 ||
                player.ComponentSleep.IsSleeping || !Allowed(player, p)) return true;
            int data = Terrain.ExtractData(before);
            int item = ChristmasRewards.StockingItem(data);
            if (gift ? data != 0 : item == 0) return true;

            Vector3 center = new Vector3(p.X + .5f, p.Y + .45f, p.Z + .5f);
            if (!gift) center += new Vector3(HomeExtensionGeometry.Offset(data & 3, 2)) * .385f;
            Vector3 eye = player.ComponentCreatureModel.EyePosition;
            Vector3 delta = center - eye;
            if (!HomeSeatRules.Finite(delta) || delta.LengthSquared() < .001f || delta.LengthSquared() > 36f) return true;
            TerrainRaycastResult? sight = miner.Raycast<TerrainRaycastResult>(
                new Ray3(eye, Vector3.Normalize(delta)), RaycastMode.Interaction);
            if (!sight.HasValue || sight.Value.CellFace.Point != p) return true;

            int after = gift ? 0 : Terrain.MakeBlockValue(id, 0, data & 3);
            SubsystemPickables drops = Project.FindSubsystem<SubsystemPickables>(true);
            if (!Commit(p, before, after, miner)) return true;
            opened++;
            if (gift)
            {
                BlockDropValue[] rewards = ChristmasRewards.Open(random);
                for (int i = 0; i < rewards.Length; i++)
                    drops.AddPickable(rewards[i].Value, rewards[i].Count, center,
                        new Vector3((i - 1) * .68f, 1.65f + .14f * i, i == 1 ? -.48f : .32f), null);
                QueueRibbons(p);
                if (CommonLib.WorkType == WorkType.Server)
                    CommonLib.Net.QueuePackage(new SantaVisitPackage { Action = SantaVisitPackage.Unwrap, Point = p });
            }
            else
                drops.AddPickable(Terrain.MakeBlockValue(item), 1,
                    new Vector3(p.X + .5f, p.Y + .52f, p.Z + .5f), Vector3.UnitY, null);
            return true;
        }

        public override void OnNeighborBlockChanged(int x, int y, int z, int nx, int ny, int nz)
        {
            Point3 p = new Point3(x, y, z);
            if (!IsAuthority || halted || !HomeSeatRules.Valid(p) || !Loaded(x, z)) return;
            int value = Signature(p), id = Terrain.ExtractContents(value);
            if (id != ChristmasStockingBlock.Index && id != ChristmasPresentBlock.Index) return;
            Point3 support = id == ChristmasStockingBlock.Index
                ? p + HomeExtensionGeometry.Offset(Terrain.ExtractData(value) & 3, 2) : new Point3(x, y - 1, z);
            if (support != new Point3(nx, ny, nz) || !Loaded(nx, nz) || ChristmasBlock.Solid(terrain.Terrain, support)) return;
            terrain.DestroyCell(0, x, y, z, 0, false, true);
        }

        private void ObserveSleep(ComponentPlayer player, bool alive, bool sleeping, float factor, double start, Point3 bed)
        {
            if (!alive || halted)
            {
                sleepers.Remove(player);
                return;
            }
            sleepers.TryGetValue(player, out SleepCycle cycle);
            if (sleeping)
            {
                if (cycle == null || cycle.Started != start)
                    sleepers[player] = cycle = new SleepCycle { Player = player, Started = start, Bed = bed };
                cycle.Rested |= factor >= .99f;
            }
            else if (cycle != null)
            {
                sleepers.Remove(player);
                // A fully dark sleep or the native accelerated overnight interval qualifies.
                if ((cycle.Rested || info.TotalElapsedGameTime - cycle.Started >= 180d)
                    && HomeSeatRules.Valid(cycle.Bed) && wakes.Count < 64) wakes.Enqueue(cycle);
            }
        }

        private void UpdateStockings()
        {
            opened = 0;
            if (halted) return;
            foreach (ComponentPlayer player in players.ComponentPlayers)
            {
                ComponentSleep sleep = player.ComponentSleep;
                if (sleep == null) continue;
                ObserveSleep(player, player.IsAddedToProject && player.ComponentHealth.Health > 0f,
                    sleep.IsSleeping, sleep.SleepFactor, sleep.m_sleepStartTime ?? 0, Terrain.ToCell(player.ComponentBody.Position));
            }

            // No world scan while awake. A bounded sphere also works with older, already loaded chunks.
            int writes = 0;
            for (int n = 0; n < 1024 && writes < 4 && wakes.Count != 0 && !halted; n++)
            {
                SleepCycle wake = wakes.Peek();
                ComponentPlayer player = wake.Player;
                if (wake.Cursor == Volume || !player.IsAddedToProject || player.ComponentHealth.Health <= 0f)
                {
                    wakes.Dequeue();
                    continue;
                }
                int i = wake.Cursor++;
                int x = i % Side - Radius, y = i / Side % Side - Radius, z = i / (Side * Side) - Radius;
                if (x*x + y*y + z*z > Radius*Radius) continue;
                Point3 p = wake.Bed + new Point3(x, y, z);
                if (!HomeSeatRules.Valid(p) || !Loaded(p.X, p.Z)) continue;
                int before = Signature(p);
                if (Terrain.ExtractContents(before) != ChristmasStockingBlock.Index ||
                    (refreshed.TryGetValue(p, out double time) && time >= wake.Started) || !Allowed(player, p)) continue;
                int next = ChristmasRewards.Refill(Terrain.ExtractData(before), random);
                writes++;
                if (Commit(p, before, Terrain.ReplaceData(before, next), player.ComponentMiner))
                    refreshed[p] = info.TotalElapsedGameTime;
            }
            if (wakes.Count == 0 && sleepers.Count == 0) refreshed.Clear();
        }

        private void ClearChristmas()
        {
            sleepers.Clear();
            wakes.Clear();
            refreshed.Clear();
            lock (pendingRibbons) pendingRibbons.Clear();
            ribbons.Clear();
            ribbonRenderer.Clear();
        }
    }
}
