using System.Collections.Generic;
using Engine;
using Game;
using Game.NetWork;
using Game.NetWork.Packages;
using GameEntitySystem;
using TemplatesDatabase;

namespace SCIEPort.Features.Vehicles
{
    /// <summary>
    /// Authoritative two-seat allocator. Both riders remain direct children of the
    /// vehicle body, while a discrete server package assigns the non-controlling role.
    /// </summary>
    public sealed class ComponentTwoSeatManager : Component, IUpdateable
    {
        private sealed class MountedInputRedirector : IUpdateable
        {
            private readonly ComponentTwoSeatManager m_owner;

            public MountedInputRedirector(ComponentTwoSeatManager owner)
            {
                m_owner = owner;
            }

            // ComponentInput is -10 and ComponentPlayer is 0 in x25.01.17.
            public UpdateOrder UpdateOrder => (UpdateOrder)(-5);

            public void Update(float dt)
            {
                m_owner.RedirectMountedInput();
            }
        }

        private sealed class SeatOffsetMaintainer : IUpdateable
        {
            private readonly ComponentTwoSeatManager m_owner;

            public SeatOffsetMaintainer(ComponentTwoSeatManager owner)
            {
                m_owner = owner;
            }

            // Rider is Default=0 and parent/child bodies are 2/3.
            public UpdateOrder UpdateOrder => UpdateOrder.Locomotion;

            public void Update(float dt)
            {
                m_owner.MaintainAssignedSeats();
            }
        }

        private readonly HashSet<ushort> m_rejectedRiders = new HashSet<ushort>();
        private ComponentBody m_body;
        private ComponentMount m_mount;
        private SubsystemUpdate m_subsystemUpdate;
        private MountedInputRedirector m_inputRedirector;
        private SeatOffsetMaintainer m_seatOffsetMaintainer;
        private Vector3 m_driverOffset;
        private Vector3 m_passengerOffset;
        private Vector3 m_driverMove;
        private Vector3 m_driverSneakMove;
        private bool m_driverJump;
        private bool m_playersOnly;
        private bool m_syncWithSoloPassenger;
        private ushort m_driverId;
        private ushort m_passengerId;

        /// <inheritdoc />
        public UpdateOrder UpdateOrder => UpdateOrder.CreatureModels;

        /// <summary>Current authoritative driver.</summary>
        public ComponentRider Driver { get; private set; }

        /// <summary>Current authoritative non-controlling passenger.</summary>
        public ComponentRider Passenger { get; private set; }

        /// <summary>Driver movement captured before personal locomotion is suppressed.</summary>
        public Vector3 DriverMove => m_driverMove;

        /// <summary>Driver sneak movement captured before mounted locomotion is suppressed.</summary>
        public Vector3 DriverSneakMove => m_driverSneakMove;

        /// <summary>Driver jump input captured before mounted locomotion is suppressed.</summary>
        public bool DriverJump => m_driverJump;

        /// <inheritdoc />
        public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
        {
            base.Load(valuesDictionary, idToEntityMap);
            m_body = Entity.FindComponent<ComponentBody>(throwOnError: true);
            m_mount = Entity.FindComponent<ComponentMount>(throwOnError: true);
            m_subsystemUpdate = Project.FindSubsystem<SubsystemUpdate>(throwOnError: true);
            m_inputRedirector = new MountedInputRedirector(this);
            m_seatOffsetMaintainer = new SeatOffsetMaintainer(this);
            m_subsystemUpdate.AddUpdateable(m_inputRedirector);
            m_subsystemUpdate.AddUpdateable(m_seatOffsetMaintainer);
            m_driverOffset = valuesDictionary.GetValue<Vector3>("DriverOffset");
            m_passengerOffset = valuesDictionary.GetValue<Vector3>("PassengerOffset");
            m_playersOnly = valuesDictionary.GetValue("PlayersOnly", false);
            m_syncWithSoloPassenger = valuesDictionary.GetValue("SyncWithSoloPassenger", false);
        }

        /// <inheritdoc />
        public override void Dispose()
        {
            if (m_subsystemUpdate != null)
            {
                if (m_inputRedirector != null)
                {
                    m_subsystemUpdate.RemoveUpdateable(m_inputRedirector);
                }

                if (m_seatOffsetMaintainer != null)
                {
                    m_subsystemUpdate.RemoveUpdateable(m_seatOffsetMaintainer);
                }
            }

            base.Dispose();
        }

