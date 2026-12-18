using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;
using Game;

namespace SCIEPort.Features.Artifacts
{
    // Row-major positions in ArtifactSkills.png. These are artwork indices, never network commands.
    internal enum SkillIcon
    {
        Blessing, TideShield, Lake, JudgmentBolt,
        Fatalism, TidalWave, Release, Dominion,
        JudgmentSpears, SeaDomain, Avalon, Tribulation,
        ToDeath, Blink, Shatter, Horizon,
        ToVoid, Empower, DeathWave, Army,
        Portal, Baihu, Blueprint
    }

    internal sealed class ArtifactSkillButton : CanvasWidget
    {
        internal const string AtlasPath = "Textures/ArtifactSkills";
        internal readonly ArtifactSkillHitTarget Hit;
        private readonly RectangleWidget icon;
        private readonly LabelWidget timer, effect;
        private readonly Texture2D atlas;
        private SkillIcon current = (SkillIcon)(-1);
        private int seconds = -1;

        internal ArtifactSkillButton(Texture2D atlas, SkillIcon image, float diameter)
        {
            this.atlas = atlas;
            Size = new Vector2(diameter);
            IsHitTestVisible = false;
            icon = new RectangleWidget
            {
                Size = this.Size, FillColor = Color.White, OutlineThickness = 0,
                OutlineColor = Color.Transparent, IsHitTestVisible = false
            };
            SetIcon(image);
            timer = Label(Size, diameter >= ArtifactSkillLayout.Ultimate ? .88f : .74f, Color.White);
            effect = Label(new Vector2(diameter, 18), .42f, new Color(255, 230, 158));
            Hit = new ArtifactSkillHitTarget
            {
                HorizontalAlignment = WidgetAlignment.Stretch, VerticalAlignment = WidgetAlignment.Stretch,
                SoundName = "Audio/UI/ButtonClick"
            };
            Children.Add(icon);
            Children.Add(timer);
            Children.Add(effect);
            Children.Add(Hit);
            CanvasWidget.SetPosition(effect, new Vector2(0, diameter * .66f));
        }

        private static LabelWidget Label(Vector2 size, float scale, Color color) => new LabelWidget
        {
            Size = size, Text = string.Empty, FontScale = scale, Color = color, DropShadow = true,
            TextAnchor = TextAnchor.HorizontalCenter | TextAnchor.VerticalCenter, IsHitTestVisible = false
        };

        internal void SetIcon(SkillIcon image)
        {
            if (current == image) return;
            int index = (int)image;
            int column = index % 4, row = index / 4;
            var start = new Vector2(column / 4f, row / 6f);
            icon.Subtexture = new Subtexture(atlas, start, start + new Vector2(.25f, 1f / 6f));
            current = image;
        }

        // Gold text tracks an ongoing effect independently of the white cooldown.
        // The army management dialog remains available while summoning is on cooldown.
        internal bool UpdateState(double cooldown, bool locked = false, string active = null)
        {
            int remaining = cooldown > 0 ? (int)Math.Ceiling(cooldown) : 0;
            if (seconds != remaining)
            {
                seconds = remaining;
                timer.Text = seconds > 0 ? seconds.ToString() : string.Empty;
            }
            if (effect.Text != (active ?? string.Empty)) effect.Text = active ?? string.Empty;
            bool ready = !locked && (remaining == 0 || current == SkillIcon.Army);
            if (!ready) Hit.IsClicked = false;
            Hit.IsEnabled = ready;
            icon.FillColor = !ready ? new Color(113, 123, 143, 224)
                : Hit.IsPressed ? new Color(255, 216, 157) : Color.White;
            return ready && Hit.IsClicked;
        }
    }

    internal sealed class ArtifactSkillPanel : CanvasWidget
    {
        internal readonly ComponentPlayer Player;
        internal readonly bool Armor;
        internal readonly ArtifactSkillLayout.Rect[] Places;
        internal readonly List<ArtifactSkillLayout.Rect> Obstacles = new List<ArtifactSkillLayout.Rect>(32);
        private readonly ArtifactSkillButton[] buttons;
        private readonly LabelWidget status;
        internal ArtifactSkillLayout.Rect StatusBounds { get; private set; }
        internal ArtifactSkillButton this[int index] => buttons[index];

