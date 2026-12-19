using System;
using System.Collections.Generic;
using Engine;
using Game;
using SCIEPort.Features.Shrines;

namespace SCIEPort.Features.Pyramid
{
    internal sealed partial class PyramidGuardians
    {
        private const int PackSize = 5, NearbyLimit = 24;
        private sealed class PatrolBudget
        {
            internal double Reset;
            internal int Spawned;
        }

        private readonly Dictionary<Point2, PatrolBudget> patrols = new Dictionary<Point2, PatrolBudget>();
        private readonly List<Point3> fires = new List<Point3>();
        private readonly HashSet<Point3> visited = new HashSet<Point3>();
        private readonly Queue<Point3> passage = new Queue<Point3>();
        private static readonly Point3[] Directions =
        {
            new Point3(1, 0, 0), new Point3(-1, 0, 0), new Point3(0, 0, 1), new Point3(0, 0, -1)
        };
        private int patrolPlayer;
        private double nextPatrol, lastSpawn = -1;

        // One player per check. Use live terrain, including chunks that never sent
        // OnBlockGenerated to this instance. Never request a chunk or rebuild a maze.
        internal void Patrol()
        {
            double now = time.GameTime;
            if (now < nextPatrol) return;
            nextPatrol = now + .75;
            var active = players.ComponentPlayers;
            if (active.Count == 0) return;
            if (patrolPlayer >= active.Count) patrolPlayer = 0;
            ComponentPlayer player = active[patrolPlayer++];
            if (!player.IsAddedToProject || player.ComponentHealth.Health <= 0f) return;
            Point3 feet = Terrain.ToCell(player.ComponentBody.Position);
            if (feet.Y < 16 || feet.Y > 242 || !PyramidSite.InBounds(feet.X, feet.Z) ||
                !ShrineWorld.Ready(terrain, feet)) return;
            Point2 chunk = new Point2(feet.X & ~15, feet.Z & ~15);
            var state = find(chunk);
            bool inside = state != null && state.Site.Monumental && state.Generated(feet) &&
                feet.Y >= state.Site.BaseY - 12 && feet.Y <= state.Site.BaseY + 12;
            // Skip outdoor players before doing the bounded 17 x 17 x 7 scan.
            if (!inside && !Covered(feet)) return;
            if (!InspectRoom(feet, inside) || now - lastSpawn < .5 || !ShrineWorld.AllowsChange(feet) ||
                terrain.Project.FindSubsystem<SubsystemGameInfo>(true).WorldSettings.GameMode == GameMode.Harmless) return;

            // A creative player can hover a few blocks above the actual aisle.
            int lowest = feet.Y - 3;
            while (feet.Y > lowest && terrain.Terrain.GetCellContents(feet.X, feet.Y - 1, feet.Z) == 0) feet.Y--;
            if (!StoneFloor(feet) || !Covered(feet) || !NeedsGuards(feet)) return;
            if (!patrols.TryGetValue(chunk, out PatrolBudget budget))
                patrols.Add(chunk, budget = new PatrolBudget());
            if (now >= budget.Reset)
            {
                budget.Reset = now + 60;
                budget.Spawned = 0;
            }
            if (budget.Spawned >= PackSize || !TryPatrolPoint(feet, out Vector3 spawn)) return;
            if (TrySpawn(Mummy, spawn, player)) budget.Spawned++;
            else nextPatrol = now + 10;
        }

        private bool Covered(Point3 p)
        {
            for (int y = 1; y <= 9; y++)
            {
                int id = terrain.Terrain.GetCellContents(p.X, p.Y + y, p.Z);
                if (id == SandstoneBlock.Index || id == LimestoneBlock.Index || id == BasaltBlock.Index ||
                    id == MarbleBlock.Index || id == PyramidMechanismBlock.Index) return true;
            }
            return false;
        }

