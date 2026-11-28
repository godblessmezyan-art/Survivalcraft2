using System;
using Engine;

namespace SCIEPort.Features.Architecture
{
    internal static partial class ArchitectureGeometry
    {
        private static readonly Color Ivory = new Color(244, 239, 230), Pearl = new Color(220, 210, 194);
        private static readonly Color SkyBlue = new Color(113, 157, 222), AzureBlue = new Color(66, 106, 165);
        private static readonly Color Navy = new Color(43, 65, 112), Gold = new Color(221, 183, 107);
        private static readonly Color BrightGold = new Color(255, 226, 147), ShadowGold = new Color(157, 107, 50);
        private static readonly Color Rose = new Color(234, 176, 199), Raspberry = new Color(174, 91, 134);
        private static readonly Color Walnut = new Color(155, 121, 86), Foliage = new Color(52, 104, 69);
        private static readonly Color WarmCrystal = new Color(255, 220, 157), Flame = new Color(255, 160, 64);
        private static readonly Color ClearPane = new Color(186, 225, 247, 49), BluePane = new Color(125, 174, 232, 102);
        private static readonly Color AmberPane = new Color(244, 202, 126, 83), RosePane = new Color(224, 133, 171, 109);

        private static Vector3 P(float x, float y, float z) => new Vector3(x, y, z);

        private static int AzureSwatch(int id, Color color)
        {
            if (id == AzureArchitecture.Roof && color.B > color.R) return 1;
            if (color.Equals(Ivory) || color.Equals(Pearl) || color.Equals(new Color(233,224,211))) return 2;
            if ((id == AzureArchitecture.Salon || id == AzureArchitecture.Bed || id == AzureArchitecture.Canopy) &&
                (color.Equals(SkyBlue) || color.Equals(AzureBlue) || color.Equals(Rose) || color.Equals(Raspberry))) return 3;
            return 0;
        }

        private static void BuildAzure(Builder b, int id, int v)
        {
            switch (id)
            {
                case AzureArchitecture.Roof: AzureRoof(b, v); break;
                case AzureArchitecture.Finial: AzureFinial(b, v); break;
                case AzureArchitecture.Stone: AzureStone(b, v); break;
                case AzureArchitecture.Glass: AzureGlass(b, v); break;
                case AzureArchitecture.Salon: AzureSalon(b, v); break;
                case AzureArchitecture.Botanical: AzurePlant(b, v); break;
                case AzureArchitecture.Lighting: AzureLight(b, v); break;
                case AzureArchitecture.Cabinetry: AzureCabinet(b, v); break;
                case AzureArchitecture.Bed: AzureCanopy(b, v); break;
                case AzureArchitecture.Canopy: AzureCanopy(b, v + 4); break;
                case AzureArchitecture.Stair: AzureStair(b, v); break;
                default: throw new ArgumentOutOfRangeException(nameof(id));
            }
        }

        private static void AzureRoof(Builder b, int v)
        {
            if (v >= 8)
            {
                ClosedRoof(b, v);
                return;
            }
            if (v == 7)
            {
                b.Box(0, 0, .81f, 1, 1, 1, Navy);
                for (int i = 0; i < 4; i++)
                for (int j = 0; j < 4; j++)
                    b.Box(i / 4f + .009f, j / 4f + .009f, .77f - j * .009f,
                        (i + 1) / 4f - .009f, (j + 1) / 4f, .81f, (i + j) % 3 == 0 ? SkyBlue : AzureBlue, false);
                return;
            }
            if (v == 4)
            {
                b.Slope(0, 1, 0, .5f, .02f, .62f, .08f, AzureBlue);
                b.Slope(0, 1, .5f, 1, .62f, .02f, .08f, Navy);
                b.Box(0, .60f, .43f, 1, .72f, .57f, Gold, false);
                return;
            }
            if (v == 5)
            {
                b.Box(0, .03f, .02f, 1, .20f, 1, Ivory);
                b.Box(0, .18f, 0, 1, .24f, .65f, Gold);
                b.Box(0, .24f, .03f, 1, .39f, 1, AzureBlue);
                for (int i = 0; i < 4; i++)
                    b.Box(i / 4f + .07f, 0, .09f, i / 4f + .18f, .08f, .40f, Pearl, false);
                return;
            }
            if (v == 3)
            {
                // A diagonal hip built from smaller courses. The doubly exposed corner stays low.
                for (int i = 0; i < 5; i++)
                for (int j = 0; j < 5; j++)
                {
                    float a = i / 5f, z = j / 5f, y = Math.Min(a, z);
                    b.Box(a, y, z, a + .2f, y + .12f, z + .2f, (i + j) % 3 == 0 ? SkyBlue : AzureBlue);
                }
                return;
            }
            float start = v == 1 ? .5f : 0f, span = v < 2 ? .5f : 1f;
            for (int row = 0; row < 5; row++)
            {
                float low = row / 5f, high = (row + 1) / 5f;
                float y0 = v == 6 ? .06f + .82f * low * low : low * .93f;
                float y1 = v == 6 ? .06f + .82f * high * high : high * .93f;
                float z0 = start + low * span, z1 = start + high * span;
                b.Slope(0, 1, z0, z1, y0, y1, .036f, Navy);
                for (int tile = 0; tile < 4; tile++)
                {
                    float x = tile / 4f;
                    b.Slope(x + .008f, x + .241f, z0, z1, y0 + .038f, y1 + .022f, .035f,
                        (row + tile) % 4 == 0 ? new Color(87, 131, 191) : AzureBlue, false);
                }
            }
            if (v == 6)
                b.Beam(P(.5f, .13f, .05f), P(.5f, .91f, .94f), .045f, Gold, false);
        }

