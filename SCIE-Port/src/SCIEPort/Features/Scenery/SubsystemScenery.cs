#pragma warning disable CS1591

using System.Collections.Generic;
using Engine;
using Game;
using Game.NetWork;
using GameEntitySystem;
using SCIEPort.Features.Pyramid;
using SCIEPort.Features.Shrines;
using SCIEPort.Features.Suspension;
using TemplatesDatabase;

namespace SCIEPort.Features.Scenery
{
    /// <summary>
    /// Stocks the single artifact carried by every airship and sky island. The display
    /// block is written during terrain generation; the prize is attached afterwards,
    /// when its chunk is initialized, and only by the host. Unstocked prizes survive
    /// save/reload so a crash between generation and stocking cannot lose the reward.
    /// </summary>
    public sealed class SubsystemScenery : Subsystem, IUpdateable
    {
        private sealed class Pending
        {
            public Point3 Point;
            public int Reward;
            public double NextAttempt;
        }

        private readonly Dictionary<Point3, Pending> m_pending = new Dictionary<Point3, Pending>();
        private readonly Queue<Pending> incoming = new Queue<Pending>();
        private readonly Queue<Point3> rotation = new Queue<Point3>();
        private void Merge(Pending item)
        {
            if (m_pending.ContainsKey(item.Point)) return;
            m_pending.Add(item.Point, item);
            rotation.Enqueue(item.Point);
        }
        private void Drain(int limit)
        {
            lock (incoming)
                while (limit-- > 0 && incoming.Count > 0) Merge(incoming.Dequeue());
        }
        private readonly IslandHabitat habitat = new IslandHabitat();
        private SubsystemTerrain m_terrain;
        private SubsystemBlockEntities m_entities;
        private SubsystemTime m_time;

        public UpdateOrder UpdateOrder => UpdateOrder.Default;

        public override void Load(ValuesDictionary valuesDictionary)
        {
            base.Load(valuesDictionary);
            m_terrain = Project.FindSubsystem<SubsystemTerrain>(true);
            m_entities = Project.FindSubsystem<SubsystemBlockEntities>(true);
            m_time = Project.FindSubsystem<SubsystemTime>(true);
            m_pending.Clear(); rotation.Clear();
            var rows = valuesDictionary.GetValue<ValuesDictionary>("Rewards", null);
            if (rows == null) return;
            foreach (object entry in rows.Values)
            {
                var row = entry as ValuesDictionary;
                if (row == null) continue;
                int x = row.GetValue("X", 0);
                int y = row.GetValue("Y", 0);
                int z = row.GetValue("Z", 0);
                int reward = row.GetValue("Reward", 0);
                if (y < 2 || y > 253 || !PyramidLoot.IsEligible(reward)) continue;
                var point = new Point3(x, y, z);
                Merge(new Pending { Point = point, Reward = reward, NextAttempt = m_time.GameTime });
            }
        }

        public override void Save(ValuesDictionary valuesDictionary)
        {
            var rows = new ValuesDictionary();
            int index = 0;
            Drain(int.MaxValue);
            foreach (Pending item in m_pending.Values)
            {
                var row = new ValuesDictionary();
                row.SetValue("X", item.Point.X);
                row.SetValue("Y", item.Point.Y);
                row.SetValue("Z", item.Point.Z);
                row.SetValue("Reward", item.Reward);
                rows.SetValue("Reward" + index++, row);
            }
            valuesDictionary.SetValue("Rewards", rows);
        }

        /// <summary>Records the prize of a freshly painted sky landmark. Safe to call per chunk.</summary>
        internal void Note(ScenerySite site)
        {
            if (CommonLib.WorkType == WorkType.Client) return;
            if (site.Kind != SceneryKind.Airship && site.Kind != SceneryKind.SkyIsland) return;
            var point = new Point3(site.DisplayX, site.DisplayY, site.DisplayZ);
            var item = new Pending { Point = point, Reward = PyramidLoot.Draw(new Game.Random(site.Seed)) };
            lock (incoming) incoming.Enqueue(item);
        }

        public void Update(float dt)
        {
            if (CommonLib.WorkType == WorkType.Client) return;
            Drain(32);
            double now = m_time.GameTime;
            try { habitat.Update(m_terrain, now); }
            catch (System.Exception error) { Log.Error("[SCIEPort] Island wildlife: " + error); }
            int count = System.Math.Min(32, rotation.Count);
            while (count-- > 0)
            {
                Point3 point = rotation.Dequeue();
                Pending item = m_pending[point];
                bool done = false;
                try
                {
                    if (item.NextAttempt > now) continue;
                    item.NextAttempt = now + 0.5;
                    if (!ShrineWorld.Ready(m_terrain, point)) continue;
                    int contents = m_terrain.Terrain.GetCellContents(point.X, point.Y, point.Z);
                    if (contents != SuspendedItemBlock.Index || m_entities.GetBlockEntity(point.X, point.Y, point.Z) != null)
                    { done = true; continue; }
                    if (PyramidLoot.IsRegistered(item.Reward))
                        done = ShrineWorld.TryStock(m_terrain, m_entities, point,
                            Terrain.MakeBlockValue(SuspendedItemBlock.Index), Terrain.MakeBlockValue(item.Reward));
                }
                finally
                {
                    if (done) m_pending.Remove(point);
                    else rotation.Enqueue(point);
                }
            }
        }
    }
}
