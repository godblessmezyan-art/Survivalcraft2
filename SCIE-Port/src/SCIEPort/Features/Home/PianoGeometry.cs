using Engine;
using Game;

namespace SCIEPort.Features.Home
{
    // Model the two halves from their common centre line. Each terrain cell owns
    // its vertices (including at chunk boundaries). The item shows both halves.
    internal static class PianoGeometry
    {
        private static readonly Color Lacquer = new Color(32, 29, 38);
        private static readonly Color Rim = new Color(58, 50, 54);
        private static readonly Color Walnut = new Color(113, 62, 45);
        private static readonly Color Rosewood = new Color(76, 39, 38);
        private static readonly Color Gold = new Color(235, 183, 99);
        private static readonly Color Bronze = new Color(170, 112, 58);
        private static readonly Color Ivory = new Color(255, 247, 224);
        private static readonly Color Ebony = new Color(17, 16, 24);

        internal static BlockMesh Build(int data, int rotation)
        {
            var mesh = new BlockMesh();
            if (data == HomeRules.PianoIcon) // Mesh cache only. Never written to terrain.
            {
                Matrix item = Matrix.CreateTranslation(0, 0, -.5f) * Matrix.CreateScale(.55f)
                    * Matrix.CreateTranslation(.5f, 0, .5f);
                Half(mesh, item, 0, false);
                Half(mesh, item, 0, true);
                return mesh;
            }

            // Integer quarter turns keep all centre-line vertices exactly on the join.
            Point3 axis = HomeExtensionGeometry.Offset(rotation, 1);
            Matrix turn = Matrix.Identity;
            turn.M11 = turn.M33 = axis.X;
            turn.M13 = axis.Z;
            turn.M31 = -axis.Z;
            bool positive = HomeRules.IsPianoPart(HomeRules.Piano, data);
            Matrix placement = Matrix.CreateTranslation(positive ? -.5f : .5f, 0, -.5f)
                * turn * Matrix.CreateTranslation(.5f, 0, .5f);
            Half(mesh, placement, rotation, positive);
            return mesh;
        }

