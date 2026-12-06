using System;
using SCIEPort.Features.Artifacts;
using SCIEPort.Features.Tanks;

internal static class Program
{
    private static void Main()
    {
        CheckAnalogDrive();
        CheckFireButtonLayout();
        CheckTurretReplication();
        AssertNear(TankRules.GetLongitudinalAcceleration(0f, 1f), TankRules.DriveAcceleration, "forward acceleration");
        AssertNear(TankRules.GetLongitudinalAcceleration(0f, -1f), -TankRules.DriveAcceleration, "reverse acceleration");
        AssertNear(TankRules.GetLongitudinalAcceleration(5f, 0f), -TankRules.CoastDeceleration, "forward coasting");
        AssertNear(TankRules.GetLongitudinalAcceleration(-2f, 0f), TankRules.CoastDeceleration, "reverse coasting");
        AssertNear(TankRules.GetLongitudinalAcceleration(1f, -1f), -TankRules.BrakeAcceleration, "opposite input braking");
        AssertNear(TankRules.GetLongitudinalAcceleration(TankRules.ForwardSpeed, 1f), 0f, "forward speed cap");
        AssertNear(TankRules.GetLongitudinalAcceleration(-TankRules.ReverseSpeed, -1f), 0f, "reverse speed cap");
        AssertNear(TankRules.IntegrateForwardSpeed(.1f, 0f, 1f), 0f, "coast cannot cross zero");
        AssertNear(TankRules.IntegrateForwardSpeed(6.9f, 1f, 1f), TankRules.ForwardSpeed, "integrated forward cap");
        AssertNear(TankRules.IntegrateForwardSpeed(-2.9f, -1f, 1f), -TankRules.ReverseSpeed, "integrated reverse cap");
        AssertNear(TankRules.GetSteeringDirection(-1f), -1f, "reverse steering");
        AssertNear(TankRules.GetSteeringDirection(0f), 1f, "pivot steering");
        AssertNear(TankRules.GetSteeringScale(TankRules.ForwardSpeed), .6f, "high-speed steering scale");
        Assert(TankRules.CanApplyDrive(true, false, 0f), "terrain contact permits drive");
        Assert(!TankRules.CanApplyDrive(false, false, 0f), "airborne propulsion blocked");
        Assert(!TankRules.CanApplyDrive(true, true, 0f), "body-supported propulsion blocked");
        Assert(!TankRules.CanApplyDrive(true, false, .25f), "water propulsion blocked");
        AssertNear(TankRules.StepHeight, 1.05f, "one-cell smooth rise clearance");
        Assert(TankRules.CanFire(0f, true, 0f), "ready cannon can fire");
        Assert(!TankRules.CanFire(.1f, true, 0f), "cannon cooldown enforced");
        Assert(!TankRules.CanFire(0f, false, 0f), "cannon requires a trigger press");
        Assert(!TankRules.CanFire(0f, true, .8f), "submerged cannon blocked");
        Assert(TankRules.IsNewerSequence(1, 0), "first later control sequence accepted");
        Assert(!TankRules.IsNewerSequence(10, 10), "duplicate control sequence rejected");
        Assert(!TankRules.IsNewerSequence(9, 10), "stale control sequence rejected");
        Assert(TankRules.IsNewerSequence(0, ushort.MaxValue), "wrapped control sequence accepted");
        Assert(!TankRules.AreAnglesFinite(float.PositiveInfinity, 0f), "nonfinite network yaw rejected");
        Assert(!TankRules.AreAnglesFinite(0f, float.NaN), "nonfinite saved pitch rejected");
        float wrapped = TankRules.NormalizeAngle(float.MaxValue);
        Assert(Math.Abs(wrapped) <= Math.PI, "large finite yaw wraps in bounded time");
        Assert(TankRules.ShellSpeed > TankRules.ForwardSpeed, "shell faster than tank");
        AssertNear(TankRules.ShellVisualScale, 3.5f, "large tank-shell visual scale");
        AssertNear(TankRules.ShellExplosionPressure, 2160f, "shell matches audited large gunpowder keg pressure");
        AssertNear(TankRules.RecoilSpeed, 1.25f, "shot-frame recoil is explicitly configured");
        AssertNear(TankRules.MinimumGunPitch, -(float)Math.PI / 36f, "gun depression is limited to five degrees");
        AssertNear(TankRules.MaximumGunPitch, 5f * (float)Math.PI / 36f, "gun elevation is limited to twenty-five degrees");
        AssertNear(TankRules.MoveAngleTowards(0f, 1f, .25f), .25f, "turret traverse rate limited");
        AssertNear(TankRules.MoveAngleTowards(3.1f, -3.1f, .05f), -3.133185f, "turret takes wrapped shortest path");
        AssertNear(TankRules.MoveTowards(0f, 1f, .2f), .2f, "gun elevation rate limited");
        AssertNear(TankRules.MoveTowards(.3f, .1f, .5f), .1f, "gun elevation settles without overshoot");
        Assert(TankRules.MuzzleClearance >= .5f, "muzzle clears inflated body raycast");
        AssertNear(TankRules.GetBoxExitDistance(0f, 0f, 0f, 0f, 0f, -1f, 1.8f, 1.05f, 2.95f), 2.95f, "forward muzzle exits vehicle box");
        AssertNear(TankRules.GetBoxExitDistance(0f, .516f, 0f, 1f, 0f, 0f, 1.8f, 1.05f, 2.95f), 1.8f, "side muzzle exits vehicle box");
        CheckMuzzleClearance();
        Console.WriteLine("Tank drive, fire-control and touch layout tests passed.");
    }

