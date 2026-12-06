using System;
using Engine;

namespace SCIEPort.Features.Architecture
{
    // Original palace furniture: geometry, not a painted substitute for relief.
    // Existing IDs/forms keep their footprint, facing and interaction contracts.
    internal static partial class ArchitectureGeometry
    {
        private static void RoyalLeg(Builder b, float x, float z, float height)
        {
            float s = x < .5f ? 1 : -1;
            Vector3[] path = { P(x, .025f, z), P(x+s*.025f,height*.26f,z),
                P(x-s*.018f,height*.68f,z), P(x,height,z) };
            b.Tube(path,.035f,ShadowGold);
            b.Cylinder(P(x,height*.65f,z),P(x,height*.85f,z),.049f,.054f,Gold,false,8);
            b.Cylinder(P(x,.015f,z),P(x,.050f,z),.043f,.038f,Gold,false,8);
        }

        private static void RoyalApron(Builder b, float x0, float x1, float y, float z)
        {
            b.Box(x0,y-.045f,z,x1,y+.025f,z+.05f,ShadowGold,false);
            b.Tube(new[] { P(x0,y,z-.006f), P(x0+(x1-x0)*.25f,y-.045f,z-.006f),
                P((x0+x1)*.5f,y-.057f,z-.006f), P(x1-(x1-x0)*.25f,y-.045f,z-.006f),
                P(x1,y,z-.006f) }, .014f,Gold);
            b.Ellipsoid(P((x0+x1)*.5f,y-.029f,z-.013f),P(.049f,.025f,.015f),BrightGold);
        }

        private static void RoyalSalon(Builder b, int form)
        {
            if (form == 2 || form == 3 || form == 5 || form == 11 || form == 12 || form == 13)
            { RoyalTable(b,form); return; }
            bool pink = form == 1 || form == 7, chair = form == 4, stool = form == 6 || form == 7;
            bool end = form == 8 || form == 9, middle = form == 10;
            Color fabric = pink ? Rose : SkyBlue, lining = pink ? Raspberry : AzureBlue;
            float x0 = middle ? 0 : chair ? .15f : end ? .06f : .025f;
            float x1 = end || middle ? 1 : 1-x0;
            float seat = chair || stool ? .37f : .43f;
            if (form == 9 || middle) seat = .44f;
            foreach (float x in end ? new[] { .15f } : middle ? new float[0] : new[] { chair ? .21f : .13f, chair ? .79f : .87f })
                foreach (float z in new[] { .19f,.82f }) RoyalLeg(b,x,z,seat-.09f);
            b.BeveledBox(P(x0,seat-.12f,.10f),P(x1,seat,.92f),.018f,Gold,true);
            RoyalApron(b,x0+.04f,x1-.04f,seat-.047f,.075f);
            float inset = chair ? .035f : end ? .17f : middle ? .014f : .125f;
            float cushion0 = x0+inset, cushion1 = x1-(end||middle ? .013f : inset);
            b.BeveledBox(P(cushion0,seat,.13f),P(cushion1,seat+.12f,.78f),.038f,fabric,true);
            b.Tube(new[] { P(cushion0+.025f,seat+.045f,.127f),P(cushion1-.025f,seat+.045f,.127f) },.009f,Ivory);
            if (stool) return;
            b.BeveledBox(P(x0,seat-.01f,.77f),P(x1,.935f,.93f),.025f,Gold,true);
            b.BeveledBox(P(x0+.04f,seat+.02f,.925f),P(x1-.025f,.887f,.945f),.007f,lining,false);
            Frame(b,x0+.075f,x1-.055f,seat+.06f,.86f,.944f,Gold);
            b.BeveledBox(P(x0+.045f,seat+.03f,.735f),P(x1-.025f,.895f,.805f),.035f,lining,false);
            b.BeveledBox(P(cushion0,seat+.145f,.707f),P(cushion1,.86f,.77f),.045f,fabric,false);
            // Small recessed buttons give the back a tailored, upholstered scale.
            for (int i=0;i<3;i++)
                b.Ellipsoid(P(cushion0+(cushion1-cushion0)*(i+1)/4,.755f,.701f),P(.012f,.012f,.009f),Gold);
            b.Tube(new[] { P(x0+.025f,.919f,.758f),P((x0+x1)*.5f,.968f,.79f),P(x1-.015f,.919f,.758f) },.018f,Gold);
            if (!chair && !middle)
            {
                foreach (float x in end ? new[] { .145f } : new[] { .105f,.895f })
                {
                    b.BeveledBox(P(x-.066f,.46f,.18f),P(x+.066f,.63f,.83f),.035f,lining,true);
                    b.Cylinder(P(x,.64f,.21f),P(x,.64f,.78f),.069f,.064f,fabric,false,10);
                    b.Cylinder(P(x,.64f,.155f),P(x,.64f,.18f),.054f,.061f,Gold,false,10);
                }
                b.Ellipsoid(P(end ? .36f : .30f,.64f,.65f),P(.095f,.105f,.048f),Ivory);
                b.Ellipsoid(P(end ? .36f : .30f,.64f,.600f),P(.022f,.023f,.009f),Gold);
            }
        }

