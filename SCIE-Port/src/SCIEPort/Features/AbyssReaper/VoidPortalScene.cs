using System;
using Engine;
using Engine.Graphics;
using Game;
using SCIEPort.Features.Stormhammer;

namespace SCIEPort.Features.AbyssReaper
{
    // All positions below are relative to the eye. No textures, lights or terrain edits per gate.
    internal sealed class VoidPortalScene : IDisposable
    {
        private const float Tau = (float)(2 * Math.PI);
        private const float Lifetime = .8f;
        private readonly PrimitivesRenderer3D renderer = new PrimitivesRenderer3D();
        private readonly int quality;
        private readonly VoidPortalRegistry.Portal[] visible = new VoidPortalRegistry.Portal[24];
        private readonly float[] distances = new float[24];
        private readonly Wave[] waves = new Wave[16];
        private int nextWave;
        private FlatBatch3D core, light;

        private struct Wave
        {
            internal Guid Gate;
            internal double Birth;
            internal Vector3? Landing;
        }

        internal VoidPortalScene(int quality) { this.quality = VoidSkillRules.Quality(quality); }

        internal void Pulse(Guid gate, double now, Vector3? landing = null)
        {
            waves[nextWave] = new Wave { Gate = gate, Birth = now, Landing = landing };
            nextWave = (nextWave + 1) % waves.Length;
        }

        // Retain the nearest gates when several dozen share the view. Draw back to front.
        private int Collect(Camera camera, VoidPortalRegistry registry)
        {
            int count = 0;
            foreach (var portal in registry.Records)
            {
                if (!portal.Active) continue;
                Vector3 offset = Center(portal) - camera.ViewPosition;
                float d = offset.LengthSquared();
                if (d > 64 * 64 || Vector3.Dot(offset, camera.ViewDirection) < -2.5f) continue;
                if (count == visible.Length && d >= distances[count - 1]) continue;
                int at = Math.Min(count, visible.Length - 1);
                while (at > 0 && distances[at - 1] > d)
                {
                    distances[at] = distances[at - 1];
                    visible[at] = visible[at - 1];
                    at--;
                }
                visible[at] = portal;
                distances[at] = d;
                if (count < visible.Length) count++;
            }
            return count;
        }

        internal void Draw(Camera camera, VoidPortalRegistry registry, VoidPortalRoutes routes, double now)
        {
            if (registry == null || registry.Count == 0) return;
            int count = Collect(camera, registry);
            if (count == 0) return;
            Guid viewer = camera.GameWidget?.PlayerData?.ComponentPlayer?.PlayerGuid ?? Guid.Empty;
            bool reduced = StormhammerOptions.ReducedFlashes;
            try
            {
                core = renderer.FlatBatch(-2, DepthStencilState.DepthRead, RasterizerState.CullNone, BlendState.Opaque);
                light = renderer.FlatBatch(-1, DepthStencilState.DepthRead, RasterizerState.CullNone, BlendState.NonPremultiplied);
                for (int i = count - 1; i >= 0; i--)
                {
                    var gate = visible[i];
                    bool linked = routes.Destination(viewer, gate.Id) != Guid.Empty;
                    int detail = distances[i] > 28 * 28 ? -1 : i < 6 ? quality : 0;
                    DrawGate(gate, camera.ViewPosition, linked, detail, now, reduced);
                }
                renderer.Flush(camera.ViewMatrix.OrientationMatrix * camera.ProjectionMatrix);
            }
            finally
            {
                renderer.Clear();
                Array.Clear(visible, 0, count);
            }
        }

        private static Vector3 Center(VoidPortalRegistry.Portal gate) => new Vector3(gate.X, gate.Y + 2f, gate.Z);
        private static Vector3 Oval(Vector3 side, float angle)
            => side * (1.35f * (float)Math.Cos(angle)) + Vector3.UnitY * (1.85f * (float)Math.Sin(angle));

        private void Strip(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color inner, Color outer)
        {
            light.QueueTriangle(a, b, c, inner, inner, outer);
            light.QueueTriangle(a, c, d, inner, outer, outer);
        }

