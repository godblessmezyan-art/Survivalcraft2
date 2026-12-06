namespace SCIEPort.Features.Tanks
{
    /// <summary>Pure, game-independent T-34 movement limits.</summary>
    public static class TankRules
    {
        /// <summary>Maximum forward ground speed in cells per second.</summary>
        public const float ForwardSpeed = 7f;
        /// <summary>Maximum reverse ground speed in cells per second.</summary>
        public const float ReverseSpeed = 3f;
        /// <summary>Maximum native smooth-rise height.</summary>
        public const float StepHeight = 1.05f;
        /// <summary>Minimum time between main-gun shots.</summary>
        public const float FireCooldown = 1.6f;
        /// <summary>Main-gun projectile speed in cells per second.</summary>
        public const float ShellSpeed = 42f;
        /// <summary>World draw multiplier for the native 0.3 projectile render size.</summary>
        public const float ShellVisualScale = 3.5f;
        /// <summary>
        /// Explosion pressure applied when a registered shell stops. This is the exact
        /// DefaultExplosionPressure of LargeGunpowderKegBlock (ID 107) in the audited
        /// Net_x25.01.17 Content.scpak, so native explosion propagation destroys blocks.
        /// </summary>
        public const float ShellExplosionPressure = 2160f;
        /// <summary>Clearance beyond the tank collision box used for shell spawning.</summary>
        public const float MuzzleClearance = .75f;
        /// <summary>Horizontal velocity impulse applied immediately after a successful shot.</summary>
        public const float RecoilSpeed = 1.25f;
        /// <summary>Maximum horizontal turret traverse speed in radians per second.</summary>
        public const float TurretTraverseSpeed = 1.2f;
        /// <summary>Maximum gun elevation speed in radians per second.</summary>
        public const float GunElevationSpeed = .65f;
        /// <summary>Mechanical gun-depression limit (minus five degrees).</summary>
        public const float MinimumGunPitch = -.08726646f;
        /// <summary>Mechanical gun-elevation limit (plus twenty-five degrees).</summary>
        public const float MaximumGunPitch = .43633232f;
        /// <summary>Height of the gun pivot above the bottom-center body position.</summary>
        public const float GunPivotHeight = 1.566f;
        /// <summary>Forward offset of the TankGun pivot from the TankTurret axis.</summary>
        public const float GunPivotForward = .7425f;
        /// <summary>Distance along the model's gun bone to the front of its muzzle.</summary>
        public const float BarrelLength = 2.133f;
        /// <summary>Inflation used by x25.01.17 SubsystemProjectiles for body hits.</summary>
        public const float ProjectileBodyInflation = .2f;
        /// <summary>Forward or reverse acceleration in cells per second squared.</summary>
        public const float DriveAcceleration = 6.5f;
        /// <summary>Deceleration before changing direction.</summary>
        public const float BrakeAcceleration = 12f;
        /// <summary>Passive deceleration with no throttle.</summary>
        public const float CoastDeceleration = 4.5f;

        /// <summary>Removes small cross-axis drift and retains the full analog range.</summary>
        public static float ReadDriveAxis(float raw)
        {
            const float deadZone = .08f;
            float magnitude = System.Math.Abs(raw);
            if (magnitude <= deadZone) return 0f;
            float scaled = (System.Math.Min(magnitude, 1f) - deadZone) / (1f - deadZone);
            return raw < 0f ? -scaled : scaled;
        }

        /// <summary>Only terrain contact authorizes propulsion; water and other bodies do not.</summary>
        public static bool CanApplyDrive(bool standingOnTerrain, bool standingOnBody, float immersionFactor)
        {
            return standingOnTerrain && !standingOnBody && immersionFactor < 0.25f;
        }

        /// <summary>Returns the acceleration toward the speed requested by the joystick.</summary>
        public static float GetLongitudinalAcceleration(float speed, float throttle)
        {
            float target = RequestedSpeed(throttle);
            if (speed == target) return 0f;
            float rate = DriveAcceleration;
            if (speed * target < 0f) rate = BrakeAcceleration;
            else if (System.Math.Abs(speed) > System.Math.Abs(target)) rate = CoastDeceleration;
            return speed < target ? rate : -rate;
        }

        private static float RequestedSpeed(float throttle)
        {
            return throttle < 0f
                ? System.Math.Max(throttle, -1f) * ReverseSpeed
                : System.Math.Min(throttle, 1f) * ForwardSpeed;
        }

        /// <summary>Approaches the analog target; braking reaches zero before reverse acceleration starts.</summary>
        public static float IntegrateForwardSpeed(float speed, float throttle, float dt)
        {
            float target = RequestedSpeed(throttle);
            if (speed * target < 0f)
            {
                float brakeTime = System.Math.Abs(speed) / BrakeAcceleration;
                if (dt <= brakeTime) return MoveTowards(speed, 0f, BrakeAcceleration * dt);
                speed = 0f;
                dt -= brakeTime;
            }
            float rate = System.Math.Abs(GetLongitudinalAcceleration(speed, throttle));
            return MoveTowards(speed, target, rate * dt);
        }

        /// <summary>Tracked steering reverses while backing and permits slow pivot turns.</summary>
        public static float GetSteeringDirection(float speed)
        {
            return speed < -0.1f ? -1f : 1f;
        }

        /// <summary>Reduces abrupt yaw at maximum speed.</summary>
        public static float GetSteeringScale(float absoluteSpeed)
        {
            if (absoluteSpeed <= 4f) return 1f;
            float t = (absoluteSpeed - 4f) / (ForwardSpeed - 4f);
            if (t > 1f) t = 1f;
            return 1f - 0.4f * t;
        }

        /// <summary>Checks the main-gun trigger, cooldown and immersion gates.</summary>
        public static bool CanFire(float cooldownRemaining, bool triggerPressed, float immersionFactor)
        {
            return cooldownRemaining <= 0f && triggerPressed && immersionFactor < 0.8f;
        }

        /// <summary>Wrap-safe ordering for reliable driver control messages.</summary>
        public static bool IsNewerSequence(ushort candidate, ushort previous)
        {
            ushort delta = (ushort)(candidate - previous);
            return delta != 0 && delta < 32768;
        }

        /// <summary>Checks that both replicated or saved angles can drive model transforms.</summary>
        public static bool AreAnglesFinite(float yaw, float pitch)
        {
            return !float.IsNaN(yaw) && !float.IsInfinity(yaw)
                && !float.IsNaN(pitch) && !float.IsInfinity(pitch);
        }

        /// <summary>Wraps a finite angle to [-PI, PI] for shortest-path turret traversal.</summary>
        public static float NormalizeAngle(float angle)
        {
            const float pi = (float)System.Math.PI;
            const float twoPi = 2f * pi;
            angle %= twoPi;
            if (angle > pi) return angle - twoPi;
            if (angle < -pi) return angle + twoPi;
            return angle;
        }

        /// <summary>Moves a wrapped angle toward a target without snapping or taking the long arc.</summary>
        public static float MoveAngleTowards(float current, float target, float maximumDelta)
        {
            float delta = NormalizeAngle(target - current);
            if (delta > maximumDelta) delta = maximumDelta;
            else if (delta < -maximumDelta) delta = -maximumDelta;
            return NormalizeAngle(current + delta);
        }

        /// <summary>Moves a scalar toward a target by a bounded amount.</summary>
        public static float MoveTowards(float current, float target, float maximumDelta)
        {
            float delta = target - current;
            if (delta > maximumDelta) return current + maximumDelta;
            if (delta < -maximumDelta) return current - maximumDelta;
            return target;
        }

        internal static void InterpolateTurret(ref float yaw, ref float pitch, float targetYaw, float targetPitch, float dt)
        {
            if (dt <= 0f || (yaw == targetYaw && pitch == targetPitch)) return;
            float fraction = 1f - (float)System.Math.Exp(-16f * dt);
            float yawDelta = NormalizeAngle(targetYaw - yaw);
            float pitchDelta = targetPitch - pitch;
            yaw = System.Math.Abs(yawDelta) < .0005f ? targetYaw : NormalizeAngle(yaw + yawDelta * fraction);
            pitch = System.Math.Abs(pitchDelta) < .0005f ? targetPitch : pitch + pitchDelta * fraction;
        }

        /// <summary>Returns the first positive exit distance from an axis-aligned box.</summary>
        public static float GetBoxExitDistance(
            float offsetX, float offsetY, float offsetZ,
            float directionX, float directionY, float directionZ,
            float halfX, float halfY, float halfZ)
        {
            float result = float.MaxValue;
            AccumulateAxisExit(offsetX, directionX, halfX, ref result);
            AccumulateAxisExit(offsetY, directionY, halfY, ref result);
            AccumulateAxisExit(offsetZ, directionZ, halfZ, ref result);
            return result;
        }

        private static void AccumulateAxisExit(float offset, float direction, float halfSize, ref float result)
        {
            float distance;
            if (direction > .0001f) distance = (halfSize - offset) / direction;
            else if (direction < -.0001f) distance = (-halfSize - offset) / direction;
            else return;
            if (distance >= 0f && distance < result) result = distance;
        }

        /// <summary>Starts beyond the model tip and the native body's expanded collision bounds.</summary>
        public static float GetMuzzleDistance(
            float x, float y, float z, float dx, float dy, float dz, float hx, float hy, float hz)
        {
            float exit = GetBoxExitDistance(x, y, z, dx, dy, dz, hx, hy, hz);
            float expandedExit = GetBoxExitDistance(x, y, z, dx, dy, dz,
                hx + ProjectileBodyInflation, hy + ProjectileBodyInflation, hz + ProjectileBodyInflation);
            float distance = BarrelLength;
            if (exit != float.MaxValue) distance = System.Math.Max(distance, exit + MuzzleClearance);
            if (expandedExit != float.MaxValue) distance = System.Math.Max(distance, expandedExit + .01f);
            return distance;
        }

    }
}
