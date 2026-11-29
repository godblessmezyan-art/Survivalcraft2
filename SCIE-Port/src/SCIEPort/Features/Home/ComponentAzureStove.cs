using System;
using Engine;
using Game;
using Game.NetWork;
using Game.NetWork.Packages;
using SCIEPort.Features.Architecture;

namespace SCIEPort.Features.Home
{
    /// <summary>Runs native heat recipes and inventory synchronization without changing the stove's content ID.</summary>
    public sealed class ComponentAzureStove : ComponentFurnace, IUpdateable
    {
        private const float BatchSeconds = 6.667f;
        private float recipeHeat = -1f;
        private ComponentPlayer lastOperator;
        private double nextVisualWrite;

        internal void SetOperator(ComponentPlayer player) { lastOperator = player; }

        private Block Fuel(int value)
        {
            Block block = BlocksManager.Blocks[Terrain.ExtractContents(value)];
            return block != null && block.FuelHeatLevel > 0f && block.FuelFireDuration > 0f &&
                block.GetExplosionPressure(value) <= 0f ? block : null;
        }

        /// <inheritdoc/>
        public override int GetSlotCapacity(int slotIndex, int value)
        {
            if (slotIndex < 0 || slotIndex >= SlotsCount || slotIndex == ResultSlotIndex || slotIndex == RemainsSlotIndex) return 0;
            if (slotIndex == FuelSlotIndex && Fuel(value) == null) return 0;
            return base.GetSlotCapacity(slotIndex, value);
        }

        /// <inheritdoc/>
        public override bool AddNetSlotItems(int slotIndex, int value, int count)
        {
            int capacity = GetSlotCapacity(slotIndex, value);
            if (count <= 0 || count > capacity || GetSlotCount(slotIndex) > capacity - count) return false;
            if (!base.AddNetSlotItems(slotIndex, value, count)) return false;
            m_updateSmeltingRecipe = true;
            return true;
        }

        /// <inheritdoc/>
        public override int RemoveNetSlotItems(int slotIndex, int count)
        {
            if (count <= 0) return 0;
            int removed = base.RemoveNetSlotItems(slotIndex, count);
            if (removed > 0) m_updateSmeltingRecipe = true;
            return removed;
        }

        void IUpdateable.Update(float dt)
        {
            // The native implementation switches contents to 64/65. The interface dispatch
            // here preserves the mod ID while reusing the native entity, recipes and UI.
            if (CommonLib.WorkType == WorkType.Client || !IsAddedToProject) return;
            Point3 p = m_componentBlockEntity.Coordinates;
            var terrain = m_subsystemTerrain.Terrain;
            if (terrain.GetChunkAtCell(p.X, p.Z)?.State != TerrainChunkState.Valid) return;
            int value = terrain.GetCellValue(p.X, p.Y, p.Z);
            if (Terrain.ExtractContents(value) != AzureArchitecture.Stove) return;

            bool wasBurning = m_heatLevel > 0f;
            float remaining = m_fireTimeRemaining;
            m_fireTimeRemaining = Math.Max(0f, remaining - dt);
            if (m_fireTimeRemaining == 0f) m_heatLevel = 0f;
            Block fuel = GetSlotCount(FuelSlotIndex) > 0 ? Fuel(GetSlotValue(FuelSlotIndex)) : null;
            float available = m_heatLevel > 0f ? m_heatLevel : fuel?.FuelHeatLevel ?? 0f;
            if (m_updateSmeltingRecipe || available != recipeHeat)
            {
                CraftingRecipe next = available > 0f ? FindSmeltingRecipe(available) : null;
                if (next != m_smeltingRecipe) m_smeltingProgress = 0f;
                m_smeltingRecipe = next != null && next.ResultValue != 0 ? next : null;
                recipeHeat = available;
                m_updateSmeltingRecipe = false;
            }
            if (m_smeltingRecipe != null && m_heatLevel == 0f && fuel != null)
            {
                RemoveSlotItems(FuelSlotIndex, 1);
                m_heatLevel = fuel.FuelHeatLevel;
                m_fireTimeRemaining = fuel.FuelFireDuration;
            }
            if (m_smeltingRecipe != null && m_heatLevel > 0f)
            {
                m_smeltingProgress = Math.Min(1f, m_smeltingProgress + dt / BatchSeconds);
                if (m_smeltingProgress >= 1f) FinishBatch();
            }
            if (m_smeltingRecipe == null) m_smeltingProgress = 0f;

            UpdateFlame(p, value, m_heatLevel > 0f);
            if (wasBurning && m_heatLevel == 0f && CommonLib.WorkType == WorkType.Server)
                CommonLib.Net.QueuePackage(new ComponentFurnacePackage(Entity.EntityId, 0f, m_smeltingProgress, 0f));
        }

        private void FinishBatch()
        {
            CraftingRecipe recipe = m_smeltingRecipe;
            for (int i = 0; i < m_furnaceSize; i++)
                if (GetSlotCount(i) > 0) RemoveSlotItems(i, 1);
            PutResult(ResultSlotIndex, recipe.ResultValue, recipe.ResultCount);
            if (recipe.RemainsValue != 0 && recipe.RemainsCount > 0)
                PutResult(RemainsSlotIndex, recipe.RemainsValue, recipe.RemainsCount);
            m_smeltingRecipe = null;
            m_smeltingProgress = 0f;
            m_updateSmeltingRecipe = true;
        }

        private void PutResult(int index, int value, int count)
        {
            var slot = m_slots[index];
            slot.Value = value;
            slot.Count += count;
            OnSlotChange(index);
        }

        private void UpdateFlame(Point3 p, int value, bool burning)
        {
            int data = Terrain.ExtractData(value);
            if (((data & ArchitectureRules.LightOff) != 0) == burning || Time.RealTime < nextVisualWrite) return;
            nextVisualWrite = Time.RealTime + .5;
            ComponentPlayer owner = m_componentBlockEntity.OwnPlayerData?.ComponentPlayer;
            ComponentPlayer actor = lastOperator?.IsAddedToProject == true && lastOperator.Project == Project ? lastOperator : owner;
            Territoriy region;
            if (SubsystemBedrockBlockBehavior.CheckIsInTerritoriy(p.X, p.Z, out region) &&
                (!region.AllowBlockBehavior || region.IsVisible && SubsystemBedrockBlockBehavior.IsInTerritoriyBorder(region, p.X, p.Z)) &&
                (actor?.IsAddedToProject != true || !SubsystemBedrockBlockBehavior.AllowPlayerAction(actor, region))) return;
            m_subsystemTerrain.ChangeCell(p.X, p.Y, p.Z,
                Terrain.ReplaceData(value, data ^ ArchitectureRules.LightOff), true, actor?.ComponentMiner);
        }
    }
}