        private static float RoofHeight(int variant, float x, float z)
        {
            float rise = variant == 10 ? Math.Min(x, z) : variant >= 11 ? z * z : z;
            return .17f + .83f * rise;
        }

        private static void ClosedRoof(Builder b, int variant)
        {
            if (variant == 8)
            {
                b.Box(0,0,0,1,1,1,AzureBlue);
                return;
            }
            const int rows = 4;
            b.RoofBase(Navy);
            for (int j = 0; j < rows; j++)
            for (int i = 0; i < rows; i++)
            {
                float x0 = (float)i / rows, x1 = (float)(i + 1) / rows;
                float z0 = (float)j / rows, z1 = (float)(j + 1) / rows;
                Color tile = (i + j * 2) % 5 == 0 ? new Color(88, 133, 193) : AzureBlue;
                b.RoofTile(x0,x1,z0,z1,RoofHeight(variant,x0,z0),RoofHeight(variant,x1,z0),
                    RoofHeight(variant,x0,z1),RoofHeight(variant,x1,z1),tile);
            }
            if (variant == 12)
                for (int i = 0; i < rows; i++)
                {
                    float z0 = Math.Max(.035f,(float)i/rows), z1 = Math.Min(.95f,(float)(i+1)/rows);
                    b.Beam(P(.5f,Math.Min(.975f,RoofHeight(variant,.5f,z0)+.016f),z0),
                        P(.5f,Math.Min(.975f,RoofHeight(variant,.5f,z1)+.016f),z1),.033f,Gold,false);
                }
        }

        private static void AzureFinial(Builder b, int v)
        {
            if (v == 0 || v == 6)
            {
                b.Box(.12f, 0, .12f, .88f, .12f, .88f, Ivory);
                b.Box(.2f, .12f, .2f, .8f, .19f, .8f, Gold);
                b.Cylinder(P(.5f, .18f, .5f), P(.5f, .84f, .5f), .31f, .055f, v == 6 ? AzureBlue : Gold);
                b.Cylinder(P(.5f, .77f, .5f), P(.5f, 1, .5f), .075f, .023f, BrightGold, false);
            }
            else if (v <= 3)
            {
                b.Cylinder(P(.5f, 0, .5f), P(.5f, 1, .5f), v == 2 ? .07f : .105f, v == 2 ? .009f : .066f, Gold);
                if (v == 3)
                {
                    b.Cylinder(P(.5f, .17f, .5f), P(.5f, .48f, .5f), .08f, .26f, BrightGold, false);
                    b.Cylinder(P(.5f, .48f, .5f), P(.5f, .77f, .5f), .26f, .08f, ShadowGold, false);
                }
            }
            else if (v == 4)
            {
                b.Extrude(new Vector2(.15f,0),new Vector2(.85f,0),new Vector2(.73f,.43f),new Vector2(.27f,.43f),.28f,.72f,AzureBlue);
                b.Extrude(new Vector2(.27f,.43f),new Vector2(.73f,.43f),new Vector2(.60f,.82f),new Vector2(.40f,.82f),.32f,.68f,SkyBlue);
                b.Cylinder(P(.5f,.76f,.5f),P(.5f,1,.5f),.12f,.07f,Gold);
                b.Beam(P(.17f,.055f,.28f),P(.43f,.82f,.32f),.050f,Gold,false);
                b.Beam(P(.83f,.055f,.28f),P(.57f,.82f,.32f),.050f,Gold,false);
            }
            else
            {
                b.Beam(P(.5f,.08f,.46f), P(.5f,.9f,.46f), .084f, BrightGold, false);
                for (int side = -1; side <= 1; side += 2)
                {
                    b.Beam(P(.5f,.28f,.46f), P(.5f + side * .32f,.66f,.46f), .063f, Gold, false);
                    b.Beam(P(.5f + side * .32f,.66f,.46f), P(.5f + side * .17f,.76f,.46f), .054f, BrightGold, false);
                }
                if (v == 7)
                    Ring(b, .5f, .55f, .47f, .32f, .29f, .035f, Gold, 10, 4);
            }
        }

