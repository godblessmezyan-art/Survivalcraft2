using Engine;
using Game;
using Game.NetWork;
using SCIEPort.Features.Shrines;

namespace SCIEPort.Features.Pyramid
{
    /// <summary>Authority-side interaction for switchable tomb decor (sarcophagus lid, brazier flame).</summary>
    public sealed class SubsystemPyramidDecor : SubsystemBlockBehavior
    {
        private bool removingMonument;
        private Point3 lastRoot;
        private double nextUse;

        /// <inheritdoc/>
        public override void OnBlockGenerated(int value, int x, int y, int z, bool isLoaded)
        {
            if (CommonLib.WorkType != WorkType.Client)
                Project.FindSubsystem<SubsystemPyramid>(false)?.Guardians?.RegisterDecor(new Point3(x, y, z), value);
        }

        /// <inheritdoc/>
        public override void OnChunkDiscarding(TerrainChunk chunk)
        {
            Project.FindSubsystem<SubsystemPyramid>(false)?.Guardians?.ForgetDecor(chunk.Origin);
        }

        /// <inheritdoc/> PyramidDecor.csv supplies the native named binding.
        public override int[] HandledBlocks => new int[0];
        /// <inheritdoc/>
        public override bool OnInteract(TerrainRaycastResult hit, ComponentMiner miner)
        {
            ComponentPlayer player = miner?.ComponentPlayer;
            if (player == null) return false;
            Point3 point = hit.CellFace.Point;
            int cell = SubsystemTerrain.Terrain.GetCellValue(point.X, point.Y, point.Z);
            if (Terrain.ExtractContents(cell) != PyramidDecorRules.Index) return false;
            int stored = Terrain.ExtractData(cell);
            if (PyramidMonuments.IsMonument(stored))
            {
                if (!PyramidMonuments.Switchable(PyramidDecorRules.Kind(stored))) return false;
                if (CommonLib.WorkType == WorkType.Client)
                {
                    if (player == CommonLib.MainPlayer)
                        CommonLib.Net?.QueuePackage(new PyramidPackage { Point = point, To = CommonLib.Net.Server });
                }
                else
                {
                    var pyramid = Project.FindSubsystem<SubsystemPyramid>(true);
                    // Local input already runs on the game thread. Use the surface the
                    // player touched before their eye moves, not a later centre ray.
                    if (CommonLib.WorkType == WorkType.Local)
                        pyramid.ApplyUse(player, point, hit);
                    else pyramid.Enqueue(player, point);
                }
                return true;
            }
            if (CommonLib.WorkType == WorkType.Client) return false;
            if (!PyramidDecorRules.IsSwitchable(PyramidDecorRules.Kind(stored))) return false;
            int value = SubsystemTerrain.Terrain.GetCellValue(point.X, point.Y, point.Z);
            int data = Terrain.ExtractData(value) ^ PyramidDecorRules.StateBit;
            SubsystemTerrain.ChangeCell(point.X, point.Y, point.Z, Terrain.ReplaceData(value, data));
            return true;
        }

        internal void UseMonument(ComponentPlayer player, Point3 point, int value, PyramidState state, TerrainRaycastResult? tap)
        {
            int data = Terrain.ExtractData(value);
            if (!PyramidMonuments.IsMonument(data)) return;
            int kind = PyramidDecorRules.Kind(data), part = PyramidMonuments.Part(data);
            if (!PyramidMonuments.Switchable(kind)) return;
            Point3 root = point - PyramidMonuments.Offset(kind, part);
            double now = Project.FindSubsystem<SubsystemTime>(true).GameTime;
            // The host can receive both the native interact event and packet 234 for one tap.
            if ((root == lastRoot && now < nextUse) || !ShrineWorld.AllowsChange(root) ||
                !CanReach(player, point, root, kind, part, tap)) return;
            for (int index = 0; index < PyramidMonuments.Size(kind); index++)
                if (!Matches(root + PyramidMonuments.Offset(kind, index), kind, index)) return;
            int rootValue = SubsystemTerrain.Terrain.GetCellValue(root.X, root.Y, root.Z);
            int toggled = Terrain.ExtractData(rootValue) ^ PyramidDecorRules.StateBit;
            SubsystemTerrain.ChangeCell(root.X, root.Y, root.Z, Terrain.ReplaceData(rootValue, toggled));
            if (Terrain.ReplaceLight(SubsystemTerrain.Terrain.GetCellValue(root.X, root.Y, root.Z), 0) !=
                Terrain.ReplaceData(rootValue, toggled)) return;
            lastRoot = root;
            nextUse = now + .25;
            if (kind == PyramidMonuments.Coffin && PyramidDecorRules.IsOpen(toggled))
            {
                if (state == null || !state.Awaken(root))
                    Project.FindSubsystem<SubsystemPyramid>(true).Guardians?.AwakenUntracked(root);
            }
        }

