using System;
using Engine;
using Engine.Input;
using Engine.Graphics;
using Game;
using Game.NetWork;
using SCIEPort.Features.CelestialCodex.UI;

namespace SCIEPort.Features.Home
{
    internal sealed class PianoDialog : Dialog
    {
        private static readonly Color Gold = new Color(235, 188, 116);
        private static readonly Color Ivory = new Color(250, 241, 218);
        private static readonly Color Black = new Color(23, 21, 26);
        private static readonly Color Accent = new Color(110, 207, 193);
        private static readonly Color Wood = new Color(51, 36, 37);
        private static readonly Color Trim = new Color(128, 89, 65);
        private readonly CanvasWidget panel = new CanvasWidget { HorizontalAlignment = WidgetAlignment.Center, VerticalAlignment = WidgetAlignment.Center };
        private readonly CanvasWidget keyboard = new CanvasWidget();
        private readonly RectangleWidget[] keys = new RectangleWidget[25];
        private readonly RectangleWidget[] lips = new RectangleWidget[25];
        private readonly RectangleWidget felt = new RectangleWidget { FillColor = new Color(156, 38, 50), OutlineColor = Color.Transparent };
        private readonly CodexLabel[] labels = new CodexLabel[15];
        private readonly RectangleWidget track, progress;
        private readonly CodexLabel title, status, range, playText, time;
        private readonly ClickableWidget lower, higher, import, play, stop, close, share;
        private readonly ComponentPlayer player;
        private readonly Action closed;
        private readonly PianoVoices voices = new PianoVoices();
        private readonly PianoMusic music = new PianoMusic();
        private readonly bool[] held = new bool[128], previous = new bool[128];
        private Vector2 lastSize;
        private int start = 48, labelledStart, lastSecond = -1, lastLength = -1;
        private bool closing;
        private string error;
        internal Point3 Point { get; }
        internal bool Sharing { get; private set; }
        internal PianoMusic BroadcastMusic => Sharing && !closing && music.State == PianoMusic.Phase.Playing ? music : null;
        internal bool DrainBroadcast => Sharing && !closing && music.Finished;
        internal void SharingFailed() { Sharing = false; error = "共享失败，已自听"; }
        private void ToggleSharing()
        {
            Sharing = !Sharing;
            error = null;
        }
        internal ulong Notes
        {
            get
            {
                if (!Sharing || closing || music.Choosing) return 0;
                ulong notes = 0;
                for (int i = 36, n = 0; i <= 96 && n < 8; i++)
                    if (held[i]) { notes |= 1UL << (i - 36); n++; }
                return notes;
            }
        }
        internal PianoGesture Gesture => music.Choosing || closing ? default :
            PianoGesture.Read(held, start, PianoKeys.Count(keyboard.Size.X) == 8 ? 12 : 24, music.State == PianoMusic.Phase.Playing);

