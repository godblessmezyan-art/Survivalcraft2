using System;
using Engine;

namespace SCIEPort.Features.Architecture
{
    internal static partial class ArchitectureGeometry
    {
        private sealed partial class Builder
        {
            private static readonly Color ForestLeaf = new Color(35, 76, 49);
            private static readonly Color GardenLeaf = new Color(65, 118, 64);
            private static readonly Color FreshLeaf = new Color(104, 150, 76);
            private static readonly Color PottingSoil = new Color(65, 48, 40);
            private static readonly Color Ceramic = new Color(221, 224, 213);
            private static readonly Color Celadon = new Color(104, 151, 139);
            private static readonly Color Wicker = new Color(146, 99, 55);
            private static readonly Color[] RosePetals = {
                new Color(154, 41, 71), new Color(213, 76, 112), new Color(246, 144, 161), new Color(253, 187, 192)
            };
            private static readonly Color[] CreamPetals = {
                new Color(199, 135, 100), new Color(236, 178, 133), new Color(253, 222, 179), new Color(254, 239, 204)
            };
            private static readonly Color[] HydrangeaPetals = {
                new Color(80, 105, 165), new Color(115, 146, 205), new Color(163, 172, 229), new Color(205, 188, 228)
            };

            internal void GreenhousePlant(int form)
            {
                bool trough = form == 0 || form == 1;
                bool suspended = form == 2;
                float soil = trough ? .277f : suspended ? .421f : .252f;
                GardenVessel(trough, suspended, soil, form == 4 ? Celadon : Ceramic);
                if (form == 6) { FernCrown(soil); return; }

                Color[] flowers = form == 1 ? CreamPetals : form == 4 ? HydrangeaPetals : RosePetals;
                for (int i = 0; i < 12; i++)
                {
                    float angle = i * 2.399963f;
                    Vector3 radial = GardenDirection(angle);
                    float ring = i < 8 ? .205f : .105f;
                    Vector3 p = trough
                        ? P(.203f + i % 4 * .197f + radial.X * .023f, soil, .292f + i / 4 * .205f + radial.Z * .028f)
                        : P(.5f, soil, .5f) + radial * ring;
                    float rise = .178f + (i % 4) * .039f + (trough ? i / 4 * .021f : 0f) - (suspended ? .02f : 0f);
                    if (!trough && i >= 8) rise += .05f;
                    Vector3 head = p + radial * .029f + Vector3.UnitY * rise;
                    Beam(Vector3.Lerp(P(.5f, soil - .007f, .5f), p, .63f), head, .012f, ForestLeaf, false);
                    GardenLeaflet(p + Vector3.UnitY * (.05f + i % 3 * .022f), radial,
                        .147f, .054f, .035f, i % 2 == 0 ? ForestLeaf : GardenLeaf);
                    GardenLeaflet(p + Vector3.UnitY * (.083f + i % 2 * .038f), GardenDirection(angle + 1.9f),
                        .125f, .047f, .033f, i % 3 == 0 ? FreshLeaf : GardenLeaf);
                    float radius = (trough ? .125f : .108f) + (i % 3) * .008f;
                    if (form == 4) Hydrangea(head, radial, radius, angle, i);
                    else RoseBloom(head, radial, radius, angle, i % 4 == 0 && form != 1 ? CreamPetals : flowers);
                }

                if (!suspended) return;
                for (int i = 0; i < 4; i++)
                {
                    float angle = i * MathUtils.PI / 2f + .3f;
                    Vector3 radial = GardenDirection(angle);
                    Vector3 rim = P(.5f, soil, .5f) + radial * .285f;
                    Vector3 tip = rim + radial * .072f - Vector3.UnitY * (.13f + i % 3 * .042f);
                    Beam(rim, tip, .012f, ForestLeaf, false);
                    GardenLeaflet(tip, radial, .067f, .025f, -.082f, GardenLeaf);
                    GardenLeaflet(Vector3.Lerp(rim, tip, .53f), GardenDirection(angle + .65f),
                        .073f, .029f, -.063f, FreshLeaf);
                }
            }