        private static void AzureStone(Builder b, int v)
        {
            if (v >= 8 && v <= 11)
            {
                // Carved relief and its opaque backing occupy the same native terrain cell.
                if (v == 8)
                    b.Box(0,0,0,1,1,1,Ivory);
                else
                    CarvedWallFace(b, v);
                return;
            }
            if (v == 12 || v == 13)
            {
                BalconyRail(b, v == 13, v == 12);
                return;
            }
            if (v == 14 || v == 15)
            {
                ArchMasonry(b, v == 15);
                return;
            }
            switch (v)
            {
                case 0:
                case 1:
                    b.Box(.22f, 0, v == 0 ? .72f : .22f, .78f, 1, v == 0 ? 1 : .78f, Pearl);
                    float z = v == 0 ? .70f : .5f;
                    b.Cylinder(P(.5f, 0, z), P(.5f, 1, z), .23f, .21f, Ivory, false);
                    b.Box(.47f, 0, z - .26f, .53f, 1, z - .22f, Gold, false);
                    b.Box(.26f, .07f, z - .20f, .74f, .14f, z + .20f, BrightGold, false);
                    break;
                case 2:
                case 3:
                    for (int i = 0; i < 4; i++)
                    {
                        float a = .22f - i * .045f, y = v == 2 ? .39f + i * .14f : .42f - i * .14f;
                        b.Box(a, y, a, 1 - a, y + .13f, 1 - a, i == 2 ? Gold : Ivory);
                    }
                    b.Cylinder(P(.5f, 0, .5f), P(.5f, 1, .5f), .22f, .22f, Pearl);
                    break;
                case 4:
                    b.Box(0, .24f, .32f, 1, .84f, 1, Ivory);
                    b.Box(0, .66f, .08f, 1, .76f, 1, BrightGold);
                    b.Box(0, .77f, .02f, 1, .89f, 1, Pearl);
                    b.Box(0, .90f, .11f, 1, .97f, 1, Ivory);
                    for (int i = 0; i < 4; i++)
                        b.Box(i * .25f + .067f, .36f, .18f, i * .25f + .18f, .66f, .37f, i % 2 == 0 ? Ivory : Pearl, false);
                    break;
                case 5:
                    BalconyRail(b, false, false);
                    break;
                case 6:
                    b.Box(.09f, .1f, .42f, .91f, .90f, .73f, Ivory);
                    Ring(b, .5f,.52f,.35f,.35f,.30f,.045f,Gold,12,0);
                    Lily(b, .5f,.18f,.32f, .64f, BrightGold);
                    break;
                case 7:
                    b.Box(0, 0, .085f, 1, 1, .915f, Pearl);
                    for (int i = 0; i < 3; i++)
                    {
                        float y = i / 3f;
                        Color stone = i == 1 ? Ivory : new Color(233, 224, 211);
                        b.Box(.003f, y + .01f, .017f, .997f, y + .327f, .089f, stone, false);
                        b.Box(.003f, y + .01f, .911f, .997f, y + .327f, .983f, stone, false);
                    }
                    break;
            }
        }

        private static void CarvedWallFace(Builder b, int variant)
        {
            // Continuous stone backing with narrow returns at its tile boundaries.
            b.Box(0,0,.23f,1,1,1,Ivory);
            b.Box(0,0,0,.035f,1,.23f,Ivory);
            b.Box(.965f,0,0,1,1,.23f,Ivory);
            float y0 = variant == 11 ? .25f : .055f, y1 = variant == 11 ? .88f : .945f;
            float x0 = variant == 9 ? .22f : .02f, x1 = 1 - x0;
            b.Box(x0,y0,.018f,x1,y1,.23f,Pearl,false);
            b.Box(x0+.025f,y1-.17f,.009f,x1-.025f,y1-.10f,.055f,Gold,false);
            if (variant == 9)
                for (int i = 0; i < 3; i++)
                {
                    float x = .32f + .18f * i;
                    b.Box(x-.045f,.075f,.002f,x+.045f,.91f,.075f,i == 1 ? Gold : Ivory,false);
                }
            if (variant == 11)
                for (int i = 0; i < 4; i++)
                    b.Box(.055f+i*.25f,.32f,.005f,.18f+i*.25f,.59f,.03f,Ivory,false);
        }

        private static void BalconyRail(Builder b, bool planted, bool corner)
        {
            b.Box(0,0,0,1,.16f,.14f,Ivory);
            b.Box(0,.78f,0,1,.91f,.17f,Ivory);
            b.Box(0,.75f,0,1,.79f,.17f,Gold,false);
            for (int i = 0; i < 4; i++)
            {
                float x = .125f + i*.25f;
                b.Cylinder(P(x,.14f,.075f),P(x,.48f,.075f),.065f,.039f,Pearl);
                b.Cylinder(P(x,.48f,.075f),P(x,.79f,.075f),.039f,.065f,Ivory);
            }
            if (corner)
            {
                b.Box(0,0,.14f,.14f,.16f,1,Ivory);
                b.Box(0,.78f,.17f,.17f,.91f,1,Ivory);
                b.Box(0,.75f,.17f,.17f,.79f,1,Gold,false);
                for (int i = 0; i < 3; i++)
                {
                    float z = .32f + i*.24f;
                    b.Cylinder(P(.075f,.14f,z),P(.075f,.79f,z),.065f,.050f,Pearl);
                }
            }
            if (planted)
            {
                b.Box(.035f,0,.13f,.965f,.28f,.23f,Ivory);
                b.Box(.025f,.24f,.13f,.975f,.30f,.24f,Gold,false);
                RoseCluster(b,.33f,.32f,.145f);
                RoseCluster(b,.68f,.35f,.155f);
            }
        }