    private static void CheckAnalogDrive()
    {
        AssertNear(TankRules.ReadDriveAxis(.08f), 0f, "positive edge of stick dead zone");
        AssertNear(TankRules.ReadDriveAxis(-.06f), 0f, "negative stick drift");
        AssertNear(TankRules.ReadDriveAxis(.54f), .5f, "half-speed stick travel");
        AssertNear(TankRules.ReadDriveAxis(-1.2f), -1f, "reverse stick saturates");
        AssertNear(TankRules.IntegrateForwardSpeed(0, .5f, 3f), 3.5f, "held half throttle settles to half speed");
        AssertNear(TankRules.IntegrateForwardSpeed(7f, .5f, 3f), 3.5f, "easing off the stick permits precision driving");
        AssertNear(TankRules.IntegrateForwardSpeed(0, -.5f, 3f), -1.5f, "reverse has its own half speed");
        AssertNear(TankRules.IntegrateForwardSpeed(.02f, 0f, .1f), 0f, "near-zero residual speed actually stops");
        AssertNear(TankRules.IntegrateForwardSpeed(.6f, -1f, .1f), -.325f, "reverse accelerates only after braking to zero");
        foreach (int hz in new[] { 10, 30, 60, 120 })
        {
            float speed = 3f;
            for (int frame = 0; frame < hz; frame++)
                speed = TankRules.IntegrateForwardSpeed(speed, -.5f, 1f / hz);
            AssertNear(speed, -1.5f, "brake and reverse at " + hz + " Hz");
        }
    }

    private static void CheckFireButtonLayout()
    {
        foreach (int width in new[] { 640, 960, 1280 })
        foreach (bool left in new[] { true, false })
        foreach (bool hiddenPad in new[] { true, false })
        {
            float height = width == 640 ? 360f : 540f;
            var lookPad = new ArtifactSkillLayout.Rect { X = left ? 0 : width-140, Y = height-176, W = 140, H = 140 };
            var look = ArtifactSkillLayout.VehicleLookAnchor(width, height, hiddenPad ? default : lookPad, left);
            var move = new ArtifactSkillLayout.Rect { X = left ? width-140 : 0, Y = height-176, W = 140, H = 140 };
            var bar = new ArtifactSkillLayout.Rect { X = width/2-136, Y = height-48, W = 272, H = 48 };
            Assert(ArtifactSkillLayout.Place(width,height,look,new[] { move,bar },new[] { 76f },left,out var button),
                "fire control fits phone with visible or hidden look pad");
            Assert(!button[0].Overlaps(move) && !button[0].Overlaps(bar) && !button[0].Overlaps(look),
                "fire control clears joystick, inventory and look area");
            Assert(left ? button[0].X < width/2 : button[0].X > width/2, "fire control mirrors with look thumb");
        }
        var covered = new ArtifactSkillLayout.Rect { X = 0, Y = 0, W = 640, H = 360 };
        var anchor = ArtifactSkillLayout.VehicleLookAnchor(640,360,default,false);
        Assert(!ArtifactSkillLayout.Place(640,360,anchor,new[] { covered },new[] { 76f },false,out _),
            "a full HUD leaves the native controls uncovered");
    }

