using System;
using Engine;
using Engine.Graphics;
using Engine.Input;
using Game;
using SCIEPort.Features.Artifacts;

namespace SCIEPort.Features.Tanks
{
    /// <summary>One independent touch target so the driver's other thumb can stay on the joystick.</summary>
    internal sealed class TankFireHud : IDisposable
    {
        private sealed class FireTouchTarget : TouchInputWidget
        {
            private int m_pressedFrame = -1;

            public override void Update()
            {
                foreach (TouchLocation touch in Input.TouchLocations)
                {
                    if (touch.State == TouchLocationState.Pressed && HitTestGlobal(touch.Position) == this)
                    {
                        m_pressedFrame = Time.FrameIndex;
                        return;
                    }
                }
            }

            public override void UpdateCeases()
            {
                m_pressedFrame = -1;
                base.UpdateCeases();
            }

            internal bool ConsumePress()
            {
                bool pressed = m_pressedFrame == Time.FrameIndex;
                m_pressedFrame = -1;
                return pressed;
            }
        }

        private readonly CanvasWidget m_layer = new CanvasWidget { IsHitTestVisible = false };
        private readonly CanvasWidget[] m_slots = { new CanvasWidget { Size = new Vector2(76f), IsHitTestVisible = false } };
        private readonly FireTouchTarget m_touch = new FireTouchTarget();
        private readonly LabelWidget m_label = new LabelWidget
        {
            FontScale = .62f, TextAnchor = TextAnchor.HorizontalCenter | TextAnchor.VerticalCenter,
            Color = Color.White, DropShadow = true, IsHitTestVisible = false
        };
        internal ComponentGui Gui { get; }

        internal TankFireHud(ComponentGui gui)
        {
            Gui = gui;
            CanvasWidget slot = m_slots[0];
            slot.Children.Add(new RectangleWidget
            {
                FillColor = new Color(43, 57, 40, 215), OutlineColor = new Color(187, 194, 151),
                OutlineThickness = 2f, IsHitTestVisible = false
            });
            slot.Children.Add(m_label);
            slot.Children.Add(m_touch);
            m_layer.Children.Add(slot);
            gui.ControlsContainerWidget.Children.Add(m_layer);
        }

        internal bool ReadFireRequest(float cooldown)
        {
            if (!ArtifactSkillHud.ArrangeVehicleControl(Gui, m_layer, m_slots))
            {
                m_touch.UpdateCeases();
                return false;
            }
            m_label.Text = cooldown > 0f ? "装填中" : "开火";
            return m_touch.ConsumePress();
        }

        public void Dispose()
        {
            m_layer.ParentWidget?.Children.Remove(m_layer);
            m_layer.Dispose();
        }
    }
}
