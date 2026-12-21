#pragma warning disable CS1591
using System;
using System.Collections.Generic;
using Engine;
using Game;
using Game.NetWork;
using GameEntitySystem;
using TemplatesDatabase;

namespace SCIEPort.Features.Creatures
{
    public sealed partial class SubsystemAnubis
    {
        private enum DuatPhase : byte
        {
            None = 0,
            Opening = 1,
            Loading = 2,
            InDuat = 3,
            Returning = 4
        }

        private sealed class DuatParticipant
        {
            internal Guid Guid;
            internal ComponentPlayer Player;
            internal Client Client;
            internal Guid ClientGuid;
            internal bool Local;
            internal Vector3 Origin;
            internal float OriginYaw;
            internal Vector3 Landing;
            internal float LandingYaw;
            internal bool Prepared;
            internal bool PrepareSent;
            internal bool CommitSent;
            internal bool Ready;
            internal bool Committed;
            internal uint PrepareSerial;
            internal uint CommitSerial;
            internal double NextPrepare;
            internal double NextCommit;
            internal DuatChunkLease ReturnLease;
        }

        private struct DuatLoot
        {
            internal int Value;
            internal int Count;
        }

        private struct DuatEdit
        {
            internal int X, Y, Z, Before, After;
        }

        private sealed class DuatSession
        {
            internal DuatPhase Phase;
            internal ushort BossId;
            internal int AmmitId;
            internal double NextAmmitAttempt;
            internal Vector3 BossOrigin;
            internal float BossOriginYaw;
            internal int AnchorX, AnchorZ;
            internal double PhaseStart;
            internal double Deadline;
            internal double CommitDeadline;
            internal double ReturnDeadline;
            internal double VictoryStart;
            internal double EmptySince;
            internal bool EmptyTimer;
            internal bool CommitStarted;
            internal bool PreparedAll;
            internal bool ReturnPrepared;
            internal bool ReturnCommitStarted;
            internal bool RepairDone;
            internal int RepairChunk;
            internal int RepairCell;
            internal int Applied;
            internal readonly List<DuatEdit> Edits = new List<DuatEdit>();
            internal bool LootCaptured;
            internal bool LootSpawned;
            internal bool LootPointSet;
            internal Vector3 LootAt;
            internal bool BossDeathSeen;
            internal bool BossRemoved;
            internal bool Victory;
            internal double NextVictoryNotice;
            internal bool ExitRequested;
            internal DuatChunkLease DuatLease;
            internal DuatChunkLease BossLease;
            internal readonly List<DuatParticipant> Participants = new List<DuatParticipant>();
            internal readonly List<DuatLoot> Loot = new List<DuatLoot>();
        }

        private struct DuatSavedParticipant
        {
            internal string Guid;
            internal Vector3 Origin;
            internal float Yaw;
        }

        private sealed class DuatSaved
        {
            internal ValuesDictionary Records;
            internal DuatPhase Phase;
            internal int AnchorX, AnchorZ;
            internal ushort BossId;
            internal int AmmitId;
            internal Vector3 BossOrigin;
            internal float BossOriginYaw;
            internal readonly List<DuatSavedParticipant> Participants = new List<DuatSavedParticipant>();
            internal readonly List<DuatLoot> Loot = new List<DuatLoot>();
        }

        private sealed class DuatPresentation
        {
            internal int Mode;
            internal double Start;
            internal double ReleasedAt = -1;
        }

        private sealed class DuatRetiredLease
        {
            internal DuatChunkLease Lease;
            internal double Until;
        }

        private struct DuatClientReply
        {
            internal DuatPackage Packet;
            internal ComponentPlayer Player;
            internal Client From;
        }

        private DuatSession duat;
        private DuatSession duatRollback;
        private DuatSaved duatSaved;
        private double duatRetryAt;
        private string lastDuatDeny = "";
        private double lastDuatDenyAt;
        private uint duatSerial;
        private readonly object duatInboxLock = new object();
        private readonly Queue<DuatPackage> duatServerOutbox = new Queue<DuatPackage>();
        private readonly Queue<DuatClientReply> duatClientReplies = new Queue<DuatClientReply>();
        private readonly List<DuatRetiredLease> duatRetired = new List<DuatRetiredLease>();
        private readonly Dictionary<Entity, DuatPresentation> duatPresentations = new Dictionary<Entity, DuatPresentation>();
        private readonly Dictionary<Entity, DuatOverlay> duatOverlays = new Dictionary<Entity, DuatOverlay>();
        private readonly HashSet<Entity> duatVictoryPromptLogged = new HashSet<Entity>();
        private float duatSkyBlend;

        // Client-side transfer state (WorkType.Client only; local authority players use presentations only).
        private uint duatClientSerial;
        private uint duatClientPrepareSerial;
        private uint duatClientCommitSerial;
        private bool duatClientActive;
        private bool duatClientInDuat;
        private byte duatClientPhase;
        private int duatClientAnchorX, duatClientAnchorZ;
        private ushort duatClientBoss, duatClientCaster;
        private Vector3 duatClientOrigin, duatClientTarget;
        private float duatClientOriginYaw, duatClientTargetYaw;
        private bool duatClientReadySent;
        private bool duatClientCommitted;
        private int duatClientMode;
        private double duatClientNextReady;
        private bool duatClientVictory;
        private bool duatClientExitSent;
        private double duatClientExitNext;
        private uint duatClientExitSerial;
        private DuatChunkLease duatClientLease;
        private double duatClientLeaseUntil;

        internal float LocalSkyBlend => duatSkyBlend;

        private static bool AuthorityWork()
        {
            return DuatRules.Authority(CommonLib.WorkType == WorkType.Local, CommonLib.WorkType == WorkType.Server);
        }

        internal static bool PlayerInDuat(ComponentPlayer player)
        {
            if (player == null || player.Project == null) return false;
            return player.Project.FindSubsystem<SubsystemAnubis>(false)?.IsPlayerInDuat(player) == true;
        }

        private bool ActiveDuatAnchor(out int anchorX, out int anchorZ)
        {
            if (duat != null)
            {
                anchorX = duat.AnchorX;
                anchorZ = duat.AnchorZ;
                return true;
            }
            if (duatSaved != null)
            {
                anchorX = duatSaved.AnchorX;
                anchorZ = duatSaved.AnchorZ;
                return true;
            }
            if ((duatClientActive || duatClientInDuat) && duatClientAnchorX != 0 && duatClientAnchorZ != 0)
            {
                anchorX = duatClientAnchorX;
                anchorZ = duatClientAnchorZ;
                return true;
            }
            anchorX = 0;
            anchorZ = 0;
            return false;
        }

        internal bool InsideDuatRealm(float x, float y, float z)
        {
            if (game == null || !DuatRules.Finite(x) || !DuatRules.Finite(y) || !DuatRules.Finite(z)) return false;
            if (ActiveDuatAnchor(out int ax, out int az) && DuatRules.InsideVolume(ax, az, x, y, z)) return true;
            DuatRules.Anchor(game.WorldSeed, out ax, out az);
            if (DuatRules.InsideVolume(ax, az, x, y, z)) return true;
            DuatRules.LegacyAnchor(game.WorldSeed, out ax, out az);
            return DuatRules.InsideVolume(ax, az, x, y, z);
        }

        internal bool IsPlayerInDuat(ComponentPlayer player)
        {
            if (player == null || player.ComponentBody == null || game == null) return false;
            if (player.Project != Project) return false;
            Vector3 pos = player.ComponentBody.Position;
            return InsideDuatRealm(pos.X, pos.Y, pos.Z);
        }

        internal bool BlocksSleep(ComponentPlayer player)
        {
            return IsPlayerInDuat(player);
        }

        internal bool LocksInput(ComponentPlayer player)
        {
            if (player == null) return false;
            if (CommonLib.WorkType == WorkType.Client)
                return duatClientActive && duatClientPhase != DuatRules.PhaseInDuat && duatClientPhase != DuatRules.PhaseNone;
            if (duat != null && (duat.Phase == DuatPhase.Opening || duat.Phase == DuatPhase.Loading ||
                duat.Phase == DuatPhase.Returning))
            {
                DuatParticipant found = FindParticipant(player);
                return found != null && found.Local;
            }
            return false;
        }

        internal bool ProtectsBoss(ComponentHealth health)
        {
            if (health == null || health.Entity == null || duat == null) return false;
            if (duat.Phase != DuatPhase.Opening && duat.Phase != DuatPhase.Loading) return false;
            if (health.Entity.EntityId != duat.BossId) return false;
            return health.Entity.FindComponent<ComponentAnubisChase>(false) != null;
        }

        internal bool IsBossTransit(ComponentAnubisChase boss)
        {
            return boss != null && duat != null && duat.BossId == boss.Entity.EntityId &&
                (duat.Phase == DuatPhase.Opening || duat.Phase == DuatPhase.Loading);
        }

        internal bool SameDuatRealm(ComponentAnubisChase boss, ComponentCreature target)
        {
            if (boss == null || target == null || target.ComponentBody == null || game == null) return true;
            Vector3 a = boss.Position, b = target.ComponentBody.Position;
            bool bossIn = InsideDuatRealm(a.X, a.Y, a.Z);
            bool targetIn = InsideDuatRealm(b.X, b.Y, b.Z);
            return bossIn == targetIn;
        }

        private static float YawOf(Quaternion rotation)
        {
            Vector3 forward = Matrix.CreateFromQuaternion(rotation).Forward;
            return MathUtils.Atan2(-forward.X, -forward.Z);
        }

        private static void SetBodyState(ComponentBody body, Vector3 at, float yaw)
        {
            if (body == null) return;
            Quaternion rotation = Quaternion.CreateFromAxisAngle(Vector3.UnitY, yaw);
            body.Position = at;
            body.Velocity = Vector3.Zero;
            body.Rotation = rotation;
            body.netPosition = new NetPosition(at);
            body.netVelocity = new NetVelocity(Vector3.Zero);
            body.netRotation = new NetRotation(rotation);
            body.SendPosition = at;
            body.SendVelocity = Vector3.Zero;
        }

        private static void DetachRider(ComponentPlayer player)
        {
            if (player == null || player.ComponentBody == null) return;
            if (player.ComponentBody.ParentBody != null) player.ComponentBody.ParentBody = null;
            ComponentRider rider = player.Entity.FindComponent<ComponentRider>(false);
            if (rider != null)
            {
                rider.m_isAnimating = false;
                rider.m_isDismounting = false;
                rider.m_animationTime = 0f;
                rider.m_targetPositionOffset = Vector3.Zero;
            }
        }

        private static void SetPlayerPosition(ComponentPlayer player, Vector3 at, float yaw, bool detach)
        {
            if (player == null || player.ComponentBody == null) return;
            if (detach) DetachRider(player);
            SetBodyState(player.ComponentBody, at, yaw);
        }

        private static bool DuatBlocksPresent()
        {
            try
            {
                return BlocksManager.Blocks[DuatStoneBlock.Index] is DuatStoneBlock &&
                    BlocksManager.Blocks[DuatBrickBlock.Index] is DuatBrickBlock &&
                    BlocksManager.Blocks[DuatLightBlock.Index] is DuatLightBlock &&
                    BlocksManager.Blocks[DuatRiverBlock.Index] is DuatRiverBlock &&
                    BlocksManager.Blocks[DuatReedBlock.Index] is DuatReedBlock &&
                    BlocksManager.Blocks[DuatAltarBlock.Index] is DuatAltarBlock &&
                    BlocksManager.Blocks[DuatGateGlyphBlock.Index] is DuatGateGlyphBlock &&
                    BlocksManager.Blocks[DuatScaleBlock.Index] is DuatScaleBlock;
            }
            catch
            {
                return false;
            }
        }

