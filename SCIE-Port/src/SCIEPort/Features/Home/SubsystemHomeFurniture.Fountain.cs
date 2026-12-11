using System.Collections.Generic;
using Engine;
using Engine.Graphics;
using Game;
using SCIEPort.Features.Architecture;

namespace SCIEPort.Features.Home
{
    public sealed partial class SubsystemHomeFurniture
    {
        private const int FountainLimit = 16;
        private readonly HashSet<Point3> fountainPoints = new HashSet<Point3>();
        private readonly Dictionary<Point3, FountainParticles> fountainEffects = new Dictionary<Point3, FountainParticles>();

        private static bool IsFountain(int value)
            => Terrain.ExtractContents(value) == AzureArchitecture.Botanical
            && ArchitectureRules.Form(AzureArchitecture.Botanical, Terrain.ExtractData(value)) == AzureArchitecture.FountainNozzle;

        private void FountainAdded(int value, int x, int y, int z)
        {
            if (fountainPoints.Count < 512 && IsFountain(value)) fountainPoints.Add(new Point3(x, y, z));
        }

        private void RemoveFountain(Point3 point)
        {
            fountainPoints.Remove(point);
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
            if (fountainEffects.Count >= FountainLimit || fountainEffects.Count == fountainPoints.Count) return;
            SubsystemParticles particles = Project.FindSubsystem<SubsystemParticles>(false);
            if (particles == null) return;
            foreach (Point3 point in fountainPoints)
            {
                if (fountainEffects.ContainsKey(point)) continue;
                var effect = new FountainParticles(new Vector3(point.X + .5f, point.Y + .42f, point.Z + .5f));
                particles.AddParticleSystem(effect);
                fountainEffects.Add(point, effect);
                if (fountainEffects.Count >= FountainLimit) break;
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

    internal sealed class FountainParticles : ParticleSystem<Particle>
    {
        internal const float Cycle = 1.6f;
        private readonly Vector3 origin;
        private float age;

        internal FountainParticles(Vector3 origin) : base(24)
        {
            this.origin = origin;
            Texture = ContentManager.Get<Texture2D>("Textures/StormhammerEffects");
            TextureSlotsCount = 4;
            foreach (Particle drop in Particles)
            {
                drop.IsActive = true;
                drop.TextureSlot = 0;
                drop.BillboardingMode = ParticleBillboardingMode.Camera;
                drop.Size = new Vector2(.07f);
                drop.Color = new Color(173, 226, 255, 205);
            }
        }

        internal static Vector3 Offset(float t, float angle)
            => new Vector3(MathUtils.Cos(angle) * .90f * t, 2f * t - 2.12f * t * t, MathUtils.Sin(angle) * .90f * t);

        public override bool Simulate(float dt)
        {
            age = (age + MathUtils.Clamp(dt, 0f, .1f)) % Cycle;
            for (int i = 0; i < Particles.Length; i++)
            {
                float t = (age + (i / 8) * (Cycle / 3f)) % Cycle;
                Particles[i].Position = origin + Offset(t, 2f * MathUtils.PI * (i % 8) / 8f);
            }
            return false;
        }
    }
}