        private static void RoyalTable(Builder b, int form)
        {
            bool low = form == 2 || form == 12, half = form == 11, floral = form == 13;
            float top = low ? .47f : floral ? .61f : .73f, right = half ? 1 : .945f;
            foreach (float x in half ? new[] { .15f } : new[] { .15f,.85f })
                foreach (float z in new[] { .18f,.82f }) RoyalLeg(b,x,z,top);
            b.BeveledBox(P(.05f,top,.065f),P(right,top+.105f,.935f),.022f,low||floral ? Ivory : Walnut,true);
            b.BeveledBox(P(.044f,top+.032f,.058f),P(half?1:.956f,top+.061f,.942f),.018f,Gold,false);
            RoyalApron(b,.12f,half?.98f:.88f,top-.022f,.10f);
            if (form == 5)
            {
                b.Box(.12f,top-.15f,.12f,.88f,top,.25f,Walnut,false);
                b.Cylinder(P(.50f,top-.08f,.080f),P(.50f,top-.08f,.12f),.024f,.024f,Gold,false,8);
                b.Box(.22f,.837f,.34f,.69f,.848f,.70f,Ivory,false);
                b.Box(.25f,.850f,.43f,.60f,.854f,.45f,ShadowGold,false);
                b.Cylinder(P(.79f,.835f,.68f),P(.79f,.90f,.68f),.038f,.031f,Navy,false,8);
                b.Tube(new[] {P(.79f,.88f,.68f),P(.72f,.98f,.71f)},.008f,Gold);
            }
            else if (floral)
            {
                b.Cylinder(P(.5f,.715f,.51f),P(.5f,.80f,.51f),.07f,.11f,Ivory,false,10);
                b.Cylinder(P(.5f,.79f,.51f),P(.5f,.86f,.51f),.11f,.055f,Ivory,false,10);
                foreach (float x in new[] {.38f,.5f,.62f})
                {
                    b.Tube(new[] {P(.5f,.84f,.51f),P(x,.94f,.49f)},.008f,Foliage);
                    RoyalRose(b,x,.935f,.49f,.054f);
                }
            }
            else if (half || form == 3) AzurePlaceSetting(b,.52f,.50f,top+.105f);
            else
            {
                float y = top+.105f;
                b.Cylinder(P(.5f,y,.50f),P(.5f,y+.022f,.50f),.29f,.29f,Gold,false,16);
                RoyalTeapot(b,.36f,y+.023f,.55f);
                foreach (float x in new[] {.59f,.70f})
                {
                    b.Cylinder(P(x,y+.025f,.39f),P(x,y+.04f,.39f),.065f,.068f,Ivory,false,10);
                    b.Cylinder(P(x,y+.04f,.39f),P(x,y+.115f,.39f),.040f,.047f,AzureBlue,false,10);
                    b.Tube(new[]{P(x+.043f,y+.105f,.39f),P(x+.075f,y+.085f,.39f),P(x+.043f,y+.052f,.39f)},.008f,Gold);
                }
            }
        }

