using Engine;
using Engine.Graphics;
using Game;
using SCIEPort.Features.Architecture;

namespace SCIEPort.Features.Home
{
    // The geometry is queued into the native particle pass. No sprites, fluid
    // cells or per-drop particle systems are needed.
    internal sealed class FountainParticles : ParticleSystemBase
    {
        private const int Spouts = 8;
        private const float Turn = 2f * MathUtils.PI;
        private static readonly Vector3[] Directions = MakeDirections();
        private readonly Terrain terrain;
        private readonly Vector3 center;
        private readonly float scale;
        private readonly float[] surface = new float[Spouts * 2];
        private float age, refresh, light;
        private bool marbleBase;
        private readonly float[] tiles = new float[64];
        private Vector3 eye, right;
        private FlatBatch3D batch;
        internal readonly bool Joined;

        internal FountainParticles(Terrain terrain, Point3 point, bool joined)
        {
            this.terrain = terrain;
            Joined = joined;
            scale = joined ? 1f : .5f;
            center = new Vector3(point.X + scale, point.Y, point.Z + scale);
            age = ((point.X * 11 + point.Z * 7) & 63) * .112f;
            SamplePool();
        }

        private static Vector3[] MakeDirections()
        {
            var directions = new Vector3[32];
            for (int i = 0; i < directions.Length; i++)
                directions[i] = new Vector3(MathUtils.Cos(i * Turn / 32), 0, MathUtils.Sin(i * Turn / 32));
            return directions;
        }

        private Vector3 Landing(int i)
        {
            bool spill = i >= Spouts;
            return center + Directions[(i % Spouts) * 4 + (spill ? 2 : 0)] * ((spill ? 1.69f : 2.97f) * scale);
        }

        private void SamplePool()
        {
            int cx = Terrain.ToCell(center.X), cz = Terrain.ToCell(center.Z);
            marbleBase = Joined;
            for (int dz = -1; dz <= 0 && marbleBase; dz++)
            for (int dx = -1; dx <= 0; dx++)
                if (terrain.GetCellContents(cx + dx, (int)center.Y - 1, cz + dz) != MarbleBlock.Index)
                    marbleBase = false;

            // One bounded height cache drives both reflections and impacts.
            int radius = Joined ? 4 : 2;
            for (int z = -radius; z < radius; z++)
            for (int x = -radius; x < radius; x++)
            {
                int tile = (z + 4) * 8 + x + 4;
                tiles[tile] = float.NaN;
                for (int y = (int)center.Y; y >= center.Y - 3 && y >= 0; y--)
                {
                    int value = terrain.GetCellValue(cx + x, y, cz + z);
                    if (Terrain.ExtractContents(value) == 0) continue;
                    if (FountainLayout.IsPool(value)) tiles[tile] = y + FountainLayout.Surface;
                    break;
                }
            }
            for (int i = 0; i < surface.Length; i++)
            {
                Vector3 p = Landing(i);
                surface[i] = tiles[(Terrain.ToCell(p.Z) - cz + 4) * 8 + Terrain.ToCell(p.X) - cx + 4];
            }
            refresh = .45f;
        }

        public override bool Simulate(float dt)
        {
            dt = MathUtils.Clamp(dt, 0, .1f);
            age = (age + dt) % 128f;
            refresh -= dt;
            if (refresh <= 0) SamplePool();
            return false;
        }

        public override void Draw(Camera camera)
        {
            float d2 = (camera.ViewPosition - center).LengthSquared();
            if (d2 > 54 * 54 || !camera.ViewFrustum.Intersection(new BoundingSphere(center, 4f))) return;
            var renderer = SubsystemParticles.PrimitivesRenderer;
            int layer = 0;
            FlatBatch3D water;
            // Engine flat batches use ushort indices, shared across all visible systems.
            do water = renderer.FlatBatch(layer++, DepthStencilState.DepthRead, RasterizerState.CullNone, BlendState.NonPremultiplied);
            while (water.TriangleVertices.Count > 56000);
            int sky = terrain.GetCellLight(Terrain.ToCell(center.X), (int)center.Y + 1, Terrain.ToCell(center.Z));
            Queue(water, camera.ViewPosition, camera.ViewRight, d2 < 18 * 18, .28f + .048f * sky);
        }

