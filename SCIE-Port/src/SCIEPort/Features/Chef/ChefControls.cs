using System.Collections.Generic;
using Engine;
using Game;
using Game.NetWork;
using GameEntitySystem;
using SCIEPort.Features.Artifacts;

namespace SCIEPort.Features.Chef
{
    internal sealed class ChefControls
    {
        private static readonly Dictionary<Entity, ChefControls> sessions = new Dictionary<Entity, ChefControls>();
        private static readonly string[] Replies = { "无法操作厨师", "还没有出菜", "背包已满", "已取菜", "已设灶", "灶台已占用或无法到达" };
        private readonly CanvasWidget root = new CanvasWidget { IsHitTestVisible = false };
        private readonly CanvasWidget primarySlot = Slot();
        private readonly CanvasWidget secondarySlot = Slot();
        private readonly BevelledButtonWidget primary = Button();
        private readonly BevelledButtonWidget secondary = Button();
        private ComponentChef assigning;
        private double expires;

        private ChefControls(ComponentGui gui)
        {
            primarySlot.Children.Add(primary);
            secondarySlot.Children.Add(secondary);
            root.Children.Add(primarySlot);
            root.Children.Add(secondarySlot);
            gui.ControlsContainerWidget.Children.Add(root);
        }

        private static CanvasWidget Slot()
            => new CanvasWidget { Size = new Vector2(76f), IsHitTestVisible = false };

        private static BevelledButtonWidget Button()
            => new BevelledButtonWidget
            {
                Size = new Vector2(76f, 56f),
                FontScale = .65f,
                CenterColor = new Color(51, 53, 67),
                BevelColor = new Color(201, 172, 128)
            };

        internal static void Update(ComponentGui gui)
        {
            ComponentPlayer player = gui.m_componentPlayer;
            if (player == null || CommonLib.WorkType != WorkType.Local && !player.PlayerData.IsMainPlayer) return;
            bool active = gui.ControlsContainerWidget.IsVisibleGlobal && gui.ModalPanelWidget == null &&
                !DialogsManager.HasDialogs(player.GuiWidget) && player.ComponentHealth.Health > 0f;
            object target = null;
            if (active && player.GameWidget.ActiveCamera.IsEntityControlEnabled)
            {
                Camera camera = player.GameWidget.ActiveCamera;
                target = player.ComponentMiner.Raycast(new Ray3(camera.ViewPosition, camera.ViewDirection), RaycastMode.Interaction);
            }
            ComponentChef chef = target is BodyRaycastResult body ? body.ComponentBody.Entity.FindComponent<ComponentChef>(false) : null;
            if (!sessions.TryGetValue(player.Entity, out ChefControls controls))
            {
                if (chef?.Alive != true) return;
                sessions.Add(player.Entity, controls = new ChefControls(gui));
            }
            controls.UpdateTarget(gui, player, active, target, chef);
        }

        private void UpdateTarget(ComponentGui gui, ComponentPlayer player, bool active, object target, ComponentChef chef)
        {
            if (assigning != null && (Time.RealTime > expires || !assigning.Alive)) assigning = null;
            bool binding = assigning != null;
            if (!active || !binding && chef?.Alive != true)
            {
                root.IsVisible = false;
                return;
            }
            if (!ArtifactSkillHud.Arrange(gui, root, primarySlot, secondarySlot)) return;

            primary.Text = binding ? "设灶" : "取菜";
            secondary.Text = binding ? "取消" : "设灶";
            SubsystemChef service = player.Project.FindSubsystem<SubsystemChef>(true);
            Point3? stove = binding && target is TerrainRaycastResult tile && service.IsStove(tile.CellFace.Point)
                ? (Point3?)tile.CellFace.Point : null;
            primary.IsEnabled = !binding || stove.HasValue;
            if (secondary.IsClicked)
            {
                assigning = binding ? null : chef;
                expires = Time.RealTime + 15;
                return;
            }
            if (!primary.IsClicked) return;
            if (!binding) Send(player, service, chef, ChefPackage.Collect, default);
            else if (stove.HasValue)
            {
                Send(player, service, assigning, ChefPackage.Bind, stove.Value);
                assigning = null;
            }
        }

        private static void Send(ComponentPlayer player, SubsystemChef service, ComponentChef chef, byte action, Point3 point)
        {
            if (SubsystemChef.Authority) ShowReply(player, service.Execute(player, chef, action, point));
            else if (chef.Entity.EntityId != 0)
                CommonLib.Net?.QueuePackage(new ChefPackage { ChefId = chef.Entity.EntityId, Action = action, Point = point });
        }

        internal static void ShowReply(ComponentPlayer player, byte reply)
        {
            if (reply < Replies.Length)
                player.ComponentGui.DisplaySmallMessage(Replies[reply], Color.White, false, false);
        }

        internal static void Remove(Entity entity)
        {
            if (!sessions.TryGetValue(entity, out ChefControls controls)) return;
            controls.root.ParentWidget?.Children.Remove(controls.root);
            sessions.Remove(entity);
        }
    }
}
