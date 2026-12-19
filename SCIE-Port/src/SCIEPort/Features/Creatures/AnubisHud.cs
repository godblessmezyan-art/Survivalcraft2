using Engine;
using Engine.Graphics;
using Game;

namespace SCIEPort.Features.Creatures
{
    // Dedicated non-interactive boss bar, independent of artifact button placement.
    internal sealed class AnubisHud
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
        private ComponentAnubisChase lastBoss;

        internal AnubisHud(ComponentGui gui)
        {
            parent = gui.ControlsContainerWidget;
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

        internal void Show(ComponentGui gui, ComponentAnubisChase boss, double now)
        {
            Vector2 size = parent.ActualSize;
            if (size.X < 160f || size.Y < 45f)
            {
                Hide();
                return;
            }
            root.Size = size;

            float health = MathUtils.Saturate(boss.Fraction);
            if (boss != lastBoss || !root.IsVisible)
            {
                shownHealth = health;
                lastTime = now;
                lastBoss = boss;
            }
            else
            {
                float dt = MathUtils.Clamp((float)(now - lastTime), 0f, .25f);
                lastTime = now;
                shownHealth = health >= shownHealth ? health : MathUtils.Max(health, shownHealth - dt * .9f);
            }

            float leftGuard = 64f;
            float rightGuard = 64f;
            if (gui.m_leftControlsContainerWidget != null)
                leftGuard = MathUtils.Max(leftGuard, gui.m_leftControlsContainerWidget.ActualSize.X + 8f);
            if (gui.m_rightControlsContainerWidget != null)
                rightGuard = MathUtils.Max(rightGuard, gui.m_rightControlsContainerWidget.ActualSize.X + 8f);
            float x = leftGuard;
            float width = size.X - leftGuard - rightGuard;
            if (width < 180f)
            {
                x = 8f;
                width = size.X - 16f;
            }
            if (width < 120f)
            {
                Hide();
                return;
            }

            root.IsVisible = true;
            name.Size = new Vector2(width, 22f);
            root.SetWidgetPosition(name, new Vector2(x, 3f));
            phase.Text = health <= .5f ? "冥怒" : "审判进行中";
            phase.Size = new Vector2(width, 16f);
            root.SetWidgetPosition(phase, new Vector2(x, 42f));

            const float barY = 25f;
            Place(frame, x, barY, width, 14f);
            Place(track, x + 2f, barY + 2f, width - 4f, 10f);
            Place(trail, x + 4f, barY + 4f, (width - 8f) * shownHealth, 6f);
            fill.FillColor = health <= .5f ? new Color(239, 48, 35) : new Color(187, 34, 83);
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

        internal void Hide()
        {
            root.IsVisible = false;
            lastBoss = null;
            shownHealth = 1f;
        }

        internal void Remove() => parent.Children.Remove(root);
    }
}
