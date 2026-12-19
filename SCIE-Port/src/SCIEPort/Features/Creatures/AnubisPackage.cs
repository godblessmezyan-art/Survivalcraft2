#pragma warning disable CS1591
using Engine;
using Game.NetWork;

namespace SCIEPort.Features.Creatures
{
    // Server to client only. Never accepts damage, targets or spawn requests.
    public sealed class AnubisPackage : IPackage
    {
        public byte ID => 222;
        public Client To { get; set; }
        public Client Except { get; set; }
        public Client From { get; set; }
        public ClientState MinNeedState => ClientState.ProjectLoaded;
        internal ushort Boss;
        internal uint Serial;
        internal byte Action;
        internal float Health;
        internal Vector3 Origin, Point;

        private bool HasPosition => Action != ComponentAnubisChase.Pulse && Action != ComponentAnubisChase.Stop &&
            Action != ComponentAnubisChase.Cancel;

        public void WriteData(PackageStreamWriter writer)
        {
            writer.Write(Boss);
            writer.Write(Serial);
            writer.Write(Action);
            writer.Write(Health);
            if (!HasPosition) return;
            writer.Write(Origin.X); writer.Write(Origin.Y); writer.Write(Origin.Z);
            writer.Write(Point.X); writer.Write(Point.Y); writer.Write(Point.Z);
        }

        public void ReadData(PackageStreamReader reader)
        {
            Boss = reader.ReadUInt16();
            Serial = reader.ReadUInt32();
            Action = reader.ReadByte();
            Health = reader.ReadSingle();
            if (!HasPosition) return;
            Origin = new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
            Point = new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
        }

        internal bool Valid() => Boss != 0 && Serial != 0 && Action <= ComponentAnubisChase.Cancel &&
            Health > 0f && Health <= 1f && (!HasPosition || MathUtils.Abs(Origin.X) <= 8000030 && MathUtils.Abs(Origin.Z) <= 8000030 &&
            Origin.Y >= 0 && Origin.Y <= 256 && Vector3.DistanceSquared(Origin, Point) < 48f * 48f);

        public void Handle(ProjectNet project, NetNode node, bool server)
        {
            if (!server && SCIEPort.Compatibility.ServerConnection.IsServer(node, From) && Valid())
                project?.FindSubsystem<SubsystemAnubis>(false)?.Receive(this);
        }
    }
}