        private uint NextDuatSerial()
        {
            unchecked
            {
                duatSerial++;
                if (duatSerial == 0) duatSerial = 1;
                return duatSerial;
            }
        }

        private DuatParticipant FindParticipant(ComponentPlayer player)
        {
            if (duat == null || player == null) return null;
            foreach (DuatParticipant p in duat.Participants)
                if (p.Player == player || p.Guid == player.PlayerGuid) return p;
            return null;
        }

        private ComponentAnubisChase FindBoss(ushort id)
        {
            if (id == 0) return null;
            foreach (ComponentAnubisChase boss in Bosses)
                if (boss != null && boss.Entity != null && boss.Entity.EntityId == id) return boss;
            return null;
        }

        private bool DenyDuat(string reason)
        {
            double now = time != null ? time.GameTime : 0;
            if (reason != lastDuatDeny || now - lastDuatDenyAt >= 5.0)
            {
                lastDuatDeny = reason;
                lastDuatDenyAt = now;
                Log.Warning("[SCIEPort:Duat] Trigger unavailable: " + reason);
            }
            return false;
        }

        internal bool TryOpenDuat(ComponentAnubisChase boss)
        {
            if (time != null && time.GameTime < duatRetryAt) return false;
            if (!AuthorityWork()) return DenyDuat("work=" + CommonLib.WorkType);
            if (!Hostile) return DenyDuat("game mode=" + game.WorldSettings.GameMode);
            if (duat != null || duatSaved != null || duatRollback != null) return false;
            if (boss == null || !boss.Alive) return DenyDuat("boss unavailable");
            if (!DuatBlocksPresent()) return DenyDuat("Duat blocks missing");
            DuatRules.Anchor(game.WorldSeed, out int anchorX, out int anchorZ);
            var session = new DuatSession
            {
                BossId = boss.Entity.EntityId,
                AnchorX = anchorX,
                AnchorZ = anchorZ,
                Phase = DuatPhase.Opening,
                PhaseStart = time.GameTime
            };
            ComponentBody bossBody = boss.m_componentCreature?.ComponentBody;
            if (bossBody != null)
            {
                session.BossOrigin = bossBody.Position;
                session.BossOriginYaw = YawOf(bossBody.Rotation);
            }
            var participants = new List<DuatParticipant>();
            var seen = new HashSet<Guid>();
            foreach (ComponentPlayer p in players.ComponentPlayers)
            {
                if (participants.Count >= DuatRules.MaxParticipants) break;
                if (!PlayerAlive(p) || p.ComponentBody == null || p.PlayerData == null || !p.PlayerData.IsReadyForPlaying) continue;
                if (p.PlayerGuid == Guid.Empty || !seen.Add(p.PlayerGuid)) continue;
                bool local = p.PlayerData.IsMainPlayer;
                Client client = local ? null : p.PlayerData.Client;
                if (!local && (client == null || client.State < ClientState.ProjectLoaded)) continue;
                if (p.ComponentSleep != null && p.ComponentSleep.IsSleeping)
                {
                    try { p.ComponentSleep.WakeUp(); }
                    catch { p.ComponentSleep.m_sleepStartTime = null; }
                }
                DetachRider(p);
                Vector3 origin = p.ComponentBody.Position;
                float yaw = YawOf(p.ComponentBody.Rotation);
                DuatRules.LandingSlot(participants.Count, out int lx, out int lz);
                participants.Add(new DuatParticipant
                {
                    Guid = p.PlayerGuid,
                    Player = p,
                    Client = client,
                    ClientGuid = client != null ? client.GUID : Guid.Empty,
                    Local = local,
                    Origin = origin,
                    OriginYaw = yaw,
                    Landing = new Vector3(anchorX + lx + .5f, DuatRules.BaseY + DuatRules.FeetY, anchorZ + lz + .5f),
                    LandingYaw = 0f,
                    Ready = local
                });
            }
            if (participants.Count == 0) return DenyDuat("no alive participants");
            if (!DuatChunkLease.TryCreate(terrain.TerrainUpdater, new Vector2(anchorX + 40f, anchorZ + 40f), out session.DuatLease))
                return DenyDuat("chunk lease unavailable at " + anchorX + "," + anchorZ);
            if (!DuatChunkLease.TryCreate(terrain.TerrainUpdater, new Vector2(session.BossOrigin.X, session.BossOrigin.Z), out session.BossLease))
                Log.Warning("[SCIEPort:Duat] Boss origin chunk lease unavailable");
            session.Participants.AddRange(participants);
            duat = session;
            lastDuatDeny = "";
            boss.ClearSpellsForDuat();
            for (int i = bolts.Count - 1; i >= 0; i--)
                if (bolts[i].Owner == boss) bolts.RemoveAt(i);
            foreach (DuatParticipant p in session.Participants)
            {
                if (p.Local) ShowDuatPresentation(p.Player, DuatRules.PresentEntry, time.GameTime);
                else SendDuatPacket(p, DuatRules.KindBegin, DuatPhase.Opening, p.Landing, p.LandingYaw, out _);
            }
            Log.Warning("[SCIEPort:Duat] Opened by boss " + session.BossId + " for " + session.Participants.Count +
                " player(s) at " + anchorX + "," + anchorZ);
            return true;
        }

        private void SendDuatPacket(DuatParticipant p, byte kind, DuatPhase phase, Vector3 point, float yaw, out uint serial)
        {
            serial = NextDuatSerial();
            if (p == null || duat == null) return;
            if (p.Local)
            {
                if (kind == DuatRules.KindCancel) ReleaseDuatPresentation(p.Player, time.GameTime);
                return;
            }
            if (p.Client == null || CommonLib.WorkType != WorkType.Server) return;
            var packet = new DuatPackage
            {
                Sequence = serial, Kind = kind, Phase = (byte)phase,
                Caster = p.Player != null ? p.Player.Entity.EntityId : (ushort)0,
                Boss = duat.BossId, AnchorX = duat.AnchorX, AnchorZ = duat.AnchorZ,
                Point = point, Yaw = yaw, To = p.Client
            };
            try { CommonLib.Net?.QueuePackage(packet); }
            catch (Exception error) { Log.Warning("[SCIEPort:Duat] Packet send failed: " + error.GetType().Name); }
        }

        internal void ReceiveDuatFromServer(DuatPackage packet)
        {
            if (packet == null) return;
            DuatPackage copy = packet.CopyFields();
            lock (duatInboxLock)
            {
                if (duatServerOutbox.Count >= 64) return;
                duatServerOutbox.Enqueue(copy);
            }
        }

        internal void ReceiveDuatFromClient(DuatPackage packet, ComponentPlayer player, Client from)
        {
            if (packet == null || player == null || from == null) return;
            var entry = new DuatClientReply { Packet = packet.CopyFields(), Player = player, From = from };
            lock (duatInboxLock)
            {
                if (duatClientReplies.Count >= 64) return;
                duatClientReplies.Enqueue(entry);
            }
        }

        private void ShowDuatPresentation(ComponentPlayer player, int mode, double now)
        {
            if (player == null || player.Entity == null) return;
            duatPresentations[player.Entity] = new DuatPresentation { Mode = mode, Start = now };
        }

        private void ReleaseDuatPresentation(ComponentPlayer player, double now)
        {
            if (player == null || player.Entity == null) return;
            if (!duatPresentations.TryGetValue(player.Entity, out DuatPresentation view)) return;
            if (view.ReleasedAt < 0) view.ReleasedAt = DuatRules.ReleaseTime(view.Start, now);
        }

        private void ClearDuatPresentation(ComponentPlayer player)
        {
            if (player == null || player.Entity == null) return;
            duatPresentations.Remove(player.Entity);
            if (duatOverlays.TryGetValue(player.Entity, out DuatOverlay overlay)) overlay.Hide();
        }

        private void UpdateDuatOverlay(ComponentGui gui)
        {
            if (gui == null || gui.m_componentPlayer == null || time == null) return;
            ComponentPlayer player = gui.m_componentPlayer;
            double now = time.GameTime;
            bool victoryHeld = CommonLib.WorkType == WorkType.Client
                ? duatClientInDuat && duatClientVictory && duatClientPhase == DuatRules.PhaseInDuat
                : duat != null && duat.Victory && duat.Phase == DuatPhase.InDuat &&
                  FindParticipant(player) != null && PlayerAlive(player) && IsPlayerInDuat(player);
            if (victoryHeld)
            {
                if (!duatPresentations.TryGetValue(player.Entity, out DuatPresentation current) ||
                    current.Mode != DuatRules.PresentVictory || current.ReleasedAt >= 0)
                    duatPresentations[player.Entity] = new DuatPresentation
                    {
                        Mode = DuatRules.PresentVictory, Start = now
                    };
                if (duatVictoryPromptLogged.Add(player.Entity))
                    Log.Warning("[SCIEPort:Duat] Victory prompt visible; client=" +
                        (CommonLib.WorkType == WorkType.Client));
            }
            else if (!duatClientVictory)
            {
                duatVictoryPromptLogged.Remove(player.Entity);
            }
            if (!duatPresentations.TryGetValue(player.Entity, out DuatPresentation view))
            {
                if (duatOverlays.TryGetValue(player.Entity, out DuatOverlay hidden)) hidden.Hide();
                return;
            }
            float alpha = DuatRules.OverlayAlpha(now, view.Start, view.ReleasedAt);
            if (view.ReleasedAt >= 0 && alpha <= .001f)
            {
                duatPresentations.Remove(player.Entity);
                if (duatOverlays.TryGetValue(player.Entity, out DuatOverlay finished)) finished.Hide();
                return;
            }
            if (!duatOverlays.TryGetValue(player.Entity, out DuatOverlay overlay))
            {
                try { overlay = new DuatOverlay(gui); duatOverlays.Add(player.Entity, overlay); }
                catch (Exception error)
                {
                    Log.Warning("[SCIEPort:Duat] Overlay unavailable: " + error.GetType().Name);
                    duatPresentations.Remove(player.Entity);
                    return;
                }
            }
            if (view.Mode == DuatRules.PresentVictory)
            {
                bool waiting = CommonLib.WorkType == WorkType.Client
                    ? duatClientExitSent : duat != null && duat.Victory && duat.ExitRequested;
                overlay.ShowVictory(alpha, waiting);
                if (overlay.ConsumeExitClick()) RequestDuatExit(player);
            }
            else
            {
                overlay.Show(view.Mode, alpha);
            }
        }