        /// <inheritdoc />
        public void Update(float dt)
        {
            List<ComponentRider> riders = GetRiders();
            RefreshKnownOccupants(riders);

            // ComponentBody's x25.01.17 network authority is selected from
            // ChildBodies[0]. Keep the assigned driver first on every peer so the
            // native parent-body BodyUpdate path follows the driver, never the
            // passenger. This only changes list order; both riders remain direct
            // children and retain their native saved parent relationship.
            MoveDriverBodyToFront();
            SuppressLocalPassengerBodyEcho();
            MaintainAssignedSeats();

            if (!IsAuthority())
            {
                return;
            }

            List<ComponentRider> unassigned = new List<ComponentRider>();
            foreach (ComponentRider rider in riders)
            {
                if (rider != Driver && rider != Passenger)
                {
                    unassigned.Add(rider);
                }
            }

            // On world reload there are no transient IDs. The saved native parent
            // offsets distinguish the two roles without persisting player identity.
            if (Driver == null && Passenger == null && riders.Count > 0)
            {
                ComponentRider first = riders[0];
                bool savedPassengerOnly = riders.Count == 1 && !first.m_isAnimating &&
                    DistanceTo(first, m_passengerOffset.Z) < DistanceTo(first, m_driverOffset.Z);
                if (savedPassengerOnly)
                {
                    Passenger = first;
                }
                else
                {
                    Driver = ClosestTo(riders, m_driverOffset.Z);
                    Passenger = FirstExcept(riders, Driver);
                }

                unassigned.Remove(Driver);
                unassigned.Remove(Passenger);
                Assign(Driver, VehicleSeatRole.Driver);
                Assign(Passenger, VehicleSeatRole.Passenger);
            }
            else
            {
                if (Driver == null && unassigned.Count > 0)
                {
                    Driver = unassigned[0];
                    unassigned.RemoveAt(0);
                    Assign(Driver, VehicleSeatRole.Driver);
                }

                if (Passenger == null && unassigned.Count > 0)
                {
                    Passenger = unassigned[0];
                    unassigned.RemoveAt(0);
                    Assign(Passenger, VehicleSeatRole.Passenger);
                }
            }

            foreach (ComponentRider rider in unassigned)
            {
                Reject(rider);
            }

            m_driverId = Driver?.Entity.EntityId ?? 0;
            m_passengerId = Passenger?.Entity.EntityId ?? 0;
            ClearDetachedRejections(riders);
            MaintainAssignedSeats();
        }

        private void RedirectMountedInput()
        {
            m_driverMove = Vector3.Zero;
            m_driverSneakMove = Vector3.Zero;
            m_driverJump = false;
            RedirectRiderInput(Driver, captureDriverMove: true);
            RedirectRiderInput(Passenger, captureDriverMove: false);
        }

        private void RedirectRiderInput(ComponentRider rider, bool captureDriverMove)
        {
            if (rider == null || rider.m_isAnimating ||
                rider.ComponentCreature.ComponentBody.ParentBody != m_body)
            {
                return;
            }

            ComponentPlayer player = rider.Entity.FindComponent<ComponentPlayer>(throwOnError: false);
            if (player == null || player.ComponentInput == null)
            {
                return;
            }

            PlayerInput input = player.ComponentInput.m_playerInput;
            if (captureDriverMove)
            {
                m_driverMove = input.Move;
                m_driverSneakMove = input.SneakMove;
                m_driverJump = input.Jump;
            }

            ComponentLocomotion locomotion = rider.ComponentCreature.ComponentLocomotion;
            locomotion.LookOrder += new Vector2(input.Look.X, 0f);
            input.Look = new Vector2(0f, input.Look.Y);

            // Preserve Aim/Dig/Hit/Interact and inventory/mount controls. Only the
            // rider's personal movement is suppressed; the vehicle consumes DriverMove.
            input.Move = Vector3.Zero;
            input.SneakMove = Vector3.Zero;
            input.VrMove = null;
            input.Jump = false;
            player.ComponentInput.m_playerInput = input;
        }

        /// <summary>Applies one server-issued role on a client replica.</summary>
        public void ApplyNetworkAssignment(ComponentRider rider, VehicleSeatRole seat)
        {
            if (rider == null)
            {
                return;
            }

            if (rider.ComponentCreature.ComponentBody.ParentBody != m_body)
            {
                rider.StartNetMounting(m_mount);
            }

            ApplySeatOffset(rider, seat);
            if (seat == VehicleSeatRole.Driver)
            {
                Driver = rider;
                m_driverId = rider.Entity.EntityId;
                MoveDriverBodyToFront();
            }
            else
            {
                Passenger = rider;
                m_passengerId = rider.Entity.EntityId;
            }
        }

        private static bool IsAuthority()
        {
            return CommonLib.WorkType == WorkType.Local || CommonLib.WorkType == WorkType.Server;
        }

        private List<ComponentRider> GetRiders()
        {
            List<ComponentRider> result = new List<ComponentRider>();
            foreach (ComponentBody child in m_body.ChildBodies)
            {
                ComponentRider rider = child.Entity.FindComponent<ComponentRider>(throwOnError: false);
                if (rider != null && (!m_playersOnly || rider.ComponentCreature is ComponentPlayer))
                {
                    result.Add(rider);
                }
            }

            return result;
        }

        private void RefreshKnownOccupants(List<ComponentRider> riders)
        {
            Driver = FindById(riders, m_driverId);
            Passenger = FindById(riders, m_passengerId);
            if (Driver == null)
            {
                m_driverId = 0;
            }

            if (Passenger == null)
            {
                m_passengerId = 0;
            }
        }

