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
        private readonly BevelledButtonWidget exitButton;
        private bool attached;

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
            exitButton = new BevelledButtonWidget
            {
                Text = "返回现世", FontScale = .6f, IsVisible = false,
                CenterColor = new Color(63, 24, 18), BevelColor = new Color(216, 166, 60)
            };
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
            if (attached) return;
            parent.Children.Remove(root);
            parent.Children.Add(root);
            attached = true;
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
            float scale = MathUtils.Clamp(size.Y / 720f, .55f, 2.1f);
            float pad = 8f * scale;
            float titleHeight = 46f * scale;
            float subtitleHeight = 27f * scale;
            float hintHeight = 24f * scale;
            float buttonGap = 5f * scale;
            float buttonHeight = MathUtils.Max(48f, 54f * scale);
            float buttonWidth = MathUtils.Max(208f, 246f * scale);
            float bandHeight = MathUtils.Min(size.Y * .55f,
                pad * 2 + titleHeight + subtitleHeight + hintHeight + buttonGap + buttonHeight);
            float centerX = size.X * .5f;
            backdrop.Size = new Vector2(size.X, bandHeight);
            root.SetWidgetPosition(backdrop, Vector2.Zero);
            backdrop.FillColor = Rgba(10, 7, 18, Alpha(196, alpha));
            float width = MathUtils.Min(size.X * .72f, 760f * scale);
            Place(lineTop, centerX - width * .5f, bandHeight - MathUtils.Max(2f, 3f * scale),
                width, MathUtils.Max(2f, 3f * scale), GoldColor, alpha);
            lineBottom.Size = Vector2.Zero;
            title.Text = "恭喜战胜阿努比斯";
            subtitle.Text = "审判终结 · 阿努比斯已陨落";
            verse.Text = "拾取战利品后，点击按钮返回现世";
            title.FontScale = 1.02f * scale;
            subtitle.FontScale = .5f * scale;
            verse.FontScale = .46f * scale;
            title.Color = Rgba(216, 166, 60, Alpha(255, alpha));
            subtitle.Color = Rgba(232, 220, 192, Alpha(255, alpha));
            verse.Color = Rgba(200, 185, 155, Alpha(235, alpha));
            float y = pad;
            PlaceLabel(title, 0f, y, size.X, titleHeight);
            y += titleHeight;
            PlaceLabel(subtitle, 0f, y, size.X, subtitleHeight);
            y += subtitleHeight;
            PlaceLabel(verse, 0f, y, size.X, hintHeight);
            y += hintHeight + buttonGap;
            exitButton.Text = waiting ? "正在返回现世…" : "返回现世";
            exitButton.FontScale = MathUtils.Clamp(.58f * scale, .42f, 1.0f);
            exitButton.IsEnabled = !waiting;
            exitButton.IsVisible = true;
            exitButton.Size = new Vector2(buttonWidth, buttonHeight);
            root.SetWidgetPosition(exitButton, new Vector2(centerX - buttonWidth * .5f, y));
        }

        internal bool ConsumeExitClick()
        {
            return exitButton.IsVisible && exitButton.IsEnabled && exitButton.IsClicked;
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
            if (attached) parent.Children.Remove(root);
            attached = false;
            root.IsVisible = false;
            exitButton.IsVisible = false;
        }
    }
}