        internal void RequestDuatExit(ComponentPlayer player)
        {
            if (player == null) return;
            if (CommonLib.WorkType == WorkType.Client)
            {
                if (!duatClientActive || !duatClientInDuat || duatClientPhase != DuatRules.PhaseInDuat ||
                    !duatClientVictory || duatClientExitSent || player.ComponentBody == null) return;
                duatClientExitSent = true;
                duatClientExitNext = (time != null ? time.GameTime : 0) + 2.0;
                if (++duatClientExitSerial == 0) duatClientExitSerial = 1;
                var packet = new DuatPackage
                {
                    Sequence = duatClientExitSerial, Kind = DuatRules.KindExit, Phase = DuatRules.PhaseInDuat,
                    Caster = player.Entity.EntityId, Boss = duatClientBoss,
                    AnchorX = duatClientAnchorX, AnchorZ = duatClientAnchorZ,
                    Point = player.ComponentBody.Position, Yaw = YawOf(player.ComponentBody.Rotation)
                };
                try { CommonLib.Net?.QueuePackage(packet); }
                catch (Exception error)
                {
                    duatClientExitSent = false;
                    Log.Warning("[SCIEPort:Duat] Exit request send failed: " + error.GetType().Name);
                }
                return;
            }
            if (duat == null || !duat.Victory || duat.ExitRequested) return;
            DuatParticipant p = FindParticipant(player);
            if (p == null || !PlayerAlive(player) || !IsPlayerInDuat(player)) return;
            duat.ExitRequested = true;
            Log.Warning("[SCIEPort:Duat] Manual exit requested");
        }

        private void RemoveDuatOverlay(Entity entity)
        {
            duatPresentations.Remove(entity);
            duatVictoryPromptLogged.Remove(entity);
            if (duatOverlays.TryGetValue(entity, out DuatOverlay overlay))
            {
                overlay.Remove();
                duatOverlays.Remove(entity);
            }
        }

        internal void HandlePlayerDead(PlayerData data)
        {
            if (data == null || players == null) return;
            ComponentPlayer player = data.ComponentPlayer;
            Guid guid = player != null ? player.PlayerGuid : data.PlayerGUID;
            double now = time != null ? time.GameTime : 0;
            if (duat != null && guid != Guid.Empty)
            {
                for (int i = duat.Participants.Count - 1; i >= 0; i--)
                {
                    DuatParticipant p = duat.Participants[i];
                    if (p.Guid != guid) continue;
                    duat.Participants.RemoveAt(i);
                    RetireLease(p.ReturnLease, now);
                    if (p.Local)
                    {
                        ClearDuatPresentation(p.Player);
                    }
                    else
                    {
                        SendDuatPacket(p, DuatRules.KindCancel, duat.Phase, p.Origin, p.OriginYaw, out _);
                    }
                }
            }
            if (player != null && player == players.MainPlayer)
            {
                ClearDuatPresentation(player);
                if (CommonLib.WorkType == WorkType.Client) ResetDuatClientOnDeath(player, now);
            }
        }

        private void LoadDuat(ValuesDictionary values)
        {
            duatSaved = null;
            if (!AuthorityWork()) return;
            try
            {
                ValuesDictionary records = values.GetValue("Duat", new ValuesDictionary());
                if (records == null || records.Count == 0) return;
                var saved = new DuatSaved { Records = records };
                bool hasMeta = false;
                foreach (object entry in records.Values)
                {
                    if (!(entry is ValuesDictionary row)) continue;
                    if (row.GetValue("Phase", -1) >= 0)
                    {
                        int phase = row.GetValue("Phase", 0);
                        int ax = row.GetValue("AnchorX", 0), az = row.GetValue("AnchorZ", 0);
                        int bossId = row.GetValue("BossId", 0);
                        Vector3 bossOrigin = row.GetValue("BossOrigin", Vector3.Zero);
                        float bossYaw = row.GetValue("BossYaw", 0f);
                        if (phase < DuatRules.PhaseOpening || phase > DuatRules.PhaseReturning) return;
                        if (!DuatRules.ValidAnchor(ax, az) || bossId <= 0 || bossId > ushort.MaxValue) return;
                        if (!DuatRules.ValidPoint(bossOrigin.X, bossOrigin.Y, bossOrigin.Z) || !DuatRules.ValidYaw(bossYaw)) return;
                        saved.Phase = (DuatPhase)phase;
                        saved.AnchorX = ax;
                        saved.AnchorZ = az;
                        saved.BossId = (ushort)bossId;
                        int ammitId = row.GetValue("AmmitId", 0);
                        saved.AmmitId = ammitId >= 0 && ammitId <= ushort.MaxValue ? ammitId : -1;
                        saved.BossOrigin = bossOrigin;
                        saved.BossOriginYaw = bossYaw;
                        hasMeta = true;
                        continue;
                    }
                    string text = row.GetValue("Guid", "");
                    if (text.Length > 0)
                    {
                        if (saved.Participants.Count >= DuatRules.MaxParticipants) continue;
                        if (!ValidGuidKey(text) || text == "00000000000000000000000000000000") continue;
                        Vector3 origin = row.GetValue("Origin", Vector3.Zero);
                        float yaw = row.GetValue("Yaw", 0f);
                        if (!DuatRules.ValidPoint(origin.X, origin.Y, origin.Z) || !DuatRules.ValidYaw(yaw)) continue;
                        saved.Participants.Add(new DuatSavedParticipant { Guid = text, Origin = origin, Yaw = yaw });
                        continue;
                    }
                    int lootValue = row.GetValue("LootValue", 0);
                    if (lootValue > 0 && saved.Loot.Count < DuatRules.MaxLootEntries)
                    {
                        int lootCount = row.GetValue("LootCount", 0);
                        if (lootCount <= 0 || lootCount > DuatRules.MaxLootCount) continue;
                        saved.Loot.Add(new DuatLoot { Value = lootValue, Count = lootCount });
                    }
                }
                if (!hasMeta) return;
                duatSaved = saved;
            }
            catch (Exception error)
            {
                Log.Warning("[SCIEPort:Duat] Ignoring unreadable saved session: " + error.GetType().Name);
                duatSaved = null;
            }
        }

        private void SaveDuat(ValuesDictionary values)
        {
            if (!AuthorityWork()) return;
            if (duat == null)
            {
                if (duatSaved != null) values.SetValue("Duat", duatSaved.Records);
                return;
            }
            try
            {
                var records = new ValuesDictionary();
                var meta = new ValuesDictionary();
                meta.SetValue("Phase", (int)duat.Phase);
                meta.SetValue("AnchorX", duat.AnchorX);
                meta.SetValue("AnchorZ", duat.AnchorZ);
                meta.SetValue("BossId", (int)duat.BossId);
                meta.SetValue("AmmitId", duat.AmmitId);
                meta.SetValue("BossOrigin", duat.BossOrigin);
                meta.SetValue("BossYaw", duat.BossOriginYaw);
                records.SetValue("Meta", meta);
                int pIndex = 0;
                foreach (DuatParticipant p in duat.Participants)
                {
                    var row = new ValuesDictionary();
                    row.SetValue("Guid", p.Guid.ToString("N"));
                    row.SetValue("Origin", p.Origin);
                    row.SetValue("Yaw", p.OriginYaw);
                    records.SetValue("P" + pIndex++, row);
                }
                // Pickables already persist in their own subsystem after victory.
                if (!duat.LootSpawned)
                {
                    int lIndex = 0;
                    foreach (DuatLoot loot in duat.Loot)
                    {
                        var row = new ValuesDictionary();
                        row.SetValue("LootValue", loot.Value);
                        row.SetValue("LootCount", loot.Count);
                        records.SetValue("L" + lIndex++, row);
                    }
                }
                values.SetValue("Duat", records);
            }
            catch (Exception error)
            {
                Log.Warning("[SCIEPort:Duat] Save failed: " + error.GetType().Name);
            }
        }

        // The base partial no longer stores a players field or PlayerAlive helper (1.24.0
        // generalized Anubis targeting to all living creatures); keep the Duat flow on the
        // sharing-compatible helpers defined here.
        private SubsystemPlayers players => Project.FindSubsystem<SubsystemPlayers>(true);
        private bool PlayerAlive(ComponentPlayer p) => Alive(p);

        private static bool ValidGuidKey(string text)
        {
            if (string.IsNullOrEmpty(text) || text.Length != 32) return false;
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                bool hex = (c >= '0' && c <= '9') || (c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F');
                if (!hex) return false;
            }
            return true;
        }

        private static int HexValue(char c)
        {
            if (c >= '0' && c <= '9') return c - '0';
            if (c >= 'a' && c <= 'f') return c - 'a' + 10;
            return c - 'A' + 10;
        }

        private static Guid GuidFromKey(string key)
        {
            // Inverse of Guid.ToString("N") layout; avoids the unavailable BCL Guid.TryParse.
            byte[] bytes = new byte[16];
            bytes[0] = (byte)(HexValue(key[6]) << 4 | HexValue(key[7]));
            bytes[1] = (byte)(HexValue(key[4]) << 4 | HexValue(key[5]));
            bytes[2] = (byte)(HexValue(key[2]) << 4 | HexValue(key[3]));
            bytes[3] = (byte)(HexValue(key[0]) << 4 | HexValue(key[1]));
            bytes[4] = (byte)(HexValue(key[10]) << 4 | HexValue(key[11]));
            bytes[5] = (byte)(HexValue(key[8]) << 4 | HexValue(key[9]));
            bytes[6] = (byte)(HexValue(key[14]) << 4 | HexValue(key[15]));
            bytes[7] = (byte)(HexValue(key[12]) << 4 | HexValue(key[13]));
            for (int i = 0; i < 8; i++)
                bytes[8 + i] = (byte)(HexValue(key[16 + i * 2]) << 4 | HexValue(key[17 + i * 2]));
            return new Guid(bytes);
        }

        private void UpdateDuat(float dt)
        {
            if (terrain == null || time == null || players == null || game == null) return;
            double now = time.GameTime;
            UpdateDuatSky(dt);
            UpdateDuatRetired(now);
            if (CommonLib.WorkType == WorkType.Client)
            {
                ProcessDuatClientInbox(now);
                UpdateDuatClient(dt, now);
                return;
            }
            if (!AuthorityWork()) return;
            if (duatRollback != null) RollBackDuatRepair(now);
            ProcessDuatClientReplies(now);
            if (duatSaved != null)
            {
                // Player entities can join after the first subsystem update. Do not consume
                // their saved origins or discard a living companion while the roster is empty.
                if (duatSaved.Participants.Count > 0 && players.ComponentPlayers.Count == 0) return;
                ResumeDuatFromSave(now);
            }
            RemoveStrayAmmits();
            NormalizeStaleDuatFlags();
            UpdateDuatAuthority(dt, now);
        }

        private void NormalizeStaleDuatFlags()
        {
            if (duat != null || duatSaved != null) return;
            foreach (ComponentAnubisChase boss in Bosses)
                if (boss != null && boss.DuatOpened) boss.DuatOpened = false;
        }

        private void UpdateDuatSky(float dt)
        {
            float target = 0f;
            ComponentPlayer main = players != null ? players.MainPlayer : null;
            if (main != null && main.IsAddedToProject && main.ComponentBody != null &&
                main.ComponentHealth != null && main.ComponentHealth.Health > 0f && game != null)
            {
                Vector3 pos = main.ComponentBody.Position;
                if (InsideDuatRealm(pos.X, pos.Y, pos.Z)) target = 1f;
            }
            float step = MathUtils.Clamp(dt, 0f, .1f) * 2.4f;
            if (duatSkyBlend < target) duatSkyBlend = MathUtils.Min(target, duatSkyBlend + step);
            else if (duatSkyBlend > target) duatSkyBlend = MathUtils.Max(target, duatSkyBlend - step);
        }

