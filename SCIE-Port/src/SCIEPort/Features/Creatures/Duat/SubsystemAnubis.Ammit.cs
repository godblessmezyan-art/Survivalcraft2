using System;
using System.Collections.Generic;
using Engine;
using Game;
using Game.NetWork;
using GameEntitySystem;

namespace SCIEPort.Features.Creatures
{
    /// <summary>Controls Anubis encounters, including Ammit in the Duat arena.</summary>
    public sealed partial class SubsystemAnubis
    {
        // The first landing is 43 blocks from the boss. Chase across the hall, but keep
        // the overworld aggro range and the actual reach of spells and teeth unchanged.
        internal const float ArenaRange = 96f;
        internal readonly List<ComponentAmmitChase> ammits = new List<ComponentAmmitChase>();

        internal bool InArena(ComponentAnubisChase boss) =>
            duat != null && duat.Phase == DuatPhase.InDuat && !duat.Victory &&
            !duat.BossRemoved && boss != null && duat.BossId == boss.Entity.EntityId;

        private static bool InsideHall(DuatSession s, Vector3 point) =>
            DuatRules.InsideVolume(s.AnchorX, s.AnchorZ, point.X, point.Y, point.Z);

        private static bool Online(DuatParticipant p) => p.Local ||
            (p.Client != null && p.Player?.PlayerData != null && p.Player.PlayerData.IsReadyForPlaying &&
             p.Client.State >= ClientState.ProjectLoaded && p.Player.PlayerData.Client?.GUID == p.ClientGuid);

        private bool CanHunt(DuatParticipant p) => PlayerAlive(p.Player) && Online(p) &&
            p.Player.ComponentCreatureModel != null && InsideHall(duat, p.Player.ComponentBody.Position);

        internal bool ArenaParticipant(ComponentPlayer player)
        {
            DuatParticipant p = FindParticipant(player);
            return p != null && p.Player == player && CanHunt(p);
        }

        internal ComponentPlayer ArenaTarget(ComponentAnubisChase boss)
        {
            if (!InArena(boss) || !boss.Alive || !InsideHall(duat, boss.Position)) return null;
            ComponentPlayer nearest = null;
            float best = ArenaRange * ArenaRange;
            foreach (DuatParticipant p in duat.Participants)
            {
                if (!CanHunt(p)) continue;
                float score = Vector3.DistanceSquared(boss.Position, p.Player.ComponentBody.Position);
                if (p.Player == boss.Target) score *= .7f;
                if (score >= best) continue;
                best = score;
                nearest = p.Player;
            }
            return nearest;
        }

        internal ComponentPlayer AmmitTarget(ComponentAmmitChase beast)
        {
            if (!AuthorityWork() || !Hostile || duat == null || duat.AmmitId != beast.Entity.EntityId ||
                !InsideHall(duat, beast.m_componentCreature.ComponentBody.Position)) return null;
            var boss = FindBoss(duat.BossId);
            if (!InArena(boss) || !boss.Alive || !InsideHall(duat, boss.Position)) return null;
            var focus = boss.Target as ComponentPlayer;
            return ArenaParticipant(focus) ? focus : ArenaTarget(boss);
        }

        internal static bool FriendlyFire(ComponentHealth victim, ComponentCreature attacker)
        {
            if (victim?.Entity == null || attacker?.Entity == null) return false;
            return (attacker.Entity.FindComponent<ComponentAnubisChase>(false) != null &&
                    victim.Entity.FindComponent<ComponentAmmitChase>(false) != null) ||
                   (attacker.Entity.FindComponent<ComponentAmmitChase>(false) != null &&
                    victim.Entity.FindComponent<ComponentAnubisChase>(false) != null);
        }

        // AmmitId: zero = pending (including old saves), positive = native entity,
        // -1 = consumed. A missing or slain companion must never start a second wave.
        private void EnsureAmmit(DuatSession s, double now)
        {
            if (s.AmmitId != 0 || now < s.NextAmmitAttempt || !AuthorityWork() || !Hostile ||
                s != duat || s.Phase != DuatPhase.InDuat || s.Victory || s.Participants.Count == 0) return;
            s.NextAmmitAttempt = now + 1;
            Entity entity = null;
            try
            {
                if (!AmmitLanding(s, 8, out var at) && !AmmitLanding(s, -8, out at)) return;
                entity = DatabaseManager.CreateEntity(Project, "SCIEPortAmmit", true);
                var creature = entity.FindComponent<ComponentCreature>(true);
                creature.ComponentSpawn.SpawnDuration = 0f;
                SetBodyState(creature.ComponentBody, at, (float)Math.PI);
                Project.AddEntity(entity);
                if (!entity.IsAddedToProject || entity.EntityId == 0)
                    throw new InvalidOperationException("Missing Ammit entity or ID");
                s.AmmitId = entity.EntityId;
            }
            catch (Exception error)
            {
                if (entity != null && entity.IsAddedToProject)
                    s.AmmitId = entity.EntityId == 0 ? -1 : (int)entity.EntityId;
                else entity?.Dispose();
                s.NextAmmitAttempt = now + 10;
                Log.Warning("[SCIEPort:Duat] Ammit spawn failed: " + error.Message);
            }
        }

        private bool AmmitLanding(DuatSession s, int offset, out Vector3 at)
        {
            int x = s.AnchorX + DuatRules.BossX + offset;
            int y = DuatRules.BaseY + DuatRules.FeetY;
            int z = s.AnchorZ + DuatRules.BossZ + 6;
            at = new Vector3(x + .5f, y, z + .5f);
            Terrain cells = terrain.Terrain;
            for (int i = x - 1; i <= x + 1; i++)
            for (int j = z - 1; j <= z + 1; j++)
            {
                if (!ChunkValid(i, j) || !Solid(cells.GetCellValue(i, y - 1, j), 0) ||
                    cells.GetCellContents(i, y, j) != 0 || cells.GetCellContents(i, y + 1, j) != 0) return false;
            }
            var space = new BoundingBox(at - new Vector3(1.5f, 0, 1.5f), at + new Vector3(1.5f, 2, 1.5f));
            nearbyBodies.Clear();
            bodies.FindBodiesInArea(space.Min.XZ, space.Max.XZ, nearbyBodies);
            foreach (var body in nearbyBodies)
                if (space.Intersection(body.BoundingBox)) return false;
            return true;
        }

        internal void ForgetAmmit(ComponentAmmitChase beast)
        {
            ammits.Remove(beast);
            if (duat != null && duat.AmmitId == beast.Entity.EntityId) duat.AmmitId = -1;
        }

        private void RemoveStrayAmmits()
        {
            if (!AuthorityWork()) return;
            for (int i = ammits.Count - 1; i >= 0; i--)
            {
                var beast = ammits[i];
                if (duat != null && duat.AmmitId > 0 && duat.Phase == DuatPhase.InDuat && !duat.Victory &&
                    duat.AmmitId == beast.Entity.EntityId && InsideHall(duat, beast.m_componentCreature.ComponentBody.Position)) continue;
                if (beast.IsAddedToProject) Project.RemoveEntity(beast.Entity, true);
            }
        }
    }
}
