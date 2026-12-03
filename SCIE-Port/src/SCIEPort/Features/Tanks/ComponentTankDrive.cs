using Engine;
using Engine.Graphics;
using Game;
using Game.NetWork;
using GameEntitySystem;
using SCIEPort.Features.Vehicles;
using TemplatesDatabase;

namespace SCIEPort.Features.Tanks
{
    /// <summary>The local driver controls the tracks; ComponentBody owns collision and network motion.</summary>
    public sealed class ComponentTankDrive : Component, IUpdateable
    {
        private const float TurnRate = 1.1f;
        private const float LateralGrip = 7f;
        private const float DiagnosticPeriod = 5f;

        private ComponentBody m_body;
        private ComponentMount m_mount;
        private ComponentModel m_model;
        private SubsystemAudio m_audio;
        private SubsystemTankShellBlockBehavior m_shellBehavior;
        private readonly object m_shellSource = new object();
        private ModelBone m_turretBone;
        private ModelBone m_gunBone;
        private float m_turretYaw;
        private float m_gunPitch;
        private float m_diagnosticTime;
        private float m_fireCooldown;
        private float m_networkStateTime;
        private float m_sentYaw;
        private float m_sentPitch;
        private TankFireHud m_fireHud;
        private ushort m_localSequence;
        private ushort m_remoteSequence;
        private ushort m_remoteRiderId;
        private bool m_hasRemoteSequence;

        /// <summary>Saved independent turret yaw used by the main-gun aiming controller.</summary>
        public float TurretYaw => m_turretYaw;
        /// <summary>Saved independent gun pitch used by the main-gun aiming controller.</summary>
        public float GunPitch => m_gunPitch;

        /// <summary>Recovery must not abandon active shells or a firing cooldown.</summary>
        public bool CanRecover => m_fireCooldown <= 0f && !m_shellBehavior.HasActiveShell(m_shellSource);

        /// <summary>Updates persisted turret state without affecting hull steering.</summary>
        public void SetTurretAngles(float yaw, float pitch)
        {
            if (!TankRules.AreAnglesFinite(yaw, pitch)) return;
            m_turretYaw = TankRules.NormalizeAngle(yaw);
            m_gunPitch = MathUtils.Clamp(pitch, TankRules.MinimumGunPitch, TankRules.MaximumGunPitch);
        }

        /// <summary>Applies replicated visual articulation on a non-authoritative peer.</summary>
        public void ApplyNetworkTurretState(float yaw, float pitch)
        {
            SetTurretAngles(yaw, pitch);
            ApplyArticulation();
        }

        /// <summary>Validates and applies one remote-driver request on the server.</summary>
        public bool AcceptRemoteControl(
            ComponentPlayer player,
            ushort sequence,
            float yaw,
            float pitch,
            bool fire)
        {
            if (CommonLib.WorkType != WorkType.Server || player == null ||
                player.ComponentRider == null || m_mount.Rider != player.ComponentRider ||
                player.ComponentRider.m_isAnimating || player.ComponentHealth.Health <= 0f ||
                player.ComponentBody.ParentBody != m_body || !TankRules.AreAnglesFinite(yaw, pitch))
            {
                return false;
            }

            ushort riderId = player.Entity.EntityId;
            if (m_remoteRiderId != riderId)
            {
                m_remoteRiderId = riderId;
                m_hasRemoteSequence = false;
            }

            if (m_hasRemoteSequence && !TankRules.IsNewerSequence(sequence, m_remoteSequence))
            {
                return false;
            }

            m_hasRemoteSequence = true;
            m_remoteSequence = sequence;
            SetTurretAngles(yaw, pitch);
            ApplyArticulation();
            if (fire && TankRules.CanFire(m_fireCooldown, true, m_body.ImmersionFactor))
            {
                FireMainGun(player, CalculateGunDirection());
            }

            return true;
        }
        /// <inheritdoc />
        public UpdateOrder UpdateOrder => (UpdateOrder)(-5); // After ComponentInput (-10), before ComponentPlayer (0).