        private void UpdateDuatRetired(double now)
        {
            for (int i = duatRetired.Count - 1; i >= 0; i--)
            {
                if (now < duatRetired[i].Until) continue;
                try { duatRetired[i].Lease?.Dispose(); } catch { }
                duatRetired.RemoveAt(i);
            }
        }

        private void RetireLease(DuatChunkLease lease, double now)
        {
            if (lease == null) return;
            duatRetired.Add(new DuatRetiredLease { Lease = lease, Until = now + 2.0 });
        }

        private void ResumeDuatFromSave(double now)
        {
            DuatSaved saved = duatSaved;
            duatSaved = null;
            if (saved == null) return;
            var session = new DuatSession
            {
                Phase = saved.Phase,
                BossId = saved.BossId,
                AmmitId = saved.AmmitId,
                BossOrigin = saved.BossOrigin,
                BossOriginYaw = saved.BossOriginYaw,
                AnchorX = saved.AnchorX,
                AnchorZ = saved.AnchorZ,
                PhaseStart = now,
                RepairDone = true
            };
            session.Loot.AddRange(saved.Loot);
            session.LootCaptured = saved.Loot.Count > 0;
            foreach (DuatSavedParticipant sp in saved.Participants)
            {
                ComponentPlayer player = null;
                foreach (ComponentPlayer candidate in players.ComponentPlayers)
                    if (candidate != null && candidate.PlayerGuid.ToString("N") == sp.Guid) { player = candidate; break; }
                if (player == null || !PlayerAlive(player) || player.ComponentBody == null) continue;
                Vector3 pos = player.ComponentBody.Position;
                if (!DuatRules.InsideVolume(saved.AnchorX, saved.AnchorZ, pos.X, pos.Y, pos.Z)) continue;
                bool local = player.PlayerData.IsMainPlayer;
                Client client = local ? null : player.PlayerData.Client;
                DuatRules.LandingSlot(session.Participants.Count, out int lx, out int lz);
                session.Participants.Add(new DuatParticipant
                {
                    Guid = GuidFromKey(sp.Guid), Player = player, Local = local, Client = client,
                    ClientGuid = client != null ? client.GUID : Guid.Empty,
                    Origin = sp.Origin, OriginYaw = sp.Yaw,
                    Landing = new Vector3(session.AnchorX + lx + .5f, DuatRules.BaseY + DuatRules.FeetY, session.AnchorZ + lz + .5f),
                    LandingYaw = 0f, Ready = local, Committed = local, Prepared = local
                });
            }
            ComponentAnubisChase boss = FindBoss(saved.BossId);
            if (session.Phase == DuatPhase.Opening || session.Phase == DuatPhase.Loading)
            {
                // The shutdown interrupted preparation before anyone was committed: restore
                // players and clear the one-shot flag so the next half-health trigger can retry.
                RestoreParticipantsToOrigin(session);
                if (boss != null) boss.ResetAfterDuatAbort();
                return;
            }
            if (boss == null || !boss.Alive)
            {
                // A saved victory has no living boss. Restore each participant's own origin.
                RestoreParticipantsToOrigin(session);
                SpawnDuatLoot(session);
                SetAltarState(session, DuatAltarBlock.Done);
                return;
            }
            if (!DuatChunkLease.TryCreate(terrain.TerrainUpdater, new Vector2(session.AnchorX + 40f, session.AnchorZ + 40f), out session.DuatLease))
                Log.Warning("[SCIEPort:Duat] Resumed session without Duat chunk lease");
            if (!DuatChunkLease.TryCreate(terrain.TerrainUpdater, new Vector2(session.BossOrigin.X, session.BossOrigin.Z), out session.BossLease))
                Log.Warning("[SCIEPort:Duat] Resumed session without boss chunk lease");
            duat = session;
            if (session.Phase == DuatPhase.InDuat)
            {
                SetAltarState(session, DuatAltarBlock.Weighing);
            }
            else if (session.Phase == DuatPhase.Returning)
            {
                session.Phase = DuatPhase.InDuat;
                StartReturning(session, now, true);
            }
        }

        private void RestoreParticipantsToOrigin(DuatSession session)
        {
            foreach (DuatParticipant p in session.Participants)
            {
                if (p.Player == null || !PlayerAlive(p.Player)) continue;
                SetPlayerPosition(p.Player, p.Origin, p.OriginYaw, false);
                if (p.Local) ClearDuatPresentation(p.Player);
            }
        }

        private void ProcessDuatClientReplies(double now)
        {
            int processed = 0;
            while (processed < 32)
            {
                DuatClientReply item;
                lock (duatInboxLock)
                {
                    if (duatClientReplies.Count == 0) break;
                    item = duatClientReplies.Dequeue();
                }
                processed++;
                if (duat == null || item.Player == null || item.From == null) continue;
                DuatParticipant p = null;
                foreach (DuatParticipant candidate in duat.Participants)
                    if (candidate.Player == item.Player) { p = candidate; break; }
                if (p == null || p.Local || p.Client == null) continue;
                if (item.From.GUID != p.ClientGuid || item.Player.PlayerGuid != p.Guid) continue;
                DuatPackage packet = item.Packet;
                if (packet == null) continue;
                if (packet.AnchorX != duat.AnchorX || packet.AnchorZ != duat.AnchorZ || packet.Boss != duat.BossId) continue;
                if (packet.Kind == DuatRules.KindReady)
                {
                    if (duat.Phase != DuatPhase.Loading && duat.Phase != DuatPhase.Returning) continue;
                    if (p.Ready || p.Committed || !p.PrepareSent || packet.Sequence != p.PrepareSerial) continue;
                    if (packet.Phase != (byte)duat.Phase) continue;
                    p.Ready = true;
                }
                else if (packet.Kind == DuatRules.KindAck)
                {
                    if (duat.Phase != DuatPhase.Loading && duat.Phase != DuatPhase.Returning) continue;
                    if (p.Committed || !p.CommitSent || packet.Sequence != p.CommitSerial) continue;
                    byte expectedPhase = duat.Phase == DuatPhase.Loading ? DuatRules.PhaseInDuat : DuatRules.PhaseReturning;
                    if (packet.Phase != expectedPhase) continue;
                    Vector3 target = duat.Phase == DuatPhase.Loading ? p.Landing : p.Origin;
                    float yaw = duat.Phase == DuatPhase.Loading ? p.LandingYaw : p.OriginYaw;
                    if (Vector3.DistanceSquared(packet.Point, target) > .04f) continue;
                    if (p.Player != null && PlayerAlive(p.Player)) SetPlayerPosition(p.Player, target, yaw, false);
                    p.Committed = true;
                    p.CommitSerial = 0;
                }
                else if (packet.Kind == DuatRules.KindExit)
                {
                    if (duat.Phase != DuatPhase.InDuat || !duat.Victory) continue;
                    if (packet.Phase != DuatRules.PhaseInDuat) continue;
                    if (duat.ExitRequested) continue;
                    duat.ExitRequested = true;
                    Log.Warning("[SCIEPort:Duat] Manual exit requested by client");
                }
            }
        }

        private void UpdateDuatAuthority(float dt, double now)
        {
            if (duat == null) return;
            if (!Hostile)
            {
                CancelDuat("非敌意模式");
                return;
            }
            DuatSession s = duat;
            if (s.Phase == DuatPhase.Opening)
            {
                ComponentAnubisChase boss = FindBoss(s.BossId);
                if (s.BossRemoved || boss == null || !boss.Alive)
                {
                    CancelDuat("引魂阶段首领已不在场");
                    return;
                }
                PruneInactiveParticipants(s);
                if (s.Participants.Count == 0)
                {
                    CancelDuat("引魂阶段已无在场玩家");
                    return;
                }
                if (now - s.PhaseStart < DuatRules.OpeningSeconds) return;
                s.Phase = DuatPhase.Loading;
                s.PhaseStart = now;
                s.Deadline = now + DuatRules.LoadTimeout;
                s.PreparedAll = false;
                s.CommitStarted = false;
                Log.Warning("[SCIEPort:Duat] Loading pocket at " + s.AnchorX + "," + s.AnchorZ +
                    " for " + s.Participants.Count + " player(s)");
                return;
            }
            if (s.Phase == DuatPhase.Loading)
            {
                UpdateDuatLoading(s, now);
                return;
            }
            if (s.Phase == DuatPhase.InDuat)
            {
                UpdateDuatCombat(s, now);
                return;
            }
            if (s.Phase == DuatPhase.Returning)
            {
                UpdateDuatReturning(s, now);
            }
        }

        private void UpdateDuatLoading(DuatSession s, double now)
        {
            if (s.BossRemoved)
            {
                CancelDuat("准备阶段首领已不在场");
                return;
            }
            if (now >= s.Deadline)
            {
                CancelDuat("杜阿特准备超时 " + s.AnchorX + "," + s.AnchorZ);
                return;
            }
            PruneInactiveParticipants(s);
            if (s.Participants.Count == 0)
            {
                CancelDuat("准备阶段已无在场玩家");
                return;
            }
            if (!DuatChunksStreamed(s)) return;
            if (!s.RepairDone)
            {
                try
                {
                    if (!RunDuatRepair(s)) return;
                }
                catch (Exception error)
                {
                    Log.Error("[SCIEPort:Duat] Terrain repair failed: " + error);
                    CancelDuat("杜阿特地形校验失败");
                    return;
                }
            }
            if (!s.CommitStarted)
            {
                foreach (DuatParticipant p in s.Participants)
                {
                    if (p.Local)
                    {
                        p.Ready = true;
                        continue;
                    }
                    if (p.Ready) continue;
                    if (p.PrepareSent && now < p.NextPrepare) continue;
                    p.PrepareSent = true;
                    p.Prepared = true;
                    p.Ready = false;
                    SendDuatPacket(p, DuatRules.KindPrepare, DuatPhase.Loading, p.Landing, p.LandingYaw, out p.PrepareSerial);
                    p.NextPrepare = now + 2.0;
                }
                bool allReady = true;
                foreach (DuatParticipant p in s.Participants)
                    if (!p.Local && !p.Ready && !p.Committed) { allReady = false; break; }
                if (!allReady) return;
                s.PreparedAll = true;
                s.CommitStarted = true;
                s.CommitDeadline = now + DuatRules.CommitTimeout;
                foreach (DuatParticipant p in s.Participants)
                {
                    if (p.Local)
                    {
                        if (p.Committed) continue;
                        if (p.Player != null && PlayerAlive(p.Player)) SetPlayerPosition(p.Player, p.Landing, p.LandingYaw, true);
                        p.Committed = true;
                        continue;
                    }
                    if (p.CommitSent) continue;
                    p.CommitSent = true;
                    SendDuatPacket(p, DuatRules.KindCommit, DuatPhase.Loading, p.Landing, p.LandingYaw, out p.CommitSerial);
                    p.NextCommit = now + 1.5;
                }
            }
            else
            {
                foreach (DuatParticipant p in s.Participants)
                {
                    if (p.Local && !p.Committed)
                    {
                        if (p.Player != null && PlayerAlive(p.Player)) SetPlayerPosition(p.Player, p.Landing, p.LandingYaw, true);
                        p.Committed = true;
                    }
                    else if (!p.Local && !p.Committed && p.CommitSent && now >= p.NextCommit)
                    {
                        SendDuatPacket(p, DuatRules.KindCommit, DuatPhase.Loading, p.Landing, p.LandingYaw, out p.CommitSerial);
                        p.NextCommit = now + 1.5;
                    }
                }
                bool allCommitted = true;
                foreach (DuatParticipant p in s.Participants)
                    if (!p.Committed) { allCommitted = false; break; }
                if (allCommitted)
                {
                    EnterDuatCombat(s, now);
                    return;
                }
                if (now >= s.CommitDeadline)
                {
                    CancelDuat("传送同步超时");
                }
            }
        }

