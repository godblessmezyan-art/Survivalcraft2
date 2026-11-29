using Engine;

namespace SCIEPort.Features.Architecture
{
    internal static partial class ArchitectureGeometry
    {
        private static void AzureSalonDetail(Builder b, int form)
        {
            if (form == 9 || form == 10)
            {
                bool end = form == 9;
                float edge = end ? .06f : 0f;
                b.Box(edge,.22f,.07f,1,.31f,.93f,Gold);
                b.Box(edge,.31f,.085f,1,.46f,.915f,Navy);
                b.Box(edge,.46f,.10f,1,.56f,.775f,SkyBlue);
                b.Box(edge,.42f,.78f,1,.91f,.92f,AzureBlue);
                b.Box(edge,.907f,.776f,1,.963f,.925f,Gold);
                b.Box(edge+.08f,.59f,.746f,.97f,.86f,.795f,SkyBlue,false);
                if (end)
                {
                    b.Cylinder(P(.15f,0,.17f),P(.15f,.23f,.17f),.06f,.073f,ShadowGold);
                    b.Cylinder(P(.15f,0,.83f),P(.15f,.23f,.83f),.06f,.073f,ShadowGold);
                    b.Box(.079f,.50f,.12f,.23f,.72f,.86f,AzureBlue);
                    b.Cylinder(P(.15f,.722f,.21f),P(.15f,.722f,.81f),.077f,.079f,SkyBlue,false);
                    for (int i=0; i<3; i++)
                        b.Cylinder(P(.38f+i*.21f,.72f,.738f),P(.38f+i*.21f,.72f,.768f),.024f,.024f,Gold,false);
                }
                return;
            }
            if (form == 11)
            {
                foreach (float z in new[] { .18f, .82f })
                {
                    b.Cylinder(P(.16f,0,z),P(.16f,.73f,z),.037f,.067f,ShadowGold);
                    b.Cylinder(P(.16f,.13f,z),P(.16f,.59f,z),.071f,.051f,Walnut,false);
                }
                b.Box(.05f,.72f,.057f,1,.830f,.943f,Walnut);
                b.Box(.043f,.762f,.048f,1,.789f,.952f,Gold,false);
                AzurePlaceSetting(b,.52f,.50f,.83f);
                return;
            }
            AzureSalon(b, 2);
            b.Cylinder(P(.26f,.58f,.32f),P(.26f,.61f,.32f),.13f,.132f,Gold,false);
            b.Cylinder(P(.26f,.61f,.32f),P(.26f,.76f,.32f),.12f,.081f,Ivory,false);
            b.Cylinder(P(.26f,.76f,.32f),P(.26f,.791f,.32f),.090f,.075f,AzureBlue,false);
            b.Beam(P(.15f,.67f,.32f),P(.055f,.76f,.32f),.035f,Gold,false);
            AzurePlaceSetting(b,.53f,.79f,.58f);
        }

        private static void AzurePlaceSetting(Builder b, float x, float z, float y)
        {
            b.Cylinder(P(x,y,z),P(x,y+.026f,z),.137f,.154f,Gold,false);
            b.Cylinder(P(x,y+.024f,z),P(x,y+.040f,z),.125f,.135f,Ivory,false);
            b.Box(x-.073f,y+.04f,z-.038f,x+.073f,y+.073f,z+.038f,Rose,false);
            b.Box(x+.173f,y+.007f,z-.096f,x+.198f,y+.021f,z+.095f,Gold,false);
            b.Cylinder(P(x-.199f,y,z+.06f),P(x-.199f,y+.092f,z+.06f),.039f,.047f,AzureBlue,false);
        }

