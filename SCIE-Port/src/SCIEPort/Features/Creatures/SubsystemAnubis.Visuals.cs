#pragma warning disable CS1591
using Engine;
using Engine.Graphics;
using Game;
using SCIEPort.Features.Stormhammer;

namespace SCIEPort.Features.Creatures
{
    public sealed partial class SubsystemAnubis
    {
        private readonly PrimitivesRenderer3D renderer = new PrimitivesRenderer3D();
        private static readonly int[] Orders = { 104 };
        private static readonly Color Gold = new Color(255, 187, 56, 222);
        private static readonly Color Ember = new Color(255, 57, 35, 212);
        private static readonly Color Spirit = new Color(68, 255, 236, 226);
        public int[] DrawOrders => Orders;

        private static Vector3 Radial(float a) => new Vector3(MathUtils.Cos(a), 0, MathUtils.Sin(a));

        private static void Crystal(FlatBatch3D batch, Vector3 point, float radius, float angle, Color color)
        {
            Vector3 up = Vector3.UnitY * radius * 1.55f;
            Vector3 p = Radial(angle) * radius, q = Radial(angle + 1.570796f) * radius;
            for (int i = 0; i < 4; i++)
            {
                batch.QueueTriangle(point + p, point + q, point + up, color);
                batch.QueueTriangle(point + p, point + q, point - up, Gold);
                Vector3 next = -p;
                p = q;
                q = next;
            }
        }

        private static void Ring(FlatBatch3D batch, Vector3 center, float radius, float angle, int count, Color color)
        {
            Vector3 p = Radial(angle);
            for (int j = 1; j <= count; j++)
            {
                Vector3 q = Radial(angle + j * (6.283185f / count));
                batch.QueueQuad(center + p * radius, center + q * radius,
                    center + q * (radius - .105f), center + p * (radius - .105f), color);
                if (j % 3 == 0)
                    batch.QueueTriangle(center + p * radius, center + q * radius,
                        center + (p + q) * (.39f * radius) + Vector3.UnitY * .28f, Gold);
                p = q;
            }
        }

        private static void GlowDisc(FlatBatch3D batch, Vector3 center, Vector3 right, Vector3 up,
            float radius, Color core, Color edge, int segments = 12)
        {
            Vector3 previous = center + right * radius;
            for (int i = 1; i <= segments; i++)
            {
                float a = i * (6.283185f / segments);
                Vector3 next = center + (right * MathUtils.Cos(a) + up * MathUtils.Sin(a)) * radius;
                batch.QueueTriangle(center, previous, next, core, edge, edge);
                previous = next;
            }
        }

        private static void QueueEyeGlow(FlatBatch3D batch, ComponentAnubisChase boss, Camera camera, double now, bool rage)
        {
            ComponentAnubisModel model = boss.Entity?.FindComponent<ComponentAnubisModel>(false);
            if (model == null || !model.IsVisibleForCamera || model.Model == null ||
                model.AbsoluteBoneTransformsForCamera == null) return;
            ModelBone head = model.Model.FindBone("Head", false);
            if (head == null || head.Index >= model.AbsoluteBoneTransformsForCamera.Length) return;
            Matrix world = model.AbsoluteBoneTransformsForCamera[head.Index] * camera.InvertedViewMatrix;
            Vector3 right = Vector3.Normalize(camera.InvertedViewMatrix.Right);
            Vector3 up = Vector3.Normalize(camera.InvertedViewMatrix.Up);
            float pulse = .8f + .2f * MathUtils.Sin((float)(now * (rage ? 7.2 : 3.4)) + boss.Entity.EntityId * .61f);
            float scale = pulse * (rage ? 1.32f : 1f);
            for (int side = -1; side <= 1; side += 2)
            {
                Vector3 eye = Vector3.Transform(new Vector3(side * .196f, .242f, .248f), world);
                GlowDisc(batch, eye, right, up, .24f * scale, new Color(255, 18, 6, 80), new Color(255, 18, 6, 0));
                GlowDisc(batch, eye, right, up, .115f * scale, new Color(255, 62, 28, 205), new Color(255, 24, 8, 0));
                GlowDisc(batch, eye, right, up, .05f * scale, new Color(255, 205, 150, 255), new Color(255, 48, 16, 40), 10);
            }
        }

