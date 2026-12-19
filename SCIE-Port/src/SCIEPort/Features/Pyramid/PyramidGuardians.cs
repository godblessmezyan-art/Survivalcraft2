using System;
using System.Collections.Generic;
using Engine;
using Game;
using Game.NetWork;
using GameEntitySystem;
using SCIEPort.Features.Shrines;

namespace SCIEPort.Features.Pyramid
{
    /// <summary>Creates the pyramid's resident creatures on the authoritative update thread.</summary>
    internal sealed partial class PyramidGuardians
    {
        private const string Mummy = PyramidGuardianSkills.Mummy, Pharaoh = PyramidGuardianSkills.Pharaoh;
        private const float ArrivalRange = 14f;
        // Alternate sides of the 2 x 3 coffin, then use spare positions if the aisle is occupied.
        private static readonly Point2[] Ring =
        {
            new Point2(0, -1), new Point2(1, 3), new Point2(-1, 1), new Point2(3, 1),
            new Point2(-2, -1), new Point2(3, 3), new Point2(-1, 3), new Point2(3, -1),
            new Point2(1, -2), new Point2(2, 0), new Point2(-1, 2), new Point2(2, 2),
            new Point2(1, -1), new Point2(0, 3), new Point2(-1, 0), new Point2(2, 1),
            new Point2(-1, -1), new Point2(2, 3), new Point2(2, -1), new Point2(0, -2)
        };
        private static readonly Encounter[] LegacyEncounters =
        {
            new Encounter(Mummy, new Point3(40, 1, 25), BasaltBlock.Index,
                new Point3(28, 1, 14), new Point3(51, 9, 44)),
            new Encounter(Mummy, new Point3(66, 1, 27), LimestoneBlock.Index,
                new Point3(51, 1, 18), new Point3(68, 7, 42)),
            new Encounter(Pharaoh, new Point3(43, -10, 64), LimestoneBlock.Index,
                new Point3(28, -11, 56), new Point3(51, -4, 71))
        };
        private static readonly Encounter[] MazeEncounters =
        {
            MazeRoom(0, 17), MazeRoom(0, 36), MazeRoom(0, 53),
            MazeRoom(1, 11), MazeRoom(1, 29), MazeRoom(1, 47),
            MazeRoom(2, 22), MazeRoom(2, 40), MazeRoom(2, PyramidMaze.Count - 1, Pharaoh)
        };
        // Preserve the first nine save bits, including the retired proximity pharaoh at bit 8.
        private static readonly Encounter[] RoyalEncounters =
        {
            MazeEncounters[0], MazeEncounters[1], MazeEncounters[2], MazeEncounters[3],
            MazeEncounters[4], MazeEncounters[5], MazeEncounters[6], MazeEncounters[7], MazeEncounters[8],
            MazeRoom(0, 4), MazeRoom(1, 55), MazeRoom(2, 8), MazeRoom(2, 62)
        };
        private static readonly Encounter TombEntry = MazeRoom(0, 3);

        private readonly SubsystemTerrain terrain;
        private readonly SubsystemTime time;
        private readonly SubsystemPlayers players;
        private readonly SubsystemBodies bodies;
        private readonly Func<Point2, PyramidState> find;
        private readonly DynamicArray<ComponentBody> nearbyBodies = new DynamicArray<ComponentBody>();
        private double nextCheck;
        private int nextPlayer;

        internal PyramidGuardians(SubsystemTerrain terrain, Func<Point2, PyramidState> find)
        {
            this.terrain = terrain;
            this.find = find;
            time = terrain.Project.FindSubsystem<SubsystemTime>(true);
            players = terrain.Project.FindSubsystem<SubsystemPlayers>(true);
            bodies = terrain.Project.FindSubsystem<SubsystemBodies>(true);
        }

