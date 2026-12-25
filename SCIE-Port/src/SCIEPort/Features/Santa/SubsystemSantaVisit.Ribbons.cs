#pragma warning disable CS1591
using System.Collections.Generic;
using Engine;
using Engine.Graphics;
using Game;
using SCIEPort.Features.Home;
using SCIEPort.Features.Stormhammer;

namespace SCIEPort.Features.Santa
{
    public sealed partial class SubsystemSantaVisit
    {
        private sealed class Burst
        {
            internal Vector3 Center;
            internal float Age;
        }

        private static readonly Color[] RibbonColors =
        {
            new Color(247, 44, 72), new Color(255, 203, 62), new Color(49, 213, 142),
            new Color(255, 241, 186), new Color(89, 185, 255)
        };
        private static readonly int[] RibbonOrders = { 104 };
        private readonly Queue<Point3> pendingRibbons = new Queue<Point3>();
        private readonly List<Burst> ribbons = new List<Burst>(8);
        private readonly PrimitivesRenderer3D ribbonRenderer = new PrimitivesRenderer3D();
        public int[] DrawOrders => RibbonOrders;

        internal void QueueRibbons(Point3 point)
        {
            if (!HomeSeatRules.Valid(point)) return;
            lock (pendingRibbons)
                if (pendingRibbons.Count < 8) pendingRibbons.Enqueue(point);
        }

        private void UpdateRibbons(float dt)
        {
            for (int i = ribbons.Count - 1; i >= 0; i--)
                if ((ribbons[i].Age += dt) >= 1.5f) ribbons.RemoveAt(i);
            lock (pendingRibbons)
            {
                while (pendingRibbons.Count > 0)
                {
                    Point3 p = pendingRibbons.Dequeue();
                    if (ribbons.Count == 8) ribbons.RemoveAt(0);
                    ribbons.Add(new Burst { Center = new Vector3(p.X + .5f, p.Y + .47f, p.Z + .5f) });
                }
            }
        }

        // Short, twisting strips with a ballistic launch and a fluttering tail.
        private static Vector3 Strand(Vector3 origin, int i, float t, float along, out Vector3 halfWidth)
        {
            float angle = i * 2.39996f;
            Vector3 radial = new Vector3(MathUtils.Cos(angle), 0, MathUtils.Sin(angle));
            Vector3 tangent = new Vector3(-radial.Z, 0, radial.X);
            float phase = i * 1.77f + 9f * t + 7f * along;
            float spread = (1.25f + .27f * (i % 5)) * t / (1f + .84f * t);
            float height = (3.45f + .33f * (i % 4)) * t - 3.55f * t * t;
            float length = MathUtils.Saturate(t * 7f);
            halfWidth = .018f * (tangent * MathUtils.Cos(phase) + radial * MathUtils.Sin(phase));
            return origin + radial * spread + tangent * (.065f * length * MathUtils.Sin(phase))
                + Vector3.UnitY * MathUtils.Max(-.445f, height - .38f * along * length);
        }

        public void Draw(Camera camera, int drawOrder)
        {
            if (ribbons.Count == 0) return;
            int tier = MathUtils.Clamp((int)StormhammerOptions.Quality, 0, 2);
            int count = StormhammerOptions.ReducedFlashes ? 8 : 10 + 4 * tier;
            FlatBatch3D batch = ribbonRenderer.FlatBatch(0, DepthStencilState.DepthRead, RasterizerState.CullNone,
                BlendState.NonPremultiplied);
            foreach (Burst burst in ribbons)
            {
                if (Vector3.DistanceSquared(camera.ViewPosition, burst.Center) > 32f * 32f) continue;
                float age = burst.Age;
                byte alpha = (byte)(MathUtils.Saturate((1.5f - age) * 2.1f) * 245);
                for (int i = 0; i < count; i++)
                {
                    Color color = RibbonColors[i % RibbonColors.Length];
                    color.A = alpha;
                    Vector3 a = Strand(burst.Center, i, age, 0, out Vector3 width);
                    for (int k = 1; k <= 6; k++)
                    {
                        Vector3 b = Strand(burst.Center, i, age, k / 6f, out Vector3 end);
                        batch.QueueQuad(a - width, a + width, b + end, b - end, color);
                        a = b;
                        width = end;
                    }
                }
            }
            ribbonRenderer.Flush(camera.ViewProjectionMatrix);
        }
    }
}
