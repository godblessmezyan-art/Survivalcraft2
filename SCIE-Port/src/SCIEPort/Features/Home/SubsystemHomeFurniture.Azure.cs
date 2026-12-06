using System;
using System.Collections.Generic;
using Engine;
using Game;
using Game.NetWork;
using Game.NetWork.Packages;
using SCIEPort.Features.Architecture;

namespace SCIEPort.Features.Home
{
    public sealed partial class SubsystemHomeFurniture
    {
        private bool chandelierUsedThisFrame;
        private bool chandelierHalted;
        private bool curtainHalted;

        private static bool IsAzureSwitch(int id, int data) => ArchitectureRules.Valid(id, data) &&
            (id == AzureArchitecture.Controller || id == AzureArchitecture.Canopy && AzureCurtain.IsCurtain(data) ||
             AzureArchitecture.IsNightstand(id, data) ||
             (id == AzureArchitecture.Lighting && ArchitectureRules.Form(id, data) != 3));

        private static Point3 Above(Point3 p) => new Point3(p.X, p.Y + 1, p.Z);
        private static int WardrobeUpper(int rootValue) => Terrain.MakeBlockValue(AzureArchitecture.WardrobeUpper, 0, Terrain.ExtractData(rootValue) & 7);
        private bool AzureWardrobeReady(Point3 root, int rootValue) =>
            AzureArchitecture.IsWardrobe(Terrain.ExtractContents(rootValue), Terrain.ExtractData(rootValue)) &&
            Ready(Above(root)) && Signature(Above(root)) == WardrobeUpper(rootValue);

        private bool TryAzureWardrobeRoot(Point3 upper, int upperValue, out Point3 root)
        {
            root = new Point3(upper.X, upper.Y - 1, upper.Z);
            if (!Ready(root)) return false;
            int candidate = Value(root);
            return AzureArchitecture.IsWardrobe(Terrain.ExtractContents(candidate), Terrain.ExtractData(candidate)) &&
                Terrain.ReplaceLight(upperValue, 0) == WardrobeUpper(candidate);
        }

        private bool InitializeAzureWardrobe(Point3 root, int rootValue, ComponentMiner miner)
        {
            Point3 upper = Above(root);
            if (miner?.ComponentPlayer == null) return false;
            if (!Ready(upper)) { RemoveRoot(root, miner); return false; }
            int before = Signature(upper), next = WardrobeUpper(rootValue);
            if (before == next) return true;
            if (Terrain.ExtractContents(before) != 0) { RemoveRoot(root, miner); return false; }

            var result = HomeCellTransaction.Apply(() => Signature(upper), v => Change(upper, v, miner), before, next, out Exception error);
            if (result == HomeCellTransaction.Result.Applied) return true;
            if (result == HomeCellTransaction.Result.RollbackFailed) HaltFootprints(error);
            else RemoveRoot(root, miner);
            return false;
        }

        private void RemoveAzureWardrobeUpper(Point3 root, int oldValue)
        {
            Point3 upper = Above(root);
            if (upper.Y < 1 || upper.Y > 254) return;
            if (Signature(upper) != WardrobeUpper(oldValue)) return;
            // The root was already removed through an authoritative placement/removal path.
            // Clear only its matching owned proxy, as for existing Home furniture.
            SubsystemTerrain.ChangeCellNet(upper.X, upper.Y, upper.Z, 0);
            CommonLib.Net.QueuePackage(new SubsystemTerrainPackage(upper.X, upper.Y, upper.Z, 0));
        }

        private ComponentAzureStove EnsureAzureStove(Point3 p, ComponentMiner miner)
        {
            var entity = m_subsystemBlockEntities.GetBlockEntity(p.X, p.Y, p.Z);
            if (entity == null && miner?.ComponentPlayer != null)
            {
                m_subsystemBlockEntities.CreateBlockEntity("SCIEPortAzureStove", p, miner);
                entity = m_subsystemBlockEntities.GetBlockEntity(p.X, p.Y, p.Z);
            }
            return entity?.Entity.FindComponent<ComponentAzureStove>(false);
        }

        private void OpenAzureStove(Point3 p, ComponentPlayer player, Client reply)
        {
            var stove = EnsureAzureStove(p, player.ComponentMiner);
            if (stove == null) return;
            stove.SetOperator(player);
            if (reply != null) CommonLib.Net.QueuePackage(new BlockEditPackage(stove) { To = reply });
            else if (player.PlayerData.IsMainPlayer)
                player.ComponentGui.ModalPanelWidget = new FurnaceWidget(player.ComponentMiner.Inventory, stove);
        }