        private void PruneInactiveParticipants(DuatSession s)
        {
            for (int i = s.Participants.Count - 1; i >= 0; i--)
            {
                DuatParticipant p = s.Participants[i];
                bool alive = PlayerAlive(p.Player);
                bool online = Online(p);
                if (alive && online) continue;
                s.Participants.RemoveAt(i);
                if (p.Local) ClearDuatPresentation(p.Player);
                else if (p.Client != null && p.Client.State >= ClientState.ProjectLoaded)
                    SendDuatCancelPacket(p, s, p.Origin, p.OriginYaw);
            }
        }

        private void EnterDuatCombat(DuatSession s, double now)
        {
            ComponentAnubisChase boss = FindBoss(s.BossId);
            if (boss == null || !boss.Alive)
            {
                CancelDuat("首领在传送完成前离场");
                return;
            }
            s.Phase = DuatPhase.InDuat;
            s.Edits.Clear();
            s.Applied = 0;
            s.PhaseStart = now;
            s.EmptyTimer = false;
            s.EmptySince = 0;
            Vector3 spawn = new Vector3(s.AnchorX + DuatRules.BossX + .5f, DuatRules.BaseY + DuatRules.FeetY, s.AnchorZ + DuatRules.BossZ + .5f);
            SetBossPosition(boss, spawn, (float)Math.PI);
            boss.EnterDuatArena(now);
            EnsureAmmit(s, now);
            SetAltarState(s, DuatAltarBlock.Weighing);
            foreach (DuatParticipant p in s.Participants)
            {
                if (p.Local)
                {
                    ReleaseDuatPresentation(p.Player, now);
                }
                else if (p.Committed)
                {
                    SendDuatPacket(p, DuatRules.KindFinish, DuatPhase.InDuat, p.Landing, p.LandingYaw, out _);
                }
            }
            Log.Warning("[SCIEPort:Duat] Players entered Duat with " + s.Participants.Count + " participant(s)");
        }

        private void SetBossPosition(ComponentAnubisChase boss, Vector3 at, float yaw)
        {
            ComponentBody body = boss?.m_componentCreature?.ComponentBody;
            if (body == null) return;
            if (body.ParentBody != null) body.ParentBody = null;
            SetBodyState(body, at, yaw);
        }

        private void SetAltarState(DuatSession s, int data)
        {
            if (s == null || terrain == null) return;
            try
            {
                int wx = s.AnchorX + DuatRules.AltarX;
                int wy = DuatRules.BaseY + DuatRules.FloorY;
                int wz = s.AnchorZ + DuatRules.AltarZ;
                TerrainChunk chunk = terrain.Terrain.GetChunkAtCell(wx, wz);
                if (chunk == null || chunk.State < TerrainChunkState.Valid) return;
                int current = terrain.Terrain.GetCellValue(wx, wy, wz);
                if (Terrain.ExtractContents(current) != DuatAltarBlock.Index) return;
                if (Terrain.ExtractData(current) == data) return;
                terrain.ChangeCell(wx, wy, wz, DuatAltarBlock.Value(data));
            }
            catch (Exception error)
            {
                Log.Warning("[SCIEPort:Duat] Altar update failed: " + error.GetType().Name);
            }
        }

        private bool DuatChunksStreamed(DuatSession s)
        {
            for (int dx = -32; dx <= 32; dx += 16)
            for (int dz = -32; dz <= 32; dz += 16)
                if (!ChunkValid(s.AnchorX + 40 + dx, s.AnchorZ + 40 + dz)) return false;
            return true;
        }

        private bool ChunksReadyAround(float x, float z)
        {
            int cellX = (int)Math.Floor(x), cellZ = (int)Math.Floor(z);
            for (int dx = -16; dx <= 16; dx += 16)
            for (int dz = -16; dz <= 16; dz += 16)
                if (!ChunkValid(cellX + dx, cellZ + dz)) return false;
            return true;
        }

        private bool ChunkValid(int cellX, int cellZ)
        {
            TerrainChunk chunk = terrain.Terrain.GetChunkAtCell(cellX, cellZ);
            return chunk != null && chunk.State >= TerrainChunkState.Valid;
        }

        private bool RunDuatRepair(DuatSession s)
        {
            const int cellsPerChunk = DuatRules.ChunkSize * DuatRules.ChunkSize * DuatRules.Height;
            int inspected = DuatRules.RepairCellsPerFrame;
            int chunks = DuatRules.RegionChunks * DuatRules.RegionChunks;
            // Scan the reserved volume before writing. Batch edits across chunks so lighting
            // doesn't need to finish after every small group of mismatches in an older hall.
            while (s.RepairChunk < chunks && inspected > 0)
            {
                int chunkX = s.AnchorX / DuatRules.ChunkSize + s.RepairChunk % DuatRules.RegionChunks;
                int chunkZ = s.AnchorZ / DuatRules.ChunkSize + s.RepairChunk / DuatRules.RegionChunks;
                int cell = s.RepairCell;
                if (cell >= cellsPerChunk)
                {
                    s.RepairChunk++;
                    s.RepairCell = 0;
                    continue;
                }
                int lx = cell % DuatRules.ChunkSize;
                int lz = (cell / DuatRules.ChunkSize) % DuatRules.ChunkSize;
                int ly = cell / (DuatRules.ChunkSize * DuatRules.ChunkSize);
                int wx = chunkX * DuatRules.ChunkSize + lx;
                int wz = chunkZ * DuatRules.ChunkSize + lz;
                int wy = DuatRules.BaseY + ly;
                int expected = DuatLayout.At(wx - s.AnchorX, ly, wz - s.AnchorZ);
                int actual = terrain.Terrain.GetCellValue(wx, wy, wz);
                if (expected != DuatLayout.Unchanged && !DuatTerrain.SameCell(actual, expected))
                {
                    int id = Terrain.ExtractContents(actual);
                    if (id != 0 && (id < DuatStoneBlock.Index || id > DuatScaleBlock.Index))
                        throw new InvalidOperationException("Foreign block in Duat pocket");
                    s.Edits.Add(new DuatEdit { X = wx, Y = wy, Z = wz, Before = actual, After = expected });
                }
                s.RepairCell = cell + 1;
                inspected--;
            }
            if (s.RepairChunk < chunks) return false;
            if (s.Applied == s.Edits.Count)
            {
                s.RepairDone = true;
                return true;
            }
            int end = Math.Min(s.Applied + DuatRules.RepairChangesPerFrame, s.Edits.Count);
            while (s.Applied < end)
            {
                DuatEdit edit = s.Edits[s.Applied];
                if (!DuatTerrain.SameCell(terrain.Terrain.GetCellValue(edit.X, edit.Y, edit.Z), edit.Before))
                    throw new InvalidOperationException("Duat pocket changed during preparation");
                s.Applied++;
                terrain.ChangeCell(edit.X, edit.Y, edit.Z, edit.After);
                if (!DuatTerrain.SameCell(terrain.Terrain.GetCellValue(edit.X, edit.Y, edit.Z), edit.After))
                    throw new InvalidOperationException("Duat repair was rejected");
            }
            // Wait for the newly lit chunks before committing player positions.
            return false;
        }

        private void RollBackDuatRepair(double now)
        {
            DuatSession s = duatRollback;
            try
            {
                int budget = DuatRules.RepairChangesPerFrame;
                while (s.Applied > 0 && budget-- > 0)
                {
                    DuatEdit edit = s.Edits[--s.Applied];
                    int current = terrain.Terrain.GetCellValue(edit.X, edit.Y, edit.Z);
                    if (DuatTerrain.SameCell(current, edit.After))
                    {
                        terrain.ChangeCell(edit.X, edit.Y, edit.Z, edit.Before);
                        if (!DuatTerrain.SameCell(terrain.Terrain.GetCellValue(edit.X, edit.Y, edit.Z), edit.Before))
                            throw new InvalidOperationException("Duat rollback was rejected");
                    }
                }
                if (s.Applied > 0) return;
            }
            catch (Exception error)
            {
                Log.Error("[SCIEPort:Duat] Stopped terrain rollback: " + error);
            }
            RetireLease(s.DuatLease, now);
            duatRollback = null;
        }

        private void UpdateDuatCombat(DuatSession s, double now)
        {
            if (s.Victory)
            {
                UpdateDuatVictoryHold(s, now);
                return;
            }
            if (s.BossRemoved)
            {
                // Boss removal during arena combat is handled as victory; never silently return
                // before players see the congrats prompt and collect loot.
                s.BossDeathSeen = true;
                EnterDuatVictory(s, now, null);
                return;
            }
            ComponentAnubisChase boss = FindBoss(s.BossId);
            if (boss == null)
            {
                s.BossRemoved = true;
                s.BossDeathSeen = true;
                EnterDuatVictory(s, now, null);
                return;
            }
            if (!boss.Alive)
            {
                if (!s.LootCaptured) CaptureBossLoot(s, boss);
                s.BossDeathSeen = true;
                EnterDuatVictory(s, now, boss);
                return;
            }
            for (int i = s.Participants.Count - 1; i >= 0; i--)
            {
                DuatParticipant p = s.Participants[i];
                bool alive = PlayerAlive(p.Player);
                bool online = Online(p);
                bool inside = alive && IsPlayerInDuat(p.Player);
                if (alive && online && inside)
                {
                    if (p.Player.ComponentSleep != null && p.Player.ComponentSleep.IsSleeping)
                        WakeSleepingInDuat(p.Player);
                    ClampDuatPlayer(p, s);
                    continue;
                }
                s.Participants.RemoveAt(i);
                if (p.Local) ClearDuatPresentation(p.Player);
                else if (p.Client != null && p.Client.State >= ClientState.ProjectLoaded)
                    SendDuatCancelPacket(p, s, p.Origin, p.OriginYaw);
            }
            if (s.Participants.Count == 0)
            {
                if (!s.EmptyTimer)
                {
                    s.EmptyTimer = true;
                    s.EmptySince = now;
                }
                else if (now - s.EmptySince >= DuatRules.EmptyAbortSeconds)
                {
                    AbortDuat(s);
                }
            }
            else
            {
                s.EmptyTimer = false;
                s.EmptySince = 0;
                EnsureAmmit(s, now);
            }
        }

        private static void WakeSleepingInDuat(ComponentPlayer p)
        {
            if (p == null || p.ComponentSleep == null || !p.ComponentSleep.IsSleeping) return;
            PlayerData data = p.PlayerData;
            Vector3 spawn = data != null ? data.SpawnPosition : Vector3.Zero;
            try { p.ComponentSleep.WakeUp(); }
            catch { p.ComponentSleep.m_sleepStartTime = null; }
            // Waking inside Duat must never overwrite the overworld respawn point.
            if (data != null) data.SpawnPosition = spawn;
        }

