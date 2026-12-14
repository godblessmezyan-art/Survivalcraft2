using System;
using System.Collections.Generic;
using SCIEPort.Features.Blueprints.Core.Blueprints;
using Game;
using Game.NetWork;
using SCIEPort.Features.Blueprints.Core;
using SCIEPort.Features.Blueprints.Core.Safety;
using SCIEPort.Features.Blueprints.Core.Transactions;

namespace SCIEPort.Features.Blueprints
{
    /// <summary>
    /// The single adapter that translates the pure ITerrainGateway contract onto
    /// the real x25.01.17 SubsystemTerrain/Terrain. It is only ever constructed
    /// and used on the main thread (from SubsystemBlockBehavior.OnUse or the
    /// GuiUpdate tick), never from a background thread. ChangeCell is used for
    /// writes because it is the engine's own main-thread entry point that also
    /// handles lighting/geometry refresh and protection checks.
    /// </summary>
    internal sealed class GameTerrainGateway : ITerrainGateway, IConstructionTerrainGateway, IReplacementPolicy
    {
        private readonly SubsystemTerrain _subsystemTerrain;
        private readonly Terrain _terrain;
        private readonly ComponentMiner actor;

        // Cached BlockIndex -> Block map over BlocksManager.Blocks, built once on the
        // main thread. Used by IsCellSoftObstruction to decide whether a non-air cell
        // is a walk-through plant/snow (safe to clear) or solid/structural (protect).
        // Keyed by Block.BlockIndex (NOT the array slot) so the mapping is exact even
        // if the array order ever diverges from the numeric ids.
        private static Dictionary<int, Block> _idToBlock;

        public GameTerrainGateway(SubsystemTerrain subsystemTerrain, ComponentMiner actor = null)
        {
            this.actor = actor;
            _subsystemTerrain = subsystemTerrain;
            _terrain = subsystemTerrain.Terrain;
        }

        public CellEditability InspectCell(CellPos cell)
        {
            if (_terrain == null)
            {
                return new CellEditability(cell, CellEditabilityStatus.TerrainNull);
            }
            if (!WorldBounds.IsYValid(cell.Y))
            {
                return new CellEditability(cell, CellEditabilityStatus.InvalidY);
            }
            if (!_terrain.IsCellValid(cell.X, cell.Y, cell.Z))
            {
                // Engine says this coordinate is outside the valid terrain extent.
                // A wait will not fix it, so the planner treats it as a hard failure.
                return new CellEditability(cell, CellEditabilityStatus.InvalidCell);
            }

            TerrainChunk chunk = _terrain.GetChunkAtCell(cell.X, cell.Z);
            if (chunk == null)
            {
                // No chunk object for this column yet; it may still stream in.
                return new CellEditability(cell, CellEditabilityStatus.ChunkMissing);
            }

            int stateOrdinal = (int)chunk.State;
            bool loaded = chunk.IsLoaded;
            int chunkX = chunk.Coords.X;
            int chunkZ = chunk.Coords.Y;

            // Native ChangeCellNet downgrades the neighborhood to InvalidLight.
            // Once block behaviors are initialized, relighting and remeshing do
            // not invalidate its block contents. Freshly generating chunks still wait.
            bool stateValid = chunk.State == TerrainChunkState.Valid ||
                (chunk.State >= TerrainChunkState.InvalidLight && chunk.AreBehaviorsNotified);
            bool contentsReady = chunk.Cells != null;

            if (!stateValid)
            {
                return new CellEditability(
                    cell, CellEditabilityStatus.ChunkStateNotReady,
                    true, chunkX, chunkZ, stateOrdinal, loaded);
            }
            if (!contentsReady)
            {
                return new CellEditability(
                    cell, CellEditabilityStatus.ChunkContentsNotReady,
                    true, chunkX, chunkZ, stateOrdinal, loaded);
            }

            return CellEditability.Ok(cell);
        }

        public bool IsCellEditable(CellPos cell)
        {
            return InspectCell(cell).IsEditable;
        }

        public bool IsCellAir(CellPos cell)
        {
            int value;
            if (!TryGetCellValue(cell, out value))
            {
                return false;
            }
            return Terrain.ExtractContents(value) == 0;
        }

        /// <summary>
        /// Resolve a terrain contents value (a BlockIndex) to its real Block through a
        /// lazily built cache. Returns null when the id is unknown so callers fail safe.
        /// Only ever touched on the main thread, so no locking is required.
        /// </summary>
        private static Block BlockById(int blockIndex)
        {
            var map = _idToBlock;
            if (map == null)
            {
                map = new Dictionary<int, Block>();
                Block[] blocks = BlocksManager.Blocks;
                if (blocks != null)
                {
                    for (int i = 0; i < blocks.Length; i++)
                    {
                        Block b = blocks[i];
                        if (b != null && !map.ContainsKey(b.BlockIndex))
                        {
                            map[b.BlockIndex] = b;
                        }
                    }
                }
                _idToBlock = map;
            }
            Block found;
            return map.TryGetValue(blockIndex, out found) ? found : null;
        }

