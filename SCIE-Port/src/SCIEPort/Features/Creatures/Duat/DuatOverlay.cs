using Engine;
using Engine.Graphics;
using Game;

namespace SCIEPort.Features.Creatures
{
    /// <summary>Non-interactive full-screen Duat narration layer (black drape + gold title + ivory verses).</summary>
    internal sealed class DuatOverlay
    {
        private readonly CanvasWidget root = new CanvasWidget { IsHitTestVisible = false };
        private readonly ContainerWidget parent;
        private readonly RectangleWidget backdrop;
        private readonly RectangleWidget lineTop, lineBottom;
        private readonly LabelWidget title, subtitle, verse;
        private bool attached;

        internal DuatOverlay(ComponentGui gui)
        {
            // The root player GUI stays visible through sleep/wake and modal panels, so the
            // cinematic curtain covers every HUD layer without depending on control visibility.
            parent = gui.m_componentPlayer != null && gui.m_componentPlayer.GuiWidget != null
                ? gui.m_componentPlayer.GuiWidget
                : gui.ControlsContainerWidget;
            root.Children.Add(backdrop = new RectangleWidget
            {
                FillColor = new Color(12, 8, 20), OutlineThickness = 0, IsHitTestVisible = false
            });
            lineTop = new RectangleWidget { FillColor = new Color(216, 166, 60), OutlineThickness = 0, IsHitTestVisible = false };
            lineBottom = new RectangleWidget { FillColor = new Color(216, 166, 60), OutlineThickness = 0, IsHitTestVisible = false };
            root.Children.Add(lineTop);
            root.Children.Add(lineBottom);
            title = Label("", new Color(216, 166, 60), 1.55f);
            subtitle = Label("", new Color(232, 220, 192), .72f);
            verse = Label("", new Color(200, 185, 155), .58f);
            root.Children.Add(title);
            root.Children.Add(subtitle);
            root.Children.Add(verse);
            root.IsVisible = false;
        }

        private LabelWidget Label(string text, Color color, float scale)
        {
            return new LabelWidget
            {
                Text = text, Color = color, DropShadow = true, FontScale = scale,
                TextAnchor = TextAnchor.HorizontalCenter | TextAnchor.VerticalCenter,
                IsHitTestVisible = false
            };
        }

        internal void Show(int mode, float alpha)
        {
            if (alpha <= 0.001f)
            {
                Hide();
                return;
            }
            if (!attached)
            {
                parent.Children.Remove(root);
                parent.Children.Add(root);
                attached = true;
            }
            if (!root.IsVisible) root.IsVisible = true;
            if (mode == DuatRules.PresentVictory)
            {
                title.Text = "审判终结";
                subtitle.Text = "阿努比斯已陨落";
                verse.Text = "魂归现世";
            }
            else
            {
                title.Text = "杜阿特";
                subtitle.Text = "阿努比斯将汝等拖入亡者之国";
                verse.Text = "汝心将置于玛阿特之羽前";
            }

            Vector2 size = parent.ActualSize;
            root.Size = size;
            float scale = MathUtils.Clamp(size.Y / 720f, .55f, 2.1f);
            float centerX = size.X * .5f;
            float centerY = size.Y * .5f;
            backdrop.Size = size;
            backdrop.FillColor = new Color(12, 8, 20, (int)Alpha(235, alpha));
            float width = MathUtils.Min(size.X * .64f, 720f * scale);
            float lineHeight = MathUtils.Max(3f, 3f * scale);
            Place(lineTop, centerX - width * .5f, centerY - 128f * scale, width, lineHeight, alpha);
            Place(lineBottom, centerX - width * .5f, centerY + 126f * scale, width, lineHeight, alpha);
            title.FontScale = 1.55f * scale;
            subtitle.FontScale = .72f * scale;
            verse.FontScale = .58f * scale;
            title.Color = new Color(216, 166, 60, (int)Alpha(255, alpha));
            subtitle.Color = new Color(232, 220, 192, (int)Alpha(255, alpha));
            verse.Color = new Color(200, 185, 155, (int)Alpha(255, alpha));
            PlaceLabel(title, 0f, centerY - 92f * scale, size.X, 120f * scale);
            PlaceLabel(subtitle, 0f, centerY + 20f * scale, size.X, 64f * scale);
            PlaceLabel(verse, 0f, centerY + 72f * scale, size.X, 48f * scale);
        }

        private void Place(RectangleWidget widget, float x, float y, float width, float height, float alpha)
        {
            widget.Size = new Vector2(MathUtils.Max(0f, width), MathUtils.Max(0f, height));
            root.SetWidgetPosition(widget, new Vector2(x, y));
            Color baseColor = widget == lineTop || widget == lineBottom
                ? new Color(216, 166, 60) : widget.FillColor;
            widget.FillColor = new Color(baseColor.R, baseColor.G, baseColor.B, (int)Alpha(220, alpha));
        }

        private void PlaceLabel(LabelWidget label, float x, float y, float width, float height)
        {
            label.Size = new Vector2(MathUtils.Max(0f, width), MathUtils.Max(0f, height));
            root.SetWidgetPosition(label, new Vector2(x, y));
        }

        private static byte Alpha(int alpha, float scale)
        {
            int value = (int)(alpha * MathUtils.Clamp(scale, 0f, 1f));
            return (byte)MathUtils.Clamp(value, 0, 255);
        }

        internal void Hide()
        {
            root.IsVisible = false;
        }

        internal void Remove()
        {
            if (attached) parent.Children.Remove(root);
            attached = false;
            root.IsVisible = false;
        }
    }
}