        private static void RoyalTeapot(Builder b, float x, float y, float z)
        {
            b.Ellipsoid(P(x,y+.086f,z),P(.092f,.085f,.080f),Ivory);
            b.Cylinder(P(x,y+.147f,z),P(x,y+.172f,z),.069f,.048f,Gold,false,10);
            b.Ellipsoid(P(x,y+.184f,z),P(.018f,.016f,.018f),AzureBlue);
            b.Tube(new[]{P(x-.070f,y+.07f,z),P(x-.13f,y+.12f,z),P(x-.16f,y+.16f,z)},.021f,Ivory);
            b.Tube(new[]{P(x+.07f,y+.14f,z),P(x+.13f,y+.14f,z),P(x+.15f,y+.065f,z),P(x+.07f,y+.03f,z)},.012f,Gold);
        }

        private static void RoyalRose(Builder b, float x, float y, float z, float r)
        {
            for (int i=0;i<5;i++)
            {
                float a=i*MathUtils.PI*2/5;
                b.Ellipsoid(P(x+(float)Math.Cos(a)*r*.43f,y,z+(float)Math.Sin(a)*r*.43f),P(r*.64f,r*.42f,r*.64f),i%2==0?Rose:Raspberry,6,3);
            }
            b.Ellipsoid(P(x,y+.022f,z),P(r*.45f,r*.43f,r*.45f),Ivory,6,3);
        }

        private static void RoyalBed(Builder b, int form)
        {
            AzureCanopy(b,form); // native sleep surface, footprint and head/foot remain intact
            Color cloth = form>=2 ? Rose : SkyBlue;
            if ((form&1)==0)
            {
                b.BeveledBox(P(.12f,.50f,.47f),P(.88f,.65f,.73f),.055f,Ivory,false);
                b.Tube(new[]{P(.15f,.755f,.775f),P(.5f,.90f,.87f),P(.85f,.755f,.775f)},.022f,Gold);
                for(int i=0;i<3;i++) b.Ellipsoid(P(.32f+i*.18f,.68f,.775f),P(.012f,.013f,.012f),Gold);
            }
            else
            {
                b.BeveledBox(P(.07f,.52f,.22f),P(.93f,.56f,.60f),.018f,form>=2?Raspberry:AzureBlue,false);
                for(int i=0;i<7;i++) b.Box(.10f+i*.125f,.56f,.25f,.111f+i*.125f,.564f,.57f,Gold,false);
                b.Tube(new[]{P(.10f,.58f,.16f),P(.5f,.66f,.10f),P(.90f,.58f,.16f)},.018f,Gold);
            }
        }

