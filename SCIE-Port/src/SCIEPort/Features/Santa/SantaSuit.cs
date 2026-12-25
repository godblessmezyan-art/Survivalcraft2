using System;
using System.IO;
using System.Xml.Linq;
using Engine;
using Game;
using SCIEPort.Features.Inventory;

namespace SCIEPort.Features.Santa
{
    internal static class SantaSuit
    {
        internal static readonly ClothingSlot[] Slots =
            { ClothingSlot.Head, ClothingSlot.Torso, ClothingSlot.Legs, ClothingSlot.Feet };

        // The native .clo merge sometimes misses a file. Reuse the same XML and game
        // parser for only the empty entries, before the creative catalog is populated.
        internal static void EnsureRegistered(ModEntity entity)
        {
            try
            {
                ClothingBlock block = BlocksManager.Blocks[ClothingBlock.Index] as ClothingBlock;
                if (block != null)
                {
                    for (int i = PortInventoryRules.SantaHat; i <= PortInventoryRules.SantaBoots; i++)
                    {
                        if (i < block.m_clothingData.Count && block.m_clothingData[i] != null) continue;
                        if (entity == null || !entity.GetFile("Assets/SantaSuit.clo", stream => FillMissing(block, stream)))
                            Log.Error("[SCIEPort] SantaSuit.clo unavailable.");
                        return;
                    }
                }
            }
            catch (Exception e)
            {
                Log.Error("[SCIEPort] Santa clothing registration failed: " + e);
            }
        }

        internal static void FillMissing(ClothingBlock block, Stream stream)
        {
            foreach (XElement item in XElement.Load(stream).Descendants("ClothingData"))
            {
                int index = (int)item.Attribute("Index");
                if (!PortInventoryRules.IsSanta(ClothingBlock.Index, index) ||
                    (index < block.m_clothingData.Count && block.m_clothingData[index] != null)) continue;
                try { block.LoadClothingData(item); }
                catch (Exception e) { Log.Error("[SCIEPort] Santa clothing " + index + ": " + e); }
            }
        }

        internal static int RandomGift(System.Random random)
        {
            ClothingBlock block = BlocksManager.Blocks[ClothingBlock.Index] as ClothingBlock;
            int part = random.Next(Slots.Length);
            int index = PortInventoryRules.SantaHat + part;
            if (block == null || index >= block.m_clothingData.Count ||
                block.m_clothingData[index]?.Slot != Slots[part]) return 0;
            return Terrain.MakeBlockValue(ClothingBlock.Index, 0, ClothingBlock.SetClothingIndex(0, index));
        }

        internal static int WornParts(ComponentClothing clothes)
        {
            if (clothes == null) return 0;
            int mask = 0;
            for (int part = 0; part < Slots.Length; part++)
            {
                int value = clothes.GetSlotValue((int)Slots[part]);
                if (Terrain.ExtractContents(value) == ClothingBlock.Index &&
                    ClothingBlock.GetClothingIndex(Terrain.ExtractData(value)) == PortInventoryRules.SantaHat + part)
                    mask |= 1 << part;
            }
            return mask;
        }
    }
}
