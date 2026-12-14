using System;
using Engine;
using Engine.Input;
using Engine.Graphics;
using Game;
using SCIEPort.Features.CelestialCodex.UI;

namespace SCIEPort.Features.Home
{
    internal sealed class PianoDialog : Dialog
    {
        private static readonly Color Gold = new Color(235, 188, 116);
        private static readonly Color Ivory = new Color(250, 241, 218);
        private static readonly Color Black = new Color(32, 28, 37);
        private static readonly Color Accent = new Color(110, 207, 193);
        private readonly CanvasWidget panel = new CanvasWidget { HorizontalAlignment = WidgetAlignment.Center, VerticalAlignment = WidgetAlignment.Center };
        private readonly CanvasWidget keyboard = new CanvasWidget();
        private readonly RectangleWidget[] keys = new RectangleWidget[25];
        private readonly RectangleWidget[] lips = new RectangleWidget[25];
        private readonly RectangleWidget felt = new RectangleWidget { FillColor = new Color(156, 38, 50), OutlineColor = Color.Transparent };
        private readonly CodexLabel[] labels = new CodexLabel[15];
        private readonly CodexLabel title, status, range, playText;
        private readonly ClickableWidget lower, higher, import, play, stop, close;
        private readonly ComponentPlayer player;
        private readonly Action closed;
        private readonly PianoVoices voices = new PianoVoices();
        private readonly PianoMusic music = new PianoMusic();
        private readonly bool[] held = new bool[128], previous = new bool[128];
        private Vector2 lastSize;
        private int start = 48, labelledStart;
        private bool closing;
        private string error;
        internal Point3 Point { get; }
        internal PianoGesture Gesture => music.Choosing || closing ? default :
            PianoGesture.Read(held, start, PianoKeys.Count(keyboard.Size.X) == 8 ? 12 : 24, music.State == PianoMusic.Phase.Playing);

        internal PianoDialog(ComponentPlayer player, Point3 point, Action closed)
        {
            this.player = player;
            this.closed = closed;
            Point = point;
            Children.Add(panel);
            panel.Children.Add(new RectangleWidget { FillColor = Black, OutlineColor = Gold, OutlineThickness = 2 });
            title = Label(panel, "钢琴", Gold, .78f);
            status = Label(panel, music.Title ?? "自由弹奏", Ivory, .72f);
            range = Label(panel, "", Gold, .62f);
            close = Button("起身", out _);
            lower = Button("低八度", out _);
            higher = Button("高八度", out _);
            import = Button("导入", out _);
            play = Button("播放", out playText);
            stop = Button("停止", out _);
            panel.Children.Add(keyboard);
            keyboard.Children.Add(new RectangleWidget { FillColor = new Color(12, 10, 15), OutlineColor = Color.Transparent });
            for (int i = 0; i < 15; i++)
            {
                keys[PianoKeys.White(i)] = Key(PianoKeys.White(i));
                labels[i] = Label(keyboard, "", new Color(85, 59, 52), .54f);
            }
            for (int i = 0; i < 14; i++)
                if (PianoKeys.HasBlackAfter(i)) keys[PianoKeys.White(i) + 1] = Key(PianoKeys.White(i) + 1);
            keyboard.Children.Add(felt);
            Layout(player.GameWidget.GuiWidget.ActualSize);
            Window.Deactivated += Deactivate;
        }

        private static CodexLabel Label(CanvasWidget canvas, string text, Color color, float scale)
        {
            var widget = new CodexLabel
            {
                Text = text, FontScale = scale, Color = color, MaxLines = 1, Ellipsis = true,
                TextAnchor = TextAnchor.HorizontalCenter | TextAnchor.VerticalCenter, IsHitTestVisible = false
            };
            canvas.Children.Add(widget);
            return widget;
        }

        private ClickableWidget Button(string text, out CodexLabel caption)
        {
            var box = new CanvasWidget();
            panel.Children.Add(box);
            box.Children.Add(new RectangleWidget { FillColor = new Color(62, 49, 53), OutlineColor = new Color(149, 112, 78) });
            caption = Label(box, text, Ivory, .61f);
            var button = new ClickableWidget();
            box.Children.Add(button);
            return button;
        }

        private RectangleWidget Key(int note)
        {
            var key = new RectangleWidget { OutlineColor = new Color(15, 13, 21), OutlineThickness = 1, IsHitTestVisible = false };
            keyboard.Children.Add(key);
            lips[note] = new RectangleWidget { OutlineColor = Color.Transparent, IsHitTestVisible = false };
            keyboard.Children.Add(lips[note]);
            return key;
        }

