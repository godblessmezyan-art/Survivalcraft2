using System.Collections.Generic;
using Engine;
using Game;
using Game.NetWork;
using TemplatesDatabase;

namespace SCIEPort.Features.Tanks
{
    /// <summary>Tracks authoritative tank shells from launch to their first physical impact.</summary>
    public sealed class SubsystemTankShellBlockBehavior : SubsystemBlockBehavior
    {
        private sealed class Shot
        {
            public object Source;
            public PlayerData Driver;
        }

        private readonly Dictionary<Projectile, Shot> m_active = new Dictionary<Projectile, Shot>();
        private SubsystemProjectiles m_projectiles;
        private SubsystemExplosions m_explosions;
        private SubsystemBodies m_bodies;

        // Tanks.csv registers this behavior by name. x25 appends HandledBlocks to
        // the CSV registrations, so adding 926 here would deliver every hit twice.
        /// <inheritdoc />
        public override int[] HandledBlocks => new int[0];

        /// <inheritdoc />
        public override void Load(ValuesDictionary valuesDictionary)
        {
            base.Load(valuesDictionary);
            m_projectiles = Project.FindSubsystem<SubsystemProjectiles>(true);
            m_explosions = Project.FindSubsystem<SubsystemExplosions>(true);
            m_bodies = Project.FindSubsystem<SubsystemBodies>(true);
            m_projectiles.ProjectileRemoved += OnProjectileRemoved;
        }

        /// <inheritdoc />
        public override void Dispose()
        {
            if (m_projectiles != null) m_projectiles.ProjectileRemoved -= OnProjectileRemoved;
            m_active.Clear();
            base.Dispose();
        }

        internal bool HasActiveShell(object source)
        {
            foreach (Shot shot in m_active.Values)
                if (shot.Source == source) return true;
            return false;
        }

        internal bool TryFire(object source, ComponentPlayer player, ComponentBody tank,
            Vector3 pivot, Vector3 muzzle, Vector3 direction)
        {
            if (CommonLib.WorkType != WorkType.Local && CommonLib.WorkType != WorkType.Server) return false;

            // Native flight starts checking at the projectile tip. Sweep the skipped
            // segment too, or moving the spawn outside the chassis can skip a wall.
            Block shellBlock = BlocksManager.Blocks[TankShellBlock.Index];
            Vector3 tip = muzzle + direction * shellBlock.ProjectileTipOffset;
            TerrainRaycastResult? terrainHit = SubsystemTerrain.Raycast(pivot, tip, false, true,
                (value, distance) => BlocksManager.Blocks[Terrain.ExtractContents(value)].IsCollidable);
            BodyRaycastResult? bodyHit = m_bodies.Raycast(pivot, tip, TankRules.ProjectileBodyInflation,
                (body, distance) => body != tank && body != player.ComponentBody);
            if (terrainHit.HasValue || bodyHit.HasValue)
            {
                bool hitBody = bodyHit.HasValue && (!terrainHit.HasValue || bodyHit.Value.Distance < terrainHit.Value.Distance);
                Vector3 impact = hitBody ? bodyHit.Value.HitPoint() : CellCenter(terrainHit.Value.CellFace);
                if (player.PlayerStats != null)
                {
                    player.PlayerStats.RangedAttacks++;
                    if (hitBody) player.PlayerStats.RangedHits++;
                }
                ExplodeShell(player.PlayerData, impact);
                return true;
            }

            // AddProjectile queues the native Add variant of packet 28. Both peers
            // keep this muzzle and the driver's ID, without hand-weapon relocation.
            Projectile shell = m_projectiles.AddProjectile(Terrain.MakeBlockValue(TankShellBlock.Index),
                muzzle, direction * TankRules.ShellSpeed, Vector3.Zero, player);
            if (shell == null) return false;
            shell.ProjectileStoppedAction = ProjectileStoppedAction.Disappear;
            m_active.Add(shell, new Shot { Source = source, Driver = player.PlayerData });
            return true;
        }

        private void OnProjectileRemoved(Projectile projectile)
        {
            m_active.Remove(projectile);
        }

        /// <inheritdoc />
        public override bool OnHitAsProjectile(CellFace? cellFace, ComponentBody hitBody, WorldItem worldItem)
        {
            Projectile projectile = worldItem as Projectile;
            Shot shot;
            if ((!cellFace.HasValue && hitBody == null) || projectile == null ||
                !m_active.TryGetValue(projectile, out shot)) return true;
            m_active.Remove(projectile);
            projectile.ToRemove = true;
            ExplodeShell(shot.Driver, GetImpactPosition(projectile, cellFace, hitBody));
            return true;
        }

        private Vector3 GetImpactPosition(Projectile projectile, CellFace? cellFace, ComponentBody hitBody)
        {
            if (hitBody == null) return CellCenter(cellFace.Value);
            if (projectile.Velocity.LengthSquared() < .0001f)
                return cellFace.HasValue ? CellCenter(cellFace.Value) : hitBody.BoundingBox.Center();

            // x25 calls block behaviors before choosing the nearer of its terrain
            // and body rays, and before advancing projectile.Position for the frame.
            Vector3 direction = Vector3.Normalize(projectile.Velocity);
            Ray3 tipRay = new Ray3(projectile.Position + direction * BlocksManager.Blocks[TankShellBlock.Index].ProjectileTipOffset, direction);
            BoundingBox bounds = hitBody.BoundingBox;
            bounds.Min -= new Vector3(TankRules.ProjectileBodyInflation);
            bounds.Max += new Vector3(TankRules.ProjectileBodyInflation);
            float? bodyDistance = tipRay.Intersection(bounds);
            if (!bodyDistance.HasValue)
                return cellFace.HasValue ? CellCenter(cellFace.Value) : hitBody.BoundingBox.Center();
            if (cellFace.HasValue)
            {
                CellFace cell = cellFace.Value;
                int value = SubsystemTerrain.Terrain.GetCellValue(cell.X, cell.Y, cell.Z);
                Block block = BlocksManager.Blocks[Terrain.ExtractContents(value)];
                Ray3 localRay = new Ray3(tipRay.Position - new Vector3(cell.X, cell.Y, cell.Z), direction);
                int boxIndex;
                BoundingBox nearestBox;
                float? terrainDistance = block.Raycast(localRay, SubsystemTerrain, value, false, out boxIndex, out nearestBox);
                if (terrainDistance.HasValue && terrainDistance.Value <= bodyDistance.Value) return CellCenter(cell);
            }
            return tipRay.Position + direction * bodyDistance.Value;
        }

        private static Vector3 CellCenter(CellFace cell)
        {
            return new Vector3(cell.X + .5f, cell.Y + .5f, cell.Z + .5f);
        }

        private void ExplodeShell(PlayerData driver, Vector3 impact)
        {
            m_explosions.AddExplosion(Terrain.ToCell(impact.X), Terrain.ToCell(impact.Y), Terrain.ToCell(impact.Z),
                TankRules.ShellExplosionPressure, false, false, driver);
        }
    }
}