        /// <inheritdoc />
        public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
        {
            base.Load(valuesDictionary, idToEntityMap);
            m_body = Entity.FindComponent<ComponentBody>(true);
            m_mount = Entity.FindComponent<ComponentMount>(true);
            m_model = Entity.FindComponent<ComponentModel>(true);
            m_audio = Project.FindSubsystem<SubsystemAudio>(true);
            m_shellBehavior = Project.FindSubsystem<SubsystemTankShellBlockBehavior>(true);
            SetTurretAngles(valuesDictionary.GetValue("TurretYaw", 0f), valuesDictionary.GetValue("GunPitch", 0f));
            m_body.IsGravityEnabled = true;
            m_body.IsGroundDragEnabled = true;
            m_body.IsSmoothRiseEnabled = true;
            m_body.MaxSmoothRiseHeight = TankRules.StepHeight;
            m_model.TextureOverride = TankBlock.Texture;
            // Keep the atlas colors readable under the world's lighting.
            m_model.DiffuseColor = new Vector3(.85f, .9f, .8f);
            m_model.EmissionColor = new Vector4(.04f, .04f, .03f, 0f);
        }

        /// <inheritdoc />
        public override void Save(ValuesDictionary valuesDictionary, EntityToIdMap entityToIdMap)
        {
            base.Save(valuesDictionary, entityToIdMap);
            if (m_turretYaw != 0f) valuesDictionary.SetValue("TurretYaw", m_turretYaw);
            if (m_gunPitch != 0f) valuesDictionary.SetValue("GunPitch", m_gunPitch);
        }

        /// <inheritdoc />
        public override void Dispose()
        {
            ReleaseFireHud();
            base.Dispose();
        }

        private void ReleaseFireHud()
        {
            m_fireHud?.Dispose();
            m_fireHud = null;
        }