        private void ClampDuatPlayer(DuatParticipant p, DuatSession s)
        {
            if (p.Player == null || p.Player.ComponentBody == null) return;
            Vector3 pos = p.Player.ComponentBody.Position;
            if (!DuatRules.ClampToArena(s.AnchorX, s.AnchorZ, pos.X, pos.Y, pos.Z, out float x, out float y, out float z)) return;
            float yaw = YawOf(p.Player.ComponentBody.Rotation);
            SetPlayerPosition(p.Player, new Vector3(x, y, z), yaw, false);
        }

        private void SendDuatCancelPacket(DuatParticipant p, DuatSession s, Vector3 point, float yaw)
        {
            uint serial = NextDuatSerial();
            if (p.Local)
            {
                ReleaseDuatPresentation(p.Player, time.GameTime);
                return;
            }
            if (p.Client == null || CommonLib.WorkType != WorkType.Server || s == null) return;
            var packet = new DuatPackage
            {
                Sequence = serial, Kind = DuatRules.KindCancel, Phase = (byte)s.Phase,
                Caster = p.Player != null ? p.Player.Entity.EntityId : (ushort)0,
                Boss = s.BossId, AnchorX = s.AnchorX, AnchorZ = s.AnchorZ,
                Point = point, Yaw = yaw, To = p.Client
            };
            try { CommonLib.Net?.QueuePackage(packet); } catch { }
        }

        private void EnterDuatVictory(DuatSession s, double now, ComponentAnubisChase boss)
        {
            if (s == null || s.Victory) return;
            s.Victory = true;
            RemoveStrayAmmits();
            s.VictoryStart = now;
            s.ExitRequested = false;
            s.BossDeathSeen = true;
            try
            {
                RecordDuatLootPoint(s, boss);
                if (!s.LootCaptured && boss != null) CaptureBossLoot(s, boss);
                SetAltarState(s, DuatAltarBlock.Done);
                SpawnDuatLoot(s);
            }
            catch (Exception error)
            {
                Log.Warning("[SCIEPort:Duat] Victory prep failed: " + error.GetType().Name);
            }
            int localShown = 0;
            foreach (DuatParticipant p in s.Participants)
            {
                if (p.Player == null || !PlayerAlive(p.Player) || !IsPlayerInDuat(p.Player))
                {
                    Log.Warning("[SCIEPort:Duat] Victory prompt skipped for unavailable participant");
                    continue;
                }
                p.Ready = true;
                if (p.Local)
                {
                    ShowDuatPresentation(p.Player, DuatRules.PresentVictory, now);
                    localShown++;
                }
                else SendDuatPacket(p, DuatRules.KindVictory, DuatPhase.InDuat, p.Origin, p.OriginYaw, out _);
            }
            s.NextVictoryNotice = now + 3.0;
            Log.Warning("[SCIEPort:Duat] Victory; " + s.Loot.Count +
                " loot stack(s) dropped inside Duat at " + s.LootAt.X.ToString("F1") + "," + s.LootAt.Z.ToString("F1") +
                "; localPrompt=" + localShown + "; waiting for manual exit");
        }

        private void UpdateDuatVictoryHold(DuatSession s, double now)
        {
            for (int i = s.Participants.Count - 1; i >= 0; i--)
            {
                DuatParticipant p = s.Participants[i];
                bool alive = PlayerAlive(p.Player);
                bool online = Online(p);
                bool inside = alive && IsPlayerInDuat(p.Player);
                if (alive && online && inside)
                {
                    if (p.Player.ComponentSleep != null && p.Player.ComponentSleep.IsSleeping)
                        WakeSleepingInDuat(p.Player);
                    ClampDuatPlayer(p, s);
                    continue;
                }
                s.Participants.RemoveAt(i);
                if (p.Local) ClearDuatPresentation(p.Player);
                else if (p.Client != null && p.Client.State >= ClientState.ProjectLoaded)
                    SendDuatCancelPacket(p, s, p.Origin, p.OriginYaw);
            }
            if (s.Participants.Count == 0)
            {
                Log.Warning("[SCIEPort:Duat] Victory session closed without remaining players");
                CleanupDuatSession(s, now);
                return;
            }
            if (!s.ExitRequested && now >= s.NextVictoryNotice)
            {
                s.NextVictoryNotice = now + 3.0;
                foreach (DuatParticipant p in s.Participants)
                    if (!p.Local) SendDuatPacket(p, DuatRules.KindVictory, DuatPhase.InDuat, p.Origin, p.OriginYaw, out _);
            }
            if (s.ExitRequested)
            {
                Log.Warning("[SCIEPort:Duat] Victory manual exit; returning " + s.Participants.Count + " player(s)");
                StartReturning(s, now, true);
            }
        }

        private void RecordDuatLootPoint(DuatSession s, ComponentAnubisChase boss)
        {
            if (s.LootPointSet) return;
            float fallbackX = s.AnchorX + DuatRules.BossX + .5f;
            float fallbackZ = s.AnchorZ + DuatRules.BossZ + .5f;
            float fallbackY = DuatRules.BaseY + DuatRules.FeetY + .45f;
            Vector3 at = new Vector3(fallbackX, fallbackY, fallbackZ);
            ComponentBody body = boss?.m_componentCreature?.ComponentBody;
            if (body != null)
            {
                Vector3 pos = body.Position;
                DuatRules.ClampToArena(s.AnchorX, s.AnchorZ, pos.X, pos.Y, pos.Z, out float x, out float y, out float z);
                pos = new Vector3(x, y, z);
                if (DuatRules.InsideVolume(s.AnchorX, s.AnchorZ, pos.X, pos.Y, pos.Z))
                    at = new Vector3(pos.X, MathUtils.Max(DuatRules.BaseY + DuatRules.FeetY + .3f, pos.Y + .55f), pos.Z);
            }
            s.LootAt = at;
            s.LootPointSet = true;
        }

        private void CaptureBossLoot(DuatSession s, ComponentAnubisChase boss)
        {
            if (s.LootCaptured) return;
            s.LootCaptured = true;
            if (boss == null) return;
            try
            {
                ComponentLoot loot = boss.Entity.FindComponent<ComponentLoot>(false);
                if (loot == null) return;
                loot.m_lootDropped = true;
                ComponentOnFire fire = boss.Entity.FindComponent<ComponentOnFire>(false);
                List<ComponentLoot.Loot> list = fire != null && fire.IsOnFire ? loot.m_lootOnFireList : loot.m_lootList;
                if (list == null) return;
                foreach (ComponentLoot.Loot item in list)
                {
                    if (s.Loot.Count >= DuatRules.MaxLootEntries) break;
                    if (!(loot.m_random.Float(0f, 1f) < item.Probability)) continue;
                    int count = loot.m_random.Int(item.MinCount, item.MaxCount);
                    if (count <= 0) continue;
                    if (count > DuatRules.MaxLootCount) count = DuatRules.MaxLootCount;
                    s.Loot.Add(new DuatLoot { Value = item.Value, Count = count });
                }
            }
            catch (Exception error)
            {
                Log.Warning("[SCIEPort:Duat] Loot capture failed: " + error.GetType().Name);
            }
        }

        private void StartReturning(DuatSession s, double now, bool victory)
        {
            if (s.Phase == DuatPhase.Returning) return;
            for (int i = s.Participants.Count - 1; i >= 0; i--)
            {
                DuatParticipant p = s.Participants[i];
                if (PlayerAlive(p.Player) && IsPlayerInDuat(p.Player)) continue;
                s.Participants.RemoveAt(i);
                if (p.Local) ClearDuatPresentation(p.Player);
                else if (p.Client != null && p.Client.State >= ClientState.ProjectLoaded)
                    SendDuatCancelPacket(p, s, p.Origin, p.OriginYaw);
            }
            if (!victory)
            {
                foreach (DuatParticipant p in s.Participants)
                {
                    if (p.Player != null && PlayerAlive(p.Player))
                        SetPlayerPosition(p.Player, p.Origin, p.OriginYaw, false);
                    SendDuatCancelPacket(p, s, p.Origin, p.OriginYaw);
                }
                SetAltarState(s, DuatAltarBlock.Idle);
                CleanupDuatSession(s, now);
                return;
            }
            s.Phase = DuatPhase.Returning;
            s.PhaseStart = now;
            s.VictoryStart = now;
            s.Deadline = now + DuatRules.ReturnTimeout;
            s.ReturnPrepared = false;
            s.ReturnCommitStarted = false;
            s.ReturnDeadline = double.MaxValue;
            if (s.BossLease == null && !DuatChunkLease.TryCreate(terrain.TerrainUpdater,
                    new Vector2(s.BossOrigin.X, s.BossOrigin.Z), out s.BossLease))
                Log.Warning("[SCIEPort:Duat] Boss loot chunk lease unavailable");
            SetAltarState(s, DuatAltarBlock.Done);
            if (s.Participants.Count == 0)
            {
                SpawnDuatLoot(s);
                CleanupDuatSession(s, now);
                return;
            }
            foreach (DuatParticipant p in s.Participants)
            {
                p.Ready = p.Local;
                p.Committed = false;
                p.Prepared = false;
                p.PrepareSent = false;
                p.CommitSent = false;
                p.PrepareSerial = 0;
                p.CommitSerial = 0;
                p.NextPrepare = 0;
                p.NextCommit = 0;
                if (p.ReturnLease == null && !DuatChunkLease.TryCreate(terrain.TerrainUpdater,
                        new Vector2(p.Origin.X, p.Origin.Z), out p.ReturnLease))
                    Log.Warning("[SCIEPort:Duat] Return chunk lease unavailable for participant");
                if (p.Local) ShowDuatPresentation(p.Player, DuatRules.PresentReturn, now);
            }
            s.ExitRequested = false;
        }

