#pragma warning disable CS1591
using Engine;
using Game.NetWork;

namespace SCIEPort.Features.Creatures
{
    public sealed class RoyalArcherShotPackage : IPackage
    {
        internal const byte Draw = 0, Cancel = 1, Release = 2;
        internal byte Action;
        internal ushort ArcherId;
        internal Vector3 Position, Velocity;
        internal float Pitch;

        public byte ID => 225;
        public Client To { get; set; }
        public Client Except { get; set; }
        public Client From { get; set; }
        public ClientState MinNeedState => ClientState.ProjectLoaded;

        public void WriteData(PackageStreamWriter writer)
        {
            writer.Write(Action);
            writer.Write(ArcherId);
            if (Action == Draw) writer.Write(Pitch);
            else if (Action == Release)
            {
                writer.Write(Position.X);
                writer.Write(Position.Y);
                writer.Write(Position.Z);
                writer.Write(Velocity.X);
                writer.Write(Velocity.Y);
                writer.Write(Velocity.Z);
            }
        }

        public void ReadData(PackageStreamReader reader)
        {
            Action = reader.ReadByte();
            ArcherId = reader.ReadUInt16();
            if (Action == Draw) Pitch = reader.ReadSingle();
            else if (Action == Release)
            {
                Position = new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
                Velocity = new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
            }
        }

        public void Handle(ProjectNet project, NetNode node, bool isServer)
        {
            if (isServer || project == null || From == null || !ReferenceEquals(From, node?.Server) ||
                Action > Release || ArcherId == 0) return;
            project.FindSubsystem<SubsystemRoyalArrows>(false)?.Receive(this);
        }
    }
}