        private void Assign(ComponentRider rider, VehicleSeatRole seat)
        {
            if (rider == null)
            {
                return;
            }

            ApplySeatOffset(rider, seat);
            if (seat == VehicleSeatRole.Driver)
            {
                MoveDriverBodyToFront();
            }
            if (CommonLib.WorkType == WorkType.Server)
            {
                CommonLib.Net.QueuePackage(new TwoSeatAssignmentPackage(Entity, rider, seat));
            }
        }

        private void ApplySeatOffset(ComponentRider rider, VehicleSeatRole seat)
        {
            Vector3 seatOffset = seat == VehicleSeatRole.Driver ? m_driverOffset : m_passengerOffset;
            rider.m_targetPositionOffset = seatOffset + rider.m_riderOffset;
            rider.m_targetRotationOffset = Quaternion.Identity;
            MaintainSeatOffset(rider, seat);
        }

        private void MaintainAssignedSeats()
        {
            MaintainSeatOffset(Driver, VehicleSeatRole.Driver);
            MaintainSeatOffset(Passenger, VehicleSeatRole.Passenger);
        }

        private void MaintainSeatOffset(ComponentRider rider, VehicleSeatRole seat)
        {
            if (rider == null)
            {
                return;
            }

            ComponentBody riderBody = rider.ComponentCreature.ComponentBody;
            bool isMountedToVehicle = riderBody.ParentBody == m_body;
            if (!TwoSeatRules.ShouldMaintainSeatOffset(isMountedToVehicle, rider.m_isAnimating))
            {
                return;
            }

            Vector3 seatOffset = seat == VehicleSeatRole.Driver ? m_driverOffset : m_passengerOffset;
            Vector3 target = seatOffset + rider.m_riderOffset;
            rider.m_targetPositionOffset = target;
            rider.m_targetRotationOffset = Quaternion.Identity;
            riderBody.ParentBodyPositionOffset = target;
            riderBody.ParentBodyRotationOffset = Quaternion.Identity;
        }

        private void MoveDriverBodyToFront()
        {
            ComponentBody driverBody = Driver?.ComponentCreature?.ComponentBody;
            if (driverBody == null || driverBody.ParentBody != m_body)
            {
                return;
            }

            int index = m_body.m_childBodies.IndexOf(driverBody);
            if (index > 0)
            {
                m_body.m_childBodies.RemoveAt(index);
                m_body.m_childBodies.Insert(0, driverBody);
            }
        }

        private void SuppressLocalPassengerBodyEcho()
        {
            if (CommonLib.WorkType != WorkType.Client || (m_syncWithSoloPassenger && Driver == null))
            {
                return;
            }

            ComponentPlayer passengerPlayer = Passenger?.Entity.FindComponent<ComponentPlayer>(throwOnError: false);
            if (passengerPlayer == null || !passengerPlayer.PlayerData.IsMainPlayer)
            {
                return;
            }

            // ComponentPlayer normally sends its ParentBody every 0.1 seconds.
            // On a passenger peer ComponentBody has just interpolated the driver's
            // authoritative stream, so echoing those delayed values back to the
            // server would create a feedback loop. Run after UpdateOrder.Body and
            // clear only the parent body's pending network deltas.
            m_body.SendPosition = null;
            m_body.SendRotation = null;
            m_body.SendVelocity = null;
        }

        private static ComponentRider FindById(List<ComponentRider> riders, ushort id)
        {
            if (id == 0)
            {
                return null;
            }

            foreach (ComponentRider rider in riders)
            {
                if (rider.Entity.EntityId == id)
                {
                    return rider;
                }
            }

            return null;
        }

        private static ComponentRider ClosestTo(List<ComponentRider> riders, float localZ)
        {
            ComponentRider result = riders[0];
            float best = float.MaxValue;
            foreach (ComponentRider rider in riders)
            {
                float distance = DistanceTo(rider, localZ);
                if (distance < best)
                {
                    best = distance;
                    result = rider;
                }
            }

            return result;
        }

        private static float DistanceTo(ComponentRider rider, float localZ)
        {
            return MathUtils.Abs(rider.ComponentCreature.ComponentBody.ParentBodyPositionOffset.Z - localZ);
        }

        private static ComponentRider FirstExcept(List<ComponentRider> riders, ComponentRider excluded)
        {
            foreach (ComponentRider rider in riders)
            {
                if (rider != excluded)
                {
                    return rider;
                }
            }

            return null;
        }

        private void Reject(ComponentRider rider)
        {
            ushort id = rider.Entity.EntityId;
            if (!m_rejectedRiders.Add(id))
            {
                return;
            }

            rider.StartNetDismounting();
            if (CommonLib.WorkType == WorkType.Server)
            {
                CommonLib.Net?.QueuePackage(new ComponentMountPackage(rider));
            }
        }

        private void ClearDetachedRejections(List<ComponentRider> riders)
        {
            m_rejectedRiders.RemoveWhere(id => FindById(riders, id) == null);
        }
    }
}