        /// <summary>
        /// A "soft obstruction" is a non-air cell a walk-through block occupies — grass,
        /// flowers, tall grass, dead bushes, snow layers and similar plants the engine
        /// flags IsCollidable == false. In clear-soft mode the builder may replace these.
        /// Air (contents 0) is handled elsewhere (returns false here so the "target not
        /// air" bookkeeping stays accurate); fluids are deliberately protected so a build
        /// never silently drains water; and every solid/collidable block — real terrain
        /// and any player structure — returns false so it is never wiped. An unresolvable
        /// id also returns false (fail safe: never clear what we cannot classify).
        /// </summary>
        public bool IsCellSoftObstruction(CellPos cell)
        {
            int value;
            if (!TryGetCellValue(cell, out value))
            {
                return false;
            }
            int contents = Terrain.ExtractContents(value);
            if (contents == 0)
            {
                return false; // air — not an obstruction at all
            }
            Block block = BlockById(contents);
            if (block == null)
            {
                return false; // unknown block -> protect, never auto-clear
            }
            if (block is FluidBlock)
            {
                return false; // water/lava -> never silently removed
            }
            return !block.IsCollidable; // walk-through plants/snow only
        }

        public bool TryGetCellValue(CellPos cell, out int value)
        {
            bool editable = IsCellEditable(cell);
            value = editable ? _terrain.GetCellValueFast(cell.X, cell.Y, cell.Z) : 0;
            return editable;
        }

        public bool SetCellValue(CellPos cell, int value)
        {
            if (!IsCellEditable(cell))
            {
                return false;
            }
            if(CommonLib.WorkType==WorkType.Client)
            {
                // Native ChangeCell ignores Client. Predict locally, then request the host
                // through the target game's existing terrain channel (ID7, RequestChangeCell).
                _subsystemTerrain.ChangeCellNet(cell.X,cell.Y,cell.Z,value,true,actor);
                if(BlockById(Terrain.ExtractContents(value)) is DoorBlock && _terrain.GetCellContents(cell.X,cell.Y+1,cell.Z)==0)
                    _subsystemTerrain.ChangeCellNet(cell.X,cell.Y+1,cell.Z,value,true,actor);
                CommonLib.Net.QueuePackage(new Game.NetWork.Packages.SubsystemTerrainPackage(cell.X,cell.Y,cell.Z,value,true));
                return PlacementMatches(_terrain.GetCellValue(cell.X,cell.Y,cell.Z),value);
            }
            Territoriy territory;
            if (actor != null && SubsystemBedrockBlockBehavior.CheckIsInTerritoriy(cell.X,cell.Z,out territory) && !SubsystemBedrockBlockBehavior.AllowPlayerAction(actor.ComponentPlayer,territory)) return false;
            _subsystemTerrain.ChangeCell(cell.X, cell.Y, cell.Z, value, true, actor);
            return PlacementMatches(_terrain.GetCellValue(cell.X, cell.Y, cell.Z), value);
        }

        public bool SupportsAttachment(int value, BlockFamily family, int face)
        {
            Block block = BlockById(Terrain.ExtractContents(value));
            if (block == null) return false;
            return VanillaSupportRules.Supports(block,_subsystemTerrain,value,family,face);
        }

        private bool PlacementMatches(int current, int expected)
        {
            if (Terrain.ExtractContents(current) != Terrain.ExtractContents(expected)) return false;
            Block block = BlockById(Terrain.ExtractContents(expected));
            int actualData = Terrain.ExtractData(current), expectedData = Terrain.ExtractData(expected);
            // Native OnBlockAdded may derive geometry synchronously. Paint must stay exact.
            if (block is FenceBlock) return (actualData & ~15) == (expectedData & ~15);
            if (block is StairsBlock && (expectedData & 24) == 0)
                return (actualData & ~27) == (expectedData & ~27) && (actualData & 24) != 24;
            return ValuesEquivalent(current, expected);
        }

        public bool ValuesEquivalent(int current, int expected)
        {
            return Terrain.ReplaceLight(current, 0) == Terrain.ReplaceLight(expected, 0);
        }