        private static void Place(CanvasWidget parent, Widget child, float x, float y, float width, float height)
        {
            var size = new Vector2(width, height);
            if (child is ClickableWidget)
            {
                child = child.ParentWidget;
                ((CodexLabel)((CanvasWidget)child).Children[1]).Size = size;
            }
            if (child is CanvasWidget canvas) canvas.Size = size;
            else if (child is RectangleWidget rectangle) rectangle.Size = size;
            else if (child is LabelWidget label) label.Size = size;
            parent.SetWidgetPosition(child, new Vector2(x, y));
        }

        private static void SetCaption(ClickableWidget button, string text, float width)
        {
            var label = (CodexLabel)button.ParentWidget.Children[1];
            if (text != null) label.Text = text;
            label.FontScale = width < 65 ? .60f : width < 90 ? .72f : .83f;
        }

        internal static Vector2 PanelSize(Vector2 available)
            => new Vector2(Math.Min(1080, available.X - 16), Math.Min(430, available.Y - 16));

        private void Layout(Vector2 available)
        {
            if (available.X < 100 || available.Y < 100 || lastSize == available) return;
            lastSize = available;
            panel.Size = PanelSize(available);
            float w = panel.Size.X, h = panel.Size.Y;
            float bar = Math.Min(56, Math.Max(48, h * .18f)), pad = Math.Min(16, w * .023f);
            float width = w - 2 * pad, height = h - 2 * pad - 2 * bar - 16;
            float b = Math.Min(106, (width - 16) / 6);
            title.FontScale = b < 60 ? .62f : .87f;
            SetCaption(lower, b < 65 ? "低音" : "低八度", b);
            SetCaption(higher, b < 65 ? "高音" : "高八度", b);
            foreach (var button in new[] { import, play, stop, close })
                SetCaption(button, null, b);
            Place(panel, title, pad, pad, b, bar);
            Place(panel, status, pad + b, pad, width - b * 2, bar);
            Place(panel, close, w - pad - b, pad, b, bar);
            float y = h - pad - bar;
            Place(panel, lower, pad, y, b, bar);
            Place(panel, range, pad + b, y, b, bar);
            Place(panel, higher, pad + 2 * b, y, b, bar);
            Place(panel, import, w - pad - 3 * b - 12, y, b, bar);
            Place(panel, play, w - pad - 2 * b - 6, y, b, bar);
            Place(panel, stop, w - pad - b, y, b, bar);
            Place(panel, keyboard, pad, pad + bar + 8, width, height);
            int count = PianoKeys.Count(width);
            float unit = width / count;
            Place(keyboard, felt, 0, 0, width, 4);
            for (int i = 0; i < 15; i++)
            {
                int note = PianoKeys.White(i);
                keys[note].IsVisible = labels[i].IsVisible = lips[note].IsVisible = i < count;
                labels[i].FontScale = unit >= 55 ? .72f : .60f;
                Place(keyboard, lips[note], i * unit + 1, height - 7, unit - 2, 6);
                Place(keyboard, keys[note], i * unit, 0, unit, height);
                Place(keyboard, labels[i], i * unit, height * .73f, unit, height * .24f);
                if (i < 14 && PianoKeys.HasBlackAfter(i))
                {
                    keys[note + 1].IsVisible = lips[note + 1].IsVisible = i < count - 1;
                    Place(keyboard, lips[note + 1], (i + 1 - PianoKeys.BlackWidth / 2) * unit + 2,
                        height * PianoKeys.BlackHeight - 8, unit * PianoKeys.BlackWidth - 4, 5);
                    Place(keyboard, keys[note + 1], (i + 1 - PianoKeys.BlackWidth / 2) * unit, 0,
                        unit * PianoKeys.BlackWidth, height * PianoKeys.BlackHeight);
                }
            }
            RefreshKeys();
        }

