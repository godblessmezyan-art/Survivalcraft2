#pragma warning disable CS1591
using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;
using Game;
using SCIEPort.Features.Chef;
using SCIEPort.Features.Inventory;
using SCIEPort.Features.MountainShelter;
using SCIEPort.Features.OffroadVehicles;

namespace SCIEPort.Features.Santa
{
    public sealed class SantaEggBlock : FlatBlock
    {
        public const int Index = 825;
        private Texture2D icon;

        public override void Initialize()
        {
            if (icon == null) icon = BlockTextureAtlas.Load("Textures/SantaEgg");
            base.Initialize();
        }

        public override int GetTextureSlotCount(int value) => 1;
        public override int GetFaceTextureSlot(int face, int value) => 0;

        public override void DrawBlock(PrimitivesRenderer3D renderer, int value, Color color, float size,
            ref Matrix matrix, DrawBlockEnvironmentData environment)
            => BlocksManager.DrawFlatBlock(renderer, value, size, ref matrix, icon, color, false, environment);
    }

    internal static class SantaGifts
    {
        private static readonly (int Index, int Min, int Max)[] Valuables =
        {
            (DiamondChunkBlock.Index, 2, 5), (DiamondAxeBlock.Index, 1, 1), (DiamondPickaxeBlock.Index, 1, 1),
            (IronIngotBlock.Index, 10, 16), (CopperIngotBlock.Index, 12, 20)
        };

        private static readonly (int Index, int Min, int Max)[] Supplies =
        {
            (MushroomChickenBlock.Index, 3, 6), (SaltFishBlock.Index, 3, 6), (ApplePieBlock.Index, 3, 6),
            (CoalChunkBlock.Index, 7, 12), (FurBlock.Index, 4, 8), (LeatherBlock.Index, 3, 7),
            (TorchBlock.Index, 8, 16), (IronShovelBlock.Index, 1, 1), (IronAxeBlock.Index, 1, 1),
            (IronPickaxeBlock.Index, 1, 1), (StickBlock.Index, 8, 16), (CookedBirdBlock.Index, 3, 6)
        };

        internal static IEnumerable<(int Value, int Count)> Create(System.Random random)
        {
            int count = random.Next(8, 13);
            var giftSlots = new List<(int Index, int Min, int Max)>(count);
            Select(Valuables, 2, giftSlots, random);
            if (random.Next(10) == 0)
                giftSlots.Add((random.Next(3) == 0 ? OffroadCarBlock.Index : MountainShelterBlock.Index, 1, 1));
            int clothing = SantaSuit.RandomGift(random);
            if (clothing != 0) giftSlots.Add((ClothingBlock.Index, 1, 1));
            giftSlots.Add((ChristmasPresentBlock.Index, 1, 1));
            giftSlots.Add((ChristmasStockingBlock.Index, 1, 1));
            Select(Supplies, count - giftSlots.Count, giftSlots, random);
            for (int i = 0; i < giftSlots.Count; i++)
            {
                int j = random.Next(i, giftSlots.Count);
                var gift = giftSlots[j];
                giftSlots[j] = giftSlots[i];
                int value = gift.Index == ClothingBlock.Index ? clothing : Terrain.MakeBlockValue(gift.Index);
                yield return (value, random.Next(gift.Min, gift.Max + 1));
            }
        }

        private static void Select((int Index, int Min, int Max)[] pool, int count,
            List<(int Index, int Min, int Max)> result, System.Random random)
        {
            var remaining = new List<(int Index, int Min, int Max)>(pool);
            for (int i = 0; i < count; i++)
            {
                int index = random.Next(remaining.Count);
                result.Add(remaining[index]);
                remaining.RemoveAt(index);
            }
        }
    }
}
