using System.Collections.Generic;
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
        }

        /// <inheritdoc/>
        public override void OnBlockModified(int value, int oldValue, int x, int y, int z)
        {
            base.OnBlockModified(value, oldValue, x, y, z);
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
            if (!fountainsDirty) return;
            SubsystemParticles particles = Project.FindSubsystem<SubsystemParticles>(false);
            if (particles == null) return;
            fountainsDirty = false;
            Terrain terrain = SubsystemTerrain.Terrain;
            // Release obsolete streams before applying the system limit. A
            // completed square replaces its four individual streams with one.
            foreach (Point3 point in fountainPoints)
            {
                if (!fountainEffects.TryGetValue(point, out FountainParticles effect)) continue;
                int quarter = FountainLayout.Quarter(terrain, point.X, point.Y, point.Z);
                if (effect.Joined ? quarter == 2 : quarter < 0) continue;
                particles.RemoveParticleSystem(effect);
                fountainEffects.Remove(point);
            }
            foreach (Point3 point in fountainPoints)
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