        internal PianoDialog(ComponentPlayer player, Point3 point, Action closed)
        {
            this.player = player;
            this.closed = closed;
            Point = point;
            Children.Add(panel);
            panel.Children.Add(new RectangleWidget { FillColor = Wood, OutlineColor = Gold, OutlineThickness = 2 });
            Sharing = CommonLib.WorkType == WorkType.Server || CommonLib.WorkType == WorkType.Client;
            if (Sharing) share = Button("附近", out title);
            else title = Label(panel, "钢琴", Gold, .78f);
            status = Label(panel, music.Title ?? "自由弹奏", Ivory, .72f);
            time = Label(panel, "", Accent, .57f);
            track = new RectangleWidget { FillColor = Trim, OutlineColor = Color.Transparent, IsHitTestVisible = false };
            progress = new RectangleWidget { FillColor = Accent, OutlineColor = Color.Transparent, IsHitTestVisible = false };
            panel.Children.Add(track);
            panel.Children.Add(progress);
            range = Label(panel, "", Gold, .62f);
            range.Ellipsis = false;
            close = Button("起身", out _);
            lower = Button("低八度", out _);
            higher = Button("高八度", out _);
            import = Button("导入 MP3", out _);
            play = Button("播放", out playText);
            stop = Button("停止", out _);
            panel.Children.Add(keyboard);
            keyboard.Children.Add(new RectangleWidget { FillColor = new Color(12, 10, 15), OutlineColor = Color.Transparent });
            for (int i = 0; i < 15; i++)
            {
                keys[PianoKeys.White(i)] = Key(PianoKeys.White(i));
                labels[i] = Label(keyboard, "", new Color(85, 59, 52), .54f);
                labels[i].Ellipsis = false;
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
            box.Children.Add(new RectangleWidget { FillColor = Black, OutlineColor = Trim });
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

        private static void Paint(ClickableWidget button, Color fill, Color text)
        {
            var surface = (RectangleWidget)button.ParentWidget.Children[0];
            var caption = (CodexLabel)button.ParentWidget.Children[1];
            surface.FillColor = button.IsPressed ? Ivory : fill;
            surface.OutlineColor = button.IsPressed ? Gold : fill == Black ? Trim : fill;
            caption.Color = !button.IsEnabled ? Trim : button.IsPressed ? Black : text;
        }

        internal static Vector2 PanelSize(Vector2 available)
            => new Vector2(Math.Min(1080, available.X - 16), Math.Min(430, available.Y - 16));

        private void Layout(Vector2 available)
        {
            if (available.X < 100 || available.Y < 100 || lastSize == available) return;
            lastSize = available;
            panel.Size = PanelSize(available);
            float w = panel.Size.X, h = panel.Size.Y;
            float bar = Math.Min(60, Math.Max(48, h * .18f)), pad = Math.Min(16, w * .02f);
            float width = w - 2 * pad, height = h - 2 * pad - 2 * bar - 16;
            bool narrow = width < 470;
            float gap = Math.Min(8, width * .012f);
            float b = Math.Min(112, (width - 4 * gap) / 6);
            float rangeWidth = b * .65f, importWidth = b * 1.35f;
            title.FontScale = b < 60 ? .62f : .87f;
            status.FontScale = narrow ? .59f : .78f;
            time.FontScale = narrow ? .48f : .60f;
            SetCaption(lower, b < 65 ? "低音" : "低八度", b);
            SetCaption(higher, b < 65 ? "高音" : "高八度", b);
            SetCaption(import, narrow ? "导入MP3" : "导入 MP3", b);
            if (narrow) ((CodexLabel)import.ParentWidget.Children[1]).FontScale = b < 56 ? .48f : .56f;
            foreach (var button in new[] { play, stop, close })
                SetCaption(button, null, b);
            Place(panel, (Widget)share ?? title, pad, pad, b, bar);
            float displayX = pad + b + gap, displayWidth = width - 2 * (b + gap);
            float counter = narrow ? Math.Min(94, displayWidth * .47f) : 150;
            Place(panel, status, displayX, pad, displayWidth - counter, bar - 5);
            Place(panel, time, displayX + displayWidth - counter, pad, counter, bar - 5);
            Place(panel, track, displayX, pad + bar - 5, displayWidth, 3);
            Place(panel, progress, displayX, pad + bar - 5, 0, 3);
            Place(panel, close, w - pad - b, pad, b, bar);
            float y = h - pad - bar;
            Place(panel, lower, pad, y, b, bar);
            Place(panel, range, pad + b, y, rangeWidth, bar);
            Place(panel, higher, pad + b + rangeWidth, y, b, bar);
            Place(panel, import, w - pad - 2 * (b + gap) - importWidth, y, importWidth, bar);
            Place(panel, play, w - pad - 2 * b - gap, y, b, bar);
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
            RefreshPlayer();
        }

        private static string Clock(int seconds) => (seconds / 60) + ":" + (seconds % 60).ToString("00");

        private void SetProgress(int position, int duration)
        {
            position = Math.Max(0, Math.Min(position, duration));
            bool timed = duration > 0;
            progress.IsVisible = timed && position > 0;
            track.IsVisible = timed;
            if (timed) progress.Size = new Vector2(track.Size.X * ((float)position / duration), track.Size.Y);
            if (lastSecond == position / 1000 && lastLength == duration) return;
            lastSecond = position / 1000;
            lastLength = duration;
            time.Text = timed ? Clock(lastSecond) + " / " + Clock(duration / 1000) : "";
        }

        private void RefreshPlayer()
        {
            bool playing = music.State == PianoMusic.Phase.Playing || music.State == PianoMusic.Phase.Preparing;
            string message = music.Choosing ? "选择音乐" : error ?? music.Message;
            status.Text = message ?? music.Title ?? "自由弹奏";
            status.Color = message == null ? Ivory : Gold;
            SetProgress(music.PositionMs, message != null || music.Title == null ? 0 : music.DurationMs);
            // Leave all of the header to the current status when there is no timer.
            status.Size = new Vector2(track.Size.X - (time.Text.Length == 0 ? 0 : time.Size.X), status.Size.Y);
            playText.Text = music.State == PianoMusic.Phase.Paused ? "继续" : playing ? "暂停" : "播放";
            Paint(lower, Black, Ivory);
            Paint(higher, Black, Ivory);
            Paint(close, Black, Ivory);
            if (share != null)
            {
                title.Text = Sharing ? "附近" : "自听";
                Paint(share, Sharing ? Accent : Black, Sharing ? Black : Gold);
            }
            Paint(import, music.Title == null ? Gold : Black, music.Title == null ? Black : Gold);
            Paint(play, playing ? Gold : Accent, Black);
            Paint(stop, Black, Ivory);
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
                labels[i].Color = held[start + note] ? Black :
                    i % 7 == 0 ? new Color(147, 49, 52) : new Color(103, 85, 73);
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
                    if (share?.IsClicked == true) ToggleSharing();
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
            RefreshPlayer();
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
