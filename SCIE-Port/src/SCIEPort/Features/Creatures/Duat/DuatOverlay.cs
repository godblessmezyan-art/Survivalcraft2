using Engine;
using Engine.Graphics;
using Game;

namespace SCIEPort.Features.Creatures
{
    /// <summary>
    /// Duat narration layer: full-screen black drape for entry/return and a light top banner
    /// with a touch exit button after victory so players can collect loot at their own pace.
    /// </summary>
    internal sealed class DuatOverlay
    {
        private static readonly Color GoldColor = new Color(216, 166, 60);
        private static readonly Color IvoryColor = new Color(232, 220, 192);
        private static readonly Color VerseColor = new Color(200, 185, 155);
        private readonly CanvasWidget root = new CanvasWidget { IsHitTestVisible = false };
        private readonly ContainerWidget parent;
        private readonly RectangleWidget backdrop;
        private readonly RectangleWidget lineTop, lineBottom;
        private readonly LabelWidget title, subtitle, verse;
        private readonly CanvasWidget exitButton;
        private readonly ClickableWidget exitHit;
        private readonly RectangleWidget exitFace;
        private readonly LabelWidget exitText;

        internal DuatOverlay(ComponentGui gui)
        {
            // Use the same play-area canvas as AnubisHud/DeathRidingHud so children render and receive touches.
            parent = gui.ControlsContainerWidget ?? gui.m_componentPlayer?.GuiWidget;
            root.Children.Add(backdrop = new RectangleWidget
            {
                FillColor = new Color(12, 8, 20), OutlineThickness = 0, IsHitTestVisible = false
            });
            lineTop = new RectangleWidget { FillColor = GoldColor, OutlineThickness = 0, IsHitTestVisible = false };
            lineBottom = new RectangleWidget { FillColor = GoldColor, OutlineThickness = 0, IsHitTestVisible = false };
            root.Children.Add(lineTop);
            root.Children.Add(lineBottom);
            title = Label("", GoldColor, 1.55f);
            subtitle = Label("", IvoryColor, .72f);
            verse = Label("", VerseColor, .58f);
            root.Children.Add(title);
            root.Children.Add(subtitle);
            root.Children.Add(verse);
            exitButton = new CanvasWidget { IsVisible = false, IsHitTestVisible = false };
            exitFace = new RectangleWidget
            {
                FillColor = new Color(63, 24, 18), OutlineColor = GoldColor, OutlineThickness = 2,
                IsHitTestVisible = false
            };
            exitText = Label("返回现世", IvoryColor, .6f);
            exitHit = new ClickableWidget();
            exitButton.Children.Add(exitFace);
            exitButton.Children.Add(exitText);
            exitButton.Children.Add(exitHit);
            root.Children.Add(exitButton);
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

        private void EnsureAttached()
        {
            // x25 throws if Remove is called before the child belongs to the canvas.
            if (root.ParentWidget == parent) return;
            root.ParentWidget?.Children.Remove(root);
            parent.Children.Add(root);
        }

        internal void Show(int mode, float alpha)
        {
            if (alpha <= 0.001f)
            {
                Hide();
                return;
            }
            if (mode == DuatRules.PresentVictory)
            {
                ShowVictory(alpha, false);
                return;
            }
            EnsureAttached();
            exitButton.IsVisible = false;
            if (mode == DuatRules.PresentReturn)
                ShowCinematic("魂归现世", "阿努比斯的审判已终结", "返回现世", alpha);
            else
                ShowCinematic("杜阿特", "阿努比斯将汝等拖入亡者之国", "汝心将置于玛阿特之羽前", alpha);
        }

        private void ShowCinematic(string titleText, string subtitleText, string verseText, float alpha)
        {
            if (!root.IsVisible) root.IsVisible = true;
            subtitle.IsVisible = verse.IsVisible = true;
            title.Text = titleText;
            subtitle.Text = subtitleText;
            verse.Text = verseText;
            Vector2 size = parent.ActualSize;
            if (size.X < 2f || size.Y < 2f) size = new Vector2(1280f, 720f);
            root.Size = size;
            float scale = MathUtils.Clamp(size.Y / 720f, .55f, 2.1f);
            float centerX = size.X * .5f;
            float centerY = size.Y * .5f;
            backdrop.Size = size;
            root.SetWidgetPosition(backdrop, Vector2.Zero);
            backdrop.FillColor = Rgba(12, 8, 20, Alpha(235, alpha));
            float width = MathUtils.Min(size.X * .64f, 720f * scale);
            float lineHeight = MathUtils.Max(3f, 3f * scale);
            Place(lineTop, centerX - width * .5f, centerY - 128f * scale, width, lineHeight, GoldColor, alpha);
            Place(lineBottom, centerX - width * .5f, centerY + 126f * scale, width, lineHeight, GoldColor, alpha);
            title.FontScale = 1.55f * scale;
            subtitle.FontScale = .72f * scale;
            verse.FontScale = .58f * scale;
            title.Color = Rgba(216, 166, 60, Alpha(255, alpha));
            subtitle.Color = Rgba(232, 220, 192, Alpha(255, alpha));
            verse.Color = Rgba(200, 185, 155, Alpha(255, alpha));
            PlaceLabel(title, 0f, centerY - 92f * scale, size.X, 120f * scale);
            PlaceLabel(subtitle, 0f, centerY + 20f * scale, size.X, 64f * scale);
            PlaceLabel(verse, 0f, centerY + 72f * scale, size.X, 48f * scale);
        }

        internal void ShowVictory(float alpha, bool waiting)
        {
            if (alpha <= 0.001f)
            {
                Hide();
                return;
            }
            EnsureAttached();
            if (!root.IsVisible) root.IsVisible = true;
            Vector2 size = parent.ActualSize;
            if (size.X < 2f || size.Y < 2f) size = new Vector2(1280f, 720f);
            root.Size = size;
            float scale = MathUtils.Clamp(size.Y / 720f, .8f, 1.35f);
            float width = MathUtils.Min(MathUtils.Max(1f, size.X - 16f), 312f * scale);
            float top = size.X < width + 320f ? 72f : 8f;
            float height = MathUtils.Max(52f, 54f * scale);
            float left = (size.X - width) / 2f;
            float titleHeight = 40f * scale;
            Place(backdrop, left, top, width, titleHeight + height, new Color(10, 7, 18), alpha);
            lineBottom.Size = lineTop.Size = Vector2.Zero;
            subtitle.IsVisible = verse.IsVisible = false;
            title.Text = "恭喜战胜阿努比斯";
            title.FontScale = .68f * scale;
            title.Color = Rgba(216, 166, 60, Alpha(255, alpha));
            PlaceLabel(title, left, top, width, titleHeight);
            exitText.Text = waiting ? "正在返回现世…" : "返回现世";
            exitText.FontScale = .62f * scale;
            exitFace.FillColor = exitHit.IsPressed ? new Color(111, 50, 24) : new Color(63, 24, 18);
            exitButton.IsEnabled = !waiting;
            exitButton.IsVisible = true;
            exitButton.Size = new Vector2(width, height);
            exitText.Size = exitFace.Size = exitButton.Size;
            root.SetWidgetPosition(exitButton, new Vector2(left, top + titleHeight));
        }

        internal bool ConsumeExitClick()
        {
            bool clicked = exitButton.IsVisible && exitButton.IsEnabled && exitHit.IsClicked;
            exitHit.IsClicked = false;
            return clicked;
        }

        private void Place(RectangleWidget widget, float x, float y, float width, float height, Color color, float alpha)
        {
            widget.Size = new Vector2(MathUtils.Max(0f, width), MathUtils.Max(0f, height));
            root.SetWidgetPosition(widget, new Vector2(x, y));
            widget.FillColor = Rgba(color.R, color.G, color.B, Alpha(220, alpha));
        }

        private static Color Rgba(int r, int g, int b, int a)
        {
            return new Color(r, g, b, a);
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
            exitButton.IsVisible = false;
        }

        internal void Remove()
        {
            root.ParentWidget?.Children.Remove(root);
            root.IsVisible = false;
            exitButton.IsVisible = false;
        }
    }
}
