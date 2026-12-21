using System;
using System.Collections.Generic;
using Engine;
using Game;
using Game.NetWork;
using TemplatesDatabase;

namespace SCIEPort.Features.Miracles
{
    /// <summary>Records the single reward location selected for each newly admitted regional site.</summary>
    public sealed class SubsystemMiracleSites : GameEntitySystem.Subsystem
    {
        private const int MaxFootprintChunks = 144;
        private readonly object gate = new object();
        private readonly Dictionary<Point3, MiracleDeposit> admitted = new Dictionary<Point3, MiracleDeposit>();
        private readonly Dictionary<Point3, bool> withoutDeposit = new Dictionary<Point3, bool>();
        private SubsystemTerrain terrain;

        /// <inheritdoc/>
        public override void Load(ValuesDictionary values)
        {
            base.Load(values);
            if (CommonLib.WorkType == WorkType.Client) return;
            terrain = Project.FindSubsystem<SubsystemTerrain>(true);
            foreach (object item in values.GetValue("MiracleSites", new ValuesDictionary()).Values)
            {
                if (!(item is ValuesDictionary row) || !row.ContainsKey("Site")) continue;
                MiracleDeposit? group = MiracleDeposit.Read(row);
                if (group.HasValue) admitted[row.GetValue<Point3>("Site")] = group.Value;
            }
        }

        /// <inheritdoc/>
        public override void Save(ValuesDictionary values)
        {
            if (CommonLib.WorkType == WorkType.Client) return;
            var records = new ValuesDictionary();
            lock (gate)
            {
                foreach (var pair in admitted)
                {
                    var row = new ValuesDictionary();
                    row.SetValue("Site", pair.Key);
                    pair.Value.Save(row);
                    records.SetValue("Site" + records.Count, row);
                }
            }
            values.SetValue("MiracleSites", records);
        }

        // A null reward with a true result identifies an existing site. Its outstanding
        // slices use the old generator without a deposit.
        internal bool Admit(Point3 key, Point2 min, Point2 max, Func<MiracleDeposit?> plan,
            out MiracleDeposit? group)
        {
            group = null;
            if (!MiracleDeposit.Registered || CommonLib.WorkType == WorkType.Client) return true;
            lock (gate)
            {
                if (admitted.TryGetValue(key, out MiracleDeposit prior))
                {
                    group = prior;
                    return true;
                }
                if (withoutDeposit.TryGetValue(key, out bool existing)) return existing;
                var storage = terrain?.TerrainSerializer?.m_storage;
                if (storage == null) return true;

                int minX = min.X >> 4, minZ = min.Y >> 4, maxX = max.X >> 4, maxZ = max.Y >> 4;
                long width = (long)maxX - minX + 1, height = (long)maxZ - minZ + 1;
                if (width < 1 || height < 1 || width > MaxFootprintChunks || height > MaxFootprintChunks ||
                    width * height > MaxFootprintChunks) return false;

                for (int z = minZ; z <= maxZ; z++)
                for (int x = minX; x <= maxX; x++)
                {
                    if (!storage.Exists(new Point2(x, z))) continue;
                    RememberWithoutDeposit(key, true);
                    return true;
                }

                group = plan();
                if (group.HasValue) admitted.Add(key, group.Value);
                else RememberWithoutDeposit(key, false);
                return group.HasValue;
            }
        }

        internal bool Contains(Point3 key)
        {
            lock (gate) return admitted.ContainsKey(key);
        }

        internal void UpdateDeposit(Point3 key, MiracleDeposit group)
        {
            lock (gate) admitted[key] = group;
        }

        internal void Reject(Point3 key)
        {
            lock (gate)
            {
                admitted.Remove(key);
                RememberWithoutDeposit(key, false);
            }
        }

        private void RememberWithoutDeposit(Point3 key, bool existing)
        {
            if (withoutDeposit.Count >= 256) withoutDeposit.Clear();
            withoutDeposit[key] = existing;
        }

        internal static MiracleDeposit? Preview(ITerrainContentsGenerator generator, Point2 origin, bool pass4,
            Func<TerrainChunk, MiracleDeposit?> plan)
        {
            using (var preview = new Terrain())
            {
                TerrainChunk chunk = preview.AllocateChunk(origin.X >> 4, origin.Y >> 4);
                generator.GenerateChunkContentsPass1(chunk);
                generator.GenerateChunkContentsPass2(chunk);
                generator.GenerateChunkContentsPass3(chunk);
                if (pass4) generator.GenerateChunkContentsPass4(chunk);
                return plan(chunk);
            }
        }
    }
}