        public void Draw(Camera camera, int drawOrder)
        {
            if (Bosses.Count == 0) return;
            int tier = MathUtils.Clamp((int)StormhammerOptions.Quality, 0, 2);
            int sides = 18 + 6 * tier;
            double now = time.GameTime;
            float angle = (float)(now % 628.31853) * 2f;
            var batch = renderer.FlatBatch(0, DepthStencilState.DepthRead, RasterizerState.CullNone, BlendState.NonPremultiplied);
            var glowBatch = renderer.FlatBatch(1, DepthStencilState.DepthRead, RasterizerState.CullNone, BlendState.Additive);
            int visible = 0;
            foreach (var boss in Bosses)
            {
                if (!boss.Alive || Vector3.DistanceSquared(boss.Position, camera.ViewPosition) > 52 * 52) continue;
                bool rage = boss.Fraction > 0 && boss.Fraction <= .5f;
                QueueEyeGlow(glowBatch, boss, camera, now, rage);
                // Preserve cast warnings even if a crowd of idle summons fills the cosmetic budget.
                bool ornament = ++visible <= 4 + tier * 2;
                if (!ornament && boss.Spell == 0 && boss.ImpactUntil <= now) continue;
                Color color = rage ? Ember : Spirit;
                for (int i = 0; ornament && i < 3 + tier; i++)
                {
                    float a = angle + i * 6.283185f / (3 + tier);
                    Crystal(batch, boss.Position + Radial(a) * .82f + Vector3.UnitY * (1.11f + .58f * MathUtils.Sin(a * 2)),
                        .068f, -a, color);
                }
                if (boss.Spell == ComponentAnubisChase.Mark)
                {
                    float t = boss.Progress(now);
                    Ring(batch, boss.Point, ComponentAnubisChase.Radius, angle, sides, Ember);
                    Ring(batch, boss.Point, .17f + (1f - t) * 3f, -angle, sides, Gold);
                    Crystal(batch, boss.Point + Vector3.UnitY * (2.5f - 2f * t), .18f, angle, Ember);
                }
                else if (boss.Spell == ComponentAnubisChase.Charge)
                {
                    Crystal(batch, boss.Origin + Vector3.UnitY * .29f, .24f + .19f * boss.Progress(now), -angle, color);
                    Ring(batch, boss.Position + Vector3.UnitY * .11f, 1.16f, angle, sides, color);
                }
                else if (boss.ImpactUntil > now)
                {
                    float decay = (float)(boss.ImpactUntil - now) / .42f;
                    for (int j = 0; j < sides; j += 3)
                    {
                        Vector3 r = Radial(j * 6.283185f / sides);
                        Vector3 p = boss.Point + r * (3.35f - decay);
                        Vector3 w = Vector3.Cross(r, Vector3.UnitY) * .24f;
                        batch.QueueTriangle(p - w, p + w, p + Vector3.UnitY * (3.1f * decay), Ember);
                    }
                }
            }
            foreach (Bolt bolt in bolts)
            {
                if (Vector3.DistanceSquared(camera.ViewPosition, bolt.Position) > 52 * 52) continue;
                Crystal(batch, bolt.Position, .16f, angle, Spirit);
                Vector3 tail = bolt.Position - bolt.Direction * 1.36f;
                Vector3 w = Vector3.UnitY * .115f;
                batch.QueueTriangle(bolt.Position - w, bolt.Position + w, tail, Spirit);
                w = Vector3.Cross(bolt.Direction, w);
                batch.QueueTriangle(bolt.Position - w, bolt.Position + w, tail, Gold);
            }
            renderer.Flush(camera.ViewProjectionMatrix);
        }
    }
}