        private static void ArchMasonry(Builder b, bool peak)
        {
            float l = peak ? .56f : .17f, h = peak ? .97f : .56f;
            b.Extrude(new Vector2(0,0),new Vector2(l,0),new Vector2(h,1),new Vector2(0,1),.23f,1,Ivory);
            b.Extrude(new Vector2(l-.14f,0),new Vector2(l,0),new Vector2(h,1),new Vector2(h-.14f,1),.06f,.41f,Pearl);
            b.Extrude(new Vector2(l-.045f,0),new Vector2(l-.014f,0),new Vector2(h-.014f,1),new Vector2(h-.045f,1),.031f,.065f,Gold);
        }

        private static void Ring(Builder b, float x, float y, float z, float rx, float ry, float width, Color color, int segments, int start)
        {
            int end = start == 0 ? segments : segments - 1;
            for (int i = start; i < end; i++)
            {
                double a = (2.0 * Math.PI * i) / segments, c = (2.0 * Math.PI * (i + 1)) / segments;
                b.Beam(P(x + rx * (float)Math.Cos(a), y + ry * (float)Math.Sin(a), z),
                    P(x + rx * (float)Math.Cos(c), y + ry * (float)Math.Sin(c), z), width, color, false);
            }
        }

        private static void Lily(Builder b, float x, float y, float z, float scale, Color color)
        {
            b.Beam(P(x,y,z), P(x,y + .98f * scale,z), .075f * scale, color, false);
            for (int s = -1; s <= 1; s += 2)
            {
                b.Beam(P(x,y + .31f * scale,z), P(x + s * .32f * scale,y + .68f * scale,z), .09f * scale, color, false);
                b.Beam(P(x + s * .32f * scale,y + .68f * scale,z), P(x + s * .23f * scale,y + .81f * scale,z), .06f * scale, color, false);
            }
        }

        private static void AzureGlass(Builder b, int v)
        {
            if (v >= 8)
            {
                WideLancet(b,v);
                return;
            }
            if (v == 1 || v == 2)
            {
                // Two reflected halves form a pointed opening across two cells.
                float left = v == 1 ? .57f : .07f, right = v == 1 ? .72f : .24f;
                const float top = 1f;
                float outer = v == 1 ? .855f : .57f, inner = v == 1 ? .99f : .72f;
                b.Extrude(new Vector2(left,0),new Vector2(right,0),new Vector2(inner,top),new Vector2(outer,top),.31f,.69f, Ivory);
                b.Extrude(new Vector2(right-.035f,0),new Vector2(right-.008f,0),
                    new Vector2(inner-.008f,top),new Vector2(inner-.035f,top),.285f,.32f, Gold);
                b.Extrude(new Vector2(0,0),new Vector2(left,0),new Vector2(outer,top),new Vector2(0,top),.23f,.77f,Ivory);
                // Trim silhouette and an optical pane remain distinct geometry.
                b.Pane(new Vector2(right,0),new Vector2(1,0),new Vector2(1,top),new Vector2(inner,top),BluePane);
                return;
            }
            Color glass = v == 3 ? RosePane : v == 7 ? BluePane : ClearPane;
            float width = v == 5 ? .044f : .075f;
            b.Box(0, 0, .40f, width, 1, .60f, Ivory);
            b.Box(1 - width, 0, .40f, 1, 1, .60f, Ivory);
            b.Box(0, 0, .40f, 1, width, .60f, Ivory);
            b.Box(0, 1 - width, .40f, 1, 1, .60f, Ivory);
            if (v != 3 && v != 7)
                WindowPane(b,width,width,1-width,1-width,v == 5 ? ClearPane : BluePane);
            if (v == 3 || v == 7)
            {
                for (int row = 0; row < 3; row++)
                for (int col = 0; col < 3; col++)
                {
                    float x = width + col * (1 - 2*width)/3, y = width + row * (1 - 2*width)/3;
                    float span = (1 - 2*width)/3;
                    Color pane = row == 1 && col == 1 ? AmberPane : (row + col) % 2 == 0 ? ClearPane : glass;
                    WindowPane(b,x,y,x+span,y+span,pane);
                }
                Ring(b,.5f,.5f,.478f,.30f,.36f,.031f,Gold,12,0);
                Ring(b,.5f,.5f,.522f,.30f,.36f,.031f,Gold,12,0);
                CrystalRosette(b);
            }
            else
            {
                if (v != 4) b.Box(.48f, .07f, .455f, .52f, .93f, .55f, Gold, false);
                if (v == 0 || v == 5) b.Box(.07f, .475f, .454f, .93f, .525f, .546f, Gold, false);
                if (v == 6) b.Box(0,.015f,.20f,1,.14f,.80f,Pearl);
            }
        }