        /// <inheritdoc />
        public void Update(float dt)
        {
            float t = MathUtils.Clamp(dt, 0f, .1f);
            m_fireCooldown = MathUtils.Max(0f, m_fireCooldown - MathUtils.Max(dt, 0f));
            ComponentRider rider = m_mount.Rider;
            ComponentPlayer player = rider?.Entity.FindComponent<ComponentPlayer>(false);
            if (player == null || player.ComponentRider != rider || !player.PlayerData.IsMainPlayer)
            {
                // Remote occupied bodies are fed by SCNET's native parent-body
                // interpolation. Do not add a second local ground-drag pass.
                m_body.IsGroundDragEnabled = rider == null;
                ReleaseFireHud();
                ApplyArticulation();
                return;
            }

            // A tank that existed before activation must still be locked: without an
            // authorized session the local driver gets the throttled password prompt and
            // neither drive integration nor the main-gun fire path below runs.
            ComponentGui gui = player.ComponentGui;
            if (rider.m_isAnimating || player.ComponentBody.ParentBody != m_body ||
                !player.PlayerData.IsReadyForPlaying || player.ComponentHealth.Health <= 0f ||
                player.ComponentSleep.SleepFactor > 0f || !player.ComponentInput.AllowHandleInput ||
                player.GameWidget?.ActiveCamera?.IsEntityControlEnabled != true ||
                gui?.ControlsContainerWidget?.IsVisibleGlobal != true || gui.ModalPanelWidget != null ||
                gui.m_moreContentsWidget?.IsVisible == true || DialogsManager.HasDialogs(player.GuiWidget) ||
                !VehicleActivationService.EnsureActivated())
            {
                m_body.IsGroundDragEnabled = true;
                ReleaseFireHud();
                ApplyArticulation();
                return;
            }

            // ComponentBody otherwise applies native ground drag after this controller,
            // producing the same double-drag failure previously found on the ATV.
            m_body.IsGroundDragEnabled = false;
            bool terrainGrounded = m_body.StandingOnValue.HasValue;
            bool bodyGrounded = m_body.StandingOnBody != null;
            PlayerInput input = player.ComponentInput.PlayerInput;
            Camera camera = player.GameWidget.ActiveCamera;
            bool orbit = camera is OrbitCamera;
            // ComponentInput keeps CameraMove, then clears Move for the orbit camera.
            Vector3 move = orbit ? input.CameraMove : input.Move;
            float throttle = TankRules.ReadDriveAxis(move.Z);
            float steering = TankRules.ReadDriveAxis(move.X);
            float orbitPitchInput = SettingsManager.FlipVerticalAxis ? -input.CameraLook.Y : input.CameraLook.Y;
            bool fireRequested = input.Hit.HasValue;
            if (player.ComponentInput.IsControlledByTouch)
            {
                if (m_fireHud?.Gui != gui)
                {
                    ReleaseFireHud();
                    m_fireHud = new TankFireHud(gui);
                }
                fireRequested = m_fireHud.ReadFireRequest(m_fireCooldown, fireRequested);
            }
            else ReleaseFireHud();

            // A tank is neither a native steed nor a boat. ComponentPlayer otherwise routes
            // these same commands to personal locomotion and to the currently held item.
            player.ComponentLocomotion.LookOrder += new Vector2(input.Look.X, 0f);
            input.Look.X = 0f;
            input.Move = Vector3.Zero;
            input.SneakMove = Vector3.Zero;
            input.VrMove = null;
            input.Jump = false;
            input.ToggleCreativeFly = false;
            input.Hit = input.Dig = input.Aim = input.Interact = null;
            if (orbit)
            {
                // Leave horizontal orbit on the look control. The movement thumb drives
                // the hull, and vertical looking controls the gun without changing zoom.
                input.CameraSneakMove = Vector3.Zero;
                input.CameraLook.Y = 0f;
            }
            player.ComponentInput.m_playerInput = input;

            UpdateDrive(t, rider, steering, throttle, terrainGrounded, bodyGrounded);
            Vector3 aim = camera.ViewDirection;
            if (camera is TppCamera)
            {
                // TppCamera looks from above and behind at the rider's waist.
                aim = Matrix.CreateFromQuaternion(player.ComponentCreatureModel.EyeRotation).Forward;
            }
            else if (orbit)
            {
                Vector3 up = m_body.Matrix.Up;
                Vector3 horizontalAim = aim - up * Vector3.Dot(aim, up);
                if (horizontalAim.LengthSquared() < .0001f) horizontalAim = m_body.Matrix.Forward;
                float pitch = MathUtils.Clamp(m_gunPitch + orbitPitchInput * player.ComponentLocomotion.LookSpeed * t,
                    TankRules.MinimumGunPitch, TankRules.MaximumGunPitch);
                aim = Vector3.Normalize(horizontalAim) * MathUtils.Cos(pitch) + up * MathUtils.Sin(pitch);
            }
            AimTurret(aim, t);
            ApplyArticulation();
            Vector3 gunDirection = CalculateGunDirection();
            player.ComponentAimingSights?.ShowAimingSights(CalculateGunPivot(), gunDirection);
            // Fire after the drive integration so the shot-frame recoil cannot be
            // overwritten by the normal throttle/traction pass later in this update.
            bool wantsFire = TankRules.CanFire(m_fireCooldown, fireRequested, m_body.ImmersionFactor);
            if (wantsFire && CommonLib.WorkType == WorkType.Client)
            {
                // Clients never create explosive projectiles. Apply immediate local
                // recoil, then ask the server to validate and create the actual shell.
                m_fireCooldown = TankRules.FireCooldown;
                ApplyRecoil(gunDirection);
            }
            else if (wantsFire)
            {
                FireMainGun(player, gunDirection);
            }

            if (CommonLib.WorkType != WorkType.Local)
            {
                m_networkStateTime += MathUtils.Max(dt, 0f);
                bool moved = MathUtils.Abs(m_sentYaw - m_turretYaw) > .001f ||
                    MathUtils.Abs(m_sentPitch - m_gunPitch) > .001f;
                if (wantsFire || (moved && m_networkStateTime >= .1f) || m_networkStateTime >= 1f)
                {
                    QueueTankControl(rider, fire: wantsFire && CommonLib.WorkType == WorkType.Client);
                    m_networkStateTime = 0f;
                    m_sentYaw = m_turretYaw;
                    m_sentPitch = m_gunPitch;
                }
            }
        }

