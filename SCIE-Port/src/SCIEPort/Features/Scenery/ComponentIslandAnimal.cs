#pragma warning disable CS1591
using Engine;
using Engine.Graphics;
using Game;
using Game.NetWork;
using GameEntitySystem;
using TemplatesDatabase;
using SCIEPort.Features.Creatures;

namespace SCIEPort.Features.Scenery
{
    public sealed class ComponentIslandBirdModel : ComponentCreatureModel
    {
        private int left, right, leftTip, rightTip;
        private float beat, pitch, bank, lastYaw;
        public override void SetModel(Model model)
        {
            base.SetModel(model);
            if (model == null) return;
            left = model.FindBone("WingL").Index;
            right = model.FindBone("WingR").Index;
            leftTip = model.FindBone("TipL").Index;
            rightTip = model.FindBone("TipR").Index;
        }

        public override void Update(float dt)
        {
            base.Update(dt);
            var body = m_componentCreature.ComponentBody;
            float yaw = body.Rotation.ToYawPitchRoll().X;
            float t = MathUtils.Saturate(dt * 8);
            pitch = MathUtils.Lerp(pitch, MathUtils.Clamp(body.Velocity.Y * .09f, -.85f, .5f), t);
            bank = MathUtils.Lerp(bank, MathUtils.Clamp(-.18f * MathUtils.Sin(yaw-lastYaw) / MathUtils.Max(.01f,dt), -.48f,.48f),t);
            lastYaw = yaw;
            beat = MathUtils.Remainder(beat + dt * (body.BoxSize.X < .5f ? 17 : 8), 2*MathUtils.PI);
        }

        public override void Animate()
        {
            base.Animate();
            if (Model == null) return;
            var body = m_componentCreature.ComponentBody;
            float live = 1 - DeathPhase;
            float amplitude = live * MathUtils.Clamp(.44f + pitch, .05f, .8f);
            float wing = amplitude * MathUtils.Sin(beat) + .17f;
            float tip = amplitude * .55f * MathUtils.Sin(beat-.7f);
            SetBoneTransform(Model.RootBone.Index, Matrix.CreateFromYawPitchRoll(body.Rotation.ToYawPitchRoll().X,
                live*pitch, live*bank + DeathPhase*1.5f) * Matrix.CreateTranslation(body.Position));
            SetBoneTransform(left, Matrix.CreateRotationZ(-wing));
            SetBoneTransform(right, Matrix.CreateRotationZ(wing));
            SetBoneTransform(leftTip, Matrix.CreateRotationZ(-tip));
            SetBoneTransform(rightTip, Matrix.CreateRotationZ(tip));
        }
    }

    public sealed class ComponentIslandAnimal : Component, IUpdateable
    {
        private ComponentCreature creature;
        private ComponentBody body;
        private ComponentLocomotion motion;
        private SubsystemTerrain terrain;
        private SubsystemPlayers players;
        private SubsystemTime clock;
        private Vector3? home;
        private Vector3 aim, order;
        private ComponentPlayer target;
        private double thinkAt, release, ready;
        private bool hawk, beast;
        private float angle;
        public UpdateOrder UpdateOrder => UpdateOrder.Default;

        public override void Load(ValuesDictionary values, IdToEntityMap map)
        {
            base.Load(values,map);
            creature = Entity.FindComponent<ComponentCreature>(true);
            body = Entity.FindComponent<ComponentBody>(true);
            motion = Entity.FindComponent<ComponentLocomotion>(true);
            terrain = Project.FindSubsystem<SubsystemTerrain>(true);
            players = Project.FindSubsystem<SubsystemPlayers>(true);
            clock = Project.FindSubsystem<SubsystemTime>(true);
            string name = Entity.ValuesDictionary.DatabaseObject.Name;
            hawk = name == IslandHabitat.Hawk;
            beast = name == IslandHabitat.Beast;
            if (values.ContainsKey("IslandHome")) home = values.GetValue<Vector3>("IslandHome");
        }

        public override void Save(ValuesDictionary values, EntityToIdMap map)
        {
            base.Save(values,map);
            if (home.HasValue) values.SetValue("IslandHome", home.Value);
        }

        public void Update(float dt)
        {
            if (CommonLib.WorkType == WorkType.Client || dt <= 0 || creature.ComponentHealth.Health <= 0) return;
            double now = clock.GameTime;
            if (!home.HasValue)
            {
                home = body.Position;
                ready = now + 5;
                angle = body.Rotation.ToYawPitchRoll().X;
            }
            if (now >= thinkAt)
            {
                thinkAt = now + (beast ? .2 : .16);
                if (beast) Walk(now);
                else Fly(now);
            }
            if (target != null) Dive(now);
            if (!beast) motion.FlyOrder = order;
            if (order.XZ.LengthSquared() < .001f) return;
            float turn = Vector2.Angle(body.Matrix.Forward.XZ, Vector2.Normalize(order.XZ));
            motion.TurnOrder = new Vector2(MathUtils.Clamp(turn,-1,1),0);
            if (beast && MathUtils.Abs(turn) < .42f) motion.WalkOrder = new Vector2(0,.61f);
        }