            private void GardenVessel(bool trough, bool hanging, float soil, Color glaze)
            {
                float bottom = hanging ? .229f : .007f;
                float rim = soil + .043f;
                // Ring profile: foot, belly, double rim, inside wall, and recessed soil.
                Vector3[] profile = trough
                    ? new[] { P(.315f,bottom,.184f), P(.331f,bottom+.031f,.2f), P(.407f,rim-.063f,.261f),
                        P(.461f,rim-.044f,.314f), P(.469f,rim-.015f,.32f), P(.447f,rim,.298f),
                        P(.402f,rim,.25f), P(.385f,soil,.232f) }
                    : new[] { P(.156f,bottom,.156f), P(.184f,bottom+.034f,.184f), P(.244f,rim-.096f,.244f),
                        P(.288f,rim-.041f,.288f), P(.298f,rim-.014f,.298f), P(.281f,rim,.281f),
                        P(.25f,rim,.25f), P(.226f,soil,.226f) };
                const int sides = 16;
                for (int i = 0; i < sides; i++)
                {
                    Vector3 a = GardenDirection(i * 2 * MathUtils.PI / sides);
                    Vector3 b = GardenDirection((i + 1) * 2 * MathUtils.PI / sides);
                    for (int j = 0; j < profile.Length - 1; j++)
                    {
                        Vector3 low = profile[j], high = profile[j + 1];
                        Vector3 p = GardenRing(low, a, trough), q = GardenRing(low, b, trough);
                        Vector3 r = GardenRing(high, b, trough), s = GardenRing(high, a, trough);
                        Vector3 outward = (a + b) * (high.Y - low.Y) + Vector3.UnitY * (low.X - high.X);
                        Color band = hanging ? (i % 2 == j % 2 ? Wicker : ShadowGold)
                            : j == 3 ? (glaze.Equals(Celadon) ? ForestLeaf : ShadowGold)
                            : j == 6 ? Pearl : glaze;
                        GardenSurface(p, q, r, s, outward, band);
                    }
                    Triangle(P(.5f, bottom, .5f), GardenRing(profile[0], a, trough),
                        GardenRing(profile[0], b, trough), -Vector3.UnitY, hanging ? Wicker : Pearl);
                    Triangle(P(.5f, soil, .5f), GardenRing(profile[7], a, trough),
                        GardenRing(profile[7], b, trough), Vector3.UnitY, PottingSoil);
                }
                if (trough)
                    AddCollision(P(.04f, 0, .2f), P(.96f, .32f, .8f));
                else if (!hanging)
                    AddCollision(P(.22f, .015f, .22f), P(.78f, .29f, .78f));

                if (!hanging) return;
                Vector3 hook = P(.5f, .944f, .5f);
                Cylinder(hook, P(.5f, 1, .5f), .028f, .035f, ShadowGold, false, 8);
                for (int i = 0; i < 3; i++)
                {
                    Vector3 bracket = P(.5f, rim - .034f, .5f) + GardenDirection(i * MathUtils.PI * 2 / 3) * .279f;
                    Beam(bracket, hook, .022f, Wicker, false);
                }
            }

            private static Vector3 GardenDirection(float angle) =>
                P((float)Math.Cos(angle), 0, (float)Math.Sin(angle));

            private static float RoundedCorner(float value) =>
                Math.Sign(value) * (float)Math.Pow(Math.Abs(value) < .00001f ? 0 : Math.Abs(value), .43);

            private static Vector3 GardenRing(Vector3 profile, Vector3 radial, bool trough) =>
                P(.5f + profile.X * (trough ? RoundedCorner(radial.X) : radial.X), profile.Y,
                    .5f + profile.Z * (trough ? RoundedCorner(radial.Z) : radial.Z));

            private void GardenLeaflet(Vector3 root, Vector3 forward, float length, float width, float rise, Color color)
            {
                Vector3 side = Vector3.Cross(forward, Vector3.UnitY);
                Vector3 middle = root + forward * (length * .46f) + Vector3.UnitY * (rise * .58f);
                Vector3 ridge = middle + Vector3.UnitY * .012f;
                Vector3 tip = root + forward * length + Vector3.UnitY * rise;
                Vector3 left = middle - side * width, right = middle + side * width;
                GardenSurface(root, left, tip, ridge, Vector3.UnitY, color);
                GardenSurface(root, ridge, tip, right, Vector3.UnitY, GardenLeaf);
                // A leaf exposes both faces along the player's route around the pots.
                GardenSurface(root, left, tip, right, -Vector3.UnitY, ForestLeaf);
            }

            // The folded faces are intentionally nonplanar. Give both triangles their own native face normal.
            private void GardenSurface(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 normal, Color color)
            {
                Triangle(a, b, c, normal, color);
                Triangle(a, c, d, normal, color);
            }

