#pragma warning disable CS1591
using System;
using Engine;
using Game;
using GameEntitySystem;
using SCIEPort.Features.Vehicles;
using TemplatesDatabase;

namespace SCIEPort.Features.Santa
{
    public sealed class ComponentWinterSleigh : Component
    {
        internal const int Approaching = 0, Parked = 1, Boarding = 2, Departing = 3;
        internal const float Height = 5.6f, Run = 23f, FlightSeconds = 4.6f, VisitSeconds = 300f;
        private const float ForwardSpeed = 4.8f, ReverseSpeed = 2f, TurnRate = 1.25f;
        private const float FlightSpeed = 9f, FlightReverseSpeed = 3f, AscentSpeed = 3.5f, DescentSpeed = 2.2f;
        private const float MinFlightY = 1.2f, MaxFlightY = 248f;
        private SubsystemAudio audio;
        private SubsystemParticles particles;
        private Vector3 hullSize;

        internal ComponentBody Body { get; private set; }
        internal ComponentMount Mount { get; private set; }
        internal ComponentTwoSeatManager Seats { get; private set; }
        internal ComponentSantaCargo Inventory { get; private set; }
        internal int Stage { get; set; }
        internal double StageStarted { get; set; }
        internal Vector3 Landing { get; set; }
        internal Vector3 Forward { get; set; }
        internal bool IsParked => IsAddedToProject && Stage == Parked;
        internal bool Recall { get; set; }
        internal Vector3 CampSpot => Landing + Vector3.UnitX * 2.3f;

        public override void Load(ValuesDictionary values, IdToEntityMap map)
        {
            base.Load(values, map);
            Body = Entity.FindComponent<ComponentBody>(true);
            Mount = Entity.FindComponent<ComponentMount>(true);
            Seats = Entity.FindComponent<ComponentTwoSeatManager>(true);
            Inventory = Entity.FindComponent<ComponentSantaCargo>(true);
            audio = Project.FindSubsystem<SubsystemAudio>(true);
            particles = Project.FindSubsystem<SubsystemParticles>(true);
            Stage = values.GetValue("Stage", Approaching);
            StageStarted = values.GetValue("StageStarted", 0d);
            Landing = values.GetValue("Landing", Vector3.Zero);
            Forward = values.GetValue("Forward", -Vector3.UnitZ);
            Recall = values.GetValue("Recall", false);
        }

        public override void Save(ValuesDictionary values, EntityToIdMap map)
        {
            base.Save(values, map);
            values.SetValue("Stage", Stage);
            values.SetValue("StageStarted", StageStarted);
            values.SetValue("Landing", Landing);
            values.SetValue("Forward", Forward);
            if (Recall) values.SetValue("Recall", true);
        }

        public override void OnEntityAdded()
        {
            base.OnEntityAdded();
            if (hullSize == Vector3.Zero) hullSize = Body.BoxSize;
            SetPhysics();
        }

        internal void SetPhysics(bool settled = true)
        {
            bool onGround = (Stage == Parked && settled) || Stage == Boarding;
            SetPhysics(onGround, onGround, onGround && Seats.Driver == null);
        }

        private void SetPhysics(bool gravity, bool smoothRise, bool groundDrag)
        {
            Body.IsGravityEnabled = gravity;
            Body.IsGroundDragEnabled = groundDrag;
            Body.IsWaterDragEnabled = IsParked || Stage == Boarding;
            Body.IsSmoothRiseEnabled = smoothRise;
            Body.MaxSmoothRiseHeight = .52f;
            Body.BoxSize = Footprint(Body.Matrix.Forward);
        }

        internal bool CanDrive(ComponentPlayer player)
        {
            ComponentRider rider = player?.ComponentRider;
            return IsParked && player?.IsAddedToProject == true && player.ComponentHealth.Health > 0f &&
                rider != null && !rider.m_isAnimating && rider.Mount == Mount && Seats.Driver == rider;
        }

        internal bool HasDriver => Seats.Driver is ComponentRider rider && rider.Mount == Mount &&
            !rider.m_isDismounting && rider.ComponentCreature.ComponentHealth.Health > 0f;

        internal void Drive(Vector3 input, int lift, bool piloted, bool grounded, float dt, SubsystemSantaVisit terrain)
        {
            float step = MathUtils.Clamp(dt, 0f, .1f);
            bool airborne = !grounded || (lift > 0 && !Recall);
            if (grounded && !piloted) return;
            float throttle = MathUtils.Clamp(input.Z, -1f, 1f);
            float steering = MathUtils.Clamp(input.X, -1f, 1f);
            if (airborne)
                SetPhysics(false, false, false);
            if (MathUtils.Abs(steering) >= .05f)
            {
                Quaternion turn = Body.Rotation * Quaternion.CreateFromAxisAngle(Vector3.UnitY,
                    -steering * TurnRate * step * (throttle < -.05f ? -1f : 1f));
                Vector3 footprint = Footprint(Matrix.CreateFromQuaternion(turn).Forward);
                if (terrain.ClearBody(Body.Position, footprint))
                {
                    Body.Rotation = turn;
                    Body.BoxSize = footprint;
                }
            }
            float speed = throttle >= 0f ? (airborne ? FlightSpeed : ForwardSpeed) :
                (airborne ? FlightReverseSpeed : ReverseSpeed);
            Vector3 target = Body.Matrix.Forward * (throttle * speed);
            Vector3 velocity = Body.Velocity;
            float grip = MathUtils.Saturate(6f * step);
            float x = MathUtils.Lerp(velocity.X, target.X, grip);
            float z = MathUtils.Lerp(velocity.Z, target.Z, grip);
            if (airborne && !terrain.FootprintLoaded(Body.Position + new Vector3(x, 0f, z) * step, Body.BoxSize))
                x = z = 0f;
            float y = velocity.Y;
            if (airborne)
            {
                float vertical = Recall || !piloted || lift < 0 ? -DescentSpeed : lift > 0 ? AscentSpeed : 0f;
                y = MathUtils.Clamp(MathUtils.Lerp(y, vertical, grip),
                    MathUtils.Clamp((MinFlightY - Body.Position.Y) / Math.Max(step, .001f), -DescentSpeed, 0f),
                    MathUtils.Clamp((MaxFlightY - Body.Position.Y) / Math.Max(step, .001f), 0f, AscentSpeed));
            }
            Body.Velocity = new Vector3(x, y, z);
        }

        private Vector3 Footprint(Vector3 forward)
        {
            float x = MathUtils.Abs(forward.X);
            float z = MathUtils.Abs(forward.Z);
            float height = Seats.Driver != null || Seats.Passenger != null ? Math.Max(hullSize.Y, 2.65f) : hullSize.Y;
            return new Vector3(hullSize.X * z + hullSize.Z * x, height, hullSize.X * x + hullSize.Z * z);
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
            if (action == SantaVisitPackage.Recall)
            {
                Recall = true;
                return;
            }
            if (action == SantaVisitPackage.Arrive || action == SantaVisitPackage.Depart)
            {
                if (!SubsystemSantaVisit.IsAuthority && action == SantaVisitPackage.Depart) Stage = Boarding;
                audio.PlaySound("Audio/SCIESantaBell", .95f, action == SantaVisitPackage.Depart ? -.12f : .02f,
                    Body.Position, 9f, false);
                return;
            }
            if (action != SantaVisitPackage.Land) return;
            Recall = false;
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