        internal void Update()
        {
            if (CommonLib.WorkType == WorkType.Client || time.GameTime < nextCheck) return;
            nextCheck = time.GameTime + 0.5;
            bool changedFire = false;
            var activePlayers = players.ComponentPlayers;
            for (int checkedPlayers = 0; checkedPlayers < Math.Min(4, activePlayers.Count); checkedPlayers++)
            {
                if (nextPlayer >= activePlayers.Count) nextPlayer = 0;
                ComponentPlayer player = activePlayers[nextPlayer++];
                if (!player.IsAddedToProject || player.ComponentHealth.Health <= 0f) continue;
                Vector3 position = player.ComponentBody.Position;
                PyramidState state = find(new Point2(Terrain.ToCell(position.X), Terrain.ToCell(position.Z)));
                if (state == null) continue;
                if (TryAwakenedGuard(state, position) || UpdateDecor(state, player, ref changedFire)) return;
                int residentMask = state.Site.Monumental ? Mask(state.Site) & ~(1 << 8) : Mask(state.Site);
                if ((state.GuardiansSpawned & residentMask) == residentMask) continue;
                for (int index = NextEncounter(state, position, 0); index >= 0;
                    index = NextEncounter(state, position, index + 1))
                {
                    Vector3 spawn = SpawnPosition(state.Site, index);
                    if (!(state.Site.Monumental ? SafeResident(Terrain.ToCell(spawn)) :
                        IsSpawnClear(terrain, state.Site, index)) || IsOccupied(spawn))
                    {
                        if (!state.Site.Monumental || !TryAdjacent(state, Terrain.ToCell(spawn), out spawn)) continue;
                    }
                    if (TrySpawn(EncounterAt(state.Site, index).Template, spawn)) state.MarkGuardianSpawned(index);
                    return;
                }
            }
        }

        private bool SafeResident(Point3 point) => ShrineWorld.Ready(terrain, point) &&
            ShrineWorld.AllowsChange(point) && StoneFloor(point) && HasHeadroom(terrain.Terrain, point);

        private bool TryAdjacent(PyramidState state, Point3 center, out Vector3 spawn)
        {
            for (int x = -1; x <= 1; x++)
            for (int z = -1; z <= 1; z++)
            {
                if (x == 0 && z == 0) continue;
                Point3 point = center + new Point3(x, 0, z);
                if (!state.Generated(point) || !SafeResident(point)) continue;
                spawn = new Vector3(point) + new Vector3(.5f, .01f, .5f);
                if (!IsOccupied(spawn)) return true;
            }
            spawn = default;
            return false;
        }

        private bool StoneFloor(Point3 point)
        {
            int floor = terrain.Terrain.GetCellContents(point.X, point.Y - 1, point.Z);
            return floor == BasaltBlock.Index || floor == MarbleBlock.Index ||
                floor == LimestoneBlock.Index || floor == SandstoneBlock.Index;
        }

        private bool TryAwakenedGuard(PyramidState state, Vector3 player)
        {
            for (int slot = 0; slot < state.CoffinSteps.Length; slot++)
            {
                int step = state.CoffinSteps[slot];
                if (step == 0 || step >= PyramidState.LastStep) continue;
                Point3 root = state.Coffin(slot);
                Vector3 center = new Vector3(root) + new Vector3(1f, 0f, 1.5f);
                if (Math.Abs(player.Y - center.Y) > 4f || Vector3.DistanceSquared(player, center) > 12f * 12f ||
                    !state.Generated(root) || !ShrineWorld.Ready(terrain, root) || !ShrineWorld.AllowsChange(root)) continue;
                for (int i = 0; i < Ring.Length; i++)
                {
                    Point2 offset = Ring[(step - 1 + i) % Ring.Length];
                    Point3 point = root + new Point3(offset.X, 0, offset.Y);
                    if (!state.Generated(point) || !ShrineWorld.Ready(terrain, point) || !ShrineWorld.AllowsChange(point)) continue;
                    if (!StoneFloor(point)) continue;
                    Vector3 spawn = new Vector3(point) + new Vector3(.5f, .01f, .5f);
                    if (!HasHeadroom(terrain.Terrain, point) || IsOccupied(spawn)) continue;
                    nextCheck = time.GameTime + .16;
                    if (TrySpawn(step == 1 ? Pharaoh : Mummy, spawn)) state.CoffinSteps[slot]++;
                    return true;
                }
            }
            return false;
        }

        internal static int EncounterFor(PyramidState state, Vector3 position) =>
            NextEncounter(state, position, 0);

        private static int NextEncounter(PyramidState state, Vector3 position, int start)
        {
            if (state.Site.Maze == null && state.Slices != PyramidSite.Complete) return -1;
            var column = new Point2(Terrain.ToCell(position.X), Terrain.ToCell(position.Z));
            if ((state.Slices & state.Site.ChunkBit(column)) == 0) return -1;
            var local = new Point3(column.X - state.Site.Origin.X,
                Terrain.ToCell(position.Y) - state.Site.BaseY, column.Y - state.Site.Origin.Y);
            Encounter[] encounters = ForSite(state.Site);
            for (int i = start; i < encounters.Length; i++)
            {
                Encounter encounter = EncounterAt(state.Site, i);
                if ((state.GuardiansSpawned & (1 << i)) != 0 ||
                    (encounter.Template == Pharaoh && (state.Site.Monumental || !state.Solved))) continue;
                Point3 spawn = state.Site.World(encounter.Point);
                if (!state.Generated(spawn)) continue;
                // Prepare the next room while the player is still in its approach, never from the roof.
                int margin = state.Site.Monumental && i < 8 ? 6 : 0;
                if (local.X >= encounter.RoomMin.X - margin && local.X <= encounter.RoomMax.X + margin &&
                    local.Y >= encounter.RoomMin.Y && local.Y <= encounter.RoomMax.Y &&
                    local.Z >= encounter.RoomMin.Z - margin && local.Z <= encounter.RoomMax.Z + margin &&
                    Vector3.DistanceSquared(position, SpawnPosition(state.Site, i)) <= ArrivalRange * ArrivalRange)
                    return i;
            }
            return -1;
        }