        private static void WindowPane(Builder b, float x0, float y0, float x1, float y1, Color color)
            => b.Pane(new Vector2(x0,y0),new Vector2(x1,y0),new Vector2(x1,y1),new Vector2(x0,y1),color);

        private static void WideLancet(Builder b, int variant)
        {
            if (variant == 10)
            {
                const float peak = .92f;
                LancetJamb(b, .018f,.49f,peak,false);
                LancetJamb(b, .018f,.49f,peak,true);
                b.Box(0,peak,.22f,1,1,.78f,Ivory);
                b.Pane(new Vector2(.018f,0),new Vector2(.982f,0),
                    new Vector2(.51f,peak),new Vector2(.49f,peak),BluePane);
                return;
            }
            float bottom = variant == 8 ? .075f : .53f, top = variant == 8 ? .53f : .982f;
            LancetJamb(b,bottom,top,1,false);
            b.Pane(new Vector2(bottom,0),new Vector2(1,0),new Vector2(1,1),new Vector2(top,1),BluePane);
        }

        private static void LancetJamb(Builder b, float lower, float upper, float height, bool mirror)
        {
            float Hand(float x) => mirror ? 1-x : x;
            b.Extrude(new Vector2(Hand(0),0),new Vector2(Hand(lower),0),
                new Vector2(Hand(upper),height),new Vector2(Hand(0),height),.22f,.78f,Ivory);
            b.Extrude(new Vector2(Hand(lower-.016f),0),new Vector2(Hand(lower),0),
                new Vector2(Hand(upper),height),new Vector2(Hand(upper-.016f),height),.182f,.22f,Gold);
            b.Extrude(new Vector2(Hand(lower-.016f),0),new Vector2(Hand(lower),0),
                new Vector2(Hand(upper),height),new Vector2(Hand(upper-.016f),height),.78f,.818f,Gold);
        }

        private static void CrystalRosette(Builder b)
        {
            for (int i = 0; i < 4; i++)
            {
                double angle = Math.PI * i / 2;
                float dx = (float)Math.Cos(angle), dy = (float)Math.Sin(angle);
                b.Beam(P(.5f,.5f,.462f),P(.5f+.23f*dx,.5f+.27f*dy,.462f),.027f,BrightGold,false);
            }
            b.Cylinder(P(.5f,.5f,.444f),P(.5f,.5f,.554f),.077f,.061f,Gold,false);
        }

        private static void AzureSalon(Builder b, int v)
        {
            if (v == 8)
            {
                b.Cylinder(P(.15f,.01f,.20f),P(.15f,.36f,.20f),.052f,.081f,ShadowGold);
                b.Cylinder(P(.15f,.01f,.82f),P(.15f,.36f,.82f),.052f,.081f,ShadowGold);
                b.Box(.07f,.29f,.11f,1,.43f,.92f,Gold);
                b.Box(.15f,.43f,.13f,1,.56f,.79f,SkyBlue);
                b.Box(.11f,.43f,.77f,1,.92f,.94f,AzureBlue);
                b.Box(.11f,.90f,.77f,1,.96f,.94f,Gold,false);
                b.Box(.22f,.61f,.713f,.86f,.87f,.80f,SkyBlue,false);
                b.Box(.06f,.45f,.15f,.21f,.67f,.78f,Gold);
                b.Cylinder(P(.135f,.68f,.21f),P(.135f,.68f,.77f),.066f,.078f,SkyBlue,false);
                return;
            }
            Color fabric = v == 1 || v == 7 ? Rose : SkyBlue;
            Color lining = v == 1 || v == 7 ? Raspberry : AzureBlue;
            float seat = v < 2 ? .43f : .37f;
            if (v == 2 || v == 3 || v == 5)
            {
                float top = v == 2 ? .47f : .73f;
                Legs(b,top,.14f);
                b.Box(.055f,top,.07f,.945f,top+.105f,.93f,v == 2 ? Ivory : Walnut);
                b.Box(.044f,top+.037f,.061f,.956f,top+.067f,.939f,Gold,false);
                if (v == 5)
                {
                    b.Box(.12f,top-.15f,.12f,.88f,top,.25f,Walnut,false);
                    b.Box(.42f,top-.09f,.101f,.58f,top-.045f,.13f,BrightGold,false);
                }
                if (v == 2)
                {
                    b.Cylinder(P(.62f,top+.105f,.48f),P(.62f,top+.135f,.48f),.16f,.16f,Pearl,false);
                    b.Cylinder(P(.62f,top+.135f,.48f),P(.62f,top+.25f,.48f),.064f,.085f,Ivory,false);
                    b.Cylinder(P(.37f,top+.105f,.55f),P(.37f,top+.21f,.55f),.055f,.075f,AzureBlue,false);
                }
                return;
            }
            Legs(b, seat - .07f, v == 4 ? .2f : .12f);
            float x0 = v == 4 ? .15f : .025f, x1 = 1 - x0;
            b.Box(x0, seat-.10f, .10f, x1, seat, .89f, Gold);
            b.Box(x0+.035f, seat, .12f, x1-.035f, seat+.12f, .78f, fabric);
            if (v >= 6) return;
            b.Box(x0, seat-.01f, .76f, x1, .89f, .90f, lining);
            b.Box(x0, .88f, .755f, x1, .925f, .90f, Gold);
            for (int i = 0; i < 3; i++)
            {
                float x = .27f + i * .23f;
                b.Box(x-.066f, seat+.14f,.729f,x+.066f,.83f,.79f,fabric,false);
                b.Box(x-.018f,.72f,.713f,x+.018f,.755f,.739f,BrightGold,false);
            }
            if (v < 2)
            {
                b.Box(.04f,.43f,.15f,.15f,.61f,.79f,Gold);
                b.Box(.85f,.43f,.15f,.96f,.61f,.79f,Gold);
                b.Cylinder(P(.105f,.61f,.17f),P(.105f,.61f,.77f),.06f,.065f,lining,false);
                b.Cylinder(P(.895f,.61f,.17f),P(.895f,.61f,.77f),.06f,.065f,lining,false);
            }
        }

