using System.Collections.Generic;
using Engine;
using Game;
using Game.NetWork;
using SCIEPort.Features.Geology;
using SCIEPort.Features.Miracles;
using SCIEPort.Features.Shrines;
using TemplatesDatabase;

namespace SCIEPort.Features.Pyramid
{
    /// <summary>Owns pyramid generation reservations, seal progress, and single-use prizes.</summary>
    public sealed class SubsystemPyramid : SubsystemBlockBehavior, IUpdateable
    {
        private readonly object gate = new object();
        private readonly Dictionary<Point2, PyramidState> sites = new Dictionary<Point2, PyramidState>();
        private readonly Dictionary<Point2, PyramidSite> candidates = new Dictionary<Point2, PyramidSite>();
        private readonly Queue<(ComponentPlayer Player, Point3 Point)> requests = new Queue<(ComponentPlayer, Point3)>();
        private readonly Queue<PyramidState> pending = new Queue<PyramidState>();
        private readonly HashSet<PyramidState> scheduled = new HashSet<PyramidState>();
        private SubsystemBlockEntities entities;
        private PyramidGuardians guardians;
        internal PyramidGuardians Guardians => guardians;
        internal PyramidGuardianSkills Skills { get; private set; }
        private PyramidTraps traps;
        private bool withMiracles;
        private double nextRecoveryLog;
        private SubsystemPlayers players;
        private SubsystemGameInfo gameInfo;
        private SubsystemTime time;

        /// <inheritdoc/>
        public override int[] HandledBlocks => new int[0]; // Pyramid.csv supplies the native named binding.
        /// <inheritdoc/>
        public UpdateOrder UpdateOrder => UpdateOrder.Default;

        /// <inheritdoc/>
        public override void Load(ValuesDictionary values)
        {
            base.Load(values);
            entities = Project.FindSubsystem<SubsystemBlockEntities>(true);
            traps = new PyramidTraps(SubsystemTerrain, Find);
            if (CommonLib.WorkType == WorkType.Client) return;
            withMiracles = Project.FindSubsystem<SubsystemMiracleSites>(false) != null;
            players = Project.FindSubsystem<SubsystemPlayers>(true);
            gameInfo = Project.FindSubsystem<SubsystemGameInfo>(true);
            time = Project.FindSubsystem<SubsystemTime>(true);
            guardians = new PyramidGuardians(SubsystemTerrain, Find);
            guardians.LoadWaves(values);
            Skills = new PyramidGuardianSkills(Project);
            foreach (object entry in values.GetValue("Pyramids", new ValuesDictionary()).Values)
            {
                if (!(entry is ValuesDictionary row)) continue;
                Point2 origin = row.GetValue("Origin", new Point2());
                int baseY = row.GetValue("Base", 0), order = row.GetValue("Order", -1), reward = row.GetValue("Reward", 0);
                if (!PyramidSite.ValidOrigin(origin) || baseY < 32 || baseY + PyramidLayout.HighY >= 248 ||
                    order < 0 || order > 5 || !PyramidLoot.IsEligible(reward)) continue;
                var site = row.ContainsKey("MazeSeed")
                    ? new PyramidSite(origin, baseY, order, reward, row.GetValue<int>("MazeSeed"),
                        row.GetValue("ApproachFloor", -10), row.GetValue("Tomb", false), row.GetValue("Pointed", false),
                        row.GetValue("Monumental", false), row.GetValue("Dressed", false), row.GetValue("Haunted", false))
                    : new PyramidSite(origin, baseY, order, reward);
                var state = new PyramidState(site, row.GetValue("Slices", 0),
                    row.GetValue("Progress", 0), row.GetValue("Stocked", false), row.GetValue("GuardiansSpawned", 0))
                {
                    Miracle = MiracleDeposit.Read(row)
                };
                for (int i = 0; i < state.CoffinSteps.Length; i++)
                {
                    int step = row.GetValue("CoffinStep" + i, 0);
                    state.CoffinSteps[i] = step >= 0 && step <= PyramidState.LastStep ? step : PyramidState.LastStep;
                }
                sites[PyramidSite.Region(origin)] = state;
            }
        }