        private void Walk(double now)
        {
            // Follow the level gallery and refuse a step off its exposed ends.
            Vector3 delta = home.Value + Vector3.UnitX * (6f * MathUtils.Sin((float)(now*.15))) - body.Position;
            order = Vector3.Zero;
            if (delta.XZ.LengthSquared() < .35f) return;
            Vector2 dir = Vector2.Normalize(delta.XZ);
            var next = body.Position + new Vector3(dir.X,0,dir.Y) * 1.15f;
            int x = Terrain.ToCell(next.X), y = Terrain.ToCell(next.Y), z = Terrain.ToCell(next.Z);
            var map = terrain.Terrain;
            if (y < 2 || y > 252 || !LargeWildlifeHabitat.Ready(map,x,z)) return;
            int below = map.GetCellContents(x,y-1,z);
            if ((below == WindRockBlock.Index || below == SkyOreBlock.Index) &&
                map.GetCellContents(x,y,z) == 0 && map.GetCellContents(x,y+1,z) == 0)
                order = new Vector3(dir.X,0,dir.Y);
        }

        private void Fly(double now)
        {
            if (target != null) return;
            var pos = body.Position;
            Vector3 center = home.Value;
            if (hawk && now >= ready && pos.Y > center.Y-3)
            {
                foreach (var player in players.ComponentPlayers)
                {
                    if (!CanStrike(player) || Vector3.DistanceSquared(pos, player.ComponentBody.Position) > 23*23) continue;
                    target = player;
                    release = now + 1.2;
                    return;
                }
            }
            angle = MathUtils.Remainder(angle + (hawk ? .076f : .107f), MathUtils.PI*2);
            Vector3 goal = center + new Vector3(MathUtils.Cos(angle) * (hawk ? 10 : 6),
                MathUtils.Sin(angle*2), MathUtils.Sin(angle) * (hawk ? 13 : 5));
            int x = Terrain.ToCell(goal.X), z = Terrain.ToCell(goal.Z);
            if (!LargeWildlifeHabitat.Ready(terrain.Terrain,x,z)) goal = center;
            else goal.Y = MathUtils.Min(244, MathUtils.Max(goal.Y, terrain.Terrain.GetTopHeight(x,z)+3));
            if (!ClearPath(pos,goal)) goal = pos.Y < 244 ? pos + Vector3.UnitY*3 : center;
            Vector3 delta = goal-pos;
            order = delta / MathUtils.Max(6, delta.Length()) * (hawk ? .58f : .87f);
        }

        private bool ClearPath(Vector3 start, Vector3 end) =>
            (start-end).LengthSquared() < .0001f || !terrain.Raycast(start,end,false,true,
                (v, d) => BlocksManager.Blocks[Terrain.ExtractContents(v)].IsCollidable_(v)).HasValue;

        internal static bool InRange(GameMode mode, Vector3 home, Vector3 point)
            => mode != GameMode.Creative && mode != GameMode.Harmless &&
                point.Y >= home.Y-15 && point.Y <= home.Y+7 && (point.XZ-home.XZ).LengthSquared() <= 32*32;

        private bool CanStrike(ComponentPlayer player)
            => player.IsAddedToProject && player.Project == Project && player.ComponentHealth.Health > 0 &&
                InRange(terrain.SubsystemGameInfo.WorldSettings.GameMode,home.Value,player.ComponentBody.Position) &&
                ClearPath(body.BoundingBox.Center(),player.ComponentBody.BoundingBox.Center());

        private void Dive(double now)
        {
            if (!CanStrike(target) || now > release + 2.6) { Recover(now); return; }
            if (now < release)
            {
                // Rise before committing. The target position stays fixed during the dive.
                aim = target.ComponentBody.BoundingBox.Center();
                order = new Vector3(0,.17f,0);
                return;
            }
            Vector3 center = body.BoundingBox.Center();
            Vector3 contact = target.ComponentBody.BoundingBox.Center();
            if (Vector3.DistanceSquared(center,contact) < 1.55f*1.55f)
            {
                var victim = target.ComponentBody;
                Recover(now);
                Vector3 strike = contact-center;
                ComponentMiner.AttackBody(victim,creature,contact,
                    strike.LengthSquared() > .001f ? Vector3.Normalize(strike) : -Vector3.UnitY,5f,true);
                return;
            }
            Vector3 delta = aim-center;
            if (delta.LengthSquared() < 1 || !ClearPath(center,aim) || center.Y < home.Value.Y-14)
            { Recover(now); return; }
            order = Vector3.Normalize(delta);
        }

        private void Recover(double now)
        {
            target = null;
            order = Vector3.UnitY * .72f;
            thinkAt = now + .56;
            ready = now + 7;
        }
    }
}
