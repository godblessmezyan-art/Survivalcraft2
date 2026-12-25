using Game;
using SCIEPort.Features.Apple;
using SCIEPort.Features.Chef;

namespace SCIEPort.Features.Santa
{
    internal static class ChristmasRewards
    {
        // Persistent codes 1..12. Append only. Neither containers nor arbitrary DATA are rewards.
        private static readonly int[] Items =
        {
            IronIngotBlock.Index, CopperIngotBlock.Index, LeatherBlock.Index, FurBlock.Index,
            CoalChunkBlock.Index, TorchBlock.Index, CookedBirdBlock.Index, IronShovelBlock.Index,
            ApplePieBlock.Index, SaltFishBlock.Index, MushroomChickenBlock.Index, IronAxeBlock.Index
        };

        internal static int StockingItem(int data)
        {
            int code = data >> 2;
            return code > 0 && code <= Items.Length ? Items[code - 1] : 0;
        }

        internal static int Refill(int data, System.Random random)
        {
            if (data < 0 || (data >> 2) > Items.Length) return data;
            int previous = data >> 2;
            int code = 1 + random.Next(Items.Length - (previous > 0 ? 1 : 0));
            if (previous > 0 && code >= previous) code++;
            return (code << 2) | (data & 3);
        }

        internal static BlockDropValue[] Open(System.Random random)
            => new[]
            {
                new BlockDropValue { Value = Terrain.MakeBlockValue(AppleBlock.Index), Count = random.Next(1, 4) },
                new BlockDropValue { Value = Terrain.MakeBlockValue(CandyCaneBlock.Index), Count = 1 },
                new BlockDropValue { Value = Terrain.MakeBlockValue(Items[random.Next(Items.Length)]), Count = 1 }
            };
    }
}
