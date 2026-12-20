#pragma warning disable CS1591
using System.Collections.Generic;
using Engine;
using Game;
using Game.NetWork;
using GameEntitySystem;
using SCIEPort.Features.PixelFx;
using TemplatesDatabase;

namespace SCIEPort.Features.Creatures
{
    public sealed partial class SubsystemAnubis : Subsystem, IUpdateable, IDrawable
    {
        internal readonly List<ComponentAnubisChase> Bosses = new List<ComponentAnubisChase>();
        private readonly Queue<AnubisPackage> incoming = new Queue<AnubisPackage>();
        private readonly DynamicArray<ComponentBody> nearbyBodies = new DynamicArray<ComponentBody>();
        private const int BoltLimit = 24;
        private readonly List<Bolt> bolts = new List<Bolt>(BoltLimit);
        private readonly Dictionary<Entity, AnubisHud> displays = new Dictionary<Entity, AnubisHud>();
        private SubsystemTerrain terrain;
        private SubsystemBodies bodies;
        private SubsystemTime time;
        private SubsystemGameInfo game;
        private struct Bolt
        {
            internal ComponentAnubisChase Owner;
            internal Vector3 Position, Direction;
            internal float Remaining;
        }

        public UpdateOrder UpdateOrder => UpdateOrder.Default;
        // Creative precedes Harmless in SCNET. Player invulnerability belongs to ComponentHealth.
        internal bool Hostile => game.WorldSettings.GameMode != GameMode.Harmless;
        private bool Alive(ComponentCreature creature) => creature != null && creature.Project == Project &&
            creature.IsAddedToProject && creature.ComponentBody != null && creature.ComponentHealth?.Health > 0f;

        internal bool IsLivingTarget(ComponentCreature creature, ComponentCreature owner) =>
            creature != owner && Alive(creature) && (!(creature is ComponentPlayer) || Hostile) &&
            creature.Entity.FindComponent<ComponentAmmitChase>(false) == null;

        internal bool DuatInProgress => duat != null || duatSaved != null;

        public override void Load(ValuesDictionary values)
        {
            base.Load(values);
            terrain = Project.FindSubsystem<SubsystemTerrain>(true);
            bodies = Project.FindSubsystem<SubsystemBodies>(true);
            time = Project.FindSubsystem<SubsystemTime>(true);
            game = Project.FindSubsystem<SubsystemGameInfo>(true);
            LoadDuat(values);
        }

        public override void Save(ValuesDictionary values)
        {
            base.Save(values);
            SaveDuat(values);
        }

        internal void Receive(AnubisPackage message)
        {
            lock (incoming)
                if (incoming.Count < 96) incoming.Enqueue(message);
        }

        internal void Forget(ComponentAnubisChase boss)
        {
            ForgetBossDuat(boss);
            Bosses.Remove(boss);
            for (int i = bolts.Count - 1; i >= 0; i--)
                if (bolts[i].Owner == boss) bolts.RemoveAt(i);
        }

        private static bool Solid(int value, float distance) =>
            BlocksManager.Blocks[Terrain.ExtractContents(value)].IsCollidable_(value);

        internal bool Clear(Vector3 start, Vector3 end) =>
            Vector3.DistanceSquared(start, end) < .0001f || !terrain.Raycast(start, end, false, true, Solid).HasValue;

        internal void Launch(ComponentAnubisChase boss, Vector3 start, Vector3 point, bool fan)
        {
            if (bolts.Count + (fan ? 3 : 1) > BoltLimit || Vector3.DistanceSquared(start, point) < .04f) return;
            Vector3 direction = Vector3.Normalize(point - start);
            int spread = fan ? 1 : 0;
            for (int i = -spread; i <= spread; i++)
                bolts.Add(new Bolt
                {
                    Owner = boss, Position = start, Remaining = 32,
                    Direction = Vector3.Transform(direction, Matrix.CreateRotationY(i * .19f))
                });
        }

        internal void Burst(ComponentAnubisChase boss, uint serial, Vector3 point, bool rage)
        {
            ArtifactSpriteFx.Anubis(Project, boss.Entity.EntityId, serial, point, time.GameTime, rage);
            if (rage || CommonLib.WorkType == WorkType.Client || !Hostile) return;
            nearbyBodies.Clear();
            bodies.FindBodiesAroundPoint(point.XZ, ComponentAnubisChase.Radius, nearbyBodies);
            foreach (ComponentBody body in nearbyBodies)
            {
                ComponentCreature target = body.Entity.FindComponent<ComponentCreature>(false);
                if (!IsLivingTarget(target, boss.m_componentCreature) || target.ComponentBody != body) continue;
                Vector3 center = body.BoundingBox.Center();
                if ((body.Position.XZ - point.XZ).LengthSquared() <= ComponentAnubisChase.Radius * ComponentAnubisChase.Radius &&
                    MathUtils.Abs(body.Position.Y - point.Y) <= 1.8f && Clear(point, center))
                    ComponentMiner.AttackBody(body, boss.m_componentCreature, center, Vector3.UnitY, 22f, false);
            }
            nearbyBodies.Clear();
        }

