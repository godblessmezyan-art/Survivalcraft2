using System.Collections.Generic;
using Engine;
using Game;
using Game.NetWork;
using SCIEPort.Features.Artifacts;

namespace SCIEPort.Features.Creatures
{
    internal sealed class CastleGuardControls
    {
        private readonly SubsystemCastleGuardRoutes service;
        private readonly ComponentPlayer player;
        private readonly ComponentGui gui;
        private readonly CanvasWidget root = new CanvasWidget { IsHitTestVisible = false };
        private readonly CanvasWidget primarySlot = Slot(), cancelSlot = Slot();
        private readonly BevelledButtonWidget primary = Button(), cancel = Button();
        private readonly LabelWidget status = new LabelWidget { Size = new Vector2(160f, 24f), FontScale = .65f };
        private readonly List<Point3> stops = new List<Point3>(CastleGuardRoute.MaxStops);
        private ComponentCastleGuard selected;
        private Point3? first, second;
        private double inputAt, responseAt;
        private ushort request;
        private bool pending;

        internal CastleGuardControls(SubsystemCastleGuardRoutes service, ComponentPlayer player, ComponentGui gui)
        {
            this.service = service;
            this.player = player;
            this.gui = gui;
            primarySlot.Children.Add(primary);
            cancelSlot.Children.Add(cancel);
            root.Children.Add(primarySlot);
            root.Children.Add(cancelSlot);
            root.Children.Add(status);
            gui.ControlsContainerWidget.Children.Add(root);
            root.IsVisible = false;
            cancel.Text = "取消";
        }

        private static CanvasWidget Slot() => new CanvasWidget { Size = new Vector2(76f), IsHitTestVisible = false };

        private static BevelledButtonWidget Button() => new BevelledButtonWidget
        {
            Size = new Vector2(76f, 56f),
            FontScale = .65f,
            CenterColor = new Color(39, 57, 90),
            BevelColor = new Color(208, 186, 141)
        };

        private bool Active => gui.ControlsContainerWidget.IsVisibleGlobal && gui.ModalPanelWidget == null &&
            player.ComponentHealth.Health > 0 && player.GameWidget.ActiveCamera.IsEntityControlEnabled &&
            !DialogsManager.HasDialogs(player.GuiWidget);

        internal void Tick()
        {
            if (selected != null && !selected.Alive) Clear();
            if (pending && Time.RealTime >= responseAt)
            {
                pending = false;
                Message("保存超时");
            }
            if (!Active) { root.IsVisible = false; return; }
            if (selected == null)
            {
                Camera camera = player.GameWidget.ActiveCamera;
                object hit = player.ComponentMiner.Raycast(new Ray3(camera.ViewPosition, camera.ViewDirection), RaycastMode.Interaction);
                var candidate = hit is BodyRaycastResult body ? body.ComponentBody.Entity.FindComponent<ComponentCastleGuard>(false) : null;
                if (candidate?.Alive != true || !candidate.CanConfigure(player))
                {
                    root.IsVisible = false;
                    return;
                }
                cancelSlot.IsVisible = false;
                status.IsVisible = false;
                primary.Text = "设巡逻";
                primary.IsEnabled = true;
                if (ArtifactSkillHud.Arrange(gui, root, primarySlot) && primary.IsClicked)
                {
                    selected = candidate;
                    inputAt = Time.RealTime + .26;
                }
                return;
            }
            cancelSlot.IsVisible = true;
            primary.Text = "保存";
            primary.IsEnabled = second.HasValue && stops.Count >= 2 && !pending;
            cancel.IsEnabled = !pending;
            status.Text = pending ? "保存中" : !first.HasValue ? "防区第一角" : !second.HasValue ? "防区第二角" : "路标 " + stops.Count;
            if (!ArtifactSkillHud.ArrangeWithStatus(gui, root, status, primarySlot, cancelSlot)) return;
            if (cancel.IsClicked) Clear();
            else if (primary.IsClicked && primary.IsEnabled) Send();
        }

        internal void HandleInput(ComponentInput input)
        {
            if (selected == null || !selected.Alive || !root.IsVisible || !Active) return;
            Ray3? ray = input.m_playerInput.Interact ?? input.m_playerInput.Hit ?? input.m_playerInput.Dig;
            input.m_playerInput.Interact = null;
            input.m_playerInput.Hit = null;
            input.m_playerInput.Dig = null;
            if (!ray.HasValue || pending || Time.RealTime < inputAt) return;
            inputAt = Time.RealTime + .20;
            object target = player.ComponentMiner.Raycast(ray.Value, RaycastMode.Interaction);
            if (!(target is TerrainRaycastResult tile) || tile.CellFace.Face != 4) return;
            Point3 point = tile.CellFace.Point;
            if (!first.HasValue) first = point;
            else if (!second.HasValue)
            {
                if (first.Value.X == point.X || first.Value.Z == point.Z) { Message("防区需要两个对角"); return; }
                second = point;
            }
            else if (stops.Count < CastleGuardRoute.MaxStops && !stops.Contains(point)) stops.Add(point);
        }

        private void Send()
        {
            if (++request == 0) request = 1;
            var packet = new CastleGuardRoutePackage
            {
                GuardId = selected.Entity.EntityId,
                Request = request,
                First = first.Value,
                Second = second.Value,
                Stops = stops.ToArray()
            };
            if (CommonLib.WorkType != WorkType.Client)
            {
                ApplyResult(service.SaveRoute(player, selected, packet));
                return;
            }
            if (packet.GuardId == 0 || CommonLib.Net == null) return;
            pending = true;
            responseAt = Time.RealTime + 8;
            CommonLib.Net.QueuePackage(packet);
        }

        internal void Receive(CastleGuardRoutePackage packet)
        {
            if (!pending || selected == null || packet.GuardId != selected.Entity.EntityId || packet.Request != request) return;
            pending = false;
            ApplyResult(packet.Action);
        }

        private void ApplyResult(byte result)
        {
            if (result == CastleGuardRoutePackage.Saved) { Message("巡逻已保存"); Clear(); }
            else if (result == CastleGuardRoutePackage.Denied) { Message("无法设置此禁卫军"); Clear(); }
            else Message("防区或路标无效");
        }

        private void Clear()
        {
            selected = null;
            first = second = null;
            stops.Clear();
            pending = false;
        }

        private void Message(string text) => gui.DisplaySmallMessage(text, Color.White, false, false);
        internal void Remove() => root.ParentWidget?.Children.Remove(root);
    }
}
