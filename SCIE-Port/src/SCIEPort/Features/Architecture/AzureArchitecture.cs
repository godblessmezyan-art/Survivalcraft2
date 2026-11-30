namespace SCIEPort.Features.Architecture
{
    internal static class AzureArchitecture
    {
        internal const int Storage = 865, WardrobeUpper = 866, Stove = 867, Controller = 868;
        internal const int Bed = 869, Roof = 870, Finial = 871, Stone = 872, Glass = 873, Salon = 874,
            Botanical = 875, Lighting = 876, Cabinetry = 877, Canopy = 878, Stair = 879;

        internal static readonly string[][] Names =
        {
            new[] { "蓝缎床头", "蓝缎床尾", "粉缎床头", "粉缎床尾" },
            new[] { "陡瓦下段", "陡瓦上段", "蓝釉坡瓦", "蓝釉斜脊", "蓝釉屋脊", "金边滴水檐", "花冠挑瓦", "深蓝立瓦", "实心蓝釉封瓦", "实心蓝釉坡瓦", "实心蓝釉斜脊", "实心花冠曲瓦", "花冠金肋曲瓦" },
            new[] { "塔尖基座", "金色塔针", "金色针尖", "金色宝珠", "花冠花瓣", "金色百合", "蓝金小尖塔", "星月铜饰" },
            new[] { "白金壁柱", "象牙束柱", "雕花柱头", "柱础", "皇家浮雕檐", "雕花栏杆", "百合纹章", "象牙雕花石砖", "象牙围护石", "连墙雕花柱", "连墙雕花柱头", "连墙浮雕檐", "阳台转向栏杆", "蔷薇花箱栏杆", "皇家尖拱肩", "皇家尖拱顶" },
            new[] { "金线长窗", "尖拱顶", "尖拱肩", "皇家玫瑰花窗", "观景玻璃", "暖房玻璃", "尖拱窗台", "彩绘花窗", "三格尖拱下肩", "三格尖拱上肩", "三格尖拱冠" },
            new[] { "天蓝古典沙发", "蔷薇古典沙发", "镶金茶桌", "皇家餐桌", "软垫餐椅", "书桌", "蓝金脚凳", "蔷薇脚凳", "天蓝双人沙发半座", "三格沙发端座", "三格沙发中段", "双人餐桌半席", "皇家下午茶桌", "蔷薇花束边几" },
            new[] { "粉蔷薇花箱", "樱花花箱", "蔷薇吊篮", "下垂花藤", "雕花瓷盆", "蔷薇花枝", "暖房蕨", "象牙花瓶" },
            new[] { "水晶吊灯垂珠", "水晶吊灯主灯盘", "水晶吊灯副灯盘", "吊灯支链", "皇家壁灯", "床头灯", "蓝晶隐灯", "金色塔灯" },
            new[] { "壁炉火膛", "雕花壁炉罩", "壁炉侧柱", "梳妆台", "镶金橱柜", "皇家灶台", "陶瓷水槽", "皇家衣柜", "皇家藏书柜下段", "皇家藏书柜冠", "蓝金护墙板", "蔷薇护墙板", "星月浮雕挂屏", "皇家餐具吊柜", "炉上花冠浮雕", "皇家备餐岛台" },
            new[] { "床幔立杆", "蓝缎顶幔", "粉缎顶幔", "床幔角", "床幔侧梁接头", "蓝缎窗帘上段", "蓝缎窗帘下段", "蔷薇窗帘上段", "蔷薇窗帘下段", "蓝金垂花窗楣", "蔷薇垂花窗楣", "蓝缎窗帘中段", "蔷薇窗帘中段" },
            new[] { "蓝金踏步", "象牙踏步", "蓝金楼梯侧栏", "蓝金平台", "蔷薇平台", "金色护栏柱", "连续蓝毯踏步" }
        };

        private static readonly string[][] InteriorNames = {
            new[] { "皇家储物台柜", "皇家储物衣柜", "蓝金床头柜灯", "蔷薇床头柜灯", "皇家窄边柜" },
            new[] { "皇家衣柜上部" }, new[] { "皇家功能灶台" }, new[] { "大厅水晶灯开关" }
        };

        internal static bool Owns(int id) => id >= Storage && id <= Stair;
        internal static string[] Forms(int id) => id < Bed ? InteriorNames[id - Storage] : Names[id - Bed];
        internal static bool HasStateBit(int id) => id == Lighting || id == Storage || id == Stove;
        internal static bool IsNightstand(int id, int data)
            => id == Storage && (ArchitectureRules.Form(id, data) == 2 || ArchitectureRules.Form(id, data) == 3);
        internal static bool IsWardrobe(int id, int data) => id == Storage && ArchitectureRules.Form(id, data) == 1;
        internal static bool HasMirroredItem(int id, int form) => (id == Salon && (form == 9 || form == 11)) || (id == Canopy && (form >= 4 && form <= 8 || form == 11 || form == 12));
        internal static bool IsSeat(int data)
        {
            int variant = ArchitectureRules.Variant(data);
            return ArchitectureRules.Valid(Salon, data) && (variant < 2 || variant == 4 || variant == 8 || variant == 9);
        }

        internal static int Light(int id, int variant)
        {
            if (id == Lighting) return variant == 3 ? 0 : variant == 6 ? 8 : variant >= 4 ? 12 : 15;
            return id == Cabinetry && variant == 0 ? 13 : 0;
        }
    }

    /// <summary>Independent bed sections usable by the native sleep check.</summary>
    public sealed class AzureBedBlock : ArchitectureBlock { /// <summary>Content index.</summary>
        public const int Index = AzureArchitecture.Bed; }
    /// <summary>Blue glazed roof courses, ridges and cornices.</summary>
    public sealed class AzureRoofBlock : ArchitectureBlock { /// <summary>Content index.</summary>
        public const int Index = AzureArchitecture.Roof; }
    /// <summary>Palace spire and crest components.</summary>
    public sealed class AzureFinialBlock : ArchitectureBlock { /// <summary>Content index.</summary>
        public const int Index = AzureArchitecture.Finial; }
    /// <summary>Carved palace masonry and balustrades.</summary>
    public sealed class AzureStoneworkBlock : ArchitectureBlock { /// <summary>Content index.</summary>
        public const int Index = AzureArchitecture.Stone; }
    /// <summary>Transparent lancet, rose and panoramic windows.</summary>
    public sealed class AzureGlazingBlock : ArchitectureBlock { /// <summary>Content index.</summary>
        public const int Index = AzureArchitecture.Glass; }
    /// <summary>Carved salon and dining furniture.</summary>
    public sealed class AzureSalonBlock : ArchitectureBlock
    {
        /// <summary>Content index.</summary>
        public const int Index = AzureArchitecture.Salon;
        /// <inheritdoc/>
        public override bool IsInteractive(Game.SubsystemTerrain terrain, int value) =>
            AzureArchitecture.IsSeat(Game.Terrain.ExtractData(value));
    }
    /// <summary>Flower arrangements, baskets and planters.</summary>
    public sealed class AzureBotanicalBlock : ArchitectureBlock { /// <summary>Content index.</summary>
        public const int Index = AzureArchitecture.Botanical; }
    /// <summary>Crystal chandeliers and static terrain lights.</summary>
    public sealed class AzureLightingBlock : ArchitectureBlock
    {
        /// <summary>Content index.</summary>
        public const int Index = AzureArchitecture.Lighting;
        /// <inheritdoc/>
        public override bool IsInteractive(Game.SubsystemTerrain terrain, int value) =>
            ArchitectureRules.Form(Index, Game.Terrain.ExtractData(value)) != 3;
    }
    /// <summary>Fireplace, vanity, cabinetry and kitchen furniture.</summary>
    public sealed class AzureCabinetryBlock : ArchitectureBlock
    {
        /// <summary>Content index.</summary>
        public const int Index = AzureArchitecture.Cabinetry;
        /// <inheritdoc/>
        public override float GetHeat(int value) =>
            ArchitectureRules.Normalize(Index, Game.Terrain.ExtractData(value)) < 8 ? 1f : 0f;
    }
    /// <summary>Canopy bed sections and drapery.</summary>
    public sealed class AzureCanopyBlock : ArchitectureBlock { /// <summary>Content index.</summary>
        public const int Index = AzureArchitecture.Canopy; }
    /// <summary>Two-tread stairs and landing elements.</summary>
    public sealed class AzureStairBlock : ArchitectureBlock { /// <summary>Content index.</summary>
        public const int Index = AzureArchitecture.Stair; }
}
