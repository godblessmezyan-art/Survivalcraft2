#pragma warning disable CS1591
using System.Collections.Generic;
using Engine;
using Engine.Input;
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

        internal static void HandleInput(ComponentInput input, ComponentWinterSleigh cart, bool settled)
        {
            ComponentPlayer p = input?.m_componentPlayer;
            if (p?.ComponentGui == null || p.ComponentGui.ModalPanelWidget != null) return;
            if (input.m_playerInput.ToggleMount && p.ComponentRider.Mount == null)
            {
                var mount = p.ComponentRider.FindNearestMount();
                if (mount == cart.Mount && (!cart.IsParked || !settled || cart.Recall ||
                    (cart.Seats.Driver != null && cart.Seats.Passenger != null)))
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
            bool showControls = cart?.IsParked == true && gui.ModalPanelWidget == null &&
                gui.ControlsContainerWidget.IsVisibleGlobal && !DialogsManager.HasDialogs(player.GuiWidget) &&
                player.GameWidget.ActiveCamera.IsEntityControlEnabled;
            bool canFly = showControls && cart.CanDrive(player);
            bool canCollect = showControls && player.ComponentMiner.Inventory != null &&
                (player.ComponentRider.Mount == cart.Mount ||
                    Vector3.DistanceSquared(player.ComponentBody.Position, cart.Body.Position) <= 4.5f * 4.5f) &&
                service.CanOpen(player, cart);
            if (!prompts.TryGetValue(player.Entity, out GiftPrompt prompt))
            {
                if (!canCollect && !canFly) return;
                prompts.Add(player.Entity, prompt = new GiftPrompt(gui));
            }
            if (!canCollect && !canFly)
            {
                prompt.Root.IsVisible = false;
                return;
            }
            prompt.GiftSlot.IsVisible = canCollect;
            prompt.UpSlot.IsVisible = canFly;
            prompt.DownSlot.IsVisible = canFly;
            prompt.Up.IsEnabled = canFly && !cart.Recall;
            CanvasWidget[] visibleSlots = canFly ? (canCollect ? prompt.AllSlots : prompt.FlightSlots) : prompt.GiftSlots;
            if (ArtifactSkillHud.ArrangeVehicleControl(gui, prompt.Root, visibleSlots) && canCollect && prompt.Gift.IsClicked)
                Open(player, cart, service);
        }

        internal static int LiftOrder(ComponentPlayer player)
        {
            if (!prompts.TryGetValue(player.Entity, out GiftPrompt prompt) || !prompt.UpSlot.IsVisibleGlobal ||
                DialogsManager.HasDialogs(player.GuiWidget) || !player.GameWidget.ActiveCamera.IsEntityControlEnabled)
                return 0;
            bool up = prompt.Up.IsEnabled && prompt.Up.IsHeld;
            bool down = prompt.Down.IsHeld;
            return (up ? 1 : 0) - (down ? 1 : 0);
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
            internal readonly BevelledButtonWidget Gift = Style(new BevelledButtonWidget(), "取礼");
            internal readonly LiftButton Up = Style(new LiftButton(), "上升"), Down = Style(new LiftButton(), "下降");
            internal readonly CanvasWidget GiftSlot, UpSlot, DownSlot;
            internal readonly CanvasWidget[] AllSlots, FlightSlots, GiftSlots;

            internal GiftPrompt(ComponentGui gui)
            {
                GiftSlot = AddSlot(Gift);
                UpSlot = AddSlot(Up);
                DownSlot = AddSlot(Down);
                AllSlots = new[] { UpSlot, DownSlot, GiftSlot };
                FlightSlots = new[] { UpSlot, DownSlot };
                GiftSlots = new[] { GiftSlot };
                gui.ControlsContainerWidget.Children.Add(Root);
            }

            private CanvasWidget AddSlot(BevelledButtonWidget button)
            {
                var slot = new CanvasWidget { Size = new Vector2(76f), IsHitTestVisible = false };
                slot.Children.Add(button);
                Root.Children.Add(slot);
                return slot;
            }

            private static T Style<T>(T button, string label) where T : BevelledButtonWidget
            {
                button.Text = label;
                button.Size = new Vector2(76f, 56f);
                button.FontScale = .65f;
                button.CenterColor = new Color(62, 44, 47);
                button.BevelColor = new Color(169, 132, 81);
                return button;
            }
        }

        // The vanilla click target shares a single Press with other touch controls.
        // Track the finger that started on each lift button so steering can stay held.
        private sealed class LiftButton : BevelledButtonWidget
        {
            private int? touchId;
            internal bool IsHeld => touchId.HasValue || (Input.TouchLocations.Count == 0 && m_clickableWidget.IsPressed);

            public override void Update()
            {
                base.Update();
                if (!IsEnabledGlobal || !IsVisibleGlobal)
                {
                    touchId = null;
                    return;
                }
                foreach (TouchLocation touch in Input.TouchLocations)
                {
                    if (touch.State == TouchLocationState.Released ||
                        (touchId.HasValue ? touchId != touch.Id : touch.State != TouchLocationState.Pressed) ||
                        HitTestGlobal(touch.Position) != m_clickableWidget) continue;
                    touchId = touch.Id;
                    return;
                }
                touchId = null;
            }

            public override void UpdateCeases()
            {
                touchId = null;
                base.UpdateCeases();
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