        /// <inheritdoc/>
        public override void Save(ValuesDictionary values)
        {
            if (CommonLib.WorkType == WorkType.Client) return;
            guardians?.SaveWaves(values);
            var records = new ValuesDictionary();
            lock (gate)
            {
                foreach (PyramidState state in sites.Values)
                {
                    if (state.Slices == 0) continue;
                    var row = new ValuesDictionary();
                    row.SetValue("Origin", state.Site.Origin);
                    row.SetValue("Base", state.Site.BaseY);
                    row.SetValue("Order", state.Site.Order);
                    row.SetValue("Reward", state.Site.RewardId);
                    if (state.Site.Maze != null)
                    {
                        row.SetValue("MazeSeed", state.Site.Maze.Seed);
                        row.SetValue("ApproachFloor", state.Site.ApproachFloor);
                        row.SetValue("Tomb", state.Site.Tomb);
                        row.SetValue("Pointed", state.Site.Pointed);
                        row.SetValue("Monumental", state.Site.Monumental);
                        row.SetValue("Dressed", state.Site.Dressed);
                        row.SetValue("Haunted", state.Site.Haunted);
                    }
                    row.SetValue("Slices", state.Slices);
                    row.SetValue("Progress", state.Progress);
                    row.SetValue("Stocked", state.Stocked);
                    row.SetValue("GuardiansSpawned", state.GuardiansSpawned);
                    for (int i = 0; i < state.CoffinSteps.Length; i++)
                        if (state.CoffinSteps[i] != 0) row.SetValue("CoffinStep" + i, state.CoffinSteps[i]);
                    state.Miracle?.Save(row);
                    records.SetValue("Pyramid" + records.Count, row);
                }
            }
            values.SetValue("Pyramids", records);
        }

        internal Placement Prepare(TerrainChunk chunk, ITerrainContentsGenerator generator, int seed, TerrainGenerationMode mode)
        {
            if (CommonLib.WorkType == WorkType.Client || chunk.IsLoaded || !GeologySites.Enabled(mode) ||
                !(BlocksManager.Blocks[PyramidMechanismBlock.Index] is PyramidMechanismBlock) ||
                !PyramidSite.InBounds(chunk.Origin.X, chunk.Origin.Y)) return null;

            Point2 region = PyramidSite.Region(chunk.Origin);
            lock (gate)
            {
                bool newSite = !sites.TryGetValue(region, out PyramidState state);
                if (newSite)
                {
                    if (!candidates.TryGetValue(region, out PyramidSite candidate))
                    {
                        if (candidates.Count >= 128) candidates.Clear();
                        candidate = PyramidSite.Choose(generator, seed, region);
                        candidates[region] = candidate;
                    }
                    if (candidate == null || candidate.ChunkBit(chunk.Origin) == 0) return null;
                    if (ShrineWorld.OverlapsSavedChunks(SubsystemTerrain, candidate.Origin, PyramidSite.ChunkSide, PyramidSite.ChunkSide))
                    {
                        candidates[region] = null;
                        return null;
                    }
                    state = new PyramidState(candidate);
                    if (withMiracles && MiracleDeposit.Registered)
                    {
                        state.Miracle = TempleMiracles.Pyramid(candidate);
                        if (!state.Miracle.HasValue)
                        {
                            candidates[region] = null;
                            return null;
                        }
                    }
                }
                int slice = state.Site.ChunkBit(chunk.Origin);
                if (slice == 0) return null;
                PyramidLayout layout = PyramidTerrain.Prepare(chunk, state.Site);
                if (layout == null)
                {
                    if (newSite) candidates[region] = null;
                    return null;
                }
                if (newSite) sites.Add(region, state);
                return new Placement(state, layout, slice);
            }
        }

        internal void Finish(TerrainChunk chunk, Placement placement)
        {
            lock (gate)
            {
                PyramidTerrain.Write(chunk, placement.State.Site, placement.Layout);
                if ((placement.State.Slices & placement.Slice) == 0)
                    placement.State.Miracle?.Stamp(chunk);
                placement.State.Slices |= placement.Slice;
            }
        }

        internal sealed class Placement
        {
            internal readonly PyramidState State;
            internal readonly PyramidLayout Layout;
            internal readonly int Slice;

            internal Placement(PyramidState state, PyramidLayout layout, int slice)
            {
                State = state;
                Layout = layout;
                Slice = slice;
            }
        }