    private static void CheckTurretReplication()
    {
        const float dt = 1f / 60f;
        float yaw = 3.1f;
        float pitch = 0f;
        TankRules.InterpolateTurret(ref yaw, ref pitch, -3.1f, .3f, 0f);
        AssertNear(yaw, 3.1f, "paused articulation does not advance");
        float previousError = TankRules.NormalizeAngle(-3.1f - yaw);
        for (int frame = 0; frame < 60; frame++)
        {
            TankRules.InterpolateTurret(ref yaw, ref pitch, -3.1f, .3f, dt);
            float error = TankRules.NormalizeAngle(-3.1f - yaw);
            Assert(error >= 0f && error <= previousError, "replicated yaw takes the short path without overshoot");
            previousError = error;
        }
        AssertNear(yaw, -3.1f, "replicated yaw settles on target");
        AssertNear(pitch, .3f, "replicated pitch settles on target");

        yaw = pitch = 0f;
        float coarseYaw = 0f;
        float coarsePitch = 0f;
        TankRules.InterpolateTurret(ref coarseYaw, ref coarsePitch, 1f, .4f, .1f);
        for (int frame = 0; frame < 6; frame++)
            TankRules.InterpolateTurret(ref yaw, ref pitch, 1f, .4f, dt);
        AssertNear(yaw, coarseYaw, "yaw smoothing is independent of update frequency");
        AssertNear(pitch, coarsePitch, "pitch smoothing is independent of update frequency");
    }

    private static void CheckMuzzleClearance()
    {
        foreach (float pitch in new[] { TankRules.MinimumGunPitch, 0f, TankRules.MaximumGunPitch })
        {
            for (int degrees = 0; degrees < 360; degrees += 5)
            {
                double yaw = degrees * Math.PI / 180.0;
                float right = (float)Math.Sin(yaw);
                float forward = -(float)Math.Cos(yaw);
                float pivotX = right * TankRules.GunPivotForward;
                float pivotY = TankRules.GunPivotHeight - 1.05f;
                float pivotZ = forward * TankRules.GunPivotForward;
                float dx = right * (float)Math.Cos(pitch);
                float dy = (float)Math.Sin(pitch);
                float dz = forward * (float)Math.Cos(pitch);
                float distance = TankRules.GetMuzzleDistance(pivotX, pivotY, pivotZ, dx, dy, dz, 1.8f, 1.05f, 2.95f);
                Assert(distance >= TankRules.BarrelLength, "shell clears articulated model tip");
                Assert(Math.Abs(pivotX + dx * distance) > 1.8f + TankRules.ProjectileBodyInflation ||
                    Math.Abs(pivotY + dy * distance) > 1.05f + TankRules.ProjectileBodyInflation ||
                    Math.Abs(pivotZ + dz * distance) > 2.95f + TankRules.ProjectileBodyInflation,
                    "shell clears the native expanded body at yaw " + degrees + " and pitch " + pitch);
            }
        }
    }

    private static void Assert(bool condition, string name)
    {
        if (!condition) throw new InvalidOperationException(name);
    }

    private static void AssertNear(float actual, float expected, string name)
    {
        if (Math.Abs(actual - expected) > .0001f) throw new InvalidOperationException(name + ": expected " + expected + ", got " + actual);
    }
}
