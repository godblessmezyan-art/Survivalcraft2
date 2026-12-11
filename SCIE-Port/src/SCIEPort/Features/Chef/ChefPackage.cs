#pragma warning disable CS1591

using System;
using Engine;
using Game;
using Game.NetWork;

namespace SCIEPort.Features.Chef
{
    public sealed class ChefPackage : IPackage
    {
        internal const byte Collect = 0, Bind = 1, Pose = 2, Reply = 3;
        internal const byte Unavailable = 0, Empty = 1, Full = 2, Taken = 3, Bound = 4, StoveBusy = 5;

        public byte ID => 227;
        public Client To { get; set; }
        public Client Except { get; set; }
        public Client From { get; set; }
        public ClientState MinNeedState => ClientState.ProjectLoaded;
        internal ushort ChefId;
        internal Point3 Point;
        internal byte Action;
        internal byte State;

        public void WriteData(PackageStreamWriter writer)
        {
            writer.Write(Action);
            writer.Write(ChefId);
            writer.Write(State);
            if (Action != Bind) return;
            writer.Write(Point.X);
            writer.Write(Point.Y);
            writer.Write(Point.Z);
        }

        public void ReadData(PackageStreamReader reader)
        {
            Action = reader.ReadByte();
            ChefId = reader.ReadUInt16();
            State = reader.ReadByte();
            if (Action == Bind) Point = new Point3(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());
        }

        public void Handle(ProjectNet project, NetNode node, bool isServer)
        {
            if (project == null || node == null || From == null) return;
            if (isServer)
            {
                if (Action > Bind || ChefId == 0 || From.State < ClientState.ProjectLoaded) return;
                ComponentPlayer player = From.PlayerData?.ComponentPlayer;
                if (player != null) project.FindSubsystem<SubsystemChef>(false)?.Enqueue(From, player, this);
                return;
            }
            if (!ReferenceEquals(From, node.Server)) return;
            if (Action == Pose && ChefId != 0 && State <= 2)
                project.FindEntityById(ChefId, entity => entity.FindComponent<ComponentChef>(false)?.ReceivePose(State));
            if (Action == Reply && State <= StoveBusy)
                project.FindSubsystem<SubsystemChef>(false)?.ShowReply(State);
        }
    }
}