        private void UpdateDuatReturning(DuatSession s, double now)
        {
            if (now >= s.Deadline)
            {
                ForceReturnOverworld(s, now);
                return;
            }
            // A returning player may already be at Origin (native position sync or Ack).
            // Keep that participant and the return lease until Finish has been sent.
            for (int i = s.Participants.Count - 1; i >= 0; i--)
            {
                DuatParticipant p = s.Participants[i];
                if (PlayerAlive(p.Player) && Online(p)) continue;
                s.Participants.RemoveAt(i);
                RetireLease(p.ReturnLease, now);
                if (p.Local) ClearDuatPresentation(p.Player);
                else if (p.Client != null && p.Client.State >= ClientState.ProjectLoaded)
                    SendDuatCancelPacket(p, s, p.Origin, p.OriginYaw);
            }
            if (s.Participants.Count == 0)
            {
                SpawnDuatLoot(s);
                CleanupDuatSession(s, now);
                return;
            }
            foreach (DuatParticipant p in s.Participants)
                if (!s.ReturnCommitStarted && !ChunksReadyAround(p.Origin.X, p.Origin.Z)) return;
            if (now < s.VictoryStart + DuatRules.OverlayFadeIn) return;
            if (!s.ReturnCommitStarted)
            {
                foreach (DuatParticipant p in s.Participants)
                {
                    if (p.Local)
                    {
                        p.Ready = true;
                        continue;
                    }
                    if (p.Ready) continue;
                    if (p.PrepareSent && now < p.NextPrepare) continue;
                    p.PrepareSent = true;
                    p.Prepared = true;
                    p.Ready = false;
                    SendDuatPacket(p, DuatRules.KindPrepare, DuatPhase.Returning, p.Origin, p.OriginYaw, out p.PrepareSerial);
                    p.NextPrepare = now + 2.0;
                }
                bool allReady = true;
                foreach (DuatParticipant p in s.Participants)
                    if (!p.Local && !p.Ready && !p.Committed) { allReady = false; break; }
                if (!allReady) return;
                s.ReturnPrepared = true;
                s.ReturnCommitStarted = true;
                s.ReturnDeadline = now + DuatRules.CommitTimeout;
                foreach (DuatParticipant p in s.Participants)
                {
                    if (p.Local)
                    {
                        if (p.Committed) continue;
                        if (p.Player != null && PlayerAlive(p.Player))
                        {
                            SetPlayerPosition(p.Player, p.Origin, p.OriginYaw, false);
                            ReleaseDuatPresentation(p.Player, now);
                        }
                        p.Committed = true;
                        continue;
                    }
                    if (p.CommitSent) continue;
                    p.CommitSent = true;
                    SendDuatPacket(p, DuatRules.KindCommit, DuatPhase.Returning, p.Origin, p.OriginYaw, out p.CommitSerial);
                    p.NextCommit = now + 1.5;
                }
            }
            if (!s.ReturnCommitStarted) return;
            foreach (DuatParticipant p in s.Participants)
            {
                if (p.Local && !p.Committed)
                {
                    if (p.Player != null && PlayerAlive(p.Player))
                    {
                        SetPlayerPosition(p.Player, p.Origin, p.OriginYaw, false);
                        ReleaseDuatPresentation(p.Player, now);
                    }
                    p.Committed = true;
                }
                else if (!p.Local && !p.Committed && p.CommitSent && now >= p.NextCommit)
                {
                    SendDuatPacket(p, DuatRules.KindCommit, DuatPhase.Returning, p.Origin, p.OriginYaw, out p.CommitSerial);
                    p.NextCommit = now + 1.5;
                }
            }
            bool allCommitted = true;
            foreach (DuatParticipant p in s.Participants)
                if (!p.Committed) { allCommitted = false; break; }
            if (!allCommitted)
            {
                if (now >= s.ReturnDeadline) ForceReturnOverworld(s, now);
                return;
            }
            foreach (DuatParticipant p in s.Participants)
            {
                if (p.Local) continue;
                SendDuatPacket(p, DuatRules.KindFinish, DuatPhase.Returning, p.Origin, p.OriginYaw, out _);
            }
            SpawnDuatLoot(s);
            Log.Warning("[SCIEPort:Duat] Victory; returned " + s.Participants.Count + " player(s)");
            CleanupDuatSession(s, now);
        }

        private void ForceReturnOverworld(DuatSession s, double now)
        {
            Log.Warning("[SCIEPort:Duat] Return timed out; forcing overworld restoration");
            foreach (DuatParticipant p in s.Participants)
            {
                if (p.Player != null && PlayerAlive(p.Player))
                {
                    SetPlayerPosition(p.Player, p.Origin, p.OriginYaw, false);
                    if (p.Local) ReleaseDuatPresentation(p.Player, now);
                }
                SendDuatCancelPacket(p, s, p.Origin, p.OriginYaw);
            }
            SpawnDuatLoot(s);
            CleanupDuatSession(s, now);
        }

        private void SpawnDuatLoot(DuatSession s)
        {
            if (s.LootSpawned) return;
            s.LootSpawned = true;
            if (s.Loot.Count == 0 || CommonLib.WorkType == WorkType.Client) return;
            try
            {
                SubsystemPickables pickables = Project.FindSubsystem<SubsystemPickables>(false);
                if (pickables == null)
                {
                    Log.Warning("[SCIEPort:Duat] Pickables subsystem unavailable for boss loot");
                    return;
                }
                Vector3 at = s.LootPointSet ? s.LootAt : s.BossOrigin + new Vector3(0f, .6f, 0f);
                foreach (DuatLoot loot in s.Loot)
                    pickables.AddPickable(loot.Value, loot.Count, at, null, null);
            }
            catch (Exception error)
            {
                Log.Warning("[SCIEPort:Duat] Boss loot spawn failed: " + error.GetType().Name);
            }
        }

        private void AbortDuat(DuatSession s)
        {
            Log.Warning("[SCIEPort:Duat] Aborted after all participants died or left; boss reset");
            ComponentAnubisChase boss = FindBoss(s.BossId);
            if (boss != null && boss.Alive)
            {
                if (boss.m_componentCreature?.ComponentHealth != null)
                    boss.m_componentCreature.ComponentHealth.Health = 1f;
                SetBossPosition(boss, s.BossOrigin, s.BossOriginYaw);
                boss.ResetAfterDuatAbort();
            }
            foreach (DuatParticipant p in s.Participants)
            {
                if (p.Local) ReleaseDuatPresentation(p.Player, time.GameTime);
                else SendDuatCancelPacket(p, s, p.Origin, p.OriginYaw);
            }
            SetAltarState(s, DuatAltarBlock.Idle);
            CleanupDuatSession(s, time.GameTime);
        }

        private void CancelDuat(string reason)
        {
            if (duat == null) return;
            DuatSession s = duat;
            Log.Warning("[SCIEPort:Duat] Cancelled: " + reason);
            duatRetryAt = (time != null ? time.GameTime : 0) + 10.0;
            lastDuatDeny = "";
            foreach (DuatParticipant p in s.Participants)
            {
                if ((p.Committed || s.Phase == DuatPhase.Returning) && p.Player != null && PlayerAlive(p.Player))
                    SetPlayerPosition(p.Player, p.Origin, p.OriginYaw, false);
                SendDuatCancelPacket(p, s, p.Origin, p.OriginYaw);
            }
            if (s.Phase == DuatPhase.Loading && s.Applied > 0) duatRollback = s;
            if (s.Phase == DuatPhase.InDuat || s.Phase == DuatPhase.Returning)
                SetAltarState(s, DuatAltarBlock.Idle);
            CleanupDuatSession(s, time.GameTime);
        }

        private void CleanupDuatSession(DuatSession s, double now)
        {
            if (s == null) return;
            if (s != duatRollback) RetireLease(s.DuatLease, now);
            RetireLease(s.BossLease, now);
            foreach (DuatParticipant p in s.Participants) RetireLease(p.ReturnLease, now);
            if (duat == s) duat = null;
            RemoveStrayAmmits();
        }

        private void ForgetBossDuat(ComponentAnubisChase boss)
        {
            if (duat == null || boss == null || boss.Entity == null || duat.BossId != boss.Entity.EntityId) return;
            duat.BossRemoved = true;
            try
            {
                ComponentHealth health = boss.m_componentCreature?.ComponentHealth;
                if (health != null && (health.Health <= 0f || health.DeathTime.HasValue))
                {
                    duat.BossDeathSeen = true;
                    RecordDuatLootPoint(duat, boss);
                    CaptureBossLoot(duat, boss);
                }
            }
            catch { }
        }

        private void DisposeDuat()
        {
            ammits.Clear();
            duatRollback?.DuatLease?.Dispose();
            duatRollback = null;
            DuatSession s = duat;
            duat = null;
            duatSaved = null;
            if (s != null)
            {
                try { s.DuatLease?.Dispose(); } catch { }
                try { s.BossLease?.Dispose(); } catch { }
                foreach (DuatParticipant p in s.Participants)
                {
                    try { p.ReturnLease?.Dispose(); } catch { }
                }
            }
            foreach (DuatRetiredLease retired in duatRetired)
            {
                try { retired.Lease?.Dispose(); } catch { }
            }
            duatRetired.Clear();
            try { duatClientLease?.Dispose(); } catch { }
            duatClientLease = null;
            duatClientLeaseUntil = 0;
            foreach (DuatOverlay overlay in duatOverlays.Values) overlay.Remove();
            duatOverlays.Clear();
            duatVictoryPromptLogged.Clear();
            duatPresentations.Clear();
            lock (duatInboxLock)
            {
                duatServerOutbox.Clear();
                duatClientReplies.Clear();
            }
            duatClientActive = false;
            duatClientInDuat = false;
            duatClientVictory = false;
            duatClientExitSent = false;
            duatClientExitNext = 0;
            duatClientPhase = DuatRules.PhaseNone;
        }

        // ----- Client side -----

        private void ProcessDuatClientInbox(double now)
        {
            while (true)
            {
                DuatPackage packet;
                lock (duatInboxLock)
                {
                    if (duatServerOutbox.Count == 0) break;
                    packet = duatServerOutbox.Dequeue();
                }
                HandleDuatClientPacket(packet, now);
            }
        }

