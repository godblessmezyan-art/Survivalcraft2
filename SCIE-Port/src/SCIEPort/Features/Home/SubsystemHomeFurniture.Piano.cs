using System;
using System.Collections.Generic;
using Engine;
using Game;
using Game.NetWork;

namespace SCIEPort.Features.Home
{
    public sealed partial class SubsystemHomeFurniture
    {
        private readonly Queue<SeatRequest> pianoRequests = new Queue<SeatRequest>();
        private Point3? pendingPiano;
        private double pendingUntil;

        private void BeginPiano(SeatState seat)
        {
            var player = seat.Player;
            seat.Performance = new PianoPerformance();
            // Only the renderer reference is detached. Inventory and the player's miner stay intact.
            if (player.ComponentCreatureModel is ComponentHumanModel model)
            {
                seat.HiddenItemOwner = model.m_componentMiner;
                model.m_componentMiner = null;
            }
            if (!player.PlayerData.IsMainPlayer) return;
            if (pendingPiano != seat.Root || clock.GameTime > pendingUntil || player.GameWidget?.GuiWidget == null ||
                DialogsManager.HasDialogs(player.GameWidget.GuiWidget))
            {
                seat.LeavePiano = true;
                return;
            }
            pendingPiano = null;
            try
            {
                seat.Dialog = new PianoDialog(player, seat.Root, () =>
                {
                    seat.Dialog = null;
                    seat.LeavePiano = true;
                });
                DialogsManager.ShowDialog(player.GameWidget.GuiWidget, seat.Dialog);
            }
            catch (Exception e)
            {
                seat.Dialog?.Close();
                seat.LeavePiano = true;
                Log.Warning("[SCIEPort:Piano] " + e.GetType().Name);
                SeatMessage(player, "钢琴暂不可用");
            }
        }

        private static void ClearPiano(SeatState seat)
        {
            if (seat.Player.ComponentCreatureModel is ComponentHumanModel model && model.m_componentMiner == null)
                model.m_componentMiner = seat.HiddenItemOwner;
            seat.HiddenItemOwner = null;
            seat.Dialog?.Close();
            seat.Performance = null;
        }

        private void UpdatePianos(float dt)
        {
            double now = clock.GameTime;
            bool client = CommonLib.WorkType == WorkType.Client;
            bool server = CommonLib.WorkType == WorkType.Server;
            // The seat queue and its lease/exit traffic always take priority over hand motion.
            for (int n = 0; n < 32; n++)
            {
                SeatRequest request;
                lock (pianoRequests)
                {
                    if (pianoRequests.Count == 0) break;
                    request = pianoRequests.Dequeue();
                }
                var q = request.Packet;
                if (!seats.TryGetValue(q.Actor, out SeatState seat) || seat.Performance == null ||
                    seat.Revision != q.Revision || seat.Root != q.Root || seat.Value != q.Expected ||
                    seat.Player.PlayerData.IsMainPlayer) continue;
                if ((client && q.Kind == HomeSeatingPackage.PoseState) ||
                    (server && q.Kind == HomeSeatingPackage.PoseIntent && request.Player == seat.Player &&
                    request.Reply != null && request.Reply == seat.Player.PlayerData.Client))
                    seat.Performance.Receive(q, now);
            }

            foreach (var pair in seats)
            {
                SeatState seat = pair.Value;
                if (seat.Performance == null) continue;
                bool local = seat.Player.PlayerData.IsMainPlayer;
                if (local)
                {
                    if (seat.LeavePiano && now >= nextSeatIntent)
                    {
                        seat.LeavePiano = false;
                        RequestStand(seat.Player);
                    }
                    seat.Performance.Input(seat.Dialog?.Gesture ?? default, now);
                }
                seat.Performance.Step(dt, now);
                if (server || client && local)
                {
                    var q = seat.Performance.Outgoing(now, server, pair.Key, seat.Root, seat.Value, seat.Revision);
                    if (q != null) CommonLib.Net.QueuePackage(q);
                }
            }
        }
    }
}
