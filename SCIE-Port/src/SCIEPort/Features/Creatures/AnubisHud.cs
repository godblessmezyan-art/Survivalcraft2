using System.Collections.Generic;
using Engine;
using Engine.Graphics;
using Game;
using SCIEPort.Features.Artifacts;
using Rect = SCIEPort.Features.Artifacts.ArtifactSkillLayout.Rect;

namespace SCIEPort.Features.Creatures
{
    internal sealed class AnubisHud
    {
        private static readonly Color Gold = new Color(226, 172, 77);
        private readonly List<Rect> obstacles = new List<Rect>();
        private readonly CanvasWidget root = new CanvasWidget { IsHitTestVisible = false };
        private readonly ContainerWidget parent;
        private readonly LabelWidget name = new LabelWidget
        {
            Text = "神话 · 阿努比斯", Color = new Color(255, 228, 163), DropShadow = true, FontScale = .74f,
            TextAnchor = TextAnchor.HorizontalCenter | TextAnchor.VerticalCenter, IsHitTestVisible = false
        };
        private readonly RectangleWidget frame, track, fill, shine;
        private readonly RectangleWidget[] ticks = new RectangleWidget[3];

        internal AnubisHud(ComponentGui gui)
        {
            parent = gui.ControlsContainerWidget;
            parent.Children.Add(root);
            root.Children.Add(name);
            frame = Plate(Gold);
            track = Plate(new Color(31, 14, 39));
            fill = Plate(Color.White);
            shine = Plate(new Color(255, 173, 123, 185));
            for (int i = 0; i < ticks.Length; i++) ticks[i] = Plate(Gold);
        }

        private RectangleWidget Plate(Color color)
        {
            var rectangle = new RectangleWidget { FillColor = color, OutlineThickness = 0, IsHitTestVisible = false };
            root.Children.Add(rectangle);
            return rectangle;
        }

        private void Place(RectangleWidget plate, float x, float y, float width, float height)
        {
            root.SetWidgetPosition(plate, new Vector2(x, y));
            plate.Size = new Vector2(width, height);
        }

        internal static Rect Arrange(Vector2 size, List<Rect> obstacles)
        {
            // Try the top row, then the space beneath the native corner controls.
            Rect fallback = default(Rect);
            for (float y = 5; y + 40 <= size.Y * .38f && y < 110; y += 8)
            {
                float half = size.X * .44f;
                foreach (Rect r in obstacles)
                {
                    if (!r.Valid || r.Y + r.H + 4 <= y || r.Y >= y + 44) continue;
                    float gap = MathUtils.Max(r.X - size.X / 2, size.X / 2 - r.X - r.W);
                    half = MathUtils.Min(half, gap - 5);
                }
                if (half < 86 || half * 2 <= fallback.W) continue;
                fallback = new Rect { X = size.X / 2 - half, Y = y, W = half * 2, H = 40 };
                if (half >= size.X * .39f) break;
            }
            return fallback;
        }

        internal void Show(ComponentGui gui, float health)
        {
            root.Size = parent.ActualSize;
            obstacles.Clear();
            if (!ArtifactSkillHud.Collect(gui, root, obstacles)) { Hide(); return; }
            Rect area = Arrange(root.Size, obstacles);
            if (!area.Valid) { Hide(); return; }
            root.IsVisible = true;
            name.Size = new Vector2(area.W, 24);
            root.SetWidgetPosition(name, new Vector2(area.X, area.Y));
            float y = area.Y + 25;
            float width = (area.W - 8) * MathUtils.Saturate(health);
            fill.FillColor = health <= .5f ? new Color(239, 48, 35) : new Color(187, 34, 83);
            Place(frame, area.X, y, area.W, 15);
            Place(track, area.X + 2, y + 2, area.W - 4, 11);
            Place(fill, area.X + 4, y + 4, width, 7);
            Place(shine, area.X + 4, y + 4, width, 2);
            for (int i = 0; i < ticks.Length; i++)
                Place(ticks[i], area.X + 3 + (i + 1) * (area.W - 8) * .25f, y, 2, 5);
        }

        internal void Hide() => root.IsVisible = false;
        internal void Remove() => parent.Children.Remove(root);
    }
}
