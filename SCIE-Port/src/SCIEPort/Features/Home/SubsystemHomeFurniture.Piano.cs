using System;
using System.Collections.Generic;
using Engine;
using Game;
using Game.NetWork;
using Game.NetWork.Packages;

namespace SCIEPort.Features.Home
{
    public sealed partial class SubsystemHomeFurniture
    {
        private readonly Queue<SeatRequest> pianoRequests = new Queue<SeatRequest>();
        private readonly Queue<KeyValuePair<Point3, int>> pianoChecks = new Queue<KeyValuePair<Point3, int>>();
        private Point3? pendingPiano;
        private double pendingUntil;

        // A saved chunk can contain just one half after interruption or removal over an unloaded seam.
        // Validation never places a missing half, especially beside an old single-cell piano.
        private void CheckPianoLater(Point3 p, int value)
        {
            if (CommonLib.WorkType == WorkType.Client || pianoChecks.Count >= 128 || !HomeSeatRules.Valid(p)) return;
            int id = Terrain.ExtractContents(value), data = Terrain.ExtractData(value);
            if (HomeRules.IsPianoPart(id, data)) p -= HomeExtensionGeometry.Offset(data, 1);
            else if (!HomeRules.IsPianoRoot(id, data)) return;
            if (HomeSeatRules.Valid(p)) pianoChecks.Enqueue(new KeyValuePair<Point3, int>(p, data & 3));
        }

        private void CheckPianoPairs()
        {
            int limit = Math.Min(8, pianoChecks.Count);
            for (int i = 0; i < limit && !placementHalted; i++)
            {
                var check = pianoChecks.Dequeue();
                Point3 root = check.Key, part = root + HomeExtensionGeometry.Offset(check.Value, 1);
                if (!HomeSeatRules.Valid(part)) continue;
                if (!Ready(root) || !Ready(part) || waiting.Contains(root))
                {
                    if (PartAvailable(root, HomeRules.Piano) || PartAvailable(part, HomeRules.Piano)) pianoChecks.Enqueue(check);
                    continue;
                }
                bool hasRoot = Signature(root) == Terrain.MakeBlockValue(HomeRules.Piano, 0, HomeRules.PianoRoot | check.Value);
                bool hasPart = Signature(part) == PartValue(HomeRules.Piano, check.Value, 1);
                if (hasRoot == hasPart) continue;
                if (hasRoot) RemoveRoot(root, null);
                else
                {
                    SubsystemTerrain.ChangeCellNet(part.X, part.Y, part.Z, 0);
                    CommonLib.Net.QueuePackage(new SubsystemTerrainPackage(part.X, part.Y, part.Z, 0));
                }
            }
        }

        private void BeginPiano(SeatState seat)
        {
            var player = seat.Player;
            seat.Performance = new PianoPerformance();
            if (CommonLib.WorkType == WorkType.Server || CommonLib.WorkType == WorkType.Client)
                seat.Audio = new PianoAudio();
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
            seat.Audio?.Dispose();
            seat.Audio = null;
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

            if (server || client) UpdatePianoAudio(server, Time.RealTime);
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