        private void UpdateDrive(
            float dt,
            ComponentRider rider,
            float steering,
            float throttle,
            bool terrainGrounded,
            bool bodyGrounded)
        {
            if (!TankRules.CanApplyDrive(terrainGrounded, bodyGrounded, m_body.ImmersionFactor))
            {
                // Preserve horizontal momentum while airborne. Gravity, collision and
                // native air/water drag remain owned by ComponentBody.
                if (m_body.ImmersionFactor >= .8f) rider.StartDismounting();
                WriteDiagnostics(dt, throttle, terrainGrounded, bodyGrounded, "drive-blocked");
                return;
            }

            Vector3 forward = m_body.Matrix.Forward;
            forward.Y = 0f;
            if (forward.LengthSquared() < .0001f) return;
            forward = Vector3.Normalize(forward);
            Vector3 velocity = m_body.Velocity;
            Vector3 horizontal = new Vector3(velocity.X, 0f, velocity.Z);
            float speed = Vector3.Dot(horizontal, forward);
            Vector3 lateral = horizontal - forward * speed;
            speed = TankRules.IntegrateForwardSpeed(speed, throttle, dt);
            lateral = Vector3.Lerp(lateral, Vector3.Zero, MathUtils.Saturate(LateralGrip * dt));
            if (steering != 0f)
            {
                float direction = TankRules.GetSteeringDirection(speed);
                float scale = TankRules.GetSteeringScale(MathUtils.Abs(speed));
                Quaternion turn = Quaternion.CreateFromAxisAngle(Vector3.UnitY, -steering * direction * TurnRate * scale * dt);
                m_body.Rotation *= turn;
                forward = Vector3.Transform(forward, turn);
            }
            horizontal = forward * speed + lateral;
            m_body.Velocity = new Vector3(horizontal.X, velocity.Y, horizontal.Z);
            WriteDiagnostics(dt, throttle, terrainGrounded, bodyGrounded, "terrain-drive");
        }

        private void QueueTankControl(ComponentRider rider, bool fire)
        {
            m_localSequence++;
            bool request = CommonLib.WorkType == WorkType.Client;
            CommonLib.Net.QueuePackage(new TankControlPackage(this, rider, m_localSequence, fire, request));
        }

        private void AimTurret(Vector3 direction, float dt)
        {
            if (direction.LengthSquared() <= .0001f) return;
            Matrix hull = m_body.Matrix;
            float forward = Vector3.Dot(direction, hull.Forward);
            float right = Vector3.Dot(direction, hull.Right);
            float horizontal = new Vector2(right, forward).Length();
            if (horizontal > .0001f)
            {
                float targetYaw = MathUtils.Atan2(-right, forward);
                m_turretYaw = TankRules.MoveAngleTowards(
                    m_turretYaw,
                    targetYaw,
                    TankRules.TurretTraverseSpeed * dt);
            }
            float targetPitch = MathUtils.Clamp(
                MathUtils.Atan2(Vector3.Dot(direction, hull.Up), horizontal),
                TankRules.MinimumGunPitch,
                TankRules.MaximumGunPitch);
            m_gunPitch = TankRules.MoveTowards(
                m_gunPitch,
                targetPitch,
                TankRules.GunElevationSpeed * dt);
        }

