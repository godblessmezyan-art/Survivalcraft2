#pragma warning disable CS1591
using System;
using Engine;
using Game;
using GameEntitySystem;
using TemplatesDatabase;

namespace SCIEPort.Features.Santa
{
    public sealed class ComponentWinterSleigh : Component
    {
        internal const int Approaching = 0, Parked = 1, Boarding = 2, Departing = 3;
        internal const float Height = 5.6f, Run = 23f, FlightSeconds = 4.6f, VisitSeconds = 300f;
        private SubsystemAudio audio;
        private SubsystemParticles particles;

        internal ComponentBody Body { get; private set; }
        internal ComponentMount Mount { get; private set; }
        internal ComponentSantaCargo Inventory { get; private set; }
        internal int Stage { get; set; }
        internal double StageStarted { get; set; }
        internal Vector3 Landing { get; set; }
        internal Vector3 Forward { get; set; }
        internal bool IsParked => IsAddedToProject && Stage == Parked;
        internal Vector3 CampSpot => Landing + Vector3.UnitX * 2.3f;

        public override void Load(ValuesDictionary values, IdToEntityMap map)
        {
            base.Load(values, map);
            Body = Entity.FindComponent<ComponentBody>(true);
            Mount = Entity.FindComponent<ComponentMount>(true);
            Inventory = Entity.FindComponent<ComponentSantaCargo>(true);
            audio = Project.FindSubsystem<SubsystemAudio>(true);
            particles = Project.FindSubsystem<SubsystemParticles>(true);
            Stage = values.GetValue("Stage", Approaching);
            StageStarted = values.GetValue("StageStarted", 0d);
            Landing = values.GetValue("Landing", Vector3.Zero);
            Forward = values.GetValue("Forward", -Vector3.UnitZ);
        }

        public override void Save(ValuesDictionary values, EntityToIdMap map)
        {
            base.Save(values, map);
            values.SetValue("Stage", Stage);
            values.SetValue("StageStarted", StageStarted);
            values.SetValue("Landing", Landing);
            values.SetValue("Forward", Forward);
        }

        public override void OnEntityAdded()
        {
            base.OnEntityAdded();
            Body.IsGravityEnabled = false;
            Body.IsGroundDragEnabled = false;
            Body.IsWaterDragEnabled = false;
        }

        internal Vector3 PositionAt(float progress, bool leaving)
        {
            float fraction = MathUtils.Saturate(progress);
            float distance = leaving ? fraction * fraction : -(1f - fraction) * (1f - fraction);
            float climb = leaving ? fraction : 1f - fraction;
            return Landing + Forward * (Run * distance) + Vector3.UnitY * (Height * climb * climb);
        }

        internal void Present(byte action)
        {
            if (action == SantaVisitPackage.Arrive || action == SantaVisitPackage.Depart)
            {
                if (!SubsystemSantaVisit.IsAuthority && action == SantaVisitPackage.Depart) Stage = Boarding;
                audio.PlaySound("Audio/SCIESantaBell", .95f, action == SantaVisitPackage.Depart ? -.12f : .02f,
                    Body.Position, 9f, false);
                return;
            }
            if (action != SantaVisitPackage.Land) return;
            if (!SubsystemSantaVisit.IsAuthority) Stage = Parked;
            Vector3 origin = Body.Position + Vector3.UnitY * 4.4f;
            particles.AddParticleSystem(new FireworksParticleSystem(origin - Vector3.UnitX * 1.9f,
                new Color(251, 186, 93), (FireworksBlock.Shape)1, 0f, .2f));
            particles.AddParticleSystem(new FireworksParticleSystem(origin + Vector3.UnitY * 1.1f,
                new Color(226, 98, 110), (FireworksBlock.Shape)1, 0f, .2f));
            particles.AddParticleSystem(new FireworksParticleSystem(origin + Vector3.UnitX * 1.9f,
                new Color(116, 212, 161), (FireworksBlock.Shape)1, 0f, .2f));
        }
    }

    public sealed class ComponentSantaCargo : ComponentChest
    {
        private bool movingGift;

        public override int GetSlotCapacity(int slotIndex, int value) => 0;

        public override int RemoveNetSlotItems(int slotIndex, int count)
            => movingGift ? base.RemoveNetSlotItems(slotIndex, count) : 0;

        internal void Seed(System.Random random)
        {
            int slot = 0;
            foreach (var item in SantaGifts.Create(random))
            {
                m_slots[slot].Value = item.Value;
                m_slots[slot].Count = item.Count;
                slot++;
            }
        }

        internal bool MoveGift(IInventory destination, int slot, int expectedValue)
        {
            int count = GetSlotCount(slot);
            int value = GetSlotValue(slot);
            if (count <= 0 || value != expectedValue) return true;
            int remainder = ComponentInventoryBase.AcquireItems(destination, value, count);
            if (remainder == count) return false;
            movingGift = true;
            try { RemoveSlotItems(slot, count - remainder); }
            finally { movingGift = false; }
            return true;
        }
    }
}