        /// <inheritdoc/>
        public override void OnChunkInitialized(TerrainChunk chunk)
        {
            if (CommonLib.WorkType == WorkType.Client) return;
            PyramidState state = Find(chunk.Origin);
            if (state == null) return;
            if (chunk.IsLoaded && state.Site.Maze != null && !state.Site.Pointed &&
                (state.Slices & state.Site.ChunkBit(chunk.Origin)) != 0)
                PyramidTerrain.RestoreDecor(SubsystemTerrain, chunk, state.Site);
            if (state.Site.Maze == null)
            {
                if (state.Slices == PyramidSite.Complete) Schedule(state);
                return;
            }
            Point3 display = state.Site.World(PyramidMaze.Display);
            if (!state.Stocked && state.Generated(display) &&
                chunk.Origin.X == (display.X & ~15) && chunk.Origin.Y == (display.Z & ~15))
                Schedule(state);
        }

        /// <inheritdoc/>
        public override bool OnInteract(TerrainRaycastResult hit, ComponentMiner miner)
        {
            ComponentPlayer player = miner?.ComponentPlayer;
            if (player == null || !BlocksManager.Blocks[PyramidMechanismBlock.Index].IsInteractive(SubsystemTerrain, hit.Value))
                return false;
            Point3 point = hit.CellFace.Point;
            if (CommonLib.WorkType == WorkType.Client)
            {
                if (player == CommonLib.MainPlayer)
                    CommonLib.Net?.QueuePackage(new PyramidPackage { Point = point, To = CommonLib.Net.Server });
            }
            else Enqueue(player, point);
            return true;
        }

        /// <inheritdoc/>
        public override void OnBlockRemoved(int value, int newValue, int x, int y, int z)
        {
            if (Terrain.ExtractData(value) == PyramidMechanismBlock.Cracked && newValue == 0)
                traps?.Sound(new Point3(x, y, z), true);
        }

        /// <inheritdoc/>
        public override void OnBlockModified(int value, int oldValue, int x, int y, int z)
        {
            if (Terrain.ExtractData(oldValue) == PyramidMechanismBlock.Fang &&
                Terrain.ExtractData(value) == PyramidMechanismBlock.Spent)
                traps?.Sound(new Point3(x, y, z), false);
        }

        internal void Enqueue(ComponentPlayer player, Point3 point)
        {
            lock (requests)
            {
                if (requests.Count < 24) requests.Enqueue((player, point));
            }
        }

        /// <inheritdoc/>
        public void Update(float dt)
        {
            traps?.Update();
            if (CommonLib.WorkType == WorkType.Client) return;
            for (int count = 0; count < 4; count++)
            {
                (ComponentPlayer Player, Point3 Point) request;
                lock (requests)
                {
                    if (requests.Count == 0) break;
                    request = requests.Dequeue();
                }
                ApplyUse(request.Player, request.Point);
            }
            for (int count = 0; count < 2 && pending.Count != 0; count++)
            {
                PyramidState state = pending.Dequeue();
                scheduled.Remove(state);
                Synchronize(state);
            }
            guardians?.Update();
            Skills?.Update();
        }

        // Also runs for worlds whose terrain was already loaded when the mod
        // was enabled. The usual update and the hook share the same timers.
        internal void AfterNativeUpdates()
        {
            if (CommonLib.WorkType == WorkType.Client || guardians == null) return;
            try
            {
                // Native item use runs before block interaction. In Creative mode a
                // held item may consume the tap without dispatching it to the lid.
                if (gameInfo.WorldSettings.GameMode == GameMode.Creative)
                {
                    foreach (var player in players.ComponentPlayers)
                    {
                        if (CommonLib.WorkType != WorkType.Local && player != CommonLib.MainPlayer) continue;
                        Ray3? tap = player.ComponentInput?.PlayerInput.Interact;
                        if (!tap.HasValue || player.ComponentMiner == null) continue;
                        var hit = player.ComponentMiner.Raycast<TerrainRaycastResult>(tap.Value, RaycastMode.Interaction);
                        if (!hit.HasValue || Terrain.ExtractContents(hit.Value.Value) != PyramidDecorRules.Index ||
                            PyramidDecorRules.Kind(Terrain.ExtractData(hit.Value.Value)) != PyramidMonuments.Coffin) continue;
                        Point3 point = hit.Value.CellFace.Point;
                        if (SubsystemBedrockBlockBehavior.CheckIsInTerritoriy(point.X, point.Z, out Territoriy territory) &&
                            !SubsystemBedrockBlockBehavior.AllowPlayerAction(player, territory)) continue;
                        ApplyUse(player, point, hit);
                    }
                }
                guardians.Update();
                guardians.Patrol();
            }
            catch (System.Exception error)
            {
                // Keep this optional pass isolated from the other post-update hooks.
                if (time.GameTime < nextRecoveryLog) return;
                nextRecoveryLog = time.GameTime + 30;
                Log.Error("[SCIEPort] Pyramid room update: " + error);
            }
        }

