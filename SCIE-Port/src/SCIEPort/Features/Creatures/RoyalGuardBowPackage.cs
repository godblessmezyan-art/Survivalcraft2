#pragma warning disable CS1591
using Game.NetWork;

namespace SCIEPort.Features.Creatures
{
    public sealed class RoyalGuardBowPackage : IPackage
    {
        public byte ID => 229;
        public Client To { get; set; }
        public Client Except { get; set; }
        public Client From { get; set; }
        public ClientState MinNeedState => ClientState.ProjectLoaded;
        internal ushort EntityId;
        internal bool IsBowing;

        public void WriteData(PackageStreamWriter writer)
        {
            writer.Write(EntityId);
            writer.Write(IsBowing);
        }

        public void ReadData(PackageStreamReader reader)
        {
            EntityId = reader.ReadUInt16();
            IsBowing = reader.ReadBoolean();
        }

        public void Handle(ProjectNet project, NetNode node, bool isServer)
        {
            if (isServer || project == null || From == null || !ReferenceEquals(From, node?.Server)) return;
            project.FindEntityById(EntityId, entity => entity.FindComponent<ComponentRoyalGuardModel>(false)?.ReceiveBow(IsBowing));
        }
    }
}
