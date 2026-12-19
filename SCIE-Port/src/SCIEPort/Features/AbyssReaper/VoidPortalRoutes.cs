using System;
using System.Collections.Generic;
using System.Text;
using SCIEPort.Compatibility;

namespace SCIEPort.Features.AbyssReaper
{
    // A route belongs to the player, never to Portal.Target (the legacy shared link).
    internal sealed class VoidPortalRoutes
    {
        private const int MaxRoutes = 4096;
        private const int RowLength = 3 * 37; // ;player,source,target with D-format GUIDs
        private readonly Dictionary<Guid, Dictionary<Guid, Guid>> byPlayer = new Dictionary<Guid, Dictionary<Guid, Guid>>();
        private int count;
        private string rejected;

        internal bool ReadOnly => rejected != null;

        internal Guid Destination(Guid player, Guid source)
        {
            Dictionary<Guid, Guid> rows;
            Guid target;
            return byPlayer.TryGetValue(player, out rows) && rows.TryGetValue(source, out target) ? target : Guid.Empty;
        }

        internal bool CanSet(Guid player, Guid source)
            => !ReadOnly && player != Guid.Empty && (count < MaxRoutes || Destination(player, source) != Guid.Empty);

        internal bool Set(VoidPortalRegistry gates, Guid player, Guid source, Guid target)
        {
            VoidPortalRegistry.Portal from, to;
            if (!CanSet(player, source) || source == target || !gates.TryGet(source, out from) || !from.Active
                || !gates.TryGet(target, out to) || !to.Active) return false;
            Dictionary<Guid, Guid> rows;
            if (!byPlayer.TryGetValue(player, out rows)) byPlayer.Add(player, rows = new Dictionary<Guid, Guid>());
            if (!rows.ContainsKey(source)) count++;
            rows[source] = target;
            return true;
        }

        internal void RemoveGate(Guid id)
        {
            var empty = new List<Guid>();
            var sources = new List<Guid>();
            foreach (var player in byPlayer)
            {
                sources.Clear();
                foreach (var row in player.Value)
                    if (row.Key == id || row.Value == id) sources.Add(row.Key);
                foreach (Guid source in sources) player.Value.Remove(source);
                count -= sources.Count;
                if (player.Value.Count == 0) empty.Add(player.Key);
            }
            foreach (Guid player in empty) byPlayer.Remove(player);
        }

        internal string Serialize(Guid world)
        {
            if (ReadOnly) return rejected;
            var text = new StringBuilder(36 + count * RowLength);
            text.Append(world.ToString("D"));
            foreach (var player in byPlayer)
                foreach (var row in player.Value)
                    text.Append(';').Append(player.Key.ToString("D")).Append(',').Append(row.Key.ToString("D")).Append(',').Append(row.Value.ToString("D"));
            return text.ToString();
        }

        internal static VoidPortalRoutes Load(VoidPortalRegistry gates, string raw)
        {
            var routes = new VoidPortalRoutes();
            if (string.IsNullOrEmpty(raw)) return routes;
            if (gates != null && routes.Read(gates, raw)) return routes;
            // Never install a partial document or overwrite an unknown format on the next world save.
            return new VoidPortalRoutes { rejected = raw };
        }

        private bool Read(VoidPortalRegistry gates, string raw)
        {
            Guid world;
            if (raw.Length < 36 || raw.Length > 36 + MaxRoutes * RowLength || (raw.Length - 36) % RowLength != 0
                || !LegacyGuid.TryParse(raw.Substring(0, 36), out world) || gates.WorldId != world) return false;
            for (int i = 36; i < raw.Length; i += RowLength)
            {
                Guid player, source, target;
                if (raw[i] != ';' || raw[i + 37] != ',' || raw[i + 74] != ','
                    || !LegacyGuid.TryParse(raw.Substring(i + 1, 36), out player) || player == Guid.Empty
                    || !LegacyGuid.TryParse(raw.Substring(i + 38, 36), out source) || source == Guid.Empty
                    || !LegacyGuid.TryParse(raw.Substring(i + 75, 36), out target) || target == Guid.Empty
                    || source == target || Destination(player, source) != Guid.Empty) return false;
                // Deleted or disabled endpoints can never be rebound by reusing a name or a coordinate.
                Set(gates, player, source, target);
            }
            return true;
        }
    }
}