        private static void Half(BlockMesh mesh, Matrix placement, int rotation, bool positive)
        {
            // X is distance from the centre. Mirror the bounds, preserving face winding.
            void Part(float x0, float y0, float z0, float x1, float y1, float z1, Color color)
                => BookshelfGeometry.Box(mesh, placement, rotation, positive ? x0 : -x1, y0, z0,
                    positive ? x1 : -x0, y1, z1, color);

            // Recessed upper and lower panels, side pilasters, three-step hinged lid.
            Part(0, .045f, .725f, .855f, .932f, .963f, Lacquer);
            Part(0, .020f, .698f, .871f, .076f, .975f, Rim);
            Part(0, .082f, .716f, .809f, .429f, .726f, Walnut);
            Part(0, .099f, .709f, .792f, .412f, .717f, Rosewood);
            Part(0, .116f, .704f, .775f, .395f, .710f, Lacquer);
            Part(.261f, .682f, .712f, .807f, .902f, .726f, Walnut);
            Part(.273f, .694f, .706f, .795f, .890f, .713f, Rosewood);
            Part(.289f, .710f, .700f, .779f, .874f, .707f, Lacquer);
            Part(.818f, .062f, .687f, .882f, .928f, .968f, Rim);
            Part(.825f, .068f, .682f, .875f, .922f, .688f, Walnut);
            Part(.882f, .095f, .712f, .888f, .883f, .943f, Rosewood);
            Part(.888f, .110f, .727f, .893f, .868f, .928f, Lacquer);
            Part(0, .920f, .679f, .891f, .942f, .978f, Rim);
            Part(0, .942f, .676f, .894f, .951f, .982f, Gold);
            Part(0, .951f, .671f, .907f, .984f, .988f, Lacquer);
            Part(.587f, .979f, .959f, .676f, .989f, .987f, Bronze);

            // Key bed, red felt, fallboard and central brass lozenge.
            Part(0, .454f, .521f, .886f, .479f, .728f, Rim);
            Part(0, .479f, .504f, .895f, .528f, .729f, Lacquer);
            Part(0, .491f, .501f, .879f, .499f, .505f, Gold);
            Part(.781f, .528f, .511f, .880f, .593f, .691f, Walnut);
            Part(.788f, .593f, .518f, .875f, .605f, .689f, Rim);
            Part(0, .528f, .668f, .781f, .598f, .721f, new Color(158, 33, 47));
            Part(0, .597f, .648f, .820f, .668f, .726f, Rim);
            Part(0, .606f, .640f, .810f, .665f, .649f, Lacquer);
            Part(0, .623f, .635f, .019f, .653f, .641f, Gold);
            Part(.019f, .633f, .635f, .086f, .643f, .641f, Gold);

            // A0 to C8. The seam falls naturally between E4 and F4. From the
            // player's seat the bass end lies on +X. Both key colours have relief.
            const float width = .030f;
            for (int i = 0; i < 26; i++)
            {
                float x = i * width;
                Part(x + .0009f, .528f, .506f, x + width - .0009f, .556f, .668f, Ivory);
                int lower = positive ? 24 - i : 26 + i;
                if (i < 25 && PianoKeys.HasBlackAfter(lower + 5))
                    Part(x + .69f * width, .556f, .569f, x + 1.31f * width, .582f, .666f, Ebony);
            }

            // Raised music rest. Pivot the score, both staves and the notes together.
            Part(0, .673f, .609f, .256f, .694f, .726f, Walnut);
            Part(0, .687f, .604f, .258f, .698f, .610f, Gold);
            Matrix cabinet = placement;
            placement = Matrix.CreateRotationX(.20f) * Matrix.CreateTranslation(0, .694f, .633f) * cabinet;
            Part(0, 0, 0, .244f, .201f, .024f, Rim);
            Part(.005f, 0, -.008f, .228f, .193f, .001f, Ivory);
            for (int i = 0; i < 5; i++)
                Part(.028f, .060f + i * .019f, -.010f, .205f, .063f + i * .019f, -.008f, Walnut);
            for (int i = 0; i < 4; i++)
            {
                float x = .041f + i * .042f;
                float y = .055f + ((positive ? i + 2 : i * 3) % 5) * .019f;
                Part(x, y, -.013f, x + .020f, y + .014f, -.010f, Ebony);
                float stem = positive ? x : x + .015f;
                Part(stem, y + .014f, -.013f, stem + .005f, y + .045f, -.010f, Ebony);
            }
            placement = cabinet;

            // Turned legs, brass collars, casters and three projecting pedals.
            Part(.794f, .034f, .515f, .890f, .082f, .736f, Lacquer);
            Part(.813f, .078f, .535f, .871f, .407f, .593f, Lacquer);
            Part(.807f, .087f, .529f, .877f, .105f, .599f, Gold);
            Part(.805f, .356f, .527f, .879f, .382f, .601f, Walnut);
            Part(.803f, .382f, .525f, .881f, .395f, .603f, Gold);
            Part(.797f, .395f, .519f, .887f, .460f, .625f, Rim);
            foreach (float z in new[] { .534f, .889f })
                Part(.819f, 0, z, .865f, .038f, z + .043f, Bronze);
            Part(0, .027f, .682f, .155f, .094f, .707f, Ebony);
            Part(0, .049f, .594f, .018f, .069f, .688f, Bronze);
            Part(0, .041f, .558f, .024f, .070f, .611f, Gold);
            Part(.083f, .049f, .594f, .119f, .069f, .688f, Bronze);
            Part(.077f, .041f, .558f, .125f, .070f, .611f, Gold);

            // Matching bench. The seat and both cushion halves use the pose's height.
            const float centre = PianoBlock.BenchCenter;
            foreach (float z in new[] { centre - .097f, centre + .097f })
            {
                Part(.316f, 0, z - .026f, .368f, .236f, z + .026f, Lacquer);
                Part(.313f, .019f, z - .029f, .371f, .040f, z + .029f, Gold);
                Part(.311f, .185f, z - .031f, .373f, .226f, z + .031f, Rim);
            }
            Part(0, .224f, centre - .134f, .378f, .266f, centre + .134f, Walnut);
            Part(0, .266f, centre - .137f, .383f, .275f, centre + .137f, Gold);
            Part(0, .275f, centre - .142f, .390f, .299f, centre + .142f, Lacquer);
            Part(0, .299f, centre - .137f, .384f, .337f, centre + .137f, new Color(114, 30, 45));
            for (int i = 0; i < 2; i++)
                Part(.003f + i * .190f, .337f, centre - .130f, .187f + i * .190f, PianoBlock.CushionTop,
                    centre + .130f, new Color(162, 48, 62));
        }
    }
}