        private static void RoyalCabinet(Builder b, int form)
        {
            if(form==15)
            {
                // Freestanding preparation island, finished on all four sides.
                // Decorative worktop; inventory remains in the native storage cabinets.
                b.BeveledBox(P(.045f,.045f,.10f),P(.955f,.70f,.90f),.02f,Ivory,true);
                foreach(float z in new[]{.095f,.905f})
                {
                    Frame(b,.10f,.90f,.16f,.64f,z,Gold);
                    b.Box(.47f,.40f,z-.012f,.53f,.43f,z+.020f,Gold,false);
                }
                b.BeveledBox(P(.015f,.70f,.065f),P(.985f,.785f,.935f),.015f,Walnut,true);
                b.Box(.025f,.72f,.061f,.975f,.742f,.075f,Gold,false);
                b.BeveledBox(P(.10f,.785f,.27f),P(.58f,.805f,.73f),.018f,Walnut,false);
                b.Ellipsoid(P(.33f,.844f,.51f),P(.18f,.065f,.12f),Gold,10,4);
                for(int i=0;i<3;i++)
                    b.Tube(new[]{P(.22f+i*.10f,.885f,.45f),P(.25f+i*.10f,.900f,.53f)},.009f,Ivory);
                b.Cylinder(P(.76f,.785f,.48f),P(.76f,.845f,.48f),.10f,.14f,Ivory,false,12);
                foreach(float x in new[]{.70f,.80f})
                {
                    b.Ellipsoid(P(x,.875f,.48f),P(.045f,.046f,.045f),Rose,8,4);
                    b.Beam(P(x,.916f,.48f),P(x+.01f,.945f,.48f),.008f,Foliage,false);
                }
                return;
            }
            if (form<8)
            {
                AzureCabinet(b,form);
                if(form==1) RoyalScroll(b,.5f,.61f,.38f,.24f);
                if(form==2) RoyalScroll(b,.5f,.56f,.204f,.16f);
                if(form==3 || form==4 || form==7)
                    foreach(float x in new[]{.285f,.705f}) RoyalScroll(b,x,.48f,.075f,.10f);
                return;
            }
            if(form==8 || form==9) { RoyalBookcase(b,form==9); return; }
            if(form==13)
            {
                b.AddCollision(P(.035f,.11f,.54f),P(.965f,.94f,1));
                b.Box(.035f,.11f,.94f,.965f,.94f,1,Ivory,false);
                b.Box(.035f,.11f,.54f,.085f,.94f,1,Ivory,false);
                b.Box(.915f,.11f,.54f,.965f,.94f,1,Ivory,false);
                b.Box(.035f,.89f,.54f,.965f,.94f,1,Ivory,false);
                b.Box(.09f,.18f,.935f,.91f,.87f,.945f,Navy,false);
                for(int row=0;row<2;row++)
                {
                    float y=.22f+row*.34f;
                    b.Box(.065f,y-.035f,.54f,.935f,y,.99f,Gold,false);
                    for(int i=0;i<3;i++)
                    {
                        float x=.24f+i*.26f;
                        b.Cylinder(P(x,y+.13f,.64f),P(x,y+.13f,.674f),.12f,.12f,Ivory,false,12);
                        b.Cylinder(P(x,y+.13f,.634f),P(x,y+.13f,.64f),.086f,.086f,AzureBlue,false,12);
                    }
                }
                return;
            }
            Color panel = form==11?Rose:form==12?Navy:Ivory;
            b.Box(.015f,.01f,.92f,.985f,.99f,1,panel,true);
            Frame(b,.06f,.94f,.06f,.94f,.898f,Gold);
            Frame(b,.09f,.91f,.09f,.91f,.891f,Ivory);
            if(form==10 || form==11)
            {
                b.Box(0,.02f,.86f,1,.10f,1,Pearl,false);
                b.Box(0,.90f,.865f,1,.97f,1,Ivory,false);
                RoyalScroll(b,.5f,.52f,.874f,.19f);
            }
            else if(form==12)
            {
                // Raised stars and a crescent; this is a decorative panel, not a mirror.
                for(int i=0;i<10;i++)
                {
                    float a=(i-4)*MathUtils.PI/9;
                    b.Tube(new[]{P(.49f+(float)Math.Cos(a)*.22f,.51f+(float)Math.Sin(a)*.28f,.877f),
                        P(.49f+(float)Math.Cos(a+.22f)*.22f,.51f+(float)Math.Sin(a+.22f)*.28f,.877f)},.016f,Gold);
                }
                foreach(Vector3 p in new[]{P(.27f,.74f,.87f),P(.30f,.32f,.87f),P(.72f,.79f,.87f)})
                { b.Beam(p-P(.045f,0,0),p+P(.045f,0,0),.013f,Gold,false); b.Beam(p-P(0,.055f,0),p+P(0,.055f,0),.013f,Gold,false); }
            }
            else
            {
                RoyalScroll(b,.5f,.43f,.875f,.28f);
                foreach(float x in new[]{.31f,.5f,.69f}) RoyalRose(b,x,.72f,.84f,.065f);
            }
        }

