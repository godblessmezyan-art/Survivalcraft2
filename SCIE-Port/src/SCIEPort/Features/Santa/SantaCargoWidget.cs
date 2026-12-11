#pragma warning disable CS1591
using Engine;
using Game;
using Game.NetWork;

namespace SCIEPort.Features.Santa
{
    internal sealed class SantaCargoWidget : ChestWidget
    {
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
            if (service?.CanOpen(p, target) == true && p.ComponentMiner.Inventory != null)
                p.ComponentGui.ModalPanelWidget = new SantaCargoWidget(p, target, service);
            else if (!target.IsParked)
                p.ComponentGui.DisplaySmallMessage("雪橇尚未停稳", Color.White, false, false);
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
