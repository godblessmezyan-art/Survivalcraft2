namespace SCIEPort.Features.Architecture
{
    /// <summary>Original, single-cell architectural parts. No inventories or companion cells.</summary>
    internal static class ArchitectureRules
    {
        internal const int Roof = 1014, Timber = 1015, Window = 1016, Lantern = 1017, Tea = 1018, Garden = 1019, Telescope = 1020;
        private const string LightingControllerType = "AzureLightingControllerBlock";
        internal static readonly string[] Types = {
            "AncientRoofBlock", "AncientTimberBlock", "AncientWindowBlock", "AncientLanternBlock", "AncientTeaBlock", "AncientGardenBlock", "AncientTelescopeBlock",
            "AzureBedBlock", "AzureRoofBlock", "AzureFinialBlock", "AzureStoneworkBlock", "AzureGlazingBlock", "AzureSalonBlock", "AzureBotanicalBlock",
            "AzureLightingBlock", "AzureCabinetryBlock", "AzureCanopyBlock", "AzureStairBlock", LightingControllerType
        };
        private static readonly string[][] Names = {
            new[] { "叠瓦坡面", "屋脊", "平檐", "翘檐", "转角檐", "封边坡面" },
            new[] { "木柱", "横梁", "檐下托木", "木斜撑", "木栏" },
            new[] { "格栅玻璃窗", "木格窗", "月窗左上", "月窗右上", "月窗左下", "月窗右下" },
            new[] { "吊灯笼", "壁灯笼", "座灯笼" },
            new[] { "茶桌", "坐垫", "茶具", "短帘" },
            new[] { "樱花枝", "垂藤", "盆竹", "花盆" },
            new[] { "望远镜" }
        };
        internal static int Id(string type)
        {
            if (type == LightingControllerType) return AzureArchitecture.Controller;
            for (int i = 0; i < Types.Length; i++)
                if (Types[i] == type) return i < Names.Length ? Roof + i : AzureArchitecture.Bed + i - Names.Length;
            return -1;
        }
        internal static int Variants(int id) => AzureArchitecture.Owns(id) || id >= Roof && id <= Telescope ? Forms(id).Length : 0;
        private static string[] Forms(int id) => AzureArchitecture.Owns(id) ? AzureArchitecture.Forms(id) : Names[id - Roof];
        internal static int Variant(int data) => data >> 3;
        internal const int LightOff = 64;
        internal static int AlternateStateBit(int id) =>
            id == AzureArchitecture.Canopy ? AzureArchitecture.CurtainClosed : AzureArchitecture.HasStateBit(id) ? LightOff : 0;
        internal static int Form(int id, int data) => Variant(data & ~AlternateStateBit(id));
        internal static bool Valid(int id, int data)
        {
            int form = Form(id, data);
            if (data < 0 || data >= (id == AzureArchitecture.Canopy ? 256 : 128) || form >= Variants(id)) return false;
            if (id == AzureArchitecture.Canopy && (data & AzureArchitecture.CurtainClosed) != 0) return AzureArchitecture.IsCurtainForm(form);
            return id != AzureArchitecture.Storage || (data & LightOff) == 0 || AzureArchitecture.IsNightstand(id, data);
        }
        internal static int Normalize(int id, int data) => Valid(id, data) ? data : 0;
        internal static string Name(int id, int data) => Forms(id)[Form(id, Normalize(id, data))];
        internal static int Light(int id, int data)
        {
            int normal = Normalize(id, data), form = Form(id, normal);
            bool bit = (normal & LightOff) != 0;
            if (id == Lantern) return 12;
            if (id == AzureArchitecture.Storage) return AzureArchitecture.IsNightstand(id, normal) && !bit ? AzureArchitecture.FixtureLight : 0;
            if (id == AzureArchitecture.Stove) return bit ? 8 : 0;
            return id == AzureArchitecture.Lighting && bit ? 0 : AzureArchitecture.Light(id, form);
        }
        // Rotation follows native positive Y rotation; blueprint rotation is its inverse.
        internal static int Rotate(int data, int steps) => (data & ~3) | (((data & 3) - steps % 4 + 4) & 3);
        internal static int Mirror(int data) => ((data & ~3) | ((-data) & 3)) ^ 4;
    }
}