        private static void Legs(Builder b, float height, float inset)
        {
            foreach (float x in new[] { inset, 1 - inset })
            foreach (float z in new[] { inset, 1 - inset })
                b.Cylinder(P(x,.015f,z),P(x,height,z),.035f,.059f,ShadowGold);
        }

        private static void AzurePlant(Builder b, int v)
        {
            bool hanging = v == 2 || v == 3;
            float soil = v < 2 ? .32f : v == 2 ? .48f : v == 3 ? .92f : .29f;
            if (v < 2)
            {
                b.Box(.04f,0,.20f,.96f,soil,.80f,Ivory);
                b.Box(.02f,soil-.065f,.17f,.98f,soil,.83f,Gold,false);
                b.Box(.11f,soil-.01f,.28f,.89f,soil+.022f,.72f,Walnut,false);
            }
            else if (v != 3 && v != 5)
            {
                b.Cylinder(P(.5f,v == 2 ? .22f : .015f,.5f),P(.5f,soil,.5f),.17f,.28f,Ivory,!hanging);
                b.Cylinder(P(.5f,soil-.052f,.5f),P(.5f,soil+.008f,.5f),.29f,.29f,Gold,false);
            }
            if (v == 2)
            {
                b.Cylinder(P(.5f,.88f,.5f),P(.5f,1,.5f),.065f,.103f,Gold,false);
                for (int s = -1; s <= 1; s += 2)
                    b.Beam(P(.5f+s*.24f,.46f,.5f),P(.5f,.91f,.5f),.023f,ShadowGold,false);
            }
            if (v == 3)
                b.Beam(P(.48f,.988f,.68f),P(.50f,.16f,.50f),.026f,Foliage,false);
            for (int i = 0; i < 7; i++)
            {
                float x = .19f + (i * 13 % 59) / 100f, z = .29f + (i * 19 % 39) / 100f;
                float y = v == 3 ? .16f + i * .09f : soil + .15f + (i % 3) * .055f;
                b.Beam(P(.5f,soil,.54f),P(x,y,z),.021f,Foliage,false);
                b.Box(x-.087f,y-.047f,z-.056f,x+.081f,y+.005f,z+.060f,Foliage,false);
                if (v < 2 || v == 3)
                    RoseCluster(b,x,y,z);
                else if (v != 6)
                {
                    Color petal = i % 3 == 0 ? Ivory : v == 1 || v == 5 ? Rose : Raspberry;
                    b.Box(x-.049f,y,z-.047f,x+.049f,y+.075f,z+.047f,petal,false);
                    b.Box(x-.075f,y+.019f,z-.023f,x+.075f,y+.063f,z+.023f,Rose,false);
                    b.Box(x-.018f,y+.071f,z-.018f,x+.018f,y+.088f,z+.018f,BrightGold,false);
                }
            }
        }

        private static void RoseCluster(Builder b, float x, float y, float z)
        {
            b.Box(x-.12f,y-.032f,z-.095f,x+.12f,y+.07f,z+.095f,Foliage,false);
            b.Box(x-.087f,y+.035f,z-.067f,x+.087f,y+.124f,z+.067f,Raspberry,false);
            b.Box(x-.108f,y+.060f,z-.030f,x+.108f,y+.138f,z+.030f,Rose,false);
            b.Box(x-.033f,y+.10f,z-.073f,x+.033f,y+.148f,z+.073f,Rose,false);
            b.Box(x-.025f,y+.146f,z-.024f,x+.025f,y+.167f,z+.024f,WarmCrystal,false);
        }