        // A block-value journal cannot reconstruct inventories or linked cells.
        public bool CanReplace(CellPos cell, int value)
        {
            int id = Terrain.ExtractContents(value);
            if (id == 0) return true;
            Block block = BlockById(id);
            if (block == null || block is DoorBlock || block is Suspension.SuspendedItemBlock) return false;
            int data = Terrain.ExtractData(value);
            if (Home.HomeRules.IsStorage(id) || Home.HomeRules.HasFootprint(id, data) || Home.HomeRules.IsTall(id) ||
                Home.HomeRules.IsFootprintPart(id, data) || id == Home.HomeRules.Upper ||
                id == Architecture.AzureArchitecture.WardrobeUpper || id == Architecture.AzureArchitecture.Stove) return false;
            switch (block.GetType().Name)
            {
                case "ChestBlock": case "FurnaceBlock": case "LitFurnaceBlock":
                case "DispenserBlock": case "CraftingTableBlock": case "FurnitureBlock":
                case "SignBlock": case "PostedSignBlock": case "AttachedSignBlock":
                    return false;
            }
            var entities = _subsystemTerrain.Project?.FindSubsystem<SubsystemBlockEntities>();
            return entities == null || entities.GetBlockEntity(cell.X, cell.Y, cell.Z) == null;
        }

        public bool ApplyWithJournal(CellPos cell, int value, List<BlockUndoRecord> journal, out string error)
        {
            error = null;
            int old;
            if (!TryGetCellValue(cell, out old)) { error = "无法读取原值"; return false; }
            if (!CanReplace(cell, old)) { error = "请先移走门、容器或关联家具"; return false; }
            Block next = BlockById(Terrain.ExtractContents(value));
            Block previous = BlockById(Terrain.ExtractContents(old));
            bool placingDoor = next is DoorBlock;
            if (placingDoor && Terrain.ExtractContents(old) != 0)
            { error = "门事务目前只允许空气落点，以保证关联半格可完整回滚"; return false; }
            if (previous is DoorBlock && Terrain.ExtractContents(value) != 0)
            { error = "覆盖已有门需要跨电路事务，目前不支持"; return false; }
            CellPos upper = cell.Add(new CellPos(0, 1, 0));
            int oldUpper = 0;
            if (placingDoor)
            {
                int supportValue;
                if (!TryGetCellValue(cell.Add(new CellPos(0, -1, 0)), out supportValue) ||
                    !TryGetCellValue(upper, out oldUpper))
                { error = "门关联格未就绪"; return false; }
                Block support = BlockById(Terrain.ExtractContents(supportValue));
                if (!VanillaSupportRules.Supports(support, _subsystemTerrain, supportValue, BlockFamily.Door, 4))
                { error = "门下方需要不透明的非门支撑"; return false; }
                if (Terrain.ExtractContents(oldUpper) != 0)
                { error = "门上半格已被占用"; return false; }
            }
            bool success = false;
            try { success = SetCellValue(cell, value); }
            catch (Exception ex) { error = "ChangeCell 异常: " + ex.Message; }
            finally
            {
                RecordMutation(cell, old, journal);
                if (placingDoor) RecordMutation(upper, oldUpper, journal);
            }
            if (success && placingDoor &&
                !ValuesEquivalent(_terrain.GetCellValue(cell.X, cell.Y + 1, cell.Z), value))
            {
                error = "门上半格未生成或与下半格不一致";
                success = false;
            }
            if (!success && error == null) error = "写入被保护或状态复核失败";
            return success;
        }

        private void RecordMutation(CellPos cell, int original, List<BlockUndoRecord> journal)
        {
            // The native write and its immediate callbacks have already run on this thread.
            int actual = _terrain.GetCellValue(cell.X, cell.Y, cell.Z);
            if (!ValuesEquivalent(actual, original))
                journal.Add(new BlockUndoRecord(cell, original, actual));
        }

        /// <summary>
        /// Map a terrain contents value (a BlockIndex) to its vanilla block CLR type
        /// name, or null when the id is unknown. The copier uses this to turn a live
        /// cell into a concrete material key it can (or cannot) reproduce. Main-thread
        /// only, like the rest of the gateway.
        /// </summary>
        public static string TypeNameForContents(int contents)
        {
            if (contents == 0) return null;
            Block block = BlockById(contents);
            if (block == null) return null;
            return block.GetType().Name;
        }

        /// <summary>
        /// A short human classification of a non-air contents value for the copy
        /// report: "fluid" for water/lava, "植被/雪" for a walk-through (non-collidable)
        /// block, otherwise the block type name. Never assumes solidity.
        /// </summary>
        public static string DescribeContents(int contents)
        {
            if (contents == 0) return "空气";
            Block block = BlockById(contents);
            if (block == null) return "未知方块(id=" + contents + ")";
            if (block is FluidBlock) return "流体";
            if (!block.IsCollidable) return "植被/雪";
            return block.GetType().Name;
        }
    }
}
