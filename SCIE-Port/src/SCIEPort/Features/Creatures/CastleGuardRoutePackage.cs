#pragma warning disable CS1591
using System.IO;
using Engine;
using Game.NetWork;

namespace SCIEPort.Features.Creatures
{
    public sealed class CastleGuardRoutePackage : IPackage
    {
        internal const byte Save = 0, Saved = 1, Denied = 2, Invalid = 3;
        internal byte Action;
        internal ushort GuardId, Request;
        internal Point3 First, Second;
        internal Point3[] Stops;
        public byte ID => 226;
        public Client To { get; set; }
        public Client Except { get; set; }
        public Client From { get; set; }
        public ClientState MinNeedState => ClientState.ProjectLoaded;

        public void WriteData(PackageStreamWriter writer)
        {
            writer.Write(Action);
            writer.Write(GuardId);
            writer.Write(Request);
            if (Action != Save) return;
            WritePoint(writer, First);
            WritePoint(writer, Second);
            writer.Write((byte)Stops.Length);
            foreach (Point3 point in Stops) WritePoint(writer, point);
        }

        public void ReadData(PackageStreamReader reader)
        {
            Action = reader.ReadByte();
            GuardId = reader.ReadUInt16();
            Request = reader.ReadUInt16();
            if (Action != Save) return;
            First = ReadPoint(reader);
            Second = ReadPoint(reader);
            int count = reader.ReadByte();
            if (count < 2 || count > CastleGuardRoute.MaxStops) throw new InvalidDataException("Invalid castle patrol length.");
            Stops = new Point3[count];
            for (int i = 0; i < count; i++) Stops[i] = ReadPoint(reader);
        }

        private static void WritePoint(PackageStreamWriter writer, Point3 point)
        {
            writer.Write(point.X);
            writer.Write(point.Y);
            writer.Write(point.Z);
        }

        private static Point3 ReadPoint(PackageStreamReader reader)
            => new Point3(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());

        public void Handle(ProjectNet project, NetNode node, bool isServer)
        {
            if (project == null || node == null || From == null || GuardId == 0 || Request == 0) return;
            var routes = project.FindSubsystem<SubsystemCastleGuardRoutes>(false);
            if (isServer)
            {
                if (Action == Save && From.State >= ClientState.ProjectLoaded) routes?.Enqueue(From, this);
            }
            else if (Action >= Saved && Action <= Invalid && ReferenceEquals(From, node.Server))
                routes?.EnqueueReply(this);
        }
    }
}
