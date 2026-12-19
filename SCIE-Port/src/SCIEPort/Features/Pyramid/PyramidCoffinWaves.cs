using System;
using System.Collections.Generic;
using Engine;
using Game;
using SCIEPort.Features.Shrines;
using TemplatesDatabase;

namespace SCIEPort.Features.Pyramid
{
    internal sealed partial class PyramidGuardians
    {
        private sealed class Wave
        {
            internal Point3 Root;
            internal int Step;
        }

        // Only used for intact, non-placeable royal coffins without a matching
        // saved slot. Never fabricate a pyramid generation reservation or reward.
        private readonly Dictionary<Point2, List<Wave>> untracked = new Dictionary<Point2, List<Wave>>();

        internal void LoadWaves(ValuesDictionary values)
        {
            foreach (object record in values.GetValue("PyramidWaves", new ValuesDictionary()).Values)
            {
                if (!(record is ValuesDictionary row)) continue;
                Point3 root = row.GetValue("Root", new Point3());
                int step = row.GetValue("Step", 0);
                if (root.Y > 0 && root.Y < 253 && PyramidSite.InBounds(root.X, root.Z) &&
                    step >= 1 && step <= PyramidState.LastStep) AddWave(root, step);
            }
        }

        internal void SaveWaves(ValuesDictionary values)
        {
            if (untracked.Count == 0) return;
            var records = new ValuesDictionary();
            foreach (var list in untracked.Values)
            foreach (Wave wave in list)
            {
                var row = new ValuesDictionary();
                row.SetValue("Root", wave.Root);
                row.SetValue("Step", wave.Step);
                records.SetValue("Coffin" + records.Count, row);
            }
            values.SetValue("PyramidWaves", records);
        }

        private void AddWave(Point3 root, int step)
        {
            Point2 chunk = new Point2(root.X & ~15, root.Z & ~15);
            if (!untracked.TryGetValue(chunk, out var list)) untracked.Add(chunk, list = new List<Wave>());
            foreach (Wave existing in list) if (existing.Root == root) return;
            list.Add(new Wave { Root = root, Step = step });
        }

        internal void AwakenUntracked(Point3 root)
        {
            for (int i = 0; i < 6; i++)
                if (!StoneFloor(root + PyramidMonuments.Offset(PyramidMonuments.Coffin, i))) return;
            AddWave(root, 1);
        }

        private bool TryAwakenedGuard(PyramidState state, Vector3 player)
        {
            if (state != null)
            {
                for (int slot = 0; slot < state.CoffinSteps.Length; slot++)
                    if (state.CoffinSteps[slot] > 0 && state.CoffinSteps[slot] < PyramidState.LastStep &&
                        AdvanceWave(state.Coffin(slot), player, ref state.CoffinSteps[slot])) return true;
            }
            if (untracked.Count == 0) return false;
            int x = Terrain.ToCell(player.X) & ~15, z = Terrain.ToCell(player.Z) & ~15;
            for (int dx = -16; dx <= 16; dx += 16)
            for (int dz = -16; dz <= 16; dz += 16)
            {
                if (!untracked.TryGetValue(new Point2(x + dx, z + dz), out var list)) continue;
                foreach (Wave wave in list)
                    if (wave.Step < PyramidState.LastStep && AdvanceWave(wave.Root, player, ref wave.Step)) return true;
            }
            return false;
        }

        private bool AdvanceWave(Point3 root, Vector3 player, ref int step)
        {
            Vector3 center = new Vector3(root) + new Vector3(1f, 0f, 1.5f);
            if (Math.Abs(player.Y - center.Y) > 4f || Vector3.DistanceSquared(player, center) > 12f * 12f ||
                !ShrineWorld.Ready(terrain, root) || !ShrineWorld.AllowsChange(root)) return false;
            for (int i = 0; i < Ring.Length; i++)
            {
                Point2 offset = Ring[(step - 1 + i) % Ring.Length];
                Point3 point = root + new Point3(offset.X, 0, offset.Y);
                if (!ShrineWorld.Ready(terrain, point) || !ShrineWorld.AllowsChange(point)) continue;
                if (!StoneFloor(point)) continue;
                Vector3 spawn = new Vector3(point) + new Vector3(.5f, .01f, .5f);
                if (!HasHeadroom(terrain.Terrain, point) || IsOccupied(spawn)) continue;
                nextCheck = time.GameTime + .16;
                if (TrySpawn(step == 1 ? Pharaoh : Mummy, spawn)) step++;
                return true;
            }
            return false;
        }
    }
}
