using System.Collections.Generic;
using Game;
using SCIEPort.Features.Inventory;
using SCIEPort.Features.Santa;

using Engine;
using Engine.Graphics;

namespace SCIEPort.Features.FourSaints
{
    /// <summary>
    /// Null-safe replacement for SCNET x25.01.17's sparse clothing enumeration.
    /// Loading, rendering and durability remain implemented by the verified base block.
    /// </summary>
    public sealed class ClothingBlock : Game.ClothingBlock
    {
        /// <summary>Preserves the native clothing block ID and all existing save values.</summary>
        public new const int Index = 203;

        /// <summary>Use wearable meshes for the two sets and native icons for other clothing.</summary>
        public override void DrawBlock(PrimitivesRenderer3D renderer, int value, Color color, float size,
            ref Matrix matrix, DrawBlockEnvironmentData environment)
        {
            int index = GetClothingIndex(Terrain.ExtractData(value));
            if (PortInventoryRules.IsSanta(Index, index) &&
                SantaSuitRenderer.DrawIcon(index, renderer, color, size, ref matrix, environment)) return;
            if (index == FourSaintsRules.QinglongIndex &&
                QinglongCrownRenderer.DrawIcon(renderer, color, size, ref matrix, environment)) return;
            if (FourSaintsArmorRenderer.DrawIcon(index, renderer, color, size, ref matrix, environment)) return;
            base.DrawBlock(renderer, value, color, size, ref matrix, environment);
        }

        /// <summary>Keep ordinary and dyed clothing in their native categories.</summary>
        public override string GetCategory(int value)
        {
            int clothingIndex=GetClothingIndex(Terrain.ExtractData(value));
            int contents = Terrain.ExtractContents(value);
            return PortInventoryRules.IsSaint(contents, clothingIndex) || PortInventoryRules.IsSanta(contents, clothingIndex)
                ? PortInventoryRules.Gear : base.GetCategory(value);
        }

        /// <summary>Enumerates native and mod clothing without dereferencing sparse null slots.</summary>
        public override IEnumerable<int> GetCreativeValues()
        {
            foreach (ClothingData clothingData in FourSaintsClothingRules.NonNullInDisplayOrder(
                m_clothingData,
                item => item.DisplayIndex))
            {
                int colorsCount = clothingData.CanBeDyed ? 16 : 1;
                for (int color = 0; color < colorsCount; color++)
                {
                    int data = SetClothingColor(SetClothingIndex(0, clothingData.Index), color);
                    yield return Terrain.MakeBlockValue(Index, 0, data);
                }
            }
        }
    }
}
