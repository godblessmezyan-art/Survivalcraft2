using Game;

namespace SCIEPort.Features.Architecture
{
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
    public sealed class AzureCanopyBlock : ArchitectureBlock
    {
        /// <summary>Content index.</summary>
        public const int Index = AzureArchitecture.Canopy;

        /// <inheritdoc/>
        public override bool IsInteractive(SubsystemTerrain terrain, int value) =>
            AzureCurtain.IsCurtain(Terrain.ExtractData(value));
    }
    /// <summary>Two-tread stairs and landing elements.</summary>
    public sealed class AzureStairBlock : ArchitectureBlock { /// <summary>Content index.</summary>
        public const int Index = AzureArchitecture.Stair; }
}
