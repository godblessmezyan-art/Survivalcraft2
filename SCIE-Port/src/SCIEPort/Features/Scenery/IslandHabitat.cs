using System;
using System.Collections.Generic;
using Engine;
using Game;
using Game.NetWork;
using SCIEPort.Features.Creatures;

namespace SCIEPort.Features.Scenery
{
    // The flight and landing coordinates come from the same deterministic layout
    // as generation. Confirm actual blocks too: a seed alone cannot distinguish
    // a legacy footprint or a player who has excavated the meadow.
    internal sealed class IslandHabitat
    {
        internal const string Finch = "SCIEPortStarfinch", Beast = "SCIEPortPrismback", Hawk = "SCIEPortThunderHawk";
        private static readonly string[] Names = { Finch, Beast, Hawk };
        private readonly DynamicArray<ComponentBody> nearby = new DynamicArray<ComponentBody>();
        private double next;
        private readonly Dictionary<Point2,double> hawkReturns =
            new Dictionary<Point2,double>();
        private int playerIndex, species;

        internal static bool Near(SubsystemTerrain world, Vector3 point, out ScenerySite site)
        {
            site = default;
            if (point.Y < 130 || point.Y > 246 || world?.SubsystemGameInfo == null) return false;
            var source = world.TerrainContentsGenerator;
            if (source == null || world.SubsystemGameInfo.WorldSettings.TerrainGenerationMode == TerrainGenerationMode.Nihility)
                return false;
            int rx = SceneryRules.FloorDiv(Terrain.ToCell(point.X), SceneryRules.RegionSize);
            int rz = SceneryRules.FloorDiv(Terrain.ToCell(point.Z), SceneryRules.RegionSize);
            if (!SceneryRules.TryCreateSkySite(world.SubsystemGameInfo.WorldSeed, rx, rz, source.OceanLevel,
                (x,z) => source.CalculateHeight(x,z), out site) || site.Kind != SceneryKind.SkyIsland) return false;
            int deck = site.DisplayY - 2;
            return Math.Abs(point.Y - deck) <= 21 && (point.XZ - new Vector2(site.X, site.Z)).LengthSquared() < 48*48;
        }

        internal void Update(SubsystemTerrain world, double now)
        {
            if (now < next || CommonLib.WorkType == WorkType.Client) return;
            next = now + 6;
            if (world?.Project == null || world.SubsystemGameInfo.WorldSettings.EnvironmentBehaviorMode != EnvironmentBehaviorMode.Living) return;
            var roster = world.Project.FindSubsystem<SubsystemPlayers>(false);
            if (roster == null || roster.ComponentPlayers.Count == 0) return;
            var players = roster.ComponentPlayers;
            var player = players[playerIndex++ % players.Count];
            if (player.ComponentHealth.Health <= 0 || !Near(world, player.ComponentBody.Position, out ScenerySite site)) return;
            var spawn = world.Project.FindSubsystem<SubsystemCreatureSpawn>(false);
            var bodies = world.Project.FindSubsystem<SubsystemBodies>(false);
            if (spawn == null || bodies == null || spawn.CountCreatures(false) >= SubsystemCreatureSpawn.m_totalLimit) return;
            int deck = site.DisplayY - 2;
            var key = new Point2(site.X,site.Z);
            for (int attempt = 0; attempt < 3; attempt++)
            {
                string name = Names[species++ % Names.Length];
                bool beast = name == Beast, hawk = name == Hawk;
                if (hawk && hawkReturns.TryGetValue(key,out double until) && now < until) continue;
                int x = site.X + (beast ? -7 : hawk ? 15 : -4);
                int z = site.Z + (beast ? 0 : hawk ? 0 : 7);
                int y = deck + (beast ? -SceneryRules.GrottoDepth : 0);
                if (!Clear(world.Terrain, x, y, z, beast, hawk)) continue;
                var pos = new Vector3(x+.5f, y + (beast ? 1.05f : hawk ? 11f : 6f), z+.5f);
                if (spawn.CountCreaturesInArea(pos.XZ - new Vector2(16f), pos.XZ + new Vector2(16f), false)
                    >= SubsystemCreatureSpawn.m_maxPointLimit) continue;
                int local = 0, total = 0;
                foreach (var animal in spawn.Creatures)
                {
                    if (animal.ComponentHealth.Health <= 0 || animal.Entity.ValuesDictionary.DatabaseObject.Name != name) continue;
                    total++;
                    if ((animal.ComponentBody.Position.XZ - pos.XZ).LengthSquared() < 72*72) local++;
                }
                if (total >= 8 || local >= (name == Finch ? 2 : 1)) continue;
                nearby.Clear();
                bodies.FindBodiesAroundPoint(pos.XZ, 3f, nearby);
                bool occupied = false;
                foreach (ComponentBody body in nearby)
                    if (Vector3.DistanceSquared(pos, body.Position) < 9f) { occupied = true; break; }
                if (occupied) continue;
                if (spawn.SpawnCreature(name, pos, false) != null && hawk)
                {
                    if (hawkReturns.Count >= 256) hawkReturns.Clear();
                    hawkReturns[key] = now + 120;
                }
                return;
            }
        }

        internal static bool Clear(Terrain terrain, int x, int y, int z, bool beast, bool hawk)
        {
            if (y < 130 || y > 232 || !LargeWildlifeHabitat.Ready(terrain,x,z)) return false;
            int ground = terrain.GetCellContents(x,y,z);
            if (beast ? ground != WindRockBlock.Index && ground != SkyOreBlock.Index : ground != CloudTurfBlock.Index)
                return false;
            for (int dx=-1; dx<=1; dx++)
            for (int dz=-1; dz<=1; dz++)
            {
                if (!LargeWildlifeHabitat.Ready(terrain,x+dx,z+dz)) return false;
                for (int h=1; h <= (beast ? 2 : hawk ? 12 : 7); h++)
                    if (terrain.GetCellContents(x+dx,y+h,z+dz) != 0) return false;
            }
            return true;
        }
    }
}
