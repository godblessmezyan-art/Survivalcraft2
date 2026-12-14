using System;
using Engine;
using Game;

namespace SCIEPort.Features.Home
{
    // Keys are positions on the visible keyboard (1..25), zero is a lifted hand.
    internal readonly struct PianoGesture
    {
        internal readonly byte Left, Right;
        internal readonly bool Playing;
        internal PianoGesture(byte left, byte right, bool playing)
        { Left = left; Right = right; Playing = playing; }

        internal static PianoGesture Read(bool[] held, int start, int span, bool playing)
        {
            byte left = 0, right = 0;
            for (int i = 0; i <= span; i++)
            {
                if (!held[start + i]) continue;
                byte key = (byte)(1 + i * 24 / span);
                if (key <= 12 && left == 0) left = key;
                if (key > 12) right = key;
            }
            return new PianoGesture(left, right, playing);
        }

        internal bool Same(PianoGesture other)
            => Left == other.Left && Right == other.Right && Playing == other.Playing;
        internal bool Idle => Left == 0 && Right == 0 && !Playing;
    }

    // One instance per occupied piano. Game time drives motion even if nobody renders this actor.
    internal sealed class PianoPerformance
    {
        private PianoGesture current, sent;
        private double nextSend, heartbeat, validUntil, liftLeft, liftRight;
        private ushort received, sequence;
        private bool hasReceived;
        private float age, phase, leftX = -.18f, rightX = .18f, leftDown, rightDown;

        internal void Input(PianoGesture gesture, double now)
        {
            // Let short taps survive frame boundaries and network coalescing.
            if (gesture.Left != 0 && gesture.Left != current.Left) liftLeft = now + .11;
            if (gesture.Right != 0 && gesture.Right != current.Right) liftRight = now + .11;
            current = new PianoGesture(gesture.Left == 0 && now < liftLeft ? current.Left : gesture.Left,
                gesture.Right == 0 && now < liftRight ? current.Right : gesture.Right, gesture.Playing);
            validUntil = now + 1.25;
        }

        internal bool Receive(HomeSeatingPackage packet, double now)
        {
            if (!packet.ValidGesture()) return false;
            ushort incoming = (ushort)packet.Exit.Z;
            if (hasReceived && unchecked((short)(incoming - received)) <= 0) return false;
            hasReceived = true;
            received = incoming;
            current = new PianoGesture((byte)packet.Exit.X, (byte)packet.Exit.Y, packet.Active);
            validUntil = now + 1.25;
            return true;
        }

        internal HomeSeatingPackage Outgoing(double now, bool server, ushort actor, Point3 root, int value, uint revision)
        {
            if (now < nextSend || (current.Same(sent) && (current.Idle || now < heartbeat))) return null;
            sent = current;
            nextSend = now + .075;
            heartbeat = now + .40;
            sequence = unchecked((ushort)(sequence + 1));
            return new HomeSeatingPackage
            {
                Kind = server ? HomeSeatingPackage.PoseState : HomeSeatingPackage.PoseIntent,
                Actor = actor, Root = root, Expected = value, Revision = revision, Active = current.Playing,
                Exit = new Vector3(current.Left, current.Right, sequence)
            };
        }

        internal void Step(float dt, double now)
        {
            if (now >= validUntil) current = default;
            age = Math.Min(1f, age + dt);
            phase = current.Playing ? (phase + dt * 9f) % (MathUtils.PI * 4) : 0;
            MoveHand(ref leftX, ref leftDown, current.Left, -1, dt);
            MoveHand(ref rightX, ref rightDown, current.Right, 1, dt);
        }

        private void MoveHand(ref float x, ref float down, int key, int side, float dt)
        {
            float target = side * .18f, depth = 0;
            if (key != 0)
            {
                target = side * (.07f + Math.Abs(key - 13) * .0205f);
                depth = 1f;
            }
            else if (current.Playing)
            {
                // Imported audio carries no note data. Alternate hands, with manual touches taking priority.
                target += .088f * MathUtils.Sin(.5f * phase + side);
                depth = .5f + side * .5f * MathUtils.Sin(phase);
            }
            x += (target - x) * Math.Min(1, dt * 16);
            down += (depth - down) * Math.Min(1, dt * (depth > down ? 25 : 13));
        }

        // Native human meshes use local -Z along each rigid arm and a scaled Z-up body.
        internal static float HipDrop(ComponentHumanModel human)
            => human.m_leg1Bone.Transform.Translation.Z * human.m_bodyBone.Transform.Forward.Length() - .061f;

        internal void Pose(ComponentHumanModel human, Vector3 seat, float yaw)
        {
            float scale = human.m_bodyBone.Transform.Forward.Length();
            float drop = HipDrop(human);
            float ready = MathUtils.Saturate(age * 4);
            float glance = (leftX + rightX) * .65f;
            human.SetBoneTransform(human.m_bodyBone.Index, Matrix.CreateRotationY(yaw) *
                Matrix.CreateTranslation(seat - Vector3.UnitY * drop));
            human.SetBoneTransform(human.m_headBone.Index, Matrix.CreateRotationX(-.32f - .05f * (leftDown + rightDown)) *
                Matrix.CreateRotationZ(-glance));
            // Foreshorten the rigid legs to leave the feet between the bench and the pedal board.
            Matrix legs = Matrix.CreateScale(1, 1, .61f / (drop + .061f));
            human.SetBoneTransform(human.m_leg1Bone.Index, legs * Matrix.CreateRotationY(.08f) * Matrix.CreateRotationX(.99f));
            human.SetBoneTransform(human.m_leg2Bone.Index, legs * Matrix.CreateRotationY(-.08f) * Matrix.CreateRotationX(.975f));
            human.SetBoneTransform(human.m_hand1Bone.Index, Arm(scale, drop, ready, -1, leftX, leftDown));
            human.SetBoneTransform(human.m_hand2Bone.Index, Arm(scale, drop, ready, 1, rightX, rightDown));
        }

        private static Matrix Arm(float scale, float drop, float ready, int side, float x, float down)
        {
            // Aim the bottom edge of the hand at the ivory, allowing for shoulder and palm width.
            float across = x - side * .236f;
            float forward = .412f;
            float vertical = PianoBlock.CushionTop + .012f + 51.5f * scale - drop - (.706f - .10f * down);
            float reach = MathUtils.Sqrt(forward * forward + vertical * vertical);
            float length = MathUtils.Sqrt(across * across + reach * reach);
            float swing = MathUtils.Atan2(-across, reach);
            float pitch = MathUtils.Atan2(forward, vertical);
            return Matrix.CreateScale(1, 1, MathUtils.Clamp(length / (22.38f * scale), .91f, 1.09f)) *
                Matrix.CreateRotationY(MathUtils.Lerp(side * -.09f, swing, ready)) *
                Matrix.CreateRotationX(MathUtils.Lerp(.38f, pitch, ready));
        }
    }
}