        private static void Frame(Builder b,float x0,float x1,float y0,float y1,float z,Color c)
        {
            b.Box(x0,y0,z,x1,y0+.02f,z+.02f,c,false); b.Box(x0,y1-.02f,z,x1,y1,z+.02f,c,false);
            b.Box(x0,y0,z,x0+.02f,y1,z+.02f,c,false); b.Box(x1-.02f,y0,z,x1,y1,z+.02f,c,false);
        }

        private static void RoyalScroll(Builder b,float x,float y,float z,float size)
        {
            foreach(int sign in new[]{-1,1})
            {
                var points=new Vector3[9];
                for(int i=0;i<points.Length;i++)
                {
                    float a=i*.54f, r=size*(1-i*.075f);
                    points[i]=P(x+sign*(size*.25f+(float)Math.Sin(a)*r),y+(float)Math.Cos(a)*r*.7f,z);
                }
                b.Tube(points,.010f,Gold);
            }
        }

        private static void RoyalBookcase(Builder b,bool crown)
        {
            b.AddCollision(P(.025f,0,.36f),P(.975f,1,1));
            b.Box(.025f,0,.93f,.975f,1,1,Walnut,false);
            b.Box(.025f,0,.40f,.080f,1,1,Walnut,false);
            b.Box(.920f,0,.40f,.975f,1,1,Walnut,false);
            b.Box(.075f,.065f,.925f,.925f,.94f,.935f,Dark,false);
            foreach(float x in new[]{.035f,.92f}) b.Box(x,0,.40f,x+.045f,1,.47f,Gold,false);
            for(int row=0;row<3;row++)
            {
                float y=.075f+row*.282f;
                b.Box(.06f,y,.39f,.94f,y+.035f,.98f,Ivory,false);
                for(int i=0;i<8;i++)
                {
                    float x=.10f+i*.10f, h=.17f+((i+row*3)%3)*.024f;
                    Color c=(i+row)%4==0?Navy:(i+row)%4==1?Raspberry:(i+row)%4==2?Foliage:AzureBlue;
                    b.Box(x,y+.035f,.40f,x+.072f,y+.035f+h,.75f,c,false);
                    b.Cylinder(P(x+.036f,y+.035f,.40f),P(x+.036f,y+.035f+h,.40f),.036f,.036f,c,false,6);
                    b.Box(x+.008f,y+.065f,.394f,x+.063f,y+.073f,.405f,Gold,false);
                    b.Box(x+.008f,y+h,.394f,x+.063f,y+h+.008f,.405f,Gold,false);
                }
            }
            if(crown)
            {
                b.Box(0,.93f,.36f,1,.97f,1,Gold,false);
                b.Box(.015f,.97f,.385f,.985f,1,1,Ivory,false);
            }
            else b.Box(.015f,0,.36f,.985f,.065f,1,Ivory,false);
        }

