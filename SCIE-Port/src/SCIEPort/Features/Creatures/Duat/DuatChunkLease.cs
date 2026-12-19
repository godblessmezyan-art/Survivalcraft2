using System;
using System.Collections.Generic;
using System.Reflection;
using Engine;
using Game;
using Game.NetWork;

namespace SCIEPort.Features.Creatures
{
    // Same audited x25.01.17 location-queue adapter as VoidChunkLease, with a 46-block radius:
    // it covers all 25 chunks of the 80x80 Duat footprint (centers <=45.26 blocks from the middle)
    // and only ~5x5 chunks around a return point, avoiding needless network chunk requests.
    internal sealed class DuatChunkLease : IDisposable
    {
        private static readonly FieldInfo PendingField =
            typeof(TerrainUpdater).GetField("m_pendingLocations", BindingFlags.Instance | BindingFlags.NonPublic);
        private const float Distance = 46f;
        private readonly TerrainUpdater updater;
        private readonly Dictionary<int, TerrainUpdater.UpdateLocation?> pending;
        private readonly int id;
        private readonly Vector2 center;
        private bool released;

        private DuatChunkLease(TerrainUpdater updater, Dictionary<int, TerrainUpdater.UpdateLocation?> pending, int id, Vector2 center)
        {
            this.updater = updater;
            this.pending = pending;
            this.id = id;
            this.center = center;
        }

        internal static bool TryCreate(TerrainUpdater updater, Vector2 center, out DuatChunkLease lease)
        {
            return Create(updater, center, false, out lease);
        }

        internal static bool TryCreateClient(TerrainUpdater updater, Vector2 center, out DuatChunkLease lease)
        {
            return CommonLib.WorkType == WorkType.Client ? Create(updater, center, true, out lease) : Fail(out lease);
        }

        private static bool Fail(out DuatChunkLease lease)
        {
            lease = null;
            return false;
        }

        private static bool Create(TerrainUpdater updater, Vector2 center, bool client, out DuatChunkLease lease)
        {
            lease = null;
            if (updater == null || (CommonLib.WorkType == WorkType.Client && !client) || PendingField == null ||
                !DuatRules.Finite(center.X) || !DuatRules.Finite(center.Y)) return false;
            Dictionary<int, TerrainUpdater.UpdateLocation?> pending = null;
            Dictionary<int, TerrainUpdater.UpdateLocation> active = null;
            try
            {
                pending = PendingField.GetValue(updater) as Dictionary<int, TerrainUpdater.UpdateLocation?>;
                active = updater.UpdateLocations;
            }
            catch (Exception error)
            {
                Log.Warning("[SCIEPort:Duat] Chunk lease unavailable: " + error.GetType().Name);
                return false;
            }
            if (pending == null || active == null) return false;
            int seed = Guid.NewGuid().GetHashCode() & 0x3fffffff;
            for (int i = 0; i < 128; i++)
            {
                int id = int.MinValue + ((seed + i) & 0x3fffffff);
                if (active.ContainsKey(id) || pending.ContainsKey(id)) continue;
                var created = new DuatChunkLease(updater, pending, id, center);
                try
                {
                    if (client)
                        pending[id] = new TerrainUpdater.UpdateLocation
                        {
                            Center = center, LastChunksUpdateCenter = center,
                            VisibilityDistance = Distance, ContentDistance = Distance
                        };
                    else
                        updater.SetUpdateLocation(id, center, Distance, Distance);
                    TerrainUpdater.UpdateLocation? value;
                    if (!pending.TryGetValue(id, out value) || !value.HasValue || !created.Owns(value.Value))
                    {
                        created.Dispose();
                        return false;
                    }
                    lease = created;
                    return true;
                }
                catch
                {
                    created.Dispose();
                    throw;
                }
            }
            return false;
        }

        private bool Owns(TerrainUpdater.UpdateLocation value)
        {
            return value.Center == center && value.VisibilityDistance == Distance && value.ContentDistance == Distance;
        }

        public void Dispose()
        {
            if (released) return;
            released = true;
            TerrainUpdater.UpdateLocation? waiting;
            bool hasPending = pending.TryGetValue(id, out waiting);
            if (hasPending && (!waiting.HasValue || !Owns(waiting.Value))) return;
            TerrainUpdater.UpdateLocation live;
            if (updater.UpdateLocations.TryGetValue(id, out live) && !Owns(live)) return;
            pending[id] = null;
            if (updater.UpdateLocations.ContainsKey(id)) updater.RemoveUpdateLocation(id);
        }
    }
}
