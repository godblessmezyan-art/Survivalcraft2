using System;

namespace SCIEPort.Features.Chef
{
    internal sealed class ChefMeals
    {
        internal const int Capacity = 5;
        internal const float Interval = 60f;
        private readonly byte[] meals = new byte[Capacity];
        private float work;

        internal int Count { get; private set; }
        internal int Peek => Count == 0 ? -1 : meals[0];

        internal void Work(float dt, Func<int> nextMeal)
        {
            if (Count >= Capacity || dt <= 0f) return;
            work += dt;
            if (work < Interval) return;
            meals[Count++] = (byte)nextMeal();
            work -= Interval;
        }

        internal void Take()
        {
            if (Count == 0) return;
            --Count;
            Array.Copy(meals, 1, meals, 0, Count);
        }

        internal void Load(float progress, string stock)
        {
            work = float.IsNaN(progress) ? 0f : Math.Max(0, Math.Min(progress, Interval));
            Count = 0;
            foreach (char digit in stock)
            {
                if (Count >= Capacity) break;
                if (digit >= '0' && digit <= '2') meals[Count++] = (byte)(digit - '0');
            }
        }

        internal void Save(out float progress, out string stock)
        {
            progress = work;
            var digits = new char[Count];
            for (int i = 0; i < Count; i++) digits[i] = (char)('0' + meals[i]);
            stock = new string(digits);
        }

        internal static int Contents(int meal)
        {
            switch (meal)
            {
                case 0: return MushroomChickenBlock.Index;
                case 1: return SaltFishBlock.Index;
                case 2: return ApplePieBlock.Index;
                default: throw new ArgumentOutOfRangeException(nameof(meal));
            }
        }
    }
}