        private void ApplyArticulation()
        {
            if (m_model.Model == null) return;
            if (m_turretBone == null) m_turretBone = m_model.Model.FindBone("TankTurret", false);
            if (m_gunBone == null) m_gunBone = m_model.Model.FindBone("TankGun", false);
            if (m_turretBone != null) m_model.SetBoneTransform(m_turretBone.Index, Matrix.CreateRotationY(m_turretYaw));
            if (m_gunBone != null) m_model.SetBoneTransform(m_gunBone.Index, Matrix.CreateRotationX(m_gunPitch));
        }

        private Vector3 TurretForward()
        {
            Matrix hull = m_body.Matrix;
            return hull.Forward * MathUtils.Cos(m_turretYaw)
                - hull.Right * MathUtils.Sin(m_turretYaw);
        }

        private Vector3 CalculateGunDirection()
        {
            return Vector3.Normalize(TurretForward() * MathUtils.Cos(m_gunPitch)
                + m_body.Matrix.Up * MathUtils.Sin(m_gunPitch));
        }

        private Vector3 CalculateGunPivot()
        {
            return m_body.Position + m_body.Matrix.Up * TankRules.GunPivotHeight
                + TurretForward() * TankRules.GunPivotForward;
        }

        private Vector3 CalculateSafeMuzzlePosition(Vector3 pivot, Vector3 direction)
        {
            BoundingBox box = m_body.BoundingBox;
            Vector3 offset = pivot - box.Center();
            Vector3 halfSize = (box.Max - box.Min) * .5f;
            float distance = TankRules.GetMuzzleDistance(
                offset.X, offset.Y, offset.Z,
                direction.X, direction.Y, direction.Z,
                halfSize.X, halfSize.Y, halfSize.Z);
            return pivot + direction * distance;
        }

        private void FireMainGun(ComponentPlayer player, Vector3 requestedDirection)
        {
            if (requestedDirection.LengthSquared() <= .0001f) return;
            Vector3 direction = Vector3.Normalize(requestedDirection);
            Vector3 pivot = CalculateGunPivot();
            Vector3 muzzle = CalculateSafeMuzzlePosition(pivot, direction);
            if (!m_shellBehavior.TryFire(m_shellSource, player, m_body, pivot, muzzle, direction)) return;
            m_fireCooldown = TankRules.FireCooldown;
            m_audio.PlaySound("Audio/MusketFire", 1f, 0f, muzzle, 64f, true);
            ApplyRecoil(direction);
        }

        private void ApplyRecoil(Vector3 direction)
        {
            Vector3 recoil = new Vector3(direction.X, 0f, direction.Z);
            if (recoil.LengthSquared() > .0001f)
                m_body.Velocity -= Vector3.Normalize(recoil) * TankRules.RecoilSpeed;
        }

        private void WriteDiagnostics(float dt, float throttle, bool terrainGrounded, bool bodyGrounded, string state)
        {
            m_diagnosticTime += dt;
            if (m_diagnosticTime < DiagnosticPeriod) return;
            m_diagnosticTime = 0f;
            Vector3 velocity = m_body.Velocity;
            Log.Information(string.Format(
                System.Globalization.CultureInfo.InvariantCulture,
                "SCIE-Port Tank: state={0}, speed={1:0.00}, throttle={2:0.00}, terrainGrounded={3}, bodyGrounded={4}, immersion={5:0.00}, nativeGroundDrag={6}, turretYaw={7:0.00}, gunPitch={8:0.00}",
                state,
                new Vector2(velocity.X, velocity.Z).Length(),
                throttle,
                terrainGrounded,
                bodyGrounded,
                m_body.ImmersionFactor,
                m_body.IsGroundDragEnabled,
                m_turretYaw,
                m_gunPitch));
        }
    }
}