        private static Point3 ChandelierCenter(Point3 control, int data)
        {
            int x = (data & 4) == 0 ? -3 : 3;
            int z = -5;
            for (int i = 0; i < (data & 3); i++) { int nextX = z; z = -x; x = nextX; }
            return new Point3(control.X + x, control.Y + 8, control.Z + z);
        }

        private readonly struct ChandelierLamp
        {
            internal readonly Point3 Delta;
            internal readonly int Form;
            internal ChandelierLamp(int x, int y, int z, int form) { Delta = new Point3(x,y,z); Form = form; }
        }

        private static readonly ChandelierLamp[] ChandelierLamps = {
            new ChandelierLamp(0,0,0,1), new ChandelierLamp(0,-1,0,0),
            new ChandelierLamp(-1,0,0,2), new ChandelierLamp(1,0,0,2),
            new ChandelierLamp(0,0,-1,2), new ChandelierLamp(0,0,1,2)
        };

        private void ToggleAzureChandelier(Point3 control, int data, ComponentPlayer player)
        {
            if (chandelierHalted || chandelierUsedThisFrame) return;
            chandelierUsedThisFrame = true;
            Point3 center = ChandelierCenter(control, data);
            var cells = new Point3[ChandelierLamps.Length];
            var before = new int[cells.Length];
            var after = new int[cells.Length];
            bool anyLit = false;
            for (int i = 0; i < cells.Length; i++)
            {
                var lamp = ChandelierLamps[i];
                Point3 p = center + lamp.Delta;
                if (!Ready(p) || !SeatPermission(player, p)) return;
                int actual = Signature(p), lampData = Terrain.ExtractData(actual);
                if (Terrain.ExtractContents(actual) != AzureArchitecture.Lighting || !ArchitectureRules.Valid(AzureArchitecture.Lighting, lampData) ||
                    ArchitectureRules.Form(AzureArchitecture.Lighting, lampData) != lamp.Form) return;
                cells[i] = p;
                before[i] = actual;
                anyLit |= (lampData & ArchitectureRules.LightOff) == 0;
            }

            for (int i = 0; i < cells.Length; i++)
            {
                int updated = Terrain.ExtractData(before[i]) & ~ArchitectureRules.LightOff;
                if (anyLit) updated |= ArchitectureRules.LightOff;
                after[i] = Terrain.ReplaceData(before[i], updated);
            }
            ApplyAzureGroup(cells, before, after, player.ComponentMiner, "Chandelier", ref chandelierHalted);
        }

        private void ToggleAzureCurtain(Point3 hit, int data, ComponentPlayer player)
        {
            if (curtainHalted) return;
            var cells = AzureCurtain.Group(hit, data, p => p.Y > 0 && p.Y < 255 ? Signature(p) : 0);
            var before = new int[cells.Count];
            var after = new int[cells.Count];
            bool close = !AzureCurtain.IsClosed(data);
            for (int i = 0; i < cells.Count; i++)
            {
                Point3 p = cells[i];
                if (!Ready(p) || !SeatPermission(player, p)) return;
                before[i] = Signature(p);
                int nextData = Terrain.ExtractData(before[i]) & ~AzureArchitecture.CurtainClosed;
                if (close) nextData |= AzureArchitecture.CurtainClosed;
                after[i] = Terrain.ReplaceData(before[i], nextData);
            }
            ApplyAzureGroup(cells, before, after, player.ComponentMiner, "Curtain", ref curtainHalted);
        }

        private void ApplyAzureGroup(IReadOnlyList<Point3> cells, int[] before, int[] after,
            ComponentMiner miner, string feature, ref bool halted)
        {
            for (int i = 0; i < cells.Count; i++)
            {
                if (after[i] == before[i]) continue;
                Point3 p = cells[i];
                var result = HomeCellTransaction.Apply(() => Signature(p), v => Change(p, v, miner), before[i], after[i], out Exception error);
                if (result == HomeCellTransaction.Result.Applied) continue;

                if (result == HomeCellTransaction.Result.RollbackFailed) halted = true;
                for (int j = i - 1; j >= 0; j--)
                {
                    Point3 prior = cells[j];
                    if (after[j] == before[j] || Signature(prior) != after[j]) continue;
                    var undo = HomeCellTransaction.Apply(() => Signature(prior), v => Change(prior, v, miner), after[j], before[j], out Exception undoError);
                    if (undo != HomeCellTransaction.Result.Applied) { halted = true; error = undoError ?? error; }
                }
                if (halted || error != null)
                    Log.Error("[SCIEPort:Azure] " + feature + " write interrupted at " + p + ": " + result + " " + error);
                return;
            }
        }
    }
}
