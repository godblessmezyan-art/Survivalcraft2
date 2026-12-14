using Game.NetWork;
using Game;

namespace SCIEPort.Features.Home
{
    /// <summary>223: short-lived audio for one authority-assigned piano seat.</summary>
    public sealed class PianoAudioPackage : IPackage
    {
        /// <inheritdoc/>
        public byte ID => 223;
        /// <inheritdoc/>
        public Client To { get; set; }
        /// <inheritdoc/>
        public Client Except { get; set; }
        /// <inheritdoc/>
        public Client From { get; set; }
        /// <inheritdoc/>
        public ClientState MinNeedState => ClientState.ProjectLoaded;
        internal const byte Keys = 0, Frame = 1, Stop = 2;
        internal byte Kind;
        internal ushort Actor;
        internal uint Revision, Sequence;
        internal ulong Notes;
        internal byte[] Data;

        internal PianoAudioPackage For(Client recipient)
            => new PianoAudioPackage { Kind = Kind, Actor = Actor, Revision = Revision, Sequence = Sequence,
                                       Notes = Notes, Data = Data, To = recipient };

        /// <inheritdoc/>
        public void WriteData(PackageStreamWriter w)
        {
            w.Write(Kind); w.Write(Actor); w.Write(Revision); w.Write(Sequence);
            if (Kind == Keys) { w.Write((uint)Notes); w.Write((uint)(Notes >> 32)); }
            else if (Kind == Frame) w.Write(Data);
        }

        /// <inheritdoc/>
        public void ReadData(PackageStreamReader r)
        {
            Kind = r.ReadByte(); Actor = r.ReadUInt16(); Revision = r.ReadUInt32(); Sequence = r.ReadUInt32();
            if (Kind == Keys) Notes = r.ReadUInt32() | ((ulong)r.ReadUInt32() << 32);
            else if (Kind == Frame) Data = r.ReadBytes(PianoCodec.Size);
        }

        internal bool Valid()
        {
            if (Revision == 0) return false;
            if (Kind == Frame) return Data?.Length == PianoCodec.Size && Data[2] <= 88;
            if (Kind != Keys) return Kind == Stop;
            if (Notes >> 61 != 0) return false;
            int count = 0;
            for (ulong n = Notes; n != 0; n &= n - 1) if (++count > 8) return false;
            return true;
        }

        /// <inheritdoc/>
        public void Handle(ProjectNet project, NetNode node, bool server)
        {
            if (node == null || !Valid()) return;
            if (server)
            {
                if (From == null || From.State < ClientState.ProjectLoaded ||
                    From.PlayerData?.ComponentPlayer?.Entity?.EntityId != Actor) return;
            }
            else if (!Compatibility.ServerConnection.IsServer(node, From)) return;
            project.FindSubsystem<SubsystemHomeFurniture>(false)?.QueuePianoAudio(this);
        }
    }
}
