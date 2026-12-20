using Engine;
using Engine.Graphics;
using Game;

namespace SCIEPort.Features.Creatures
{
    // Dedicated non-interactive boss bar, independent of artifact button placement.
    internal sealed class AnubisHud
    {
        private readonly MythicBar primary;
        private MythicBar partner;

        internal AnubisHud(ComponentGui gui)
        {
            primary = new MythicBar(gui, false);
        }

        internal void Show(ComponentGui gui, ComponentAnubisChase boss, ComponentAmmitChase beast, double now)
        {
            Vector2 size = gui.ControlsContainerWidget.ActualSize;
            if (size.X < 160f || size.Y < 45f)
            {
                Hide();
                return;
            }
            float leftGuard = 64f;
            float rightGuard = 64f;
            if (gui.m_leftControlsContainerWidget != null)
                leftGuard = MathUtils.Max(leftGuard, gui.m_leftControlsContainerWidget.ActualSize.X + 8f);
            if (gui.m_rightControlsContainerWidget != null)
                rightGuard = MathUtils.Max(rightGuard, gui.m_rightControlsContainerWidget.ActualSize.X + 8f);
            float x = leftGuard;
            float width = size.X - leftGuard - rightGuard;
            bool pair = boss != null && beast != null;
            float top = 0f;
            if (width < 160f)
            {
                // Drop below the native top buttons on narrow phone viewports.
                if (size.Y < 150f) { Hide(); return; }
                top = 68f;
                x = 16f;
                width = size.X - 32f;
            }
            bool stack = pair && width < 342f;
            if (stack && size.Y < top + 80f) { Hide(); return; }
            float span = pair && !stack ? (width - 30f) * .5f : width;
            if (boss != null) primary.DrawBar(boss, boss.Fraction, now, x, top, span, pair);
            else primary.HideBar();
            if (beast != null)
            {
                if (partner == null) partner = new MythicBar(gui, true);
                partner.DrawBar(beast, beast.Fraction, now, pair && !stack ? x + span + 30f : x,
                    stack ? top + 40f : top, span, true);
            }
            else partner?.HideBar();
        }

        internal void Hide()
        {
            primary.HideBar();
            partner?.HideBar();
        }

        internal void Remove()
        {
            partner?.Remove();
            primary.Remove();
        }
    }

    internal sealed class MythicBar
    {
        private readonly CanvasWidget root = new CanvasWidget { IsHitTestVisible = false };
        private readonly ContainerWidget parent;
        private readonly LabelWidget name = new LabelWidget
        {
            Text = "神话 · 阿努比斯", Color = new Color(255, 228, 163), DropShadow = true,
            FontScale = .74f, TextAnchor = TextAnchor.HorizontalCenter | TextAnchor.VerticalCenter,
            IsHitTestVisible = false
        };
        private readonly LabelWidget phase = new LabelWidget
        {
            Text = "", Color = new Color(255, 210, 130), DropShadow = true, FontScale = .52f,
            TextAnchor = TextAnchor.HorizontalCenter | TextAnchor.VerticalCenter, IsHitTestVisible = false
        };
        private readonly RectangleWidget frame, track, trail, fill, shine;
        private readonly RectangleWidget[] ornaments = new RectangleWidget[8];
        private float shownHealth = 1f;
        private double lastTime;
        private ComponentChaseBehavior lastBoss;

        internal MythicBar(ComponentGui gui, bool ammit)
        {
            parent = gui.ControlsContainerWidget;
            if (ammit)
            {
                name.Text = "神话 · 阿米特";
                name.Color = new Color(169, 255, 222);
            }
            parent.Children.Add(root);
            root.Children.Add(name);
            root.Children.Add(phase);
            frame = Plate(new Color(232, 174, 71));
            track = Plate(new Color(24, 11, 28));
            trail = Plate(new Color(255, 146, 46, 180));
            fill = Plate(new Color(188, 35, 82));
            shine = Plate(new Color(255, 211, 122, 210));
            for (int i = 0; i < ornaments.Length; i++)
                ornaments[i] = Plate(new Color(226, 172, 77));
        }

        private RectangleWidget Plate(Color color)
        {
            var rectangle = new RectangleWidget
            {
                FillColor = color, OutlineThickness = 0, IsHitTestVisible = false
            };
            root.Children.Add(rectangle);
            return rectangle;
        }

        private static float ClampWidth(float value) => MathUtils.Max(0f, value);

        private void Place(RectangleWidget plate, float x, float y, float width, float height)
        {
            root.SetWidgetPosition(plate, new Vector2(x, y));
            plate.Size = new Vector2(ClampWidth(width), MathUtils.Max(0f, height));
        }

        internal void DrawBar(ComponentChaseBehavior boss, float health, double now, float x, float top, float width, bool compact)
        {
            root.Size = parent.ActualSize;
            if (boss != lastBoss || !root.IsVisible)
            {
                shownHealth = health;
                lastBoss = boss;
            }
            else
            {
                float dt = MathUtils.Clamp((float)(now - lastTime), 0f, .25f);
                shownHealth = health >= shownHealth ? health : MathUtils.Max(health, shownHealth - dt * .9f);
            }
            lastTime = now;
            root.IsVisible = true;
            name.FontScale = compact ? .62f : .74f;
            name.Size = new Vector2(width, 22f);
            root.SetWidgetPosition(name, new Vector2(x, top + 3f));
            phase.IsVisible = !compact;
            phase.Text = health <= .5f ? "冥怒" : "审判进行中";
            phase.Size = new Vector2(width, 16f);
            root.SetWidgetPosition(phase, new Vector2(x, top + 42f));

            float barY = top + 25f;
            Place(frame, x, barY, width, 14f);
            Place(track, x + 2f, barY + 2f, width - 4f, 10f);
            Place(trail, x + 4f, barY + 4f, (width - 8f) * shownHealth, 6f);
            fill.FillColor = boss is ComponentAmmitChase ? new Color(13, 176, 151) :
                health <= .5f ? new Color(239, 48, 35) : new Color(187, 34, 83);
            Place(fill, x + 4f, barY + 4f, (width - 8f) * health, 6f);
            Place(shine, x + 4f, barY + 4f, (width - 8f) * health, 2f);

            float wing = MathUtils.Min(18f, width * .06f);
            for (int i = 0; i < 4; i++)
            {
                float h = 3f + i * 2f;
                Place(ornaments[i], x - 4f - i * 3f, barY + 7f - h * .5f, wing - i * 2f, h);
                Place(ornaments[i + 4], x + width + 4f + i * 3f - (wing - i * 2f), barY + 7f - h * .5f,
                    wing - i * 2f, h);
            }
        }

        internal void HideBar()
        {
            root.IsVisible = false;
            lastBoss = null;
            shownHealth = 1f;
        }

        internal void Remove() => parent.Children.Remove(root);
    }
}