        private static void RoyalDrapery(Builder b,int form)
        {
            bool pink=form==7 || form==8 || form==10 || form==12;
            Color fabric=pink?Rose:SkyBlue, shade=pink?Raspberry:AzureBlue;
            if(form==9 || form==10)
            {
                b.Box(0,0,.95f,1,.49f,1,Ivory,false);
                b.Cylinder(P(.01f,.49f,.89f),P(.99f,.49f,.89f),.028f,.028f,Gold,false,8);
                b.Fabric(0,1,.14f,.47f,.91f,fabric,true);
                for(int i=0;i<7;i++)
                {
                    float x=.07f+i*.143f, y=.15f-.05f*(float)Math.Sin(x*MathUtils.PI);
                    b.Tube(new[]{P(x,y+.02f,.86f),P(x,y-.055f,.86f)},.008f,Gold);
                    b.Ellipsoid(P(x,y-.068f,.86f),P(.014f,.022f,.014f),Gold,6,3);
                }
                return;
            }
            if (b.CurtainClosed)
            {
                // Each occupied column fills its pane. Adjacent sections share the same fold profile.
                b.Fabric(0, 1, 0, 1, .925f, fabric, false, fullWidth: true);
                return;
            }
            bool upper=form==5 || form==7;
            // A/B share the same attachment plane and continuous seam at the cell boundary.
            b.Fabric(.025f,.35f,0,1,.925f,fabric,false,upper,form>=11);
            if(upper)
            {
                b.Box(.03f,.04f,.858f,.245f,.085f,.88f,Gold,false);
                b.Tube(new[]{P(.24f,.075f,.87f),P(.30f,.02f,.87f)},.010f,Gold);
            }
            else if(form<11)
            {
                b.Box(.04f,.025f,.87f,.32f,.045f,.90f,Gold,false);
            }
        }

        private sealed partial class Builder
        {
            // Closed chamfered boxes avoid the brick-like edges of upholstered furniture.
            internal void BeveledBox(Vector3 lo,Vector3 hi,float bevel,Color color,bool collision)
            {
                float r=Math.Min(bevel,Math.Min(hi.X-lo.X,Math.Min(hi.Y-lo.Y,hi.Z-lo.Z))*.45f);
                Vector3[][] rings=new Vector3[4][];
                for(int j=0;j<4;j++)
                {
                    float inset=j==0||j==3?r*.45f:0, y=j==0?lo.Y:j==1?lo.Y+r:j==2?hi.Y-r:hi.Y;
                    float x0=lo.X+inset,x1=hi.X-inset,z0=lo.Z+inset,z1=hi.Z-inset;
                    // The inset rings must leave space between opposite corner cuts on thin trim.
                    float corner=r-inset;
                    rings[j]=new[]{P(x0+corner,y,z0),P(x1-corner,y,z0),P(x1,y,z0+corner),P(x1,y,z1-corner),
                        P(x1-corner,y,z1),P(x0+corner,y,z1),P(x0,y,z1-corner),P(x0,y,z0+corner)};
                }
                Vector3 center=(lo+hi)*.5f;
                for(int i=0;i<8;i++)
                {
                    int n=(i+1)%8;
                    for(int j=0;j<3;j++)
                        Quad(rings[j][i],rings[j][n],rings[j+1][n],rings[j+1][i],(rings[j][i]+rings[j+1][n])*.5f-center,color,false,false);
                    Triangle(P(center.X,lo.Y,center.Z),rings[0][n],rings[0][i],-Vector3.UnitY,color);
                    Triangle(P(center.X,hi.Y,center.Z),rings[3][i],rings[3][n],Vector3.UnitY,color);
                }
                if(collision) AddCollision(lo,hi);
            }

            internal void AddCollision(Vector3 lo,Vector3 hi)
            {
                Vector3 a=Vector3.Transform(lo,transform), b=Vector3.Transform(hi,transform);
                boxes.Add(new BoundingBox(Vector3.Min(a,b),Vector3.Max(a,b)));
            }

            internal void Ellipsoid(Vector3 center,Vector3 radius,Color color,int sides=8,int bands=4)
            {
                Vector3 Point(int i,int j)
                {
                    float a=i*2*MathUtils.PI/sides, t=-MathUtils.PI/2+j*MathUtils.PI/bands;
                    return center+P(radius.X*(float)(Math.Cos(a)*Math.Cos(t)),radius.Y*(float)Math.Sin(t),radius.Z*(float)(Math.Sin(a)*Math.Cos(t)));
                }
                for(int j=0;j<bands;j++) for(int i=0;i<sides;i++)
                {
                    Vector3 a=Point(i,j),c=Point(i+1,j+1),d=Point(i,j+1),e=Point(i+1,j);
                    Vector3 normal=(a+c+d+e)*.25f-center;
                    if(j==0) Triangle(a,c,d,normal,color);
                    else if(j==bands-1) Triangle(a,e,c,normal,color);
                    else Quad(a,e,c,d,normal,color,false,false);
                }
            }