        private bool InspectRoom(Point3 feet, bool inside)
        {
            fires.Clear();
            bool monument = false;
            int stones = 0;
            for (int x = feet.X - 8; x <= feet.X + 8; x++)
            for (int z = feet.Z - 8; z <= feet.Z + 8; z++)
            {
                TerrainChunk chunk = terrain.Terrain.GetChunkAtCell(x, z);
                if (chunk == null || chunk.State < TerrainChunkState.InvalidLight) continue;
                for (int y = feet.Y - 3; y <= feet.Y + 3; y++)
                {
                    int value = chunk.GetCellValueFast(x & 15, y, z & 15);
                    int id = Terrain.ExtractContents(value);
                    if (id == PyramidMechanismBlock.Index) stones++;
                    if (id != PyramidDecorRules.Index) continue;
                    int data = Terrain.ExtractData(value);
                    if (PyramidMonuments.Part(data) != 0) continue;
                    if (PyramidMonuments.IsMonument(data)) monument = true;
                    int kind = PyramidDecorRules.Kind(data);
                    if ((kind == PyramidDecorRules.Brazier || kind == PyramidMonuments.Brazier) && fires.Count < 32)
                        fires.Add(new Point3(x, y, z));
                }
            }
            // Only the world generator can place the large monuments and carved
            // mechanism blocks. A collection of ordinary home braziers is insufficient.
            if (!monument && stones < (inside ? 1 : 2)) return false;
            foreach (Point3 p in fires)
            {
                int value = Terrain.ReplaceLight(terrain.Terrain.GetCellValue(p.X, p.Y, p.Z), 0);
                Track(new Point2(p.X & ~15, p.Z & ~15), p, value, null);
            }
            return true;
        }

        private bool NeedsGuards(Point3 feet)
        {
            int near = 0, total = 0;
            Vector3 origin = new Vector3(feet) + new Vector3(.5f, 0f, .5f);
            nearbyBodies.Clear();
            bodies.FindBodiesAroundPoint(origin.XZ, 64f, nearbyBodies);
            foreach (ComponentBody body in nearbyBodies)
            {
                if (body.Entity?.ValuesDictionary?.DatabaseObject?.Name != Mummy ||
                    !PyramidGuardianSkills.Alive(body.Entity.FindComponent<ComponentCreature>(false))) continue;
                if (++total >= NearbyLimit) return false;
                Vector3 delta = body.Position - origin;
                if (Math.Abs(delta.Y) < 3 && delta.LengthSquared() <= 14f * 14f && ++near >= PackSize) return false;
            }
            return true;
        }

        // Flood only the player's current floor, never through a wall. Mummies
        // are 1.85 blocks tall, so the low two-block corridors are eligible too.
        private bool TryPatrolPoint(Point3 feet, out Vector3 spawn)
        {
            visited.Clear();
            passage.Clear();
            passage.Enqueue(feet);
            visited.Add(feet);
            int start = random.Int(0, 3);
            while (passage.Count > 0 && visited.Count <= 192)
            {
                Point3 p = passage.Dequeue();
                for (int i = 0; i < 4; i++)
                {
                    Point3 q = p + Directions[(start + i) & 3];
                    int dx = q.X - feet.X, dz = q.Z - feet.Z;
                    int distance = dx * dx + dz * dz;
                    if (distance > 100 || !visited.Add(q) || !ShrineWorld.Ready(terrain, q) ||
                        !StoneFloor(q) || terrain.Terrain.GetCellContents(q.X, q.Y, q.Z) != 0 ||
                        terrain.Terrain.GetCellContents(q.X, q.Y + 1, q.Z) != 0 || !ShrineWorld.AllowsChange(q)) continue;
                    passage.Enqueue(q);
                    if (distance < 9 || !Covered(q)) continue;
                    spawn = new Vector3(q) + new Vector3(.5f, .01f, .5f);
                    if (!IsOccupied(spawn)) return true;
                }
            }
            spawn = default;
            return false;
        }
    }
}