        private bool CanReach(ComponentPlayer player, Point3 point, Point3 root, int kind, int part, TerrainRaycastResult? tap)
        {
            var bounds = PyramidMonuments.CollisionBoxes(kind, part)[0];
            Vector3 eye = player.ComponentCreatureModel.EyePosition;
            Vector3 target = new Vector3(point) + (bounds.Min + bounds.Max) * .5f;
            if (tap.HasValue && tap.Value.Distance > 0f)
            {
                Ray3 ray = tap.Value.Ray;
                Vector3 contact = ray.Position + ray.Direction * (tap.Value.Distance + .002f);
                if (Terrain.ToCell(contact) == point) target = contact;
            }
            float reach = 5f;
            if (Project.FindSubsystem<SubsystemGameInfo>(true).WorldSettings.GameMode == GameMode.Creative)
            {
                float configured = SettingsManager.CreativeReach;
                reach = configured > 0f ? MathUtils.Min(configured, 15f) : 7.5f;
            }
            // Match the native reach at the first surface. A line to a lid centre can
            // enter the adjacent panel of that same monument first.
            if (!(Vector3.DistanceSquared(eye, target) <= (reach + 1) * (reach + 1))) return false;
            var hit = SubsystemTerrain.Raycast(eye, target, true, true,
                (value, _) => Terrain.ExtractContents(value) == PyramidDecorRules.Index ||
                    !BlocksManager.Blocks[Terrain.ExtractContents(value)].IsPlacementTransparent);
            if (!hit.HasValue || hit.Value.Distance > reach ||
                Terrain.ExtractContents(hit.Value.Value) != PyramidDecorRules.Index) return false;
            int data = Terrain.ExtractData(hit.Value.Value);
            return PyramidMonuments.IsMonument(data) && PyramidDecorRules.Kind(data) == kind &&
                hit.Value.CellFace.Point - PyramidMonuments.Offset(kind, PyramidMonuments.Part(data)) == root;
        }

        /// <inheritdoc/>
        public override void OnBlockRemoved(int value, int newValue, int x, int y, int z)
        {
            if (CommonLib.WorkType == WorkType.Client || removingMonument) return;
            int data = Terrain.ExtractData(value);
            if (!PyramidMonuments.IsMonument(data)) return;
            int kind = PyramidDecorRules.Kind(data), removedPart = PyramidMonuments.Part(data);
            Point3 root = new Point3(x, y, z) - PyramidMonuments.Offset(kind, removedPart);
            removingMonument = true;
            try
            {
                for (int part = 0; part < PyramidMonuments.Size(kind); part++)
                {
                    Point3 point = root + PyramidMonuments.Offset(kind, part);
                    if (part != removedPart && Matches(point, kind, part))
                        SubsystemTerrain.ChangeCell(point.X, point.Y, point.Z, 0);
                }
            }
            finally { removingMonument = false; }
        }

        private bool Matches(Point3 point, int kind, int part)
        {
            int value = SubsystemTerrain.Terrain.GetCellValue(point.X, point.Y, point.Z);
            return Terrain.ExtractContents(value) == PyramidDecorRules.Index &&
                (Terrain.ExtractData(value) & ~PyramidDecorRules.StateBit) == PyramidMonuments.Data(kind, part);
        }
    }
}