        public void Update(float dt)
        {
            UpdateDuat(dt);
            bool client = CommonLib.WorkType == WorkType.Client;
            if (client)
            {
                lock (incoming)
                {
                    while (incoming.Count > 0)
                    {
                        var p = incoming.Dequeue();
                        foreach (ComponentAnubisChase boss in Bosses)
                            if (boss.Entity.EntityId == p.Boss)
                            {
                                boss.Apply(p.Serial, p.Action, p.Point, p.Health, p.Origin);
                                break;
                            }
                    }
                }
                foreach (ComponentAnubisChase boss in Bosses)
                    if (time.GameTime > boss.ReleaseAt + .25) boss.Spell = 0;
            }
            if (dt <= 0) return;
            for (int i = bolts.Count - 1; i >= 0; i--)
            {
                Bolt bolt = bolts[i];
                if (!bolt.Owner.Alive || !Hostile || !Step(ref bolt, dt, client)) bolts.RemoveAt(i);
                else bolts[i] = bolt;
            }
        }

        private bool Step(ref Bolt bolt, float dt, bool client)
        {
            float length = MathUtils.Min(bolt.Remaining, dt * 19f);
            Vector3 end = bolt.Position + bolt.Direction * length;
            if (end.Y < 0 || end.Y >= 256 ||
                !LargeWildlifeHabitat.Ready(terrain.Terrain, Terrain.ToCell(end.X), Terrain.ToCell(end.Z))) return false;
            var owner = bolt.Owner.m_componentCreature;
            var wall = terrain.Raycast(bolt.Position, end, false, true, Solid);
            var hit = bodies.Raycast(bolt.Position, end, .12f, (body, _) =>
                body != owner.ComponentBody && body.Entity.FindComponent<ComponentAmmitChase>(false) == null);
            if (!client && hit.HasValue && (!wall.HasValue || hit.Value.Distance < wall.Value.Distance))
            {
                ComponentBody body = hit.Value.ComponentBody;
                ComponentCreature target = body.Entity.FindComponent<ComponentCreature>(false);
                if (IsLivingTarget(target, owner))
                    ComponentMiner.AttackBody(body, owner, bolt.Position + bolt.Direction * hit.Value.Distance, bolt.Direction, 14f, false);
            }
            if (wall.HasValue || hit.HasValue) return false;
            bolt.Position = end;
            bolt.Remaining -= length;
            return bolt.Remaining > 0;
        }

        internal ComponentAnubisChase Nearest(Vector3 position)
        {
            float range = InsideDuatRealm(position.X, position.Y, position.Z) ? ArenaRange : ComponentAnubisChase.PursuitRange;
            float best = range * range;
            ComponentAnubisChase nearest = null;
            foreach (var boss in Bosses)
            {
                if (!boss.Alive || boss.EngagedUntil <= time.GameTime) continue;
                float distance = Vector3.DistanceSquared(position, boss.Position);
                if (distance > best) continue;
                nearest = boss;
                best = distance;
            }
            return nearest;
        }

        internal void UpdateHud(ComponentGui gui)
        {
            UpdateDuatOverlay(gui);
            var player = gui.m_componentPlayer;
            displays.TryGetValue(player.Entity, out var hud);
            bool visible = (Bosses.Count > 0 || ammits.Count > 0) && Hostile && Alive(player) &&
                (CommonLib.WorkType == WorkType.Local || player.PlayerData.IsMainPlayer) &&
                gui.ControlsContainerWidget?.IsVisibleGlobal == true && gui.ModalPanelWidget == null &&
                !DialogsManager.HasDialogs(player.GuiWidget);
            var boss = visible ? Nearest(player.ComponentBody.Position) : null;
            ComponentAmmitChase beast = null;
            if (visible && ammits.Count > 0 && IsPlayerInDuat(player) &&
                (CommonLib.WorkType == WorkType.Client ? !duatClientVictory : ArenaParticipant(player)))
            {
                foreach (var candidate in ammits)
                    if (candidate.Alive && Vector3.DistanceSquared(candidate.Position, player.ComponentBody.Position) <= ArenaRange * ArenaRange)
                    {
                        beast = candidate;
                        break;
                    }
            }
            if (boss == null && beast == null)
            {
                hud?.Hide();
                return;
            }
            if (hud == null) displays.Add(player.Entity, hud = new AnubisHud(gui));
            hud.Show(gui, boss, beast, time.GameTime);
        }

        public override void OnEntityRemoved(Entity entity)
        {
            RemoveDuatOverlay(entity);
            if (displays.TryGetValue(entity, out var hud))
            {
                hud.Remove();
                displays.Remove(entity);
            }
            base.OnEntityRemoved(entity);
        }

        public override void Dispose()
        {
            DisposeDuat();
            foreach (var hud in displays.Values) hud.Remove();
            displays.Clear();
            Bosses.Clear();
            bolts.Clear();
            lock (incoming) incoming.Clear();
            base.Dispose();
        }
    }
}