        private PyramidState Find(Point2 point)
        {
            lock (gate)
            {
                return sites.TryGetValue(PyramidSite.Region(point), out PyramidState state) &&
                    state.Site.ChunkBit(point) != 0 ? state : null;
            }
        }

        private void Schedule(PyramidState state)
        {
            if (pending.Count < 32 && scheduled.Add(state)) pending.Enqueue(state);
        }

        internal void ApplyUse(ComponentPlayer player, Point3 point, TerrainRaycastResult? tap = null)
        {
            if (CommonLib.WorkType == WorkType.Client || !player.IsAddedToProject || player.Project != Project || player.ComponentHealth.Health <= 0f ||
                !ShrineWorld.Ready(SubsystemTerrain, point) || !ShrineWorld.AllowsChange(point))
                return;
            PyramidState state = Find(new Point2(point.X, point.Z));
            int value = Cell(point);
            if (Terrain.ExtractContents(value) == PyramidDecorRules.Index)
            {
                // An intact world-only monument is authoritative even when the
                // Pyramids table is absent from a previously saved world.
                Project.FindSubsystem<SubsystemPyramidDecor>(true).UseMonument(player, point, value, state, tap);
                return;
            }
            if (state == null || state.Slices != PyramidSite.Complete || state.Solved) return;
            for (int index = 0; index < PyramidSite.Seals.Length; index++)
            {
                if (point != state.Site.World(PyramidSite.Seals[index]) ||
                    state.IsLit(index) || value != PyramidMechanismBlock.Value(index) ||
                    !ShrineWorld.CanReach(SubsystemTerrain, player, point)) continue;
                if (state.Press(index)) Schedule(state);
                break;
            }
        }

        private void Synchronize(PyramidState state)
        {
            PyramidSite site = state.Site;
            if (site.Maze == null)
            {
                if (state.Slices != PyramidSite.Complete) return;
                SynchronizeLegacySeals(state);
            }
            Point3 display = site.World(site.Maze == null ? PyramidSite.Display : PyramidMaze.Display);
            if (state.Solved && !state.Stocked && state.Generated(display) && ShrineWorld.AllowsChange(display) &&
                PyramidLoot.IsRegistered(site.RewardId) &&
                ShrineWorld.TryStock(SubsystemTerrain, entities, display,
                    PyramidMechanismBlock.Value(PyramidMechanismBlock.Seal), Terrain.MakeBlockValue(site.RewardId)))
                state.MarkStocked();
        }

        private void SynchronizeLegacySeals(PyramidState state)
        {
            PyramidSite site = state.Site;
            for (int index = 0; index < PyramidSite.Seals.Length; index++)
            {
                Point3 point = site.World(PyramidSite.Seals[index]);
                if (!ShrineWorld.Ready(SubsystemTerrain, point)) continue;
                int dark = PyramidMechanismBlock.Value(index), lit = PyramidMechanismBlock.Value(index + PyramidMechanismBlock.Lit);
                int current = Cell(point), desired = state.IsLit(index) ? lit : dark;
                if (current != desired && (current == dark || current == lit)) Change(point, desired);
            }
            if (!state.Solved) return;
            for (int x = 37; x <= 42; x++)
            for (int y = 1; y <= 4; y++)
            {
                Point3 point = site.World(new Point3(x, y, PyramidSite.GateZ));
                if (ShrineWorld.Ready(SubsystemTerrain, point) && Cell(point) == PyramidMechanismBlock.Value(PyramidMechanismBlock.Gate))
                    Change(point, 0);
            }
        }

        private int Cell(Point3 point) =>
            Terrain.ReplaceLight(SubsystemTerrain.Terrain.GetCellValue(point.X, point.Y, point.Z), 0);

        private void Change(Point3 point, int value) => SubsystemTerrain.ChangeCell(point.X, point.Y, point.Z, value);
    }
}
