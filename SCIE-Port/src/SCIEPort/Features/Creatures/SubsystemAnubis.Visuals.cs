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

        private static Color Rgba(int r, int g, int b, int a) => new Color(r, g, b, a);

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

        private static void GroundGlow(FlatBatch3D batch, Vector3 center, float radius,
            Color core, Color edge, int segments = 16)
        {
            Vector3 previous = center + Radial(0f) * radius;
            for (int i = 1; i <= segments; i++)
            {
                Vector3 next = center + Radial(i * (6.283185f / segments)) * radius;
                batch.QueueTriangle(center, previous, next, core, edge, edge);
                previous = next;
            }
        }

        private static void Ribbon(FlatBatch3D batch, Vector3 from, Vector3 to, Vector3 viewDirection,
            float width, Color start, Color end)
        {
            Vector3 dir = to - from;
            if (dir.LengthSquared() < .0001f) return;
            Vector3 side = Vector3.Cross(dir, viewDirection);
            if (side.LengthSquared() < .00001f) side = Vector3.Cross(dir, Vector3.UnitY);
            if (side.LengthSquared() < .00001f) return;
            side = Vector3.Normalize(side) * (width * .5f);
            batch.QueueTriangle(from - side, to - side, to + side, start, end, end);
            batch.QueueTriangle(from - side, to + side, from + side, start, end, start);
        }

        private static void QueueEyeGlow(FlatBatch3D batch, ComponentCreatureModel model, double now, bool rage)
        {
            if (model == null || !model.IsVisibleForCamera || model.Model == null || model.DeathPhase > 0 ||
                model.m_componentCreature.ComponentHealth.Health <= 0f ||
                model.AbsoluteBoneTransformsForCamera == null) return;
            ModelBone head = model.Model.FindBone("Head", false);
            if (head == null || head.Index >= model.AbsoluteBoneTransformsForCamera.Length) return;
            // Remain in view space like the native model shader. A world-space round trip
            // can collapse the pupil and halo to the same float at a legacy Duat anchor.
            Matrix view = model.AbsoluteBoneTransformsForCamera[head.Index];
            bool ammit = model is ComponentAmmitModel;
            Vector3 right = Vector3.UnitX, up = Vector3.UnitY;
            float pulse = StormhammerOptions.ReducedFlashes ? .8f :
                .8f + .2f * MathUtils.Sin((float)(now * (rage ? 7.2 : 3.4)) + model.Entity.EntityId * .61f);
            float scale = pulse * (rage ? 1.32f : 1f);
            for (int side = -1; side <= 1; side += 2)
            {
                // Ammit faces -Z in a Y-up rig. The focal point sits just outside
                // the black slit, relative to the head pivot (0, 1.22, -.62).
                Vector3 local = ammit ? new Vector3(side * .367f, .232f, -.565f)
                                      : new Vector3(side * .196f, .242f, .248f);
                Vector3 eye = Vector3.Transform(local, view);
                if (eye.Z >= 0f) continue;
                if (ammit && Vector3.Dot(eye, Vector3.TransformNormal(new Vector3(side * .65f, 0, -.76f), view)) >= 0f)
                    continue;
                GlowDisc(batch, eye, right, up, .24f * scale, new Color(255, 18, 6, 80), new Color(255, 18, 6, 0));
                GlowDisc(batch, eye, right, up, .115f * scale, new Color(255, 62, 28, 205), new Color(255, 24, 8, 0));
                GlowDisc(batch, eye, right, up, .05f * scale, new Color(255, 205, 150, 255), new Color(255, 48, 16, 40), 10);
            }
        }

        public void Draw(Camera camera, int drawOrder)
        {
            if (Bosses.Count == 0 && ammits.Count == 0) return;
            int tier = MathUtils.Clamp((int)StormhammerOptions.Quality, 0, 2);
            int sides = 18 + 6 * tier;
            double now = time.GameTime;
            float angle = (float)(now % 628.31853) * 2f;
            Vector3 camRight = Vector3.Normalize(camera.InvertedViewMatrix.Right);
            Vector3 camUp = Vector3.Normalize(camera.InvertedViewMatrix.Up);
            var eyes = renderer.FlatBatch(1, DepthStencilState.DepthRead, RasterizerState.CullNone, BlendState.Additive);
            foreach (var boss in Bosses)
                if (boss.Alive && Vector3.DistanceSquared(boss.Position, camera.ViewPosition) <= 52 * 52)
                    QueueEyeGlow(eyes, boss.m_componentCreature.ComponentCreatureModel, now, boss.Fraction <= .5f);
            foreach (var beast in ammits)
                if (beast.Alive && Vector3.DistanceSquared(beast.Position, camera.ViewPosition) <= 52 * 52)
                    QueueEyeGlow(eyes, beast.m_componentCreature.ComponentCreatureModel, now, beast.Fraction <= .5f);
            renderer.Flush(camera.ProjectionMatrix);
            var batch = renderer.FlatBatch(0, DepthStencilState.DepthRead, RasterizerState.CullNone, BlendState.NonPremultiplied);
            var glowBatch = renderer.FlatBatch(1, DepthStencilState.DepthRead, RasterizerState.CullNone, BlendState.Additive);
            int visible = 0;
            foreach (var boss in Bosses)
            {
                if (!boss.Alive || Vector3.DistanceSquared(boss.Position, camera.ViewPosition) > 52 * 52) continue;
                bool rage = boss.Fraction > 0 && boss.Fraction <= .5f;
                // Preserve cast warnings even if a crowd of idle summons fills the cosmetic budget.
                bool ornament = ++visible <= 4 + tier * 2;
                if (!ornament && boss.Spell == 0 && boss.ImpactUntil <= now) continue;
                Vector3 pos = boss.Position;
                Vector3 feet = pos + Vector3.UnitY * .045f;
                float breath = .5f + .5f * MathUtils.Sin((float)(now * (rage ? 5.2 : 2.4)) + boss.Entity.EntityId * .37f);
                if (ornament && rage)
                {
                    GroundGlow(glowBatch, feet, 1.55f + .2f * breath,
                        Rgba(255, 44, 18, (int)(32 + 30 * breath)), Rgba(255, 20, 8, 0), 18);
                    int embers = 3 + tier * 2;
                    for (int i = 0; i < embers; i++)
                    {
                        float lift = (float)((now * (.42 + .09 * tier) + i / (float)embers) % 1.0);
                        float a = angle * .7f + i * 2.399963f;
                        Vector3 dir = Radial(a);
                        Vector3 ep = pos + dir * (.55f + .32f * MathUtils.Sin(i * 1.7f + angle)) +
                            Vector3.UnitY * (.15f + lift * (1.75f + .45f * tier));
                        float size = .026f * (1f - lift * .55f);
                        Vector3 side = new Vector3(-dir.Z, 0f, dir.X) * size;
                        glowBatch.QueueTriangle(ep + Vector3.UnitY * size * 2.2f, ep - side, ep + side,
                            Rgba(255, 96, 42, (int)(210 * (1f - lift * .55f))),
                            Rgba(255, 32, 12, 0), Rgba(255, 32, 12, 0));
                    }
                }
                Color color = rage ? Ember : Spirit;
                Color glow = rage ? new Color(255, 64, 30, 150) : new Color(68, 255, 236, 130);
                for (int i = 0; ornament && i < 3 + tier; i++)
                {
                    float a = angle + i * 6.283185f / (3 + tier);
                    Crystal(batch, pos + Radial(a) * .82f + Vector3.UnitY * (1.11f + .58f * MathUtils.Sin(a * 2)),
                        .068f, -a, color);
                }
                if (boss.Spell == ComponentAnubisChase.Mark)
                {
                    float t = boss.Progress(now);
                    Vector3 point = boss.Point;
                    float pulse = .72f + .28f * MathUtils.Sin((float)(now * 11.0));
                    Ring(batch, point, ComponentAnubisChase.Radius, angle, sides, Ember);
                    Ring(batch, point, ComponentAnubisChase.Radius * .88f, -angle * 1.25f, sides, new Color(255, 187, 56, 120));
                    Ring(batch, point, .17f + (1f - t) * 3f, -angle, sides, Gold);
                    Ring(batch, point, ComponentAnubisChase.Radius * (.18f + .62f * t), angle * .8f, sides,
                        Rgba(255, 72, 40, (int)(80 + 120 * t)));
                    int ticks = 8 + tier * 4;
                    for (int i = 0; i < ticks; i++)
                    {
                        float a = angle * .4f + i * 6.283185f / ticks;
                        Vector3 dir = Radial(a);
                        Vector3 rim = point + dir * ComponentAnubisChase.Radius;
                        float tick = .34f + .26f * t;
                        Vector3 side = new Vector3(-dir.Z, 0f, dir.X) * (ComponentAnubisChase.Radius * .035f);
                        batch.QueueTriangle(rim, rim - dir * tick - side, rim - dir * tick + side, Gold);
                    }
                    int pillars = 4 + tier * 2;
                    for (int i = 0; i < pillars; i++)
                    {
                        float a = -angle + i * 6.283185f / pillars;
                        Vector3 basePoint = point + Radial(a) * ComponentAnubisChase.Radius + Vector3.UnitY * .04f;
                        float height = 1.25f + 1.85f * t;
                        Ribbon(glowBatch, basePoint, basePoint + Vector3.UnitY * height, camera.ViewDirection,
                            .055f + .05f * t, Rgba(255, 48, 22, (int)(55 + 105 * t)), Rgba(255, 24, 8, 0));
                    }
                    Vector3 falling = point + Vector3.UnitY * (2.5f - 2f * t);
                    Crystal(batch, falling, .18f + .08f * t, angle * 1.3f, Ember);
                    GroundGlow(glowBatch, point + Vector3.UnitY * .035f, ComponentAnubisChase.Radius * (.35f + .55f * t),
                        Rgba(255, 38, 18, (int)((26 + 74 * t) * pulse)), Rgba(255, 20, 8, 0), 20);
                    GlowDisc(glowBatch, falling, camRight, camUp, .42f * pulse,
                        Rgba(255, 96, 42, (int)((90 + 65 * t) * pulse)), Rgba(255, 36, 14, 0), 10);
                }
                else if (boss.Spell == ComponentAnubisChase.Charge)
                {
                    float t = boss.Progress(now);
                    float pulse = .76f + .24f * MathUtils.Sin((float)(now * 12.0));
                    Vector3 cast = boss.Origin + Vector3.UnitY * (.29f + .12f * t);
                    Crystal(batch, cast, .22f + .18f * t, -angle * 1.4f, color);
                    Ring(batch, pos + Vector3.UnitY * .11f, 1.05f + .2f * t, angle, sides, color);
                    Ring(batch, pos + Vector3.UnitY * .08f, .58f + .36f * (1f - t), -angle * 1.4f, sides, Gold);
                    int shards = 4 + tier * 2;
                    for (int i = 0; i < shards; i++)
                    {
                        float a = -angle + i * 6.283185f / shards;
                        float run = (float)((now * 2.15 + i * .37) % 1.0);
                        Vector3 dir = Radial(a);
                        Vector3 p = pos + dir * (2.35f - run * 1.5f) +
                            Vector3.UnitY * (.18f + run * (1.05f + .5f * t));
                        float s = .045f + .04f * t;
                        Vector3 side = new Vector3(-dir.Z, 0f, dir.X) * s;
                        batch.QueueTriangle(p + Vector3.UnitY * s * 2.1f, p - side, p + side, Gold);
                    }
                    Vector3 aim = boss.Point - cast;
                    if (t > .08f && aim.LengthSquared() > 1f)
                        Ribbon(glowBatch, cast, boss.Point, camera.ViewDirection, .045f + .035f * t,
                            Rgba(glow.R, glow.G, glow.B, (int)(60 + 90 * t)), Rgba(glow.R, glow.G, glow.B, 20));
                    GlowDisc(glowBatch, cast, camRight, camUp, (.3f + .26f * t) * pulse, glow,
                        Rgba(glow.R, glow.G, glow.B, 0), 10);
                    GlowDisc(glowBatch, cast, camRight, camUp, .1f * pulse, new Color(255, 245, 220, 210),
                        Rgba(glow.R, glow.G, glow.B, 0), 8);
                    GroundGlow(glowBatch, feet, 1.25f + .25f * t,
                        Rgba(glow.R, glow.G, glow.B, (int)(40 + 22 * t)), Rgba(glow.R, glow.G, glow.B, 0), 16);
                }
                else if (boss.ImpactUntil > now)
                {
                    float decay = MathUtils.Clamp((float)(boss.ImpactUntil - now) / .42f, 0f, 1f);
                    float grow = 1f - decay;
                    Vector3 point = boss.Point;
                    float radius = ComponentAnubisChase.Radius;
                    Ring(batch, point + Vector3.UnitY * .05f, radius * (.35f + .65f * grow), angle, sides,
                        Rgba(255, 187, 56, (int)(230 * decay)));
                    Ring(batch, point + Vector3.UnitY * .07f, radius * (.2f + .42f * grow), -angle * 1.3f, sides,
                        Rgba(255, 57, 35, (int)(190 * decay)));
                    for (int j = 0; j < sides; j += 3)
                    {
                        Vector3 r = Radial(j * 6.283185f / sides);
                        Vector3 p = point + r * (3.35f - decay);
                        Vector3 w = Vector3.Cross(r, Vector3.UnitY) * .24f;
                        batch.QueueTriangle(p - w, p + w, point + Vector3.UnitY * (3.1f * decay), Ember);
                    }
                    GroundGlow(glowBatch, point + Vector3.UnitY * .04f, radius * (1.15f - .45f * decay),
                        Rgba(255, 56, 24, (int)(150 * decay)), Rgba(255, 30, 10, 0), 24);
                    GlowDisc(glowBatch, point + Vector3.UnitY * (1f + 1f * grow), camRight, camUp,
                        radius * (.8f + .3f * grow), Rgba(255, 180, 110, (int)(140 * decay)),
                        Rgba(255, 50, 20, 0), 16);
                }
                if (boss.Spell == ComponentAnubisChase.Mark || boss.Spell == ComponentAnubisChase.Charge)
                {
                    Vector3 staff = boss.Origin + Vector3.UnitY * .29f;
                    GlowDisc(glowBatch, staff, camRight, camUp, .34f + .16f * boss.Progress(now), glow,
                        Rgba(glow.R, glow.G, glow.B, 0), 10);
                }
            }
            foreach (Bolt bolt in bolts)
            {
                if (Vector3.DistanceSquared(camera.ViewPosition, bolt.Position) > 52 * 52) continue;
                bool boltRage = bolt.Owner.Fraction > 0 && bolt.Owner.Fraction <= .5f;
                Color coreColor = boltRage ? Rgba(255, 128, 64, 232) : Spirit;
                Color boltGlow = boltRage ? Rgba(255, 62, 28, 150) : Rgba(68, 255, 236, 140);
                Crystal(batch, bolt.Position, .16f, angle * 1.6f, coreColor);
                Vector3 tail = bolt.Position - bolt.Direction * 1.5f;
                Vector3 w = Vector3.UnitY * .125f;
                batch.QueueTriangle(bolt.Position - w, bolt.Position + w, tail, coreColor);
                w = Vector3.Cross(bolt.Direction, w);
                batch.QueueTriangle(bolt.Position - w, bolt.Position + w, tail, Gold);
                Vector3 side = Vector3.Cross(bolt.Direction, Vector3.UnitY);
                if (side.LengthSquared() > .001f)
                {
                    side = Vector3.Normalize(side) * .105f;
                    Vector3 mid = bolt.Position - bolt.Direction * 1.05f;
                    batch.QueueTriangle(bolt.Position - side, bolt.Position + side, mid,
                        Rgba(255, 248, 226, boltRage ? 205 : 170));
                }
                float pulse = .82f + .18f * MathUtils.Sin((float)(now * 15.0) + bolt.Position.X);
                GlowDisc(glowBatch, bolt.Position, camRight, camUp, .36f * pulse, boltGlow,
                    Rgba(boltGlow.R, boltGlow.G, boltGlow.B, 0), 10);
                GlowDisc(glowBatch, bolt.Position, camRight, camUp, .115f, new Color(255, 248, 230, 230),
                    Rgba(boltGlow.R, boltGlow.G, boltGlow.B, 0), 8);
                int beads = 1 + tier;
                for (int k = 1; k <= beads; k++)
                {
                    float f = k / (float)(beads + 1);
                    Vector3 tp = bolt.Position - bolt.Direction * (1.5f * f);
                    GlowDisc(glowBatch, tp, camRight, camUp, .16f * (1f - f * .5f),
                        Rgba(boltGlow.R, boltGlow.G, boltGlow.B, (int)(boltGlow.A * (1f - f * .75f))),
                        Rgba(boltGlow.R, boltGlow.G, boltGlow.B, 0), 8);
                }
            }
            renderer.Flush(camera.ViewProjectionMatrix);
        }
    }
}