        private void HandleDuatClientPacket(DuatPackage packet, double now)
        {
            ComponentPlayer player = players != null ? players.MainPlayer : null;
            if (packet == null || player == null || player.ComponentBody == null) return;
            if (!DuatRules.Newer(packet.Sequence, duatClientSerial)) return;
            if (!packet.Valid()) return;
            if (packet.Kind == DuatRules.KindVictory && duatClientPhase == DuatRules.PhaseNone)
            {
                // A client joining a restored fight never received the original Begin.
                Vector3 here = player.ComponentBody.Position;
                if (packet.Phase != DuatRules.PhaseInDuat || packet.Caster != player.Entity.EntityId ||
                    !DuatRules.InsideVolume(packet.AnchorX, packet.AnchorZ, here.X, here.Y, here.Z) ||
                    InsideDuatRealm(packet.Point.X, packet.Point.Y, packet.Point.Z)) return;
                duatClientInDuat = true;
                duatClientPhase = DuatRules.PhaseInDuat;
                duatClientAnchorX = packet.AnchorX;
                duatClientAnchorZ = packet.AnchorZ;
                duatClientCaster = packet.Caster;
                duatClientBoss = packet.Boss;
                duatClientOrigin = packet.Point;
                duatClientOriginYaw = packet.Yaw;
            }
            if (packet.Kind != DuatRules.KindBegin)
            {
                if (duatClientPhase == DuatRules.PhaseNone) return;
                if (packet.AnchorX != duatClientAnchorX || packet.AnchorZ != duatClientAnchorZ ||
                    packet.Boss != duatClientBoss || packet.Caster != duatClientCaster) return;
            }
            switch (packet.Kind)
            {
                case DuatRules.KindBegin:
                    ResetDuatClientSession(player, true, false, now);
                    duatClientSerial = packet.Sequence;
                    duatClientActive = true;
                    duatClientInDuat = false;
                    duatClientPhase = DuatRules.PhaseOpening;
                    duatClientAnchorX = packet.AnchorX;
                    duatClientAnchorZ = packet.AnchorZ;
                    duatClientBoss = packet.Boss;
                    duatClientCaster = packet.Caster;
                    duatClientOrigin = player.ComponentBody.Position;
                    duatClientOriginYaw = YawOf(player.ComponentBody.Rotation);
                    duatClientTarget = packet.Point;
                    duatClientTargetYaw = packet.Yaw;
                    duatClientMode = 0;
                    duatClientReadySent = false;
                    duatClientCommitted = false;
                    ShowDuatPresentation(player, DuatRules.PresentEntry, now);
                    break;
                case DuatRules.KindPrepare:
                {
                    if (duatClientPhase != DuatRules.PhaseOpening && duatClientPhase != DuatRules.PhaseLoading &&
                        duatClientPhase != DuatRules.PhaseInDuat && duatClientPhase != DuatRules.PhaseReturning) return;
                    // A return plan also closes entry if its Finish was lost.
                    if (duatClientCommitted && !(packet.Phase == DuatRules.PhaseReturning && duatClientMode == 0)) return;
                    int mode;
                    if (packet.Phase == DuatRules.PhaseLoading)
                    {
                        if (duatClientPhase != DuatRules.PhaseOpening && duatClientPhase != DuatRules.PhaseLoading) return;
                        if (!DuatRules.InsideVolume(duatClientAnchorX, duatClientAnchorZ, packet.Point.X, packet.Point.Y, packet.Point.Z)) return;
                        mode = 0;
                    }
                    else if (packet.Phase == DuatRules.PhaseReturning)
                    {
                        if (duatClientPhase != DuatRules.PhaseInDuat && duatClientPhase != DuatRules.PhaseReturning) return;
                        if (InsideDuatRealm(packet.Point.X, packet.Point.Y, packet.Point.Z)) return;
                        duatClientActive = true;
                        duatClientCommitted = false;
                        // The server owns the saved overworld origin; accept its restored position.
                        duatClientOrigin = packet.Point;
                        duatClientOriginYaw = packet.Yaw;
                        mode = 1;
                    }
                    else return;
                    bool wasReturning = duatClientPhase == DuatRules.PhaseReturning;
                    bool samePlan = duatClientLease != null && duatClientMode == mode &&
                        duatClientPhase == packet.Phase &&
                        Vector3.DistanceSquared(packet.Point, duatClientTarget) <= .04f &&
                        MathUtils.Abs(packet.Yaw - duatClientTargetYaw) <= .01f;
                    duatClientMode = mode;
                    duatClientPhase = packet.Phase;
                    duatClientPrepareSerial = packet.Sequence;
                    duatClientCommitSerial = 0;
                    duatClientTarget = packet.Point;
                    duatClientTargetYaw = packet.Yaw;
                    duatClientReadySent = false;
                    duatClientNextReady = now;
                    if (mode == 1)
                    {
                        duatClientVictory = false;
                        duatClientExitSent = false;
                        duatClientExitNext = 0;
                        if (!wasReturning) ShowDuatPresentation(player, DuatRules.PresentReturn, now);
                    }
                    if (!samePlan)
                    {
                        DisposeClientLease();
                        Vector2 leaseCenter = mode == 0
                            ? new Vector2(duatClientAnchorX + 40f, duatClientAnchorZ + 40f)
                            : new Vector2(packet.Point.X, packet.Point.Z);
                        if (!DuatChunkLease.TryCreateClient(terrain.TerrainUpdater, leaseCenter, out duatClientLease))
                            Log.Warning("[SCIEPort:Duat] Client chunk lease unavailable");
                    }
                    duatClientSerial = packet.Sequence;
                    break;
                }
                case DuatRules.KindCommit:
                {
                    if (!duatClientReadySent && !duatClientCommitted) return;
                    if (!duatClientCommitted && duatClientLease == null) return;
                    byte preparePhase = duatClientMode == 0 ? DuatRules.PhaseLoading : DuatRules.PhaseReturning;
                    if (packet.Phase != preparePhase) return;
                    if (Vector3.DistanceSquared(packet.Point, duatClientTarget) > .04f) return;
                    if (MathUtils.Abs(packet.Yaw - duatClientTargetYaw) > .01f) return;
                    if (!duatClientCommitted)
                    {
                        SetPlayerPosition(player, duatClientTarget, duatClientTargetYaw, duatClientMode == 0);
                        duatClientCommitted = true;
                        if (duatClientMode == 0)
                        {
                            duatClientInDuat = true;
                            duatClientPhase = DuatRules.PhaseInDuat;
                        }
                        else
                        {
                            duatClientPhase = DuatRules.PhaseReturning;
                        }
                    }
                    duatClientLeaseUntil = now + DuatRules.CommitTimeout + 1.5;
                    duatClientCommitSerial = packet.Sequence;
                    duatClientSerial = packet.Sequence;
                    SendClientReply(player, DuatRules.KindAck);
                    break;
                }
                case DuatRules.KindFinish:
                {
                    if (!duatClientCommitted || packet.Phase != duatClientPhase) return;
                    if (duatClientMode == 0)
                    {
                        SetPlayerPosition(player, duatClientTarget, duatClientTargetYaw, false);
                        duatClientInDuat = true;
                        duatClientPhase = DuatRules.PhaseInDuat;
                        ReleaseDuatPresentation(player, now);
                    }
                    else
                    {
                        SetPlayerPosition(player, duatClientTarget, duatClientTargetYaw, false);
                        duatClientInDuat = false;
                        duatClientPhase = DuatRules.PhaseNone;
                        ReleaseDuatPresentation(player, now);
                    }
                    duatClientActive = false;
                    duatClientCommitted = false;
                    duatClientReadySent = false;
                    duatClientVictory = false;
                    duatClientExitSent = false;
                    duatClientExitNext = 0;
                    duatClientPrepareSerial = 0;
                    duatClientCommitSerial = 0;
                    duatClientMode = 0;
                    duatClientLeaseUntil = now + 1.5;
                    duatClientSerial = packet.Sequence;
                    break;
                }
                case DuatRules.KindVictory:
                    if (!duatClientInDuat || duatClientPhase != DuatRules.PhaseInDuat ||
                        packet.Phase != DuatRules.PhaseInDuat) return;
                    duatClientSerial = packet.Sequence;
                    if (duatClientVictory) return;
                    duatClientActive = true;
                    duatClientVictory = true;
                    duatClientExitSent = false;
                    duatClientExitNext = 0;
                    duatClientPhase = DuatRules.PhaseInDuat;
                    ShowDuatPresentation(player, DuatRules.PresentVictory, now);
                    break;
                case DuatRules.KindCancel:
                {
                    bool restore = duatClientInDuat && player.ComponentHealth != null && player.ComponentHealth.Health > 0f;
                    if (restore)
                        SetPlayerPosition(player, duatClientOrigin, duatClientOriginYaw, false);
                    ResetDuatClientSession(player, false, true, now);
                    ReleaseDuatPresentation(player, now);
                    duatClientSerial = packet.Sequence;
                    break;
                }
            }
        }

        private void SendClientReply(ComponentPlayer player, byte kind)
        {
            if (player == null || CommonLib.WorkType != WorkType.Client) return;
            uint serial = kind == DuatRules.KindReady ? duatClientPrepareSerial : duatClientCommitSerial;
            if (serial == 0) return;
            var packet = new DuatPackage
            {
                Sequence = serial, Kind = kind, Phase = duatClientPhase,
                Caster = duatClientCaster, Boss = duatClientBoss,
                AnchorX = duatClientAnchorX, AnchorZ = duatClientAnchorZ,
                Point = duatClientTarget, Yaw = duatClientTargetYaw
            };
            try { CommonLib.Net?.QueuePackage(packet); }
            catch (Exception error) { Log.Warning("[SCIEPort:Duat] Reply send failed: " + error.GetType().Name); }
        }

        private void UpdateDuatClient(float dt, double now)
        {
            ComponentPlayer player = players != null ? players.MainPlayer : null;
            if (player == null)
            {
                return;
            }
            bool alive = player.IsAddedToProject && player.ComponentHealth != null && player.ComponentHealth.Health > 0f;
            if (!alive && (duatClientActive || duatClientInDuat))
            {
                ClearDuatPresentation(player);
                ResetDuatClientOnDeath(player, now);
                return;
            }
            if (player.ComponentBody != null &&
                (duatClientPhase == DuatRules.PhaseLoading || duatClientPhase == DuatRules.PhaseReturning) &&
                duatClientPrepareSerial != 0 && !duatClientCommitted && duatClientLease != null &&
                ClientTargetChunksReady())
            {
                if (!duatClientReadySent || now >= duatClientNextReady)
                {
                    duatClientReadySent = true;
                    duatClientNextReady = now + 1.0;
                    SendClientReply(player, DuatRules.KindReady);
                }
            }
            // Do not clamp a committed overworld position back into the arena while waiting for Finish.
            if (duatClientInDuat && duatClientPhase == DuatRules.PhaseInDuat && alive && player.ComponentBody != null)
            {
                Vector3 pos = player.ComponentBody.Position;
                if (DuatRules.ClampToArena(duatClientAnchorX, duatClientAnchorZ, pos.X, pos.Y, pos.Z, out float x, out float y, out float z))
                    SetPlayerPosition(player, new Vector3(x, y, z), YawOf(player.ComponentBody.Rotation), false);
            }
            if (duatClientVictory && duatClientExitSent && now >= duatClientExitNext)
                duatClientExitSent = false;
            if (duatClientLease != null && duatClientLeaseUntil > 0 && now >= duatClientLeaseUntil)
            {
                // A lost Finish must not leave the black transition over a committed destination.
                if (duatClientCommitted)
                {
                    ReleaseDuatPresentation(player, now);
                    if (duatClientPhase == DuatRules.PhaseReturning)
                        ResetDuatClientSession(player, false, true, now);
                }
                DisposeClientLease();
            }
        }

        private bool ClientTargetChunksReady()
        {
            if (duatClientMode == 0)
            {
                for (int dx = -32; dx <= 32; dx += 16)
                for (int dz = -32; dz <= 32; dz += 16)
                    if (!ChunkValid(duatClientAnchorX + 40 + dx, duatClientAnchorZ + 40 + dz)) return false;
                return true;
            }
            return ChunksReadyAround(duatClientTarget.X, duatClientTarget.Z);
        }

        private void DisposeClientLease()
        {
            if (duatClientLease == null) return;
            try { duatClientLease.Dispose(); } catch { }
            duatClientLease = null;
            duatClientLeaseUntil = 0;
        }

        private void ResetDuatClientOnDeath(ComponentPlayer player, double now)
        {
            bool restore = false;
            ResetDuatClientSession(player, restore, true, now);
            DisposeClientLease();
        }

        private void ResetDuatClientSession(ComponentPlayer player, bool restore, bool keepPresentation, double now)
        {
            if (CommonLib.WorkType != WorkType.Client) return;
            if (restore && duatClientInDuat && player != null && PlayerAlive(player))
                SetPlayerPosition(player, duatClientOrigin, duatClientOriginYaw, false);
            duatClientActive = false;
            duatClientInDuat = false;
            duatClientPhase = DuatRules.PhaseNone;
            duatClientReadySent = false;
            duatClientCommitted = false;
            duatClientVictory = false;
            duatClientExitSent = false;
            duatClientExitNext = 0;
            duatClientPrepareSerial = 0;
            duatClientCommitSerial = 0;
            duatClientMode = 0;
            if (!keepPresentation && player != null) ClearDuatPresentation(player);
            if (duatClientLease != null)
            {
                duatRetired.Add(new DuatRetiredLease { Lease = duatClientLease, Until = now + .75 });
                duatClientLease = null;
                duatClientLeaseUntil = 0;
            }
        }
    }
}
