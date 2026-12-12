#pragma warning disable CS1591
using System.Collections.Generic;
using Engine;
using Game;
using Game.NetWork;
using GameEntitySystem;
using SCIEPort.Features.Artifacts;

namespace SCIEPort.Features.Santa
{
    internal sealed class SantaCargoWidget : ChestWidget
    {
        private static readonly Dictionary<Entity, GiftPrompt> prompts = new Dictionary<Entity, GiftPrompt>();
        private readonly ComponentWinterSleigh cart;
        private readonly ComponentPlayer player;
        private readonly SubsystemSantaVisit service;

        private SantaCargoWidget(ComponentPlayer player, ComponentWinterSleigh cart, SubsystemSantaVisit service)
            : base(player.ComponentMiner.Inventory, cart.Inventory)
        {
            this.player = player;
            this.cart = cart;
            this.service = service;
            Children.Find<LabelWidget>("ChestLabel").Text = "驯鹿雪橇";
            m_chestGrid.Children.Clear();
            for (byte i = 0; i < 16; i++)
            {
                var slot = new GiftSlot(player, cart, service, i)
                {
                    CenterColor = new Color(62, 44, 47),
                    BevelColor = new Color(169, 132, 81)
                };
                slot.AssignInventorySlot(cart.Inventory, i);
                m_chestGrid.Children.Add(slot);
                m_chestGrid.SetWidgetCell(slot, new Point2(i % 4, i / 4));
            }
        }

        public override void Update()
        {
            if (!service.CanOpen(player, cart))
                player.ComponentGui.ModalPanelWidget = null;
            else base.Update();
        }

        internal static void HandleInput(ComponentInput input)
        {
            ComponentPlayer p = input?.m_componentPlayer;
            if (p?.ComponentGui == null || p.ComponentGui.ModalPanelWidget != null) return;
            if (input.m_playerInput.ToggleMount && p.ComponentRider.Mount == null)
            {
                var mount = p.ComponentRider.FindNearestMount();
                var sleigh = mount?.Entity.FindComponent<ComponentWinterSleigh>(false);
                if (sleigh != null && (!sleigh.IsParked || mount.Rider != null))
                    input.m_playerInput.ToggleMount = false;
            }
            Ray3? ray = input.m_playerInput.Interact ?? input.m_playerInput.Hit;
            if (!ray.HasValue || !(p.ComponentMiner.Raycast(ray.Value, RaycastMode.Interaction) is BodyRaycastResult body)) return;
            var target = body.ComponentBody.Entity.FindComponent<ComponentWinterSleigh>(false);
            if (target == null) return;
            input.m_playerInput.Interact = null;
            input.m_playerInput.Hit = null;
            var service = p.Project.FindSubsystem<SubsystemSantaVisit>(false);
            if (!Open(p, target, service) && !target.IsParked)
                p.ComponentGui.DisplaySmallMessage("雪橇尚未停稳", Color.White, false, false);
        }

        private static bool Open(ComponentPlayer player, ComponentWinterSleigh cart, SubsystemSantaVisit service)
        {
            if (player.ComponentGui.ModalPanelWidget != null || player.ComponentMiner.Inventory == null ||
                service?.CanOpen(player, cart) != true) return false;
            player.ComponentGui.ModalPanelWidget = new SantaCargoWidget(player, cart, service);
            return true;
        }

        internal static void UpdatePrompt(ComponentGui gui)
        {
            ComponentPlayer player = gui?.m_componentPlayer;
            if (player == null || CommonLib.WorkType != WorkType.Local && !player.PlayerData.IsMainPlayer) return;
            var service = player.Project.FindSubsystem<SubsystemSantaVisit>(false);
            var cart = service?.Cargo;
            bool available = cart?.IsParked == true && gui.ModalPanelWidget == null &&
                gui.ControlsContainerWidget.IsVisibleGlobal && !DialogsManager.HasDialogs(player.GuiWidget) &&
                player.GameWidget.ActiveCamera.IsEntityControlEnabled && player.ComponentMiner.Inventory != null &&
                Vector3.DistanceSquared(player.ComponentBody.Position, cart.Body.Position) <= 4.5f * 4.5f &&
                service.CanOpen(player, cart);
            if (!prompts.TryGetValue(player.Entity, out GiftPrompt prompt))
            {
                if (!available) return;
                prompts.Add(player.Entity, prompt = new GiftPrompt(gui));
            }
            if (!available)
            {
                prompt.Root.IsVisible = false;
                return;
            }
            if (ArtifactSkillHud.ArrangeVehicleControl(gui, prompt.Root, prompt.Slots) && prompt.Button.IsClicked)
                Open(player, cart, service);
        }

        internal static void Remove(Entity entity)
        {
            if (!prompts.TryGetValue(entity, out GiftPrompt prompt)) return;
            prompt.Root.ParentWidget?.Children.Remove(prompt.Root);
            prompts.Remove(entity);
        }

        private sealed class GiftPrompt
        {
            internal readonly CanvasWidget Root = new CanvasWidget { IsHitTestVisible = false };
            internal readonly CanvasWidget[] Slots = { new CanvasWidget { Size = new Vector2(76f), IsHitTestVisible = false } };
            internal readonly BevelledButtonWidget Button = new BevelledButtonWidget
            {
                Text = "取礼", Size = new Vector2(76f, 56f), FontScale = .65f,
                CenterColor = new Color(62, 44, 47), BevelColor = new Color(169, 132, 81)
            };

            internal GiftPrompt(ComponentGui gui)
            {
                Slots[0].Children.Add(Button);
                Root.Children.Add(Slots[0]);
                gui.ControlsContainerWidget.Children.Add(Root);
            }
        }

        private sealed class GiftSlot : InventorySlotWidget, IDragTargetWidget
        {
            private readonly ComponentPlayer player;
            private readonly ComponentWinterSleigh cart;
            private readonly SubsystemSantaVisit service;
            private readonly byte slot;

            internal GiftSlot(ComponentPlayer player, ComponentWinterSleigh cart, SubsystemSantaVisit service, byte slot)
            {
                this.player = player;
                this.cart = cart;
                this.service = service;
                this.slot = slot;
            }

            public override void Update()
            {
                var completed = Input.Click ?? Input.SpecialClick;
                if (!completed.HasValue) return;
                var click = completed.Value;
                if (HitTestGlobal(click.Start) != this || HitTestGlobal(click.End) != this) return;
                Input.Clear();
                int value = cart.Inventory.GetSlotValue(slot);
                if (cart.Inventory.GetSlotCount(slot) <= 0) return;
                if (SubsystemSantaVisit.IsAuthority) service.Collect(player, cart, slot, value);
                else CommonLib.Net?.QueuePackage(new SantaVisitPackage
                {
                    Action = SantaVisitPackage.Take,
                    EntityId = cart.Entity.EntityId,
                    Slot = slot,
                    ExpectedValue = value
                });
            }

            public new void DragDrop(Widget dragWidget, object data) { }
        }
    }
}
