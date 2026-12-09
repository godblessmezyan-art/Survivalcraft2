using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;
using Game;
using SCIEPort.Features.Architecture;

namespace SCIEPort.Features.Home
{
    public sealed partial class SubsystemHomeFurniture
    {
        private readonly HashSet<Point3> fountainPoints = new HashSet<Point3>();
        private readonly Dictionary<Point3, FountainParticles> fountainEffects = new Dictionary<Point3, FountainParticles>();
        private const int FountainLimit = 16;
        private static bool IsFountain(int value) => Terrain.ExtractContents(value) == AzureArchitecture.Botanical &&
            ArchitectureRules.Form(AzureArchitecture.Botanical, Terrain.ExtractData(value)) == 8;

        private void FountainAdded(int value, int x, int y, int z)
        {
            if (IsFountain(value) && fountainPoints.Count < 512) fountainPoints.Add(new Point3(x, y, z));
        }
        private void FountainRemoved(int value, int x, int y, int z)
        {
            if (!IsFountain(value)) return;
            var point = new Point3(x, y, z);
            fountainPoints.Remove(point);
            if (fountainEffects.TryGetValue(point, out FountainParticles effect))
            {
                Project.FindSubsystem<SubsystemParticles>(false)?.RemoveParticleSystem(effect);
                fountainEffects.Remove(point);
            }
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
            if (IsFountain(oldValue) && !IsFountain(value)) FountainRemoved(oldValue, x, y, z);
            if (IsFountain(value)) FountainAdded(value, x, y, z);
        }
        /// <inheritdoc/>
        public override void OnChunkDiscarding(TerrainChunk chunk)
        {
            var removed = new List<Point3>();
            foreach (Point3 p in fountainPoints) if ((p.X >> 4) == chunk.Coords.X && (p.Z >> 4) == chunk.Coords.Y) removed.Add(p);
            foreach (Point3 p in removed) FountainRemoved(Terrain.MakeBlockValue(AzureArchitecture.Botanical, 0, 64), p.X, p.Y, p.Z);
            base.OnChunkDiscarding(chunk);
        }
        private void UpdateFountains()
        {
            if (fountainEffects.Count >= FountainLimit || fountainEffects.Count == fountainPoints.Count) return;
            SubsystemParticles particles = Project.FindSubsystem<SubsystemParticles>(false);
            if (particles == null) return;
            foreach (Point3 p in fountainPoints)
            {
                if (fountainEffects.ContainsKey(p)) continue;
                var effect = new FountainParticles(new Vector3(p.X + .5f, p.Y + .42f, p.Z + .5f));
                particles.AddParticleSystem(effect); fountainEffects.Add(p, effect);
                if (fountainEffects.Count >= FountainLimit) break;
            }
        }
        private void ClearFountains()
        {
            SubsystemParticles particles = Project.FindSubsystem<SubsystemParticles>(false);
            foreach (FountainParticles effect in fountainEffects.Values) particles?.RemoveParticleSystem(effect);
            fountainEffects.Clear(); fountainPoints.Clear();
        }
    }

    // Visual only: a bounded particle pool, without writes to terrain or fluid simulation.
    internal sealed class FountainParticles : ParticleSystem<Particle>
    {
        internal const float Cycle = 1.6f;
        internal static Vector3 Offset(float t, float angle) => new Vector3(
            MathUtils.Cos(angle) * .9f * t, 2f * t - 2.12f * t * t,
            MathUtils.Sin(angle) * .9f * t);
        private readonly Vector3 origin;
        private float age;
        internal FountainParticles(Vector3 origin) : base(24)
        {
            this.origin = origin;
            Texture = ContentManager.Get<Texture2D>("Textures/StormhammerEffects");
            TextureSlotsCount = 4;
            foreach (Particle p in Particles)
            {
                p.IsActive = true; p.TextureSlot = 0; p.Size = new Vector2(.07f);
                p.Color = new Color(173, 226, 255, 205); p.BillboardingMode = ParticleBillboardingMode.Camera;
            }
        }
        public override bool Simulate(float dt)
        {
            age = (age + MathUtils.Clamp(dt, 0f, .1f)) % Cycle;
            for (int i = 0; i < Particles.Length; i++)
            {
                float t = (age + (i / 8) * (Cycle / 3f)) % Cycle;
                float angle = 2f * MathUtils.PI * (i % 8) / 8f;
                Particles[i].Position = origin + Offset(t, angle);
            }
            return false;
        }
    }
}
