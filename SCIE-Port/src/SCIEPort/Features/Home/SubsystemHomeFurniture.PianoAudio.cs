using System.Collections.Generic;
using Engine;
using Game;
using Game.NetWork;

namespace SCIEPort.Features.Home
{
    public sealed partial class SubsystemHomeFurniture
    {
        private readonly Queue<PianoAudioPackage> audioPackets = new Queue<PianoAudioPackage>();
        private int audioFanout;

        internal void QueuePianoAudio(PianoAudioPackage packet)
        {
            lock (audioPackets)
                if (audioPackets.Count < 128) audioPackets.Enqueue(packet);
        }

        private float PianoListeners(SeatState seat, PianoAudioPackage relay)
        {
            var origin = HomeSeatRules.Position(seat.Root, seat.Value, 0);
            float local = 0;
            foreach (var p in Project.FindSubsystem<SubsystemPlayers>(true).ComponentPlayers)
            {
                if (p == seat.Player || !p.IsAddedToProject || p.ComponentBody == null || p.PlayerData == null) continue;
                if (p.PlayerData.IsMainPlayer)
                    local = PianoAudio.Gain(p.ComponentBody.Position, origin);
                else if (relay != null && audioFanout > 0 && PianoAudio.Gain(p.ComponentBody.Position, origin) > 0)
                {
                    Client target = p.PlayerData.Client;
                    if (target == null || target == relay.From || target == CommonLib.Net.Server ||
                        target.State < ClientState.ProjectLoaded) continue;
                    CommonLib.Net.QueuePackage(relay.For(target));
                    audioFanout--;
                }
            }
            return local;
        }

        private void UpdatePianoAudio(bool server, double now)
        {
            if (seats.Count == 0)
            {
                lock (audioPackets) audioPackets.Clear();
                return;
            }
            audioFanout = 128;
            int active = 0;
            foreach (var seat in seats.Values)
            {
                if (seat.Audio == null || seat.Player.PlayerData.IsMainPlayer || !seat.Audio.Active) continue;
                seat.Audio.Listen(null, PianoListeners(seat, null), now);
                if (seat.Audio.Active) active++;
            }

            for (int i = 0; i < 32; i++)
            {
                PianoAudioPackage q;
                lock (audioPackets)
                {
                    if (audioPackets.Count == 0) break;
                    q = audioPackets.Dequeue();
                }
                if (!seats.TryGetValue(q.Actor, out SeatState seat) || seat.Audio == null ||
                    seat.Revision != q.Revision || seat.Player.PlayerData.IsMainPlayer) continue;
                if (server && (q.From == null || q.From.State < ClientState.ProjectLoaded ||
                    q.From != seat.Player.PlayerData.Client || q.From.PlayerData?.ComponentPlayer != seat.Player)) continue;
                if (!seat.Audio.Accept(q, now)) continue;
                float gain = PianoListeners(seat, server ? q : null);
                bool playing = seat.Audio.Active;
                if (!playing && active >= 4) continue;
                seat.Audio.Listen(q, gain, now);
                if (playing != seat.Audio.Active) active += playing ? 1 : -1;
            }

            foreach (var pair in seats)
            {
                var seat = pair.Value;
                if (seat.Audio == null || !seat.Player.PlayerData.IsMainPlayer) continue;
                seat.Audio.Send(seat.Dialog, now, pair.Key, seat.Revision, q =>
                {
                    if (server) PianoListeners(seat, q);
                    else CommonLib.Net.QueuePackage(q);
                });
            }
        }
    }
}
