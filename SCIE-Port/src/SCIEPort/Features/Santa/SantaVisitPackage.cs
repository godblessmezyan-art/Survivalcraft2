#pragma warning disable CS1591
using System;
using Game;
using Game.NetWork;

namespace SCIEPort.Features.Santa
{
    public sealed class SantaVisitPackage : IPackage
    {
        internal const byte Take = 0, Land = 1, Depart = 2, Swing = 3, Throw = 4, Arrive = 5, Full = 6, Recall = 7;
        internal const byte Unwrap = 8;
        internal Engine.Point3 Point;
        public byte ID => 224;
        public Client To { get; set; }
        public Client Except { get; set; }
        public Client From { get; set; }
        public ClientState MinNeedState => ClientState.ProjectLoaded;
        internal ushort EntityId;
        internal byte Action, Slot;
        internal int ExpectedValue;

        public void WriteData(PackageStreamWriter writer)
        {
            writer.Write(Action);
            if (Action == Unwrap) { writer.Write(Point); return; }
            writer.Write(EntityId);
            if (Action != Take) return;
            writer.Write(Slot);
            writer.Write(ExpectedValue);
        }

        public void ReadData(PackageStreamReader reader)
        {
            Action = reader.ReadByte();
            if (Action == Unwrap) { Point = reader.ReadPoint3(); return; }
            EntityId = reader.ReadUInt16();
            if (Action != Take) return;
            Slot = reader.ReadByte();
            ExpectedValue = reader.ReadInt32();
        }

        public void Handle(ProjectNet project, NetNode node, bool isServer)
        {
            if (project == null || node == null || From == null) return;
            if (Action == Unwrap)
            {
                if (!isServer && ReferenceEquals(From, node.Server))
                    project.FindSubsystem<SubsystemSantaVisit>(false)?.QueueRibbons(Point);
                return;
            }
            if (EntityId == 0) return;
            if (isServer)
            {
                if (Action != Take || Slot >= 16 || From.State < ClientState.ProjectLoaded) return;
                ComponentPlayer player = From.PlayerData?.ComponentPlayer;
                if (player != null)
                    project.FindSubsystem<SubsystemSantaVisit>(false)?.Enqueue(From, player, this);
                return;
            }
            if (!ReferenceEquals(From, node.Server)) return;
            project.FindEntityById(EntityId, entity =>
            {
                if (Action == Swing || Action == Throw)
                    entity.FindComponent<ComponentSantaModel>(false)?.BeginAttack(Action == Throw);
                else if (Action == Full)
                    SubsystemSantaVisit.ShowFull(entity.FindComponent<ComponentPlayer>(false));
                else if (Action == Land || Action == Depart || Action == Arrive || Action == Recall)
                    entity.FindComponent<ComponentWinterSleigh>(false)?.Present(Action);
            });
        }
    }
}
