using System;
using System.Collections.Generic;
namespace SCIEPort.Features.Artifacts
{
    // Logical coordinates relative to the native Look control.
    internal static class ArtifactSkillLayout
    {
        internal struct Rect
        {
            internal float X,Y,W,H;
            internal bool Valid => W>1 && H>1 && Finite(X) && Finite(Y) && Finite(W) && Finite(H);
            internal bool Overlaps(Rect b) => b.Valid && X<b.X+b.W+4 && X+W+4>b.X && Y<b.Y+b.H+4 && Y+H+4>b.Y;
        }
        private static bool Finite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);

        internal const float Normal = 72, Ultimate = 88, Utility = 64, Armor = 76;

        internal static float Diameter(int count, int index, bool armor)
        {
            if (armor) return Armor;
            if (count == 5 && index == 4) return Utility;
            return (count == 3 && index == 2 || count == 5 && index == 3) ? Ultimate : Normal;
        }

        // The extra form switch precedes the three combat commands in Abyss input order.
        // Search for a whole group without moving individual skills between slots.
        internal static bool PlaceSkills(float w, float h, Rect look, IList<Rect> obstacles,
            bool left, bool armor, Rect[] slots)
        {
            if (!Finite(w) || !Finite(h) || w < 240 || h < 240 || !look.Valid ||
                obstacles == null || obstacles.Count > 256 || slots == null ||
                (slots.Length != 1 && slots.Length != 3 && slots.Length != 5) ||
                (armor && slots.Length != 1)) return false;

            bool mirror = left || look.X + look.W * .5f < w * .5f;
            if (armor) return Auxiliary(w, h, look, obstacles, mirror, slots, 0, Armor);

            bool abyss = slots.Length == 5;
            int count = abyss ? 4 : slots.Length;
            // Find the opposite-side button once, even if the combat arc needs many retries.
            if (abyss && !Auxiliary(w, h, look, obstacles, mirror, slots, 4, Utility)) return false;

            // Reserve the bottom strip even when only one icon would touch the hotbar.
            // This keeps the normal slots and ultimate at the same height on weapon changes.
            bool compact = h < 340;
            float anchor = Math.Min(look.Y + look.H * .5f, h - (compact ? 132 : 136));
            float x = mirror ? look.X + look.W : look.X;
            float sign = mirror ? 1 : -1;
            for (int inward = 0; inward < 6; inward++)
            for (int rise = 0; rise < 18; rise++)
            {
                float y = anchor - rise * 12;
                int i = 0;
                for (; i < count; i++)
                {
                    int skill = abyss ? i - 1 : i;
                    float dx = skill == -1 ? 136 : skill == 1 ? 102 : 52;
                    float dy = compact
                        ? (skill == -1 ? 34 : skill == 0 ? 30 : skill == 1 ? -46 : -130)
                        : (skill == -1 ? 36 : skill == 0 ? 30 : skill == 1 ? -55 : -146);
                    float size = Diameter(slots.Length, i, false);
                    var box = Square(x + sign * (dx + inward * 16), y + dy, size);
                    if (!Safe(box, w, h, look, obstacles, slots, i) || (abyss && box.Overlaps(slots[4]))) break;
                    slots[i] = box;
                }
                if (i == count) return true;
            }
            return false;
        }

        private static Rect Square(float x, float y, float size)
            => new Rect { X = x - size * .5f, Y = y - size * .5f, W = size, H = size };

        // Keep the portal/army and armor controls on the movement side, clear of the combat arc.
        private static bool Auxiliary(float w, float h, Rect look, IList<Rect> obstacles, bool mirror,
            Rect[] slots, int index, float size)
        {
            for (int rise = 0; rise < 18; rise++)
            for (int inset = 0; inset < 6; inset++)
            {
                // Prefer distinct anchors so equipping the scythe need not move the armor skill.
                float distance = 96 + 24 * (size == Armor ? (inset + 4) % 6 : inset);
                if (distance + size * .5f > w * .5f) continue;
                var box = Square(mirror ? w - distance : distance, h - 200 - rise * 12, size);
                if (!Safe(box, w, h, look, obstacles, slots, 0)) continue;
                slots[index] = box;
                return true;
            }
            return false;
        }

        private static bool Safe(Rect box, float w, float h, Rect look, IList<Rect> obstacles, Rect[] slots, int count)
        {
            if (!box.Valid || box.X < 8 || box.Y < 8 || box.X + box.W > w - 8 ||
                box.Y + box.H > h - 8 || box.Overlaps(look)) return false;
            for (int i = 0; i < obstacles.Count; i++) if (box.Overlaps(obstacles[i])) return false;
            for (int i = 0; i < count; i++) if (box.Overlaps(slots[i])) return false;
            return true;
        }

        internal static Rect VehicleLookAnchor(float width,float height,Rect look,bool left)
        {
            if(look.Valid)return look;
            return new Rect{X=left?0:width-48,Y=height*.65f-24,W=48,H=48};
        }

        internal static bool Place(float w,float h,Rect look,IList<Rect> obstacles,float[] sizes,bool left,out Rect[] result)
        {
            result=null;
            if(float.IsNaN(w)||float.IsInfinity(w)||float.IsNaN(h)||float.IsInfinity(h)||w<240||h<240||!look.Valid||obstacles==null||obstacles.Count>256||sizes==null||sizes.Length<1||sizes.Length>4)return false;
            bool mirror=left||look.X+look.W*.5f<w*.5f;
            var candidate=new Rect[sizes.Length];
            for(int inward=0;inward<6;inward++)for(int rise=0;rise<18;rise++)
            {
                bool safe=true;
                for(int i=0;i<sizes.Length;i++)
                {
                    float dx=52,dy=sizes.Length==1?0:i==0?15:-85;
                    if(sizes.Length==3){dx=i==1?102:52;dy=i==0?30:i==1?-55:-146;}
                    if(sizes.Length==4){dx=i==1||i==2?152:60;dy=i==0?30:i==1?-10:i==2?-94:-150;}
                    float size=sizes[i];
                    var b=new Rect{X=(mirror?look.X+look.W:look.X)+(mirror?1:-1)*(dx+inward*16)-size*.5f,Y=look.Y+look.H*.5f+dy-rise*12-size*.5f,W=size,H=size};
                    if (!Safe(b, w, h, look, obstacles, candidate, i)) { safe=false; break; }
                    candidate[i]=b;
                }
                if(safe){result=candidate;return true;}
            }
            return false;
        }
    }
}
