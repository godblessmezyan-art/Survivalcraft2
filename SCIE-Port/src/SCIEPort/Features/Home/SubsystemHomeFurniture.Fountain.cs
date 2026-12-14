using System.Collections.Generic;
using Game.NetWork;
using Engine;
using Game;
using SCIEPort.Features.Architecture;

namespace SCIEPort.Features.Home
{
    public sealed partial class SubsystemHomeFurniture
    {
        private const int FountainLimit = 16;
        private readonly HashSet<Point3> fountainPoints = new HashSet<Point3>();
        private readonly Dictionary<Point3, FountainParticles> fountainEffects = new Dictionary<Point3, FountainParticles>();

        private bool fountainsDirty;
        private double refreshAt;
        private readonly List<Point3> candidates = new List<Point3>();
        private readonly List<Point3> retired = new List<Point3>();
        private Vector3 observer;
        private float Distance(Point3 p)
        {
            float dx=p.X+.5f-observer.X, dy=p.Y+.5f-observer.Y, dz=p.Z+.5f-observer.Z;
            return (dx*dx+dy*dy+dz*dz) * (fountainEffects.ContainsKey(p) ? .9f : 1f);
        }

        private static bool IsFountain(int value) => FountainLayout.IsNozzle(value);

        private void FountainAdded(int value, int x, int y, int z)
        {
            if (fountainPoints.Count < 512 && IsFountain(value) && fountainPoints.Add(new Point3(x, y, z)))
                fountainsDirty = true;
        }

        private void RemoveFountain(Point3 point)
        {
            if (fountainPoints.Remove(point)) fountainsDirty = true;
            if (!fountainEffects.TryGetValue(point, out FountainParticles effect)) return;
            Project.FindSubsystem<SubsystemParticles>(false)?.RemoveParticleSystem(effect);
            fountainEffects.Remove(point);
        }

        /// <inheritdoc/>
        public override void OnBlockGenerated(int value, int x, int y, int z, bool isLoaded)
        {
            base.OnBlockGenerated(value, x, y, z, isLoaded);
            FountainAdded(value, x, y, z);
            if (Terrain.ExtractContents(value) == HomeRules.Piano) CheckPianoLater(new Point3(x, y, z), value);
        }

        /// <inheritdoc/>
        public override void OnBlockModified(int value, int oldValue, int x, int y, int z)
        {
            base.OnBlockModified(value, oldValue, x, y, z);
            if (Terrain.ExtractContents(value) == HomeRules.Piano)
            {
                var point = new Point3(x, y, z);
                CheckPianoLater(point, oldValue);
                CheckPianoLater(point, value);
            }
            if (IsFountain(oldValue) && !IsFountain(value)) RemoveFountain(new Point3(x, y, z));
            FountainAdded(value, x, y, z);
        }

        /// <inheritdoc/>
        public override void OnChunkDiscarding(TerrainChunk chunk)
        {
            var removed = new List<Point3>();
            foreach (Point3 point in fountainPoints)
                if (point.X >> 4 == chunk.Coords.X && point.Z >> 4 == chunk.Coords.Y) removed.Add(point);
            foreach (Point3 point in removed) RemoveFountain(point);
            base.OnChunkDiscarding(chunk);
        }

        private void UpdateFountains()
        {
            if (!fountainsDirty && (fountainPoints.Count <= FountainLimit || clock.GameTime < refreshAt)) return;
            refreshAt = clock.GameTime + .5;
            var player = CommonLib.MainPlayer;
            if (player != null) observer = player.GameWidget?.ActiveCamera?.ViewPosition ?? player.ComponentBody.Position;
            SubsystemParticles particles = Project.FindSubsystem<SubsystemParticles>(false);
            if (particles == null) return;
            fountainsDirty = false;
            Terrain terrain = SubsystemTerrain.Terrain;
            candidates.Clear();
            foreach (Point3 point in fountainPoints)
            {
                int quarter = FountainLayout.Quarter(terrain, point.X, point.Y, point.Z);
                if (quarter < 0 || quarter == 2) candidates.Add(point);
            }
            if (candidates.Count > FountainLimit)
            {
                candidates.Sort((a,b) => Distance(a).CompareTo(Distance(b)));
                candidates.RemoveRange(FountainLimit, candidates.Count - FountainLimit);
            }
            retired.Clear();
            foreach (var pair in fountainEffects)
            {
                Point3 point = pair.Key;
                if (!candidates.Contains(point) ||
                    pair.Value.Joined != (FountainLayout.Quarter(terrain, point.X, point.Y, point.Z) == 2))
                    retired.Add(point);
            }
            foreach (Point3 point in retired)
            {
                particles.RemoveParticleSystem(fountainEffects[point]);
                fountainEffects.Remove(point);
            }
            foreach (Point3 point in candidates)
            {
                if (fountainEffects.Count >= FountainLimit) break;
                if (fountainEffects.ContainsKey(point)) continue;
                int quarter = FountainLayout.Quarter(terrain, point.X, point.Y, point.Z);
                if (quarter >= 0 && quarter != 2) continue;
                var effect = new FountainParticles(terrain, point, quarter == 2);
                particles.AddParticleSystem(effect);
                fountainEffects.Add(point, effect);
            }
        }

        private void ClearFountains()
        {
            if (fountainEffects.Count > 0)
            {
                SubsystemParticles particles = Project.FindSubsystem<SubsystemParticles>(false);
                foreach (FountainParticles effect in fountainEffects.Values) particles?.RemoveParticleSystem(effect);
            }
            fountainEffects.Clear();
            fountainPoints.Clear();
        }
    }
}