        private void DrawGate(VoidPortalRegistry.Portal gate, Vector3 eye, bool linked, int detail, double now, bool reduced)
        {
            Vector3 center = Center(gate) - eye;
            Vector3 side = gate.Facing == 0 ? Vector3.UnitX : Vector3.UnitZ;
            Vector3 normal = Vector3.Cross(side, Vector3.UnitY);
            if (Vector3.Dot(normal, center) > 0) normal = -normal;
            int n = detail < 0 ? 12 : VoidSkillRules.VfxSegments(detail, 16, 24, 32);
            float phase = (float)(now % (Tau * 20)) + (gate.Id.GetHashCode() & 255) * (Tau / 256f);
            float near = linked ? MathUtils.Saturate(1f - center.LengthSquared() / 25f) : 0;
            float pulse = 0;
            for (int i = 0; i < waves.Length; i++)
            {
                if (waves[i].Gate != gate.Id) continue;
                float age = (float)(now - waves[i].Birth) / Lifetime;
                if (age < 0 || age >= 1) continue;
                pulse = Math.Max(pulse, (float)Math.Sin(age * Math.PI));
                if (waves[i].Landing.HasValue && detail >= 0)
                    LandingRing(waves[i].Landing.Value - eye, age, n, reduced);
            }
            float energy = (.32f * near + .65f * pulse) * (reduced ? .32f : 1f);
            Color accent = linked ? new Color(91, 224, 252) : new Color(174, 92, 224);
            Color edge = Color.Lerp(accent, new Color(245, 232, 255), energy);
            Color abyss = new Color(4, 2, 15);
            Color rim = linked ? new Color(51, 30, 125) : new Color(42, 14, 74);
            Color haze = new Color(142, 65, 245, reduced ? 55 : 95);
            Color clear = new Color(91, 36, 205, 0);
            Vector3 prev = Oval(side, 0);
            for (int i = 1; i <= n; i++)
            {
                float angle = Tau * i / n;
                Vector3 next = Oval(side, angle);
                Vector3 a = center + prev, b = center + next;
                core.QueueTriangle(center, a, b, abyss, rim, rim);
                // The dark throat, luminous lip and outer bevel sit at different depths.
                Strip(center + prev * .68f, center + next * .68f, b, a, clear, haze);
                Strip(center + prev * .965f, center + next * .965f, b, a, edge, new Color(130, 62, 220));
                if (detail >= 0)
                {
                    Vector3 c = b + next * .045f + normal * .085f;
                    Vector3 d = a + prev * .045f + normal * .085f;
                    Strip(a, b, c, d, new Color(34, 13, 60), new Color(99, 60, 151));
                    Strip(d, c, center + next * 1.13f, center + prev * 1.13f, haze, clear);
                    if (i % 4 != 0)
                    {
                        Vector3 cap = Vector3.Lerp(d, c, .78f);
                        Strip(d, cap, cap - next * .014f, d - prev * .014f, edge, edge);
                    }
                    else
                    {
                        Vector3 tangent = Vector3.Normalize(next - prev);
                        Vector3 gem = d + normal * .045f;
                        light.QueueTriangle(gem - tangent * .075f, gem + tangent * .075f, gem + prev * .051f, edge);
                        light.QueueTriangle(gem - tangent * .075f, gem + tangent * .075f, gem - prev * .11f, new Color(237, 201, 255), edge, edge);
                    }
                }
                prev = next;
            }
            if (detail < 0) return;
            Vortex(center, side, normal, phase, detail, linked, energy, edge, reduced);
        }

        private void Vortex(Vector3 center, Vector3 side, Vector3 normal, float phase, int detail, bool linked, float energy, Color edge, bool reduced)
        {
            int steps = VoidSkillRules.VfxSegments(detail, 7, 11, 15);
            float turn = phase * (linked ? .65f : .25f);
            int arms = linked ? 3 : 2;
            Vector3 throat = center - normal * (.19f + .09f * energy);
            Color trail = new Color(125, 45, 221, 0);
            Color crest = Color.Lerp(new Color(133, 52, 233), edge, .35f + .44f * energy);
            crest.A = (byte)(reduced ? 78 : linked ? 154 : 98);
            for (int arm = 0; arm < arms; arm++)
            {
                float angle = turn + arm * Tau / arms;
                Vector3 left = throat, right = throat;
                for (int i = 0; i <= steps; i++)
                {
                    float t = (float)i / steps;
                    Vector3 ray = Oval(side, angle + t * 4.6f);
                    float width = .105f * (float)Math.Sin(Math.PI * t);
                    Vector3 point = Vector3.Lerp(throat, center, t) + ray * (.09f + t * .86f);
                    Vector3 outer = point + ray * width;
                    if (i > 0) Strip(left, point, outer, right, crest, trail);
                    left = point;
                    right = outer;
                }
            }
            // Small double-ended shards spiral into the opening from both sides.
            int shards = VoidSkillRules.VfxSegments(detail, 5, 10, 16);
            for (int i = 0; i < shards; i++)
            {
                float t = i * .618034f + phase * (linked ? 2f : 1f) / Tau;
                t -= (float)Math.Floor(t);
                Vector3 ray = Oval(side, i * 2.4f + turn + t * 1.8f);
                Vector3 point = center + ray * (1.08f - .94f * t) + normal * ((i % 2 == 0 ? .43f : -.43f) * (1f - t));
                float size = (.018f + .009f * (i % 3)) * (float)Math.Sin(Math.PI * t);
                Vector3 h = side * size, v = Vector3.UnitY * (size * (1.7f + energy));
                light.QueueTriangle(point - h, point + h, point + v, edge);
                light.QueueTriangle(point - h, point + h, point - v, new Color(153, 91, 233));
            }
        }

        private void LandingRing(Vector3 feet, float age, int n, bool reduced)
        {
            Vector3 center = feet + Vector3.UnitY * .06f;
            float fade = 1f - age;
            float radius = .25f + 1.95f * (1f - fade * fade);
            Color line = new Color(129, 219, 255, (int)((reduced ? 76 : 182) * fade));
            Color clear = new Color(122, 55, 228, 0);
            Vector3 prev = Vector3.UnitX;
            for (int i = 1; i <= n; i++)
            {
                float angle = Tau * i / n;
                Vector3 next = new Vector3((float)Math.Cos(angle), 0, (float)Math.Sin(angle));
                if (i % 4 != 0)
                    Strip(center + prev * radius, center + next * radius,
                        center + next * (radius - .23f), center + prev * (radius - .23f), line, clear);
                prev = next;
            }
        }

        public void Dispose()
        {
            renderer.Clear();
            Array.Clear(waves, 0, waves.Length);
            Array.Clear(visible, 0, visible.Length);
        }
    }
}