            private void RoseBloom(Vector3 center, Vector3 radial, float radius, float angle, Color[] petals)
            {
                Vector3 normal = Vector3.Normalize(Vector3.UnitY + radial * .48f);
                for (int i = 0; i < 5; i++)
                    CupPetal(center, normal, angle + i * 2 * MathUtils.PI / 5, radius, petals[(i + 1) % 3], petals[0]);
                Vector3 heart = center + normal * (radius * .22f);
                for (int i = 0; i < 4; i++)
                    CupPetal(heart, normal, angle + .63f + i * MathUtils.PI / 2, radius * .58f, petals[i % 2 + 2], petals[1]);
            }

            private void CupPetal(Vector3 center, Vector3 normal, float angle, float radius, Color top, Color underside)
            {
                Vector3 sideAxis = Vector3.Normalize(Vector3.Cross(normal, Vector3.UnitX));
                Vector3 forward = sideAxis * (float)Math.Cos(angle)
                    + Vector3.Cross(sideAxis, normal) * (float)Math.Sin(angle);
                Vector3 side = Vector3.Cross(normal, forward);
                Vector3 root = center + forward * (radius * .12f);
                Vector3 shoulder = center + forward * (radius * .68f) + normal * (radius * .22f);
                Vector3 tip = center + forward * radius + normal * (radius * .39f);
                Vector3 crease = shoulder - normal * (radius * .16f);
                Vector3 left = shoulder - side * (radius * .47f), right = shoulder + side * (radius * .47f);
                Triangle(root, left, crease, normal, top);
                Triangle(left, tip, crease, normal, top);
                Triangle(root, crease, right, normal, top);
                Triangle(crease, tip, right, normal, top);
                Vector3 thickness = normal * .002f;
                Triangle(root - thickness, left - thickness, crease - thickness, -normal, underside);
                Triangle(left - thickness, tip - thickness, crease - thickness, -normal, underside);
                Triangle(root - thickness, crease - thickness, right - thickness, -normal, underside);
                Triangle(crease - thickness, tip - thickness, right - thickness, -normal, underside);
            }

            private void Hydrangea(Vector3 head, Vector3 radial, float radius, float angle, int index)
            {
                Vector3 normal = Vector3.Normalize(Vector3.UnitY + radial * .37f);
                for (int i = 0; i < 5; i++)
                {
                    float theta = angle + i * MathUtils.PI * .5f;
                    Vector3 direction = GardenDirection(theta);
                    Vector3 center = i == 4 ? head + normal * (radius * .39f)
                        : head + direction * (radius * .51f) + normal * (radius * .14f);
                    for (int j = 0; j < 4; j++)
                    {
                        float a = theta + j * MathUtils.PI / 2f;
                        Vector3 edge = GardenDirection(a) * (radius * .43f);
                        Vector3 tangent = Vector3.Cross(Vector3.UnitY, edge) * .44f;
                        Vector3 middle = center + edge * .65f + normal * (radius * .11f);
                        Vector3 tip = center + edge + normal * (radius * .076f);
                        Color color = HydrangeaPetals[(index + i + j) % HydrangeaPetals.Length];
                        GardenSurface(center, middle - tangent, tip, middle + tangent, normal, color);
                        GardenSurface(center, middle - tangent, tip, middle + tangent, -normal, HydrangeaPetals[0]);
                    }
                }
            }

            private void FernCrown(float soil)
            {
                Vector3 root = P(.5f, soil, .5f);
                for (int i = 0; i < 8; i++)
                {
                    Vector3 forward = GardenDirection(i * 2.399963f);
                    float length = .28f + i % 3 * .041f;
                    Vector3 elbow = root + forward * (length * .45f) + Vector3.UnitY * .29f;
                    Vector3 tip = root + forward * length + Vector3.UnitY * (.18f + i % 3 * .044f);
                    Beam(root, elbow, .011f, GardenLeaf, false);
                    Beam(elbow, tip, .008f, FreshLeaf, false);
                    for (int leaf = 1; leaf <= 5; leaf++)
                    {
                        float t = leaf / 6f;
                        Vector3 point = t < .45f ? Vector3.Lerp(root, elbow, t / .45f)
                            : Vector3.Lerp(elbow, tip, (t - .45f) / .55f);
                        for (int side = -1; side <= 1; side += 2)
                            GardenLeaflet(point, GardenDirection(i * 2.399963f + side * .98f),
                                .111f * (1f - .62f * t), .025f * (1f - .42f * t), .026f, leaf > 2 ? FreshLeaf : GardenLeaf);
                    }
                }
            }
        }
    }
}