        internal void Queue(FlatBatch3D water, Vector3 viewPosition, Vector3 viewRight, bool near, float brightness)
        {
            batch = water;
            eye = viewPosition;
            right = viewRight;
            light = brightness;
            if (marbleBase) Plinth(near);
            if (near) Reflections();

            // Central aerated plume. Jets return to the crown rather than
            // disappearing at their apex. Individual streams crest out of phase.
            for (int i = 0; i < (near ? 9 : 5); i++)
            {
                Vector3 d = Directions[(i * 13) % 32];
                float head = (i == 0 ? 2.12f : 1.56f - .12f * (i % 5)) + .075f * MathUtils.Sin(age * 3 + i);
                Vector3 source = center + Vector3.UnitY * FountainLayout.Outlet + d * (.036f * scale);
                Vector3 end = center + Vector3.UnitY * FountainLayout.Crown + d * ((.23f + .04f * (i % 3)) * scale);
                Jet(source, end, head * scale, (i == 0 ? .065f : .031f) * scale, i, near ? 12 : 7, near, false);
            }

            for (int i = 0; i < surface.Length; i++)
            {
                bool spill = i >= Spouts;
                Vector3 target = Landing(i);
                Vector3 d = Vector3.Normalize(target - center);
                float phase = age * 2.5f + i * 4.33f;
                bool pool = !float.IsNaN(surface[i]);
                target.Y = pool ? surface[i] : center.Y;
                Vector3 source = center + d * ((spill ? .78f : .65f) * scale) + Vector3.UnitY * (spill ? FountainLayout.Lip : .64f);
                if (spill)
                {
                    // A short sheet over each scallop, and a second one from
                    // the upper bowl into the lower bowl.
                    Vector3 top = center + d * (.32f * scale) + Vector3.UnitY * FountainLayout.Crown;
                    Jet(top, source, .036f, .056f * scale, i, near ? 6 : 4, near, true);
                }
                float rise = spill ? .042f : (.85f + .21f * (i % 2) + .036f * MathUtils.Sin(phase)) * scale;
                Jet(source, target, rise, (spill ? .105f : .04f) * scale, i, near ? (spill ? 10 : 18) : 7, near, spill);
                if (pool && near) Impact(target, i);
            }
            batch = null;
        }

        // Decorative facing for the four existing marble blocks in the palace.
        // Only draw on the visible sides and keep the original terrain untouched.
        private void Plinth(bool detail)
        {
            Color enamel = Tint(40, 79, 122, 255), gilt = Tint(220, 171, 90, 255);
            Color high = Tint(255, 229, 164, 255), shade = Tint(107, 95, 80, 232);
            for (int i = 0; i < 32; i += 8)
            {
                Vector3 n = Directions[i], axis = Directions[(i + 8) % 32];
                if (Vector3.Dot(eye - center, n) < 1f) continue;
                Vector3 origin = center + n * 1.013f - Vector3.UnitY;
                void Band(float u, float v, float half, float h, Color color)
                {
                    Vector3 p = origin + axis * u + Vector3.UnitY * v, w = axis * half, rise = Vector3.UnitY * h;
                    batch.QueueQuad(p - w, p + w, p + w + rise, p - w + rise, color);
                }
                Band(0, .773f, 1, .205f, shade);
                Band(0, .815f, 1, .122f, enamel);
                Band(0, .94f, 1, .038f, high);
                Band(0, .79f, 1, .025f, gilt);
                Band(0, .025f, 1, .133f, enamel);
                Band(0, .158f, 1, .036f, gilt);
                if (!detail) continue;
                SideTrim(-1);
                SideTrim(1);
                void SideTrim(int sign)
                {
                    Band(sign * .875f, .19f, .04f, .6f, gilt);
                    Band(sign * .85f, .19f, .008f, .6f, high);
                    Band(sign * .55f, .49f, .24f, .024f, gilt);
                    Band(sign * .55f, .458f, .15f, .01f, shade);
                }
                Vector3 mid = origin + Vector3.UnitY * .49f;
                Vector3 Ray(int k) => axis * Directions[k].X + Vector3.UnitY * Directions[k].Z;
                for (int j = 0; j < 32; j += 2)
                {
                    Vector3 a = Ray(j), b = Ray((j + 2) % 32);
                    batch.QueueQuad(mid + a * .246f, mid + b * .246f, mid + b * .286f, mid + a * .286f,
                        j < 16 ? high : gilt);
                    batch.QueueTriangle(mid, mid + a * .248f, mid + b * .248f, enamel);
                    batch.QueueTriangle(mid, mid + a * (j % 4 == 0 ? .216f : .09f),
                        mid + b * (j % 4 == 0 ? .09f : .216f), j % 4 == 0 ? high : gilt);
                }
            }
        }

