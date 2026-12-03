using System;
using Engine;
using Engine.Graphics;
using Game;
using SCIEPort.Features.Artifacts;

namespace SCIEPort.Features.Tanks
{
    /// <summary>One independent touch target so the driver's other thumb can stay on the joystick.</summary>
    internal sealed class TankFireHud : IDisposable
    {
        private readonly CanvasWidget m_layer = new CanvasWidget { IsHitTestVisible = false };
        private readonly CanvasWidget[] m_slots = { new CanvasWidget { Size = new Vector2(76f), IsHitTestVisible = false } };
        private readonly TouchInputWidget m_touch = new TouchInputWidget();
        private readonly LabelWidget m_label = new LabelWidget
        {
            FontScale = .62f, TextAnchor = TextAnchor.HorizontalCenter | TextAnchor.VerticalCenter,
            Color = Color.White, DropShadow = true, IsHitTestVisible = false
        };
        private int m_lastTapFrame = -1;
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

        internal bool ReadFireRequest(float cooldown, bool sceneTapped)
        {
            if (!ArtifactSkillHud.ArrangeVehicleControl(Gui, m_layer, m_slots))
            {
                m_touch.m_touchId = null;
                m_touch.m_touchInput = null;
                return sceneTapped;
            }
            m_label.Text = cooldown > 0f ? "装填中" : "开火";
            if (m_touch.TouchInput?.InputType != TouchInputType.Tap || m_lastTapFrame == Time.FrameIndex)
                return false;
            m_lastTapFrame = Time.FrameIndex;
            return true;
        }

        public void Dispose()
        {
            m_layer.ParentWidget?.Children.Remove(m_layer);
            m_layer.Dispose();
        }
    }
}