        internal static int Mask(PyramidSite site) => (1 << ForSite(site).Length) - 1;

        internal static IEnumerable<Point3> TombFloors()
        {
            var up = new Point3(0, 1, 0);
            yield return TombEntry.Point - up;
            for (int i = 1; i < MazeEncounters.Length; i++) yield return MazeEncounters[i].Point - up;
        }

        private static Encounter[] ForSite(PyramidSite site) => site.Maze == null
            ? LegacyEncounters : site.Monumental ? RoyalEncounters : MazeEncounters;
        private static Encounter EncounterAt(PyramidSite site, int index) =>
            site.Tomb && index == 0 ? TombEntry : ForSite(site)[index];

        private static Encounter MazeRoom(int level, int cell, string template = Mummy)
        {
            Point3 floor = PyramidMaze.Room(level, cell);
            return new Encounter(template, floor + new Point3(0, 1, 0), LimestoneBlock.Index,
                floor + new Point3(-5, 1, -5), floor + new Point3(5, 3, 5));
        }

        internal static Vector3 SpawnPosition(PyramidSite site, int index) =>
            new Vector3(site.World(EncounterAt(site, index).Point)) + new Vector3(0.5f, 0.01f, 0.5f);

        internal static bool IsSpawnClear(SubsystemTerrain terrain, PyramidSite site, int index)
        {
            Encounter encounter = EncounterAt(site, index);
            Point3 point = site.World(encounter.Point);
            if (!ShrineWorld.Ready(terrain, point) || !ShrineWorld.AllowsChange(point)) return false;
            Terrain cells = terrain.Terrain;
            return cells.GetCellContents(point.X, point.Y - 1, point.Z) == encounter.Floor && HasHeadroom(cells, point);
        }

        private static bool HasHeadroom(Terrain cells, Point3 point)
        {
            return cells.GetCellContents(point.X, point.Y, point.Z) == AirBlock.Index &&
                cells.GetCellContents(point.X, point.Y + 1, point.Z) == AirBlock.Index &&
                cells.GetCellContents(point.X, point.Y + 2, point.Z) == AirBlock.Index;
        }

        private bool IsOccupied(Vector3 position)
        {
            // Reserve the whole spawn cell (both creatures have sub-block width) and three blocks of height.
            var box = new BoundingBox(position - new Vector3(.5f, 0f, .5f), position + new Vector3(.5f, 3f, .5f));
            nearbyBodies.Clear();
            bodies.FindBodiesInArea(box.Min.XZ, box.Max.XZ, nearbyBodies);
            foreach (ComponentBody body in nearbyBodies)
                if (box.Intersection(body.BoundingBox)) return true;
            return false;
        }

        private bool TrySpawn(string name, Vector3 position, ComponentPlayer intruder = null)
        {
            Project project = terrain.Project;
            Entity entity = null;
            try
            {
                entity = DatabaseManager.CreateEntity(project, name, throwIfNotFound: true);
                var creature = entity.FindComponent<ComponentCreature>(true);
                creature.ComponentBody.Position = position;
                creature.ComponentSpawn.SpawnDuration = 0f;
                project.AddEntity(entity);
                if (entity.IsAddedToProject && intruder != null)
                    entity.FindComponent<ComponentChaseBehavior>(true).Attack(intruder, 20f, 20f, true);
                return entity.IsAddedToProject;
            }
            catch (Exception error)
            {
                bool added = entity != null && entity.IsAddedToProject;
                if (!added) entity?.Dispose();
                nextCheck = time.GameTime + 10;
                Log.Error("[SCIEPort] Pyramid guardian spawn failed for " + name + ": " + error);
                return added;
            }
        }

        private readonly struct Encounter
        {
            internal readonly string Template;
            internal readonly Point3 Point, RoomMin, RoomMax;
            internal readonly int Floor;

            internal Encounter(string template, Point3 point, int floor, Point3 roomMin, Point3 roomMax)
            {
                Template = template;
                Point = point;
                Floor = floor;
                RoomMin = roomMin;
                RoomMax = roomMax;
            }
        }
    }
}