        internal ArtifactSkillPanel(ComponentGui gui, string name, params SkillIcon[] icons)
        {
            if (icons.Length != 1 && icons.Length != 3 && icons.Length != 5)
                throw new ArgumentException("Unsupported artifact skill layout.", nameof(icons));
            Player = gui.m_componentPlayer;
            Name = name;
            IsVisible = IsHitTestVisible = false;
            HorizontalAlignment = VerticalAlignment = WidgetAlignment.Near;
            Armor = icons[0] == SkillIcon.Baihu;
            Places = new ArtifactSkillLayout.Rect[icons.Length];
            buttons = new ArtifactSkillButton[icons.Length];
            Texture2D atlas = ContentManager.Get<Texture2D>(ArtifactSkillButton.AtlasPath);
            for (int i = 0; i < icons.Length; i++)
            {
                buttons[i] = new ArtifactSkillButton(atlas, icons[i], ArtifactSkillLayout.Diameter(icons.Length, i, Armor));
                Children.Add(buttons[i]);
            }
            status = new LabelWidget
            {
                Size = new Vector2(220, 20), IsHitTestVisible = false, IsVisible = false,
                FontScale = .46f, Color = new Color(255, 237, 196), DropShadow = true,
                TextAnchor = TextAnchor.HorizontalCenter | TextAnchor.VerticalCenter
            };
            Children.Add(status);
            gui.ControlsContainerWidget.Children.Add(this);
        }

        internal bool Show(ComponentGui gui)
        {
            if (!ArtifactSkillHud.ArrangeSkills(gui, this))
            {
                HideSkills();
                return false;
            }
            for (int i = 0; i < buttons.Length; i++)
                SetPosition(buttons[i], new Vector2(Places[i].X, Places[i].Y));
            status.IsVisible = false;
            StatusBounds = default(ArtifactSkillLayout.Rect);
            IsVisible = true;
            return true;
        }

        internal void Feedback(string text)
        {
            if (string.IsNullOrEmpty(text) || Places.Length < 3) return;
            // Anchor above the ultimate, excluding the opposite-side utility button.
            var top = Places[Places.Length == 5 ? 3 : 2];
            var hint = new ArtifactSkillLayout.Rect
            {
                X = Math.Max(8, Math.Min(Size.X - status.Size.X - 8, top.X + (top.W - status.Size.X) * .5f)),
                Y = top.Y - status.Size.Y - 4, W = status.Size.X, H = status.Size.Y
            };
            if (hint.Y < 8 || hint.X + hint.W > Size.X - 8) return;
            foreach (var box in Obstacles) if (hint.Overlaps(box)) return;
            foreach (var box in Places) if (hint.Overlaps(box)) return;
            SetPosition(status, new Vector2(hint.X, hint.Y));
            StatusBounds = hint;
            status.Text = text;
            status.IsVisible = true;
        }

        internal void HideSkills()
        {
            if (!IsVisible) return;
            IsVisible = false;
            foreach (var button in buttons) button.Hit.IsClicked = false;
        }

        internal void Detach()
        {
            HideSkills();
            ParentWidget?.Children.Remove(this);
            Dispose();
        }
    }

    // Each weapon owns its views. Only the equipped weapon creates widgets and loads texture data.
    internal sealed class ArtifactSkillViews : IDisposable
    {
        private readonly Dictionary<ComponentGui, ArtifactSkillPanel> panels = new Dictionary<ComponentGui, ArtifactSkillPanel>();
        private readonly string name;
        private readonly SkillIcon[] icons;

        internal ArtifactSkillViews(string name, params SkillIcon[] icons)
        {
            this.name = name;
            this.icons = icons;
        }

        internal ArtifactSkillPanel Display(ComponentGui gui, bool equipped)
        {
            if (gui == null) return null;
            panels.TryGetValue(gui, out var panel);
            if (panel != null && (panel.Player != gui.m_componentPlayer || panel.ParentWidget != gui.ControlsContainerWidget))
            {
                panel.Detach();
                panels.Remove(gui);
                panel = null;
            }
            if (!equipped || !ArtifactSkillHud.CanShow(gui))
            {
                panel?.HideSkills();
                return null;
            }
            if (panel == null)
            {
                panel = new ArtifactSkillPanel(gui, name, icons);
                panels.Add(gui, panel);
            }
            return panel.Show(gui) ? panel : null;
        }

        internal void Remove(ComponentPlayer player)
        {
            ComponentGui key = null;
            foreach (var pair in panels)
                if (pair.Value.Player == player) { key = pair.Key; break; }
            if (key == null) return;
            panels[key].Detach();
            panels.Remove(key);
        }

        public void Dispose()
        {
            foreach (var panel in panels.Values) panel.Detach();
            panels.Clear();
        }
    }
}