        private static void AzureLight(Builder b, int v)
        {
            if (v == 3)
            {
                b.Box(.487f,0,.487f,.513f,1,.513f,ShadowGold,false);
                for (int i = 0; i < 5; i++)
                {
                    float y = i / 5f + .009f;
                    b.Box(.465f,y,.465f,.535f,y+.16f,.535f,ShadowGold,false);
                    b.Box(.48f,y+.13f,.48f,.52f,y+.19f,.52f,Gold,false);
                }
                return;
            }
            if (v <= 2)
            {
                float radius = v == 1 ? .38f : v == 2 ? .28f : .16f;
                b.Box(.462f,.12f,.462f,.538f,1,.538f,Gold,false);
                for (int i = 0; i < 6; i++)
                {
                    double a = Math.PI * i / 3;
                    float x = .5f + radius * (float)Math.Cos(a), z = .5f + radius * (float)Math.Sin(a);
                    b.Beam(P(.5f,.29f,.5f),P(x,.59f,z),.045f,BrightGold,false);
                    Crystal(b,x,.57f,z,.051f,.35f);
                    Crystal(b,x,.22f,z,.024f,.16f);
                }
                Crystal(b,.5f,.06f,.5f,.07f,.35f);
                return;
            }
            float center = v == 4 ? .67f : .5f;
            b.Box(.28f,v == 7 ? 0 : .08f,center-.16f,.72f,.18f,center+.16f,Gold);
            if (v == 4)
                b.Box(.37f,.15f,.73f,.63f,.82f,.94f,ShadowGold,false);
            b.Box(.46f,.15f,center-.04f,.54f,.48f,center+.04f,Gold,false);
            Crystal(b,.5f,.36f,center,v == 6 ? .23f : .14f,.46f,v == 6);
        }

        private static void Crystal(Builder b, float x, float y, float z, float radius, float height, bool blue = false)
        {
            Color tone = blue ? SkyBlue : WarmCrystal;
            b.Box(x-radius,y+height*.2f,z-radius,x+radius,y+height*.81f,z+radius,tone,false,false,true);
            b.Box(x-radius*.56f,y,z-radius*.56f,x+radius*.56f,y+height,z+radius*.56f,Ivory,false,false,true);
        }

        private static void AzureCabinet(Builder b, int v)
        {
            if (v <= 2)
            {
                if (v != 0)
                {
                    b.Box(.02f,0,.40f,.98f,1,1,Ivory);
                    if (v == 1)
                    {
                        b.Box(0,.23f,.19f,1,.35f,1,Pearl);
                        b.Box(0,.34f,.17f,1,.37f,1,Gold,false);
                        b.Box(0,.40f,.24f,1,.48f,1,Ivory,false);
                    }
                    else
                    {
                        b.Box(.08f,.04f,.18f,.92f,.23f,.94f,Pearl);
                        b.Box(.17f,.23f,.23f,.83f,.86f,.74f,Ivory);
                        b.Box(.16f,.86f,.20f,.84f,.97f,.88f,Gold,false);
                        for (int i = 0; i < 3; i++)
                            b.Box(.28f+.20f*i,.26f,.214f,.32f+.20f*i,.83f,.255f,Pearl,false);
                    }
                    return;
                }
                Color brick = new Color(89,63,50);
                b.Box(0,0,.045f,1,.143f,1,Pearl);
                b.Box(0,.14f,.42f,.15f,1,1,Ivory);
                b.Box(.85f,.14f,.42f,1,1,1,Ivory);
                b.Box(.15f,.14f,.83f,.85f,1,1,Dark);
                b.Box(.15f,.82f,.37f,.85f,1,.84f,brick);
                for (int i = 0; i < 4; i++)
                {
                    float y = .18f + .15f * i, spread = .25f - .043f*i;
                    b.Box(.15f,y,.821f,.85f,y+.011f,.84f,brick,false);
                    b.Box(.5f-spread,y,.53f+i*.046f,.5f+spread,y+.065f,.81f,Flame,false,false,true);
                }
                b.Cylinder(P(.26f,.22f,.49f),P(.74f,.23f,.66f),.082f,.070f,Walnut,false);
                b.Cylinder(P(.72f,.22f,.49f),P(.29f,.25f,.68f),.079f,.068f,brick,false);
                b.Beam(P(.42f,.24f,.57f),P(.56f,.73f,.67f),.082f,WarmCrystal,false);
                b.Beam(P(.66f,.22f,.63f),P(.56f,.58f,.63f),.091f,Flame,false);
                return;
            }
            float top = v == 7 ? .97f : .82f;
            b.Box(.055f,.06f,.13f,.945f,top,.92f,v == 5 || v == 6 ? Ivory : Walnut);
            b.Box(.03f,.075f,.065f,.97f,.15f,.94f,Gold,false);
            b.Box(.024f,top-.049f,.07f,.976f,top+.026f,.95f,v == 5 ? Navy : Ivory);
            for (int i = 0; i < 2; i++)
            {
                float x = .12f + i * .42f;
                b.Box(x,.22f,.088f,x+.33f,top-.11f,.14f,v == 7 || v == 3 ? Pearl : AzureBlue,false);
                b.Box(x+.12f,top-.24f,.051f,x+.22f,top-.18f,.092f,BrightGold,false);
            }
            if (v == 3)
                b.Box(.23f,top+.02f,.65f,.77f,.99f,.74f,new Color(170,199,217),false);
            if (v == 5)
                foreach (float x in new[] { .28f, .72f })
                    b.Cylinder(P(x,.845f,.51f),P(x,.87f,.51f),.143f,.143f,Dark,false);
            if (v == 6)
            {
                b.Box(.20f,.845f,.30f,.80f,.875f,.73f,AzureBlue,false);
                b.Beam(P(.52f,.846f,.77f),P(.52f,.979f,.77f),.032f,Gold,false);
                b.Beam(P(.52f,.977f,.76f),P(.52f,.977f,.62f),.032f,Gold,false);
            }
        }

