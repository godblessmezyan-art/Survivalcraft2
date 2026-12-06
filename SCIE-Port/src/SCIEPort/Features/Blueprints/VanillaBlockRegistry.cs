using System;
using System.Collections.Generic;
using Game;
using SCIEPort.Features.Blueprints.Core.Blueprints;

namespace SCIEPort.Features.Blueprints
{
    /// <summary>
    /// Activates audited capabilities against the blocks actually registered by the
    /// running SCNET client. A documented type name alone is never enough: the exact
    /// runtime block and its expected base family must both match.
    /// </summary>
    internal static class VanillaBlockRegistry
    {
        internal sealed class Entry
        {
            public readonly VanillaBlockCapability Capability;
            public readonly Block Block;

            public Entry(VanillaBlockCapability capability, Block block)
            {
                Capability = capability;
                Block = block;
            }
        }

        private static Dictionary<string, Entry> _active;

        public static bool TryGet(string typeName, out Entry entry)
        {
            EnsureInitialized();
            return _active.TryGetValue(typeName ?? string.Empty, out entry);
        }

        public static void Reset()
        {
            _active = null;
        }

        private static void EnsureInitialized()
        {
            if (_active != null)
            {
                return;
            }

            var vanillaBlocks = new Dictionary<string, Block>(StringComparer.Ordinal);
            var portBlocks = new Dictionary<string, Block>(StringComparer.Ordinal);
            var vanillaAssembly = typeof(Block).Assembly;
            var portAssembly = typeof(SCIEPort.Features.Architecture.ArchitectureBlock).Assembly;
            foreach (Block candidate in BlocksManager.Blocks)
            {
                if (candidate == null) continue;
                Type type = candidate.GetType();
                var registered = type.Assembly == vanillaAssembly ? vanillaBlocks :
                    type.Assembly == portAssembly ? portBlocks : null;
                if (registered != null && !registered.ContainsKey(type.FullName))
                    registered.Add(type.FullName, candidate);
            }

            var active = new Dictionary<string, Entry>(StringComparer.Ordinal);
            foreach (VanillaBlockCapability capability in VanillaBlockCapabilities.All)
            {
                bool detail = capability.Family == BlockFamily.Detail;
                bool home = capability.Family == BlockFamily.Home;
                string fullName = (detail ? "SCIEPort.Features.Architecture." : home ? "SCIEPort.Features.Home." : "Game.") + capability.TypeName;
                Block block;
                if ((detail || home ? portBlocks : vanillaBlocks).TryGetValue(fullName, out block) &&
                    string.Equals(block.GetType().Name, capability.TypeName, StringComparison.Ordinal) &&
                    MatchesRuntimeFamily(block, capability.Family) &&
                    (capability.Family != BlockFamily.Cube || capability.SupportsPaint == (block is PaintedCubeBlock)))
                {
                    active.Add(capability.TypeName, new Entry(capability, block));
                }
            }
            _active = active;
        }

        private static bool MatchesRuntimeFamily(Block block, BlockFamily family)
        {
            switch (family)
            {
                case BlockFamily.Home: return block is SCIEPort.Features.Home.HomeBlock && block.BlockIndex == HomeBlueprintRules.Id(block.GetType().Name);
                case BlockFamily.Detail: return block is SCIEPort.Features.Architecture.ArchitectureBlock && block.BlockIndex == SCIEPort.Features.Architecture.ArchitectureRules.Id(block.GetType().Name);
                case BlockFamily.Cube: return block is CubeBlock;
                case BlockFamily.Stairs: return block is StairsBlock;
                case BlockFamily.Slab: return block is SlabBlock;
                case BlockFamily.Fence: return block is FenceBlock;
                case BlockFamily.Door: return block is DoorBlock;
                case BlockFamily.Log: return block is WoodBlock;
                case BlockFamily.Ladder: return block is LadderBlock;
                case BlockFamily.Torch: return block is TorchBlock;
                case BlockFamily.Falling: return block is SandBlock || block is GravelBlock;
                case BlockFamily.Grass: return block is GrassBlock;
                case BlockFamily.Soil: return block is SoilBlock;
                case BlockFamily.Snow: return block is SnowBlock;
                case BlockFamily.Plant: return block is CrossBlock;
                case BlockFamily.Carpet: return block is CarpetBlock;
                case BlockFamily.GroundCover: return block is FallenLeavesBlock;
                case BlockFamily.Gravestone: return block is GravestoneBlock;
                case BlockFamily.Lantern: return block is JackOLanternBlock;
                case BlockFamily.Cairn: return block is CairnBlock;
                default: return false;
            }
        }
    }
}
