using System;
using System.Collections.Generic;
using Engine;
using Game;
using Game.NetWork;
using SCIEPort.Features.Shrines;
using Stone = SCIEPort.Features.Pyramid.PyramidMechanismBlock;

namespace SCIEPort.Features.Pyramid
{
    // Player positions are sampled on the authoritative update thread. Clients only hear
    // their local room and the native block changes replicated by the host.
    internal sealed class PyramidTraps
    {
        private readonly SubsystemTerrain terrain;
        private readonly SubsystemPlayers players;
        private readonly SubsystemTime time;
        private readonly SubsystemAudio audio;
        private readonly Func<Point2, PyramidState> find;
        private readonly Queue<(Point3 Root, double Due)> pending = new Queue<(Point3, double)>();
        private readonly HashSet<Point3> armed = new HashSet<Point3>();
        private double nextScan, nextSound, nextEcho;
        private int cursor;

        internal PyramidTraps(SubsystemTerrain terrain, Func<Point2, PyramidState> find)
        {
            this.terrain = terrain;
            this.find = find;
            players = terrain.Project.FindSubsystem<SubsystemPlayers>(true);
            time = terrain.Project.FindSubsystem<SubsystemTime>(true);
            audio = terrain.Project.FindSubsystem<SubsystemAudio>(false);
        }

        internal void Update()
        {
            double now = time.GameTime;
            bool client = CommonLib.WorkType == WorkType.Client;
            if (!client && pending.Count > 0 && pending.Peek().Due <= now)
            {
                Point3 root = pending.Dequeue().Root;
                armed.Remove(root);
                Collapse(root);
            }
            if (now < nextScan) return;
            nextScan = now + .05;
            var active = players.ComponentPlayers;
            for (int i = 0; i < Math.Min(active.Count, 8); i++)
            {
                if (cursor >= active.Count) cursor = 0;
                ComponentPlayer player = active[cursor++];
                ComponentBody body = player.ComponentBody;
                if (body == null || !player.IsAddedToProject || player.ComponentHealth.Health <= 0f ||
                    body.ParentBody != null || body.StandingOnBody != null || !body.StandingOnValue.HasValue) continue;
                Vector3 pos = body.Position;
                if (!(pos.Y >= 16 && pos.Y <= 245)) continue;
                int floor = Terrain.ToCell(pos.Y + .06f) - 1;
                var p = new Point3(Terrain.ToCell(pos.X), floor, Terrain.ToCell(pos.Z));
                if (!PyramidSite.InBounds(p.X, p.Z) || Math.Abs(pos.Y - floor - 1f) > .06f ||
                    !ShrineWorld.Ready(terrain, p)) continue;
                if (audio != null && now >= nextEcho && player == CommonLib.MainPlayer) Echo(p, now);
                if (client) continue;
                int value = Read(p);
                if ((value != Stone.Value(Stone.Fang) && value != Stone.Value(Stone.Cracked)) ||
                    Terrain.ReplaceLight(body.StandingOnValue.Value, 0) != value) continue;
                int data = Terrain.ExtractData(value);
                PyramidState state = find(new Point2(p.X, p.Z));
                if (!Available(state, p) || !PyramidLayout.TrapAt(state.Site, p, data, out Point3 root)) continue;
                if (data == Stone.Fang)
                {
                    int spent = Stone.Value(Stone.Spent);
                    if (Replace(p, value, spent, out bool changed))
                        player.ComponentHealth.Injure(.12f, null, false, "蛇牙咒印");
                    else if (changed && !Replace(p, spent, value, out _))
                        Log.Error("[SCIEPort] Failed to restore fang plate at " + p);
                    break;
                }
                if (pending.Count < 16 && armed.Add(root)) pending.Enqueue((root, now + .28));
            }
        }

        private bool Available(PyramidState state, Point3 p) =>
            state != null && (state.Slices & state.Site.ChunkBit(new Point2(p.X, p.Z))) != 0 &&
            ShrineWorld.Ready(terrain, p) && ShrineWorld.AllowsChange(p);

        private int Read(Point3 p) => Terrain.ReplaceLight(terrain.Terrain.GetCellValue(p.X, p.Y, p.Z), 0);

        private static Point3 Part(Point3 root, int part) => root + new Point3(part & 1, 0, part >> 1);

        private void Collapse(Point3 root)
        {
            PyramidState state = find(new Point2(root.X, root.Z));
            int cracked = Stone.Value(Stone.Cracked);
            if (state == null || !PyramidLayout.TrapAt(state.Site, root, Stone.Cracked, out Point3 expected) ||
                root != expected) return;
            // Cancel on unload, changed footing, excavation below the trap or a new protected area.
            for (int i = 0; i < 4; i++)
            {
                Point3 p = Part(root, i);
                if (!Available(state, p) || Read(p) != cracked || Read(p - new Point3(0, 1, 0)) != 0) return;
                int bed = Read(p - new Point3(0, 2, 0));
                if (bed != Terrain.MakeBlockValue(BasaltBlock.Index) && bed != Stone.Value(Stone.Soul)) return;
            }

            for (int i = 0; i < 4; i++)
            {
                if (Replace(Part(root, i), cracked, 0, out bool changed)) continue;
                // ChangeCell may throw from a callback after writing the current cell.
                // All four originals were checked above. Only restore our own air.
                for (int undo = changed ? i : i - 1; undo >= 0; undo--)
                {
                    Point3 p = Part(root, undo);
                    if (Replace(p, 0, cracked, out _)) continue;
                    Log.Error("[SCIEPort] Failed to restore cracked floor at " + p);
                    break;
                }
                return;
            }
        }

        private bool Replace(Point3 p, int before, int after, out bool changed)
        {
            changed = false;
            if (!ShrineWorld.Ready(terrain, p) || !ShrineWorld.AllowsChange(p) || Read(p) != before) return false;
            try
            {
                terrain.ChangeCell(p.X, p.Y, p.Z, after);
                changed = Read(p) == after;
                return changed;
            }
            catch (Exception error)
            {
                Log.Error("[SCIEPort] Pyramid mechanism interrupted at " + p + ": " + error);
                changed = ShrineWorld.Ready(terrain, p) && Read(p) == after;
                return false;
            }
        }

        internal void Sound(Point3 point, bool collapse)
        {
            if (audio == null || time.GameTime < nextSound) return;
            nextSound = time.GameTime + .35;
            audio.PlaySound(collapse ? "Audio/Stormhammer/Rumble" : "Audio/Spikes",
                collapse ? .72f : .55f, -.27f, new Vector3(point), 4f, true);
        }

        private void Echo(Point3 floor, double now)
        {
            nextEcho = now + .35;
            for (int h = 3; h <= 5; h++)
            {
                Point3 roof = floor + new Point3(0, h, 0);
                int stone = Read(roof);
                if (stone == 0) continue;
                if (stone == Stone.Value(Stone.Eye) || stone == Stone.Value(Stone.Soul))
                {
                    audio.PlaySound("Audio/Abyss/HorizonWake", .24f, -.42f, new Vector3(roof), 3f, false);
                    nextEcho = now + 16 + ((floor.X ^ floor.Z) & 7);
                }
                break;
            }
        }
    }
}