        private static void AzureCanopy(Builder b, int v)
        {
            Color fabric = v == 2 || v == 3 || v == 6 ? Rose : SkyBlue;
            if (v < 4)
            {
                b.Box(.025f,.12f,0,.975f,.26f,1,ShadowGold);
                b.Box(.035f,.26f,0,.965f,.48f,1,Ivory);
                b.Box(.037f,.46f,0,.963f,.53f,.91f,fabric);
                b.Box(.035f,.46f,.04f,.065f,.54f,.91f,Gold,false);
                b.Box(.935f,.46f,.04f,.965f,.54f,.91f,Gold,false);
                if ((v & 1) == 0)
                {
                    b.Box(.04f,.19f,.83f,.96f,.81f,.98f,Gold);
                    b.Box(.14f,.49f,.79f,.86f,.75f,.85f,fabric,false);
                    b.Box(.14f,.50f,.44f,.86f,.64f,.74f,Ivory,false);
                }
                else b.Box(.052f,.23f,.025f,.948f,.60f,.15f,Gold);
            }
            else if (v == 4 || v == 7)
            {
                b.Cylinder(P(.5f,0,.5f),P(.5f,1,.5f),.08f,.06f,Gold);
                b.Cylinder(P(.5f,.67f,.5f),P(.5f,.83f,.5f),.125f,.085f,Ivory,false);
                if (v == 7) b.Box(.47f,.04f,.50f,.65f,.97f,.73f,Rose,false);
            }
            else
            {
                b.Box(0,.74f,.02f,1,.87f,.98f,fabric);
                b.Box(0,.63f,.03f,1,.71f,.10f,Gold,false);
                for (int i = 0; i < 5; i++)
                    b.Box(i*.2f+.015f,.51f,.042f,i*.2f+.18f,.77f,.065f,fabric,false);
            }
        }

        private static void AzureStair(Builder b, int v)
        {
            if (v == 0 || v == 1 || v == 6)
            {
                b.Box(0,0,0,1,.487f,1,Ivory);
                b.Box(0,.487f,.5f,1,.987f,1,Ivory);
                if (v == 6)
                {
                    b.Box(0,.487f,0,1,.502f,.5f,AzureBlue,false);
                    b.Box(0,.987f,.5f,1,1,1,AzureBlue,false);
                    b.Box(0,.451f,.002f,1,.490f,.023f,Gold,false);
                    b.Box(0,.953f,.478f,1,.991f,.502f,Gold,false);
                    return;
                }
                b.Box(.095f,.482f,0,.905f,.50f,.5f,Gold);
                b.Box(.095f,.982f,.5f,.905f,.996f,1,Gold);
                b.Box(.145f,.492f,.002f,.855f,.509f,.495f,v == 0 ? AzureBlue : Pearl,false);
                b.Box(.145f,.987f,.502f,.855f,1,.995f,v == 0 ? AzureBlue : Pearl,false);
            }
            else if (v == 3 || v == 4)
            {
                b.Box(0,0,0,1,.982f,1,Ivory);
                b.Box(.02f,.980f,.02f,.98f,.988f,.98f,v == 3 ? AzureBlue : Rose,false);
                b.Box(.09f,.986f,.09f,.91f,.994f,.91f,Gold,false);
                b.Box(.13f,.992f,.13f,.87f,1,.87f,v == 3 ? AzureBlue : Rose,false);
            }
            else
            {
                if (v == 2)
                {
                    b.Cylinder(P(.5f,0,.56f),P(.5f,.57f,.56f),.085f,.077f,Ivory);
                    b.Beam(P(.5f,.021f,.021f),P(.5f,.979f,.979f),.052f,Gold);
                }
                else
                {
                    b.Cylinder(P(.5f,0,.5f),P(.5f,.72f,.5f),.085f,.077f,Ivory);
                    b.Cylinder(P(.5f,.69f,.5f),P(.5f,.93f,.5f),.12f,.075f,Gold);
                }
            }
        }
    }
}