        private static void AzureStorage(Builder b, int form)
        {
            if (form == 1) { AzureWardrobe(b, false); return; }
            if (form == 0) { AzureCabinet(b, 4); return; }
            bool bedside = form == 2 || form == 3;
            Color painted = form == 3 ? Rose : form == 4 ? Ivory : AzureBlue;
            b.Box(.070f,.06f,.12f,.930f,.605f,.88f,painted);
            b.Box(.070f,.557f,.085f,.930f,.634f,.915f,Ivory);
            b.Box(.081f,.104f,.086f,.919f,.144f,.91f,Gold,false);
            b.Box(.145f,.25f,.093f,.855f,.508f,.133f,form == 3 ? Raspberry : Navy,false);
            b.Box(.40f,.331f,.085f,.60f,.369f,.102f,Gold,false);
            if (!bedside) return;

            // Structural column and light support share the owning cell.
            b.Cylinder(P(.5f,.62f,.5f),P(.5f,1,.5f),.072f,.064f,Gold);
            b.Cylinder(P(.5f,.634f,.277f),P(.5f,.689f,.277f),.110f,.077f,ShadowGold);
            b.Cylinder(P(.5f,.688f,.277f),P(.5f,.772f,.277f),.038f,.046f,Gold);
            b.Cylinder(P(.5f,.76f,.277f),P(.5f,.933f,.277f),.147f,.099f,WarmCrystal,false,glow:true);
            b.Cylinder(P(.5f,.925f,.277f),P(.5f,.947f,.277f),.101f,.088f,Gold,false);
        }

        private static void AzureWardrobe(Builder b, bool upper)
        {
            float low = upper ? 0f : .06f, high = upper ? .875f : 1f;
            b.Box(.052f,low,.101f,.948f,high,.929f,Ivory);
            b.Box(.087f,low,.076f,.913f,high,.115f,Walnut,false);
            foreach (float x in new[] { .112f, .516f })
            {
                b.Box(x,low+.045f,.066f,x+.372f,high-.042f,.084f,Gold,false);
                b.Box(x+.018f,low+.065f,.058f,x+.354f,high-.062f,.070f,Pearl,false);
                b.Box(x+.07f,low+.14f,.051f,x+.302f,high-.125f,.061f,Ivory,false);
            }
            if (upper)
            {
                b.Box(.044f,.872f,.066f,.956f,.923f,.942f,Gold);
                b.Box(.05f,.921f,.073f,.95f,.957f,.935f,Ivory);
            }
            else
            {
                b.Box(.434f,.70f,.055f,.463f,.89f,.071f,ShadowGold,false);
                b.Box(.537f,.70f,.055f,.566f,.89f,.071f,ShadowGold,false);
            }
        }

        private static void AzureRange(Builder b)
        {
            b.Box(.027f,.07f,.053f,.973f,.835f,.946f,Ivory);
            b.Box(.034f,.76f,.041f,.966f,.85f,.944f,Gold);
            b.Box(.039f,.835f,.055f,.961f,.888f,.93f,Navy);
            b.Box(.128f,.20f,.044f,.872f,.678f,.063f,ShadowGold,false);
            b.Box(.153f,.224f,.04f,.847f,.646f,.05f,Dark,false);
            if (b.StateBit)
            {
                b.Box(.209f,.255f,.034f,.791f,.43f,.043f,Flame,false,false,true);
                b.Box(.26f,.274f,.03f,.74f,.375f,.04f,WarmCrystal,false,false,true);
            }
            b.Box(.22f,.522f,.026f,.78f,.566f,.053f,Gold,false);
            foreach (float x in new[] { .276f, .724f })
            {
                b.Cylinder(P(x,.886f,.49f),P(x,.925f,.49f),.153f,.151f,Dark,false);
                b.Cylinder(P(x,.919f,.49f),P(x,.936f,.49f),.09f,.096f,b.StateBit ? Flame : ShadowGold,false,glow:b.StateBit);
            }
        }

        private static void AzureWallControl(Builder b)
        {
            b.Box(.289f,.241f,.925f,.711f,.788f,1,Ivory);
            b.Box(.318f,.265f,.889f,.682f,.761f,.933f,Gold);
            b.Box(.346f,.296f,.864f,.654f,.73f,.896f,Navy);
            b.Cylinder(P(.5f,.55f,.824f),P(.5f,.55f,.867f),.109f,.109f,Gold);
            b.Cylinder(P(.5f,.55f,.803f),P(.5f,.55f,.825f),.076f,.076f,Ivory);
            b.Box(.477f,.376f,.849f,.523f,.446f,.872f,BrightGold,false);
        }
    }
}