        private void Reflections()
        {
            int radius = Joined ? 4 : 2;
            for (int z = -radius; z < radius; z++)
            for (int x = -radius; x < radius; x++)
            {
                int k = (z + 4) * 8 + x + 4;
                if (float.IsNaN(tiles[k])) continue;
                Vector3 p = new Vector3(Terrain.ToCell(center.X) + x, tiles[k] + .006f, Terrain.ToCell(center.Z) + z);
                for (int j = 0; j < 3; j++)
                {
                    float phase = age * (1.7f + .29f * j) + k * 5.33f + j * 7.7f;
                    float strength = .5f + .5f * MathUtils.Sin(phase);
                    Vector3 mid = p + new Vector3(.5f + .19f * MathUtils.Cos(phase * .51f), 0,
                        .18f + .31f * j + .105f * MathUtils.Sin(phase * .71f));
                    Vector3 w = new Vector3(.07f + .22f * strength, 0, .055f * MathUtils.Sin(phase * .36f));
                    Vector3 h = Vector3.UnitZ * (.012f + .034f * strength);
                    batch.QueueQuad(mid - w, mid + h, mid + w, mid - h, Tint(218, 253, 255, (int)(91 * strength * strength)));
                }
            }
        }

        // Constant gravitational acceleration. The launch and descent times
        // are proportional to the square roots of the rise and fall distances.
        internal static Vector3 Arc(Vector3 start, Vector3 end, float rise, float t)
        {
            float flight = MathUtils.Sqrt(rise) + MathUtils.Sqrt(MathUtils.Max(0, rise + start.Y - end.Y));
            return Vector3.Lerp(start, end, t) + Vector3.UnitY * (flight * flight * t * (1 - t));
        }

        private void Jet(Vector3 start, Vector3 end, float rise, float width, int seed, int count, bool detail, bool sheet)
        {
            float phase = seed * 2.4f - age * 10f;
            Vector3 p = start, edge = Vector3.Zero;
            for (int j = 1; j <= count; j++)
            {
                float t = j / (float)count;
                Vector3 q = Arc(start, end, rise, t);
                Vector3 side = Vector3.Cross(q - p, eye - p);
                side = side.LengthSquared() > .000001f ? Vector3.Normalize(side) : right;
                if (Vector3.Dot(side, edge) < 0) side = -side;
                float glint = .5f + .5f * MathUtils.Sin(phase + 18f * t);
                Vector3 next = side * (width * (1f - .47f * t + .12f * glint));
                if (j == 1) edge = side * width;
                batch.QueueQuad(p-edge, p+edge, q+next, q-next,
                    Tint(108, 201, 227, (sheet ? 69 : 122) + (int)(47 * glint)));
                if (detail)
                {
                    batch.QueueQuad(p+edge*.22f, p+edge*.73f, q+next*.73f, q+next*.22f,
                        Tint(224, 250, 255, 55 + (int)(140 * glint)));
                }
                p = q;
                edge = next;
            }
            if (!detail) return;
            // Free droplets separate from the stream toward the end of flight.
            for (int k = 0; k < (sheet ? 4 : 7); k++)
            {
                float t = .3f + .7f * Fraction(age * (.81f + .047f * k) + seed * .31f + k * .397f);
                Vector3 offset = Directions[(seed * 3 + k * 13) % 32] * (scale * (.06f + .033f * (k % 4)));
                Vector3 pos = Arc(start, end + offset, rise * (1.02f + .022f * k), t);
                Drop(pos, (.009f + .004f * (k % 3)) * scale, .014f + t * .027f, 175);
            }
        }

        private void Impact(Vector3 pos, int seed)
        {
            pos.Y += .015f;
            float clock = age * 1.43f + seed * .59f;
            for (int j = 0; j < 2; j++)
            {
                float t = Fraction(clock + j * .5f);
                float radius = (.074f + t * .42f) * scale;
                float inner = radius - .028f * scale * (1f - t * .7f);
                Color foam = Tint(203, 249, 255, (int)(154 * (1 - t)));
                for (int k = 0; k < 32; k += 2)
                {
                    Vector3 a = Directions[k], b = Directions[(k + 2) % 32];
                    batch.QueueQuad(pos + a * inner, pos + a * radius, pos + b * radius, pos + b * inner, foam);
                }
            }
            for (int k = 0; k < 9; k++)
            {
                float t = Fraction(clock * (1.8f + k * .086f) + k * .643f);
                Vector3 d = Directions[(k * 7 + seed) % 32];
                float lift = (.084f + .043f * (k % 4)) * scale;
                Drop(pos + d * (.31f * t * scale) + Vector3.UnitY * (4 * lift * t * (1 - t)),
                    (.029f - .016f * t) * scale, .038f * scale, (int)(222 - t * 128));
            }
        }

        private void Drop(Vector3 p, float radius, float height, int alpha)
        {
            Vector3 w = right * radius, h = Vector3.UnitY * height;
            batch.QueueQuad(p - w, p + h, p + w, p - h * .73f, Tint(216, 246, 255, alpha));
        }

        private Color Tint(int r, int g, int b, int alpha)
            => new Color((int)(r * light), (int)(g * light), (int)(b * light), alpha);

        private static float Fraction(float t) => t - MathUtils.Floor(t);
    }
}
