#pragma warning disable CS1591
using Engine;
using Game;
using Game.NetWork;

namespace SCIEPort.Features.Creatures
{
    // Server <-> client only. The server owns phase, destinations and timing; clients may only answer Ready/Ack.
    public sealed class DuatPackage : IPackage
    {
        public byte ID => 221;
        public Client To { get; set; }
        public Client Except { get; set; }
        public Client From { get; set; }
        public ClientState MinNeedState => ClientState.ProjectLoaded;
        internal uint Sequence;
        internal byte Kind;
        internal byte Phase;
        internal ushort Caster;
        internal ushort Boss;
        internal int AnchorX, AnchorZ;
        internal Vector3 Point;
        internal float Yaw;

        public void WriteData(PackageStreamWriter writer)
        {
            writer.Write(Sequence);
            writer.Write(Kind);
            writer.Write(Phase);
            writer.Write(Caster);
            writer.Write(Boss);
            writer.Write(AnchorX);
            writer.Write(AnchorZ);
            writer.Write(Point.X); writer.Write(Point.Y); writer.Write(Point.Z);
            writer.Write(Yaw);
        }

        public void ReadData(PackageStreamReader reader)
        {
            Sequence = reader.ReadUInt32();
            Kind = reader.ReadByte();
            Phase = reader.ReadByte();
            Caster = reader.ReadUInt16();
            Boss = reader.ReadUInt16();
            AnchorX = reader.ReadInt32();
            AnchorZ = reader.ReadInt32();
            Point = new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
            Yaw = reader.ReadSingle();
        }

        internal bool Valid()
        {
            return Sequence != 0 && DuatRules.ValidKind(Kind) && DuatRules.ValidPhase(Phase) &&
                Caster != 0 && Boss != 0 && DuatRules.ValidAnchor(AnchorX, AnchorZ) &&
                DuatRules.ValidPoint(Point.X, Point.Y, Point.Z) && DuatRules.ValidYaw(Yaw);
        }

        internal DuatPackage CopyFields()
        {
            return new DuatPackage
            {
                Sequence = Sequence, Kind = Kind, Phase = Phase, Caster = Caster, Boss = Boss,
                AnchorX = AnchorX, AnchorZ = AnchorZ, Point = Point, Yaw = Yaw
            };
        }

        public void Handle(ProjectNet project, NetNode node, bool server)
        {
            if (project == null || node == null) return;
            if (server)
            {
                if (Kind != DuatRules.KindReady && Kind != DuatRules.KindAck && Kind != DuatRules.KindExit) return;
                if (From == null || From.State < ClientState.ProjectLoaded || !Valid()) return;
                ComponentPlayer player = From.PlayerData?.ComponentPlayer;
                if (player == null || player.Entity == null || player.Entity.EntityId != Caster) return;
                project.FindSubsystem<SubsystemAnubis>(false)?.ReceiveDuatFromClient(this, player, From);
            }
            else
            {
                if (!SCIEPort.Compatibility.ServerConnection.IsServer(node, From) || !Valid()) return;
                project.FindSubsystem<SubsystemAnubis>(false)?.ReceiveDuatFromServer(this);
            }
        }
    }
}