            internal void Tube(Vector3[] points,float radius,Color color)
            {
                // Low-sided continuous sweep: shared joins, no stacked capped cylinders.
                var rings=new Vector3[points.Length][];
                Vector3 u = Vector3.Zero;
                for(int i=0;i<points.Length;i++)
                {
                    Vector3 axis=points[Math.Min(i+1,points.Length-1)]-points[Math.Max(0,i-1)]; axis/=axis.Length();
                    // Carry the ring axis along the curve so successive rings retain their vertex order.
                    u -= axis * Vector3.Dot(u, axis);
                    if (u.LengthSquared() < .000001f)
                        u = Vector3.Cross(axis, Math.Abs(axis.Y) > .9f ? Vector3.UnitX : Vector3.UnitY);
                    u /= u.Length();
                    Vector3 v=Vector3.Cross(axis,u); rings[i]=new Vector3[6];
                    for(int j=0;j<6;j++) rings[i][j]=points[i]+radius*(u*(float)Math.Cos(j*MathUtils.PI/3)+v*(float)Math.Sin(j*MathUtils.PI/3));
                }
                for(int i=0;i<points.Length-1;i++) for(int j=0;j<6;j++)
                {
                    int n=(j+1)%6;
                    Quad(rings[i][j],rings[i][n],rings[i+1][n],rings[i+1][j],rings[i][j]-points[i],color,false,false);
                    if(i==0) Triangle(points[0],rings[0][n],rings[0][j],points[0]-points[1],color);
                    if(i==points.Length-2) Triangle(points[i+1],rings[i+1][j],rings[i+1][n],points[i+1]-points[i],color);
                }
            }

            internal void Fabric(float x0,float x1,float y0,float y1,float z,Color color,bool swag,bool tied=false,bool straight=false,bool fullWidth=false)
            {
                const int strips=12, rows=4;
                Vector3 ClothPoint(int i,int j,bool back)
                {
                    float t=i/(float)strips,h=j/(float)rows;
                    float width=swag||fullWidth?1:straight?.60f:tied?.60f+.40f*h:1-.40f*h;
                    float y=y0+(y1-y0)*h-(swag?(1-h)*.12f*(float)Math.Sin(t*MathUtils.PI):0);
                    return P(x0+(x1-x0)*t*width,y,z+(i%2==0?-.035f:.005f)+(back?.012f:0));
                }
                for(int j=0;j<rows;j++) for(int i=0;i<strips;i++)
                {
                    Vector3 a=ClothPoint(i,j,false),c=ClothPoint(i+1,j+1,false),d=ClothPoint(i,j+1,false),e=ClothPoint(i+1,j,false);
                    Quad(a,e,c,d,-Vector3.UnitZ,color,false,false);
                    Vector3 aa=ClothPoint(i,j,true),cc=ClothPoint(i+1,j+1,true),dd=ClothPoint(i,j+1,true),ee=ClothPoint(i+1,j,true);
                    Quad(aa,dd,cc,ee,Vector3.UnitZ,color,false,false);
                    if(i==0) Quad(a,d,dd,aa,-Vector3.UnitX,color,false,false);
                    if(i==strips-1) Quad(e,ee,cc,c,Vector3.UnitX,color,false,false);
                    if(j==0) Quad(a,aa,ee,e,-Vector3.UnitY,color,false,false);
                    if(j==rows-1) Quad(d,c,cc,dd,Vector3.UnitY,color,false,false);
                }
                // Thin visual fabric has no walk-blocking collision; the actual window/wall remains behind it.
            }
        }
    }
}