        private void RefreshKeys()
        {
            int octave = start / 12 - 1;
            if (labelledStart != start)
            {
                labelledStart = start;
                range.Text = "C" + octave;
                for (int i = 0; i < labels.Length; i++)
                    labels[i].Text = i % 7 == 0 ? "C" + (octave + i / 7) : "CDEFGAB"[i % 7].ToString();
            }
            for (int i = 0; i < labels.Length; i++)
            {
                int note = PianoKeys.White(i);
                keys[note].FillColor = held[start + note] ? Accent : Ivory;
                lips[note].FillColor = held[start + note] ? new Color(54, 146, 138) : new Color(179, 159, 133);
                if (i < 14 && PianoKeys.HasBlackAfter(i))
                {
                    keys[note + 1].FillColor = held[start + note + 1] ? Gold : Black;
                    lips[note + 1].FillColor = held[start + note + 1] ? new Color(178, 123, 64) : new Color(69, 63, 70);
                }
            }
            lower.IsEnabled = start > 36;
            higher.IsEnabled = start < 72;
        }

        private void Press(Vector2 screen)
        {
            if (HitTestGlobal(screen) != keyboard) return;
            Vector2 p = keyboard.ScreenToWidget(screen);
            int key = PianoKeys.Hit(p.X, p.Y, keyboard.Size.X, keyboard.Size.Y);
            if (key >= 0) held[start + key] = true;
        }

        private void PlayKeys()
        {
            Array.Copy(held, previous, held.Length);
            Array.Clear(held, 0, held.Length);
            foreach (TouchLocation touch in Input.TouchLocations)
                if (touch.State != TouchLocationState.Released) Press(touch.Position);
            if (Input.MousePosition.HasValue && Input.IsMouseButtonDown(MouseButton.Left)) Press(Input.MousePosition.Value);
            double now = Time.RealTime;
            voices.Update(held, now);
            bool changed = false;
            for (int note = 36; note <= 96; note++)
            {
                if (previous[note] == held[note]) continue;
                changed = true;
                if (held[note]) voices.Strike(note, now);
            }
            if (changed) RefreshKeys();
        }

        public override void Update()
        {
            if (closing) return;
            if (!player.IsAddedToProject || player.ComponentHealth.Health <= 0 || player.GameWidget?.GuiWidget == null ||
                Vector3.DistanceSquared(player.ComponentBody.Position, new Vector3(Point.X + .5f, Point.Y, Point.Z + .5f)) > 36 ||
                player.Project.FindSubsystem<SubsystemTerrain>(true).Terrain.GetCellContents(Point.X, Point.Y, Point.Z) != PianoBlock.Index ||
                close.IsClicked || Input.Back || Input.Cancel)
            { Close(); return; }
            Layout(player.GameWidget.GuiWidget.ActualSize);
            if (!music.Choosing)
            {
                try
                {
                    if (lower.IsClicked || higher.IsClicked)
                    {
                        start = MathUtils.Clamp(start + (higher.IsClicked ? 12 : -12), 36, 72);
                        RefreshKeys();
                    }
                    if (import.IsClicked || play.IsClicked || stop.IsClicked) error = null;
                    if (import.IsClicked) music.Import();
                    else if (play.IsClicked) music.Toggle();
                    else if (stop.IsClicked) music.Stop();
                    music.Poll();
                    if (!music.Choosing) PlayKeys();
                }
                catch (Exception exception)
                {
                    error = "音频不可用";
                    Log.Warning("[SCIEPort:Piano] " + exception.GetType().Name);
                    Deactivate();
                }
            }
            status.Text = music.Choosing ? "选择音乐" : error ?? music.Message ?? music.Title ?? "自由弹奏";
            playText.Text = music.State == PianoMusic.Phase.Paused ? "继续" :
                music.State == PianoMusic.Phase.Playing || music.State == PianoMusic.Phase.Preparing ? "暂停" : "播放";
            playText.Color = music.State == PianoMusic.Phase.Playing ? Accent : Ivory;
        }

        private void Deactivate()
        {
            try { music.Pause(); }
            catch (Exception e) { Log.Warning("[SCIEPort:Piano] " + e.GetType().Name); }
            voices.Dispose();
            Array.Clear(held, 0, held.Length);
            RefreshKeys();
        }

        internal void Close()
        {
            if (closing) return;
            closing = true;
            Window.Deactivated -= Deactivate;
            try { music.Dispose(); }
            catch (Exception e) { Log.Warning("[SCIEPort:Piano] " + e.GetType().Name); }
            voices.Dispose();
            closed();
            if (ParentWidget != null) DialogsManager.HideDialog(this);
        }
        public override void UpdateCeases() { if (!music.Choosing || ParentWidget == null) Close(); base.UpdateCeases(); }
        public override void Dispose() { Close(); base.Dispose(); }
    }
}
