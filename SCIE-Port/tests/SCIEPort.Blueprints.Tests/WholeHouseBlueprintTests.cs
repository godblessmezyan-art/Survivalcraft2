using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Game;
using Game.NetWork;
using SCIEPort.Features.Architecture;
using SCIEPort.Features.Blueprints;
using SCIEPort.Features.Blueprints.Core;
using SCIEPort.Features.Blueprints.Core.Blueprints;
using SCIEPort.Features.Blueprints.Core.BuildEngine;
using SCIEPort.Features.Blueprints.Core.Safety;
using SCIEPort.Features.Blueprints.Core.Workbench;

internal static partial class BlueprintTests
{
    internal static void ValidateBlueprintFile(string path, IReadOnlyList<string> modulePaths = null)
    {
        var oldMode=CommonLib.WorkType;var oldNet=CommonLib.Net;var oldTerritories=SubsystemBedrockBlockBehavior.Territories;
        var oldBlocks=(Block[])BlocksManager.Blocks.Clone();int builds=0,maxWrites=0,supports=0;
        int localFrames = 0, serverFrames = 0, clientFrames = 0;
        try
        {
            SubsystemBedrockBlockBehavior.Territories=new Dictionary<Guid,Territoriy>();
            BlocksManager.Blocks[0]=new AirBlock{BlockIndex=0};
            foreach(var cap in VanillaBlockCapabilities.All)
            {
                Type type=cap.Family==BlockFamily.Detail?typeof(ArchitectureBlock).Assembly.GetType("SCIEPort.Features.Architecture."+cap.TypeName,true):cap.Family==BlockFamily.Home?typeof(ArchitectureBlock).Assembly.GetType("SCIEPort.Features.Home."+cap.TypeName,true):typeof(Block).Assembly.GetType("Game."+cap.TypeName,true);
                int id=(int)type.GetField("Index",BindingFlags.Public|BindingFlags.Static|BindingFlags.FlattenHierarchy).GetRawConstantValue();
                var block=(Block)Activator.CreateInstance(type);block.BlockIndex=id;BlocksManager.Blocks[id]=block;
            }
            var palette=new VanillaBlockPalette();palette.Reset();
            var parsed=BlueprintImportService.FromString(File.ReadAllText(path),palette.IsResolvableKey);
            Check(parsed.Success,parsed.Detail??"actual blueprint import");
            var bp=parsed.Blueprint;var original=BlueprintJson.Serialize(bp);
            if(bp.Name.Contains("紧凑版")||bp.Name.Contains("阁楼版"))CompactFacingAudit(bp);
            if (Path.GetFileName(path) == "azure-fairy-palace.json") ValidatePalaceModules(bp, Path.GetDirectoryName(path), palette);
            if (modulePaths != null)
                ValidateAssembledModules(bp, ReadAssemblyModules(modulePaths, palette));
            var byPosition=new Dictionary<CellPos,BlueprintCell>();foreach(var cell in bp.Cells)byPosition.Add(cell.Relative,cell);
            foreach(var cell in bp.Cells)
            {
                CellPos support;int face;
                if(!AttachmentRules.TryGetSupport(cell.Relative,cell.Family,cell.Data,out support,out face))continue;
                BlueprintCell below;Check(byPosition.TryGetValue(support,out below),"standalone blueprint supplies native attachment support");
                int value;string error;Check(palette.TryResolve(below.MaterialKey,below.Family,below.Data,out value,out error),error??"support resolves");
                Check(VanillaSupportRules.Supports(BlocksManager.Blocks[Terrain.ExtractContents(value)],null,value,cell.Family,face),"actual native support predicate");supports++;
            }
            foreach(var role in new[]{WorkType.Local,WorkType.Server,WorkType.Client})
            {
                for(int rotation=0;rotation<4;rotation++)foreach(bool mirror in new[]{false,true})
                {
                    var oriented=bp.Reorient(rotation,mirror);var reload=BlueprintImportService.FromString(BlueprintJson.Serialize(oriented),palette.IsResolvableKey);
                    Check(reload.Success&&reload.Blueprint.CellCount==bp.CellCount,"all orientations save and reload without lost cells");
                    using(var f=new Fixture())
                    {
                        CommonLib.WorkType=role;var player=f.Player(1);
                        Check(f.Start(player,reload.Blueprint),"whole-house plan and start in "+role);f.Drain();
                        if (rotation == 0 && !mirror)
                        {
                            if (role == WorkType.Local) localFrames = f.Frames;
                            else if (role == WorkType.Server) serverFrames = f.Frames;
                            else clientFrames = f.Frames;
                        }
                        Check(f.Terrain.Occupied==bp.CellCount,"whole-house cell count matches final JSON");
                        maxWrites=Math.Max(maxWrites,f.Terrain.MaxFrameWrites);
                        Check(f.Terrain.MaxFrameWrites <= (role == WorkType.Local
                            ? BuildSafetyLimits.MaxBlocksPerBatch : BuildSafetyLimits.MaxNetworkBlocksPerBatch),
                            "whole-house per-frame construction budget");
                        f.Host.UndoDirect(player);f.Drain();Check(f.Terrain.Occupied==0,"whole-house undo restores empty terrain");builds++;
                    }
                }
                using(var f=new Fixture())
                {
                    CommonLib.WorkType=role;var player=f.Player(1);
                    Check(f.Start(player,bp),"whole-house cancellable construction starts");f.Tick();f.Tick();f.Tick();
                    f.Host.CancelDirect(player);f.Drain();Check(f.Terrain.Occupied==0,"whole-house cancellation rollback");
                    Check(f.Start(player,bp),"whole-house failure construction starts");f.Terrain.FailAt=f.Terrain.Writes+9;f.Drain();Check(f.Terrain.Occupied==0,"whole-house partial-write failure rollback");
                    CellPos occupied=bp.Cells[0].Relative.Add(new CellPos(0,64,0));f.Terrain.Cells[occupied]=3;int before=f.Terrain.Writes;
                    Check(!f.Start(player,bp)&&f.Terrain.Writes==before,"default non-air protection makes zero writes");
                    Check(f.Start(player,bp,0,true),"explicit region clear can build");f.Drain();f.Host.UndoDirect(player);f.Drain();
                    Check(f.Terrain.Occupied==1&&f.Terrain.Cells[occupied]==3,"clear and construction undo restores original block");
                    int overflowOrigin = WorldBounds.MaxYExclusive - bp.SizeY + 1;
                    var plan=BuildPlanner.Plan(bp,new CellPos(0,overflowOrigin,0),f.Host.Palette,f.Terrain,false,false);Check(!plan.Success,"invalid world height rejected");
                }
            }
            var cycled=bp;for(int i=0;i<4;i++)cycled=cycled.Reorient(1,false);
            Check(BlueprintJson.Serialize(cycled)==original,"four rotations return exact serialized structure");
            Check(BlueprintJson.Serialize(bp.Reorient(0,true).Reorient(0,true))==original,"double mirror returns exact serialized structure");
            Console.WriteLine("Whole-house actual importer/planner/transactions PASS: cells="+bp.CellCount+"; size="+bp.SizeX+"x"+bp.SizeY+"x"+bp.SizeZ+"; oriented builds="+builds+"; native supports="+supports+"; max writes/frame="+maxWrites+"; cancellation/failure/no-overwrite/clear undo/height bounds passed. In-memory terrain, no Android/live room.");
            Console.WriteLine("Whole-house build frames, original orientation: local " + localFrames +
                ", host " + serverFrames + ", client " + clientFrames + ".");
        }
        finally
        {
            for(int i=0;i<oldBlocks.Length;i++)BlocksManager.Blocks[i]=oldBlocks[i];
            VanillaBlockRegistry.Reset();CommonLib.WorkType=oldMode;CommonLib.Net=oldNet;SubsystemBedrockBlockBehavior.Territories=oldTerritories;
        }
    }

    private static void ValidatePalaceModules(Blueprint whole, string directory, VanillaBlockPalette palette)
    {
        Check(whole.SizeX == 41 && whole.SizeY == 45 && whole.SizeZ == 41 &&
            whole.PlacementAnchor == new CellPos(20, 0, -2), "palace dimensions and shared front datum");
        ValidatePalaceDoorThreshold(whole, palette);
        var paths = new List<string>();
        for (int i = 1; i <= 11; i++)
            paths.Add(Path.Combine(directory, "azure-palace-m" + i.ToString("D2") + ".json"));
        ValidateAssembledModules(whole, ReadAssemblyModules(paths, palette));
    }

    private static List<Blueprint> ReadAssemblyModules(IEnumerable<string> paths, VanillaBlockPalette palette)
    {
        var modules = new List<Blueprint>();
        foreach (string path in paths)
        {
            var result = BlueprintImportService.FromString(File.ReadAllText(path), palette.IsResolvableKey);
            Check(result.Success && result.Blueprint.PlacementAnchor.HasValue, "module imports with common datum: " + path);
            modules.Add(result.Blueprint);
        }
        return modules;
    }

    private static void ValidateAssembledModules(Blueprint whole, IReadOnlyList<Blueprint> modules)
    {
        Check(whole.PlacementAnchor.HasValue && modules.Count >= 2, "assembly has a common datum and at least two modules");
        var runtime = Bare<WorldEditRuntime>();
        var hit = new CellPos(20, 63, -2);
        for (int turn = 0; turn < 4; turn++)
        foreach (bool mirror in new[] { false, true })
        {
            var assembly = whole.Reorient(turn, mirror);
            var expected = WorldCells(assembly, runtime.WorkbenchOriginFor(assembly, hit));
            var actual = new Dictionary<CellPos, BlueprintCell>();
            using (var fixture = new Fixture())
            {
                var player = fixture.Player(1);
                Dictionary<CellPos, int> beforeLastModule = null;
                for (int index = 0; index < modules.Count; index++)
                {
                    if (index == modules.Count - 1)
                        beforeLastModule = new Dictionary<CellPos, int>(fixture.Terrain.Cells);
                    var oriented = modules[index].Reorient(turn, mirror);
                    var origin = runtime.WorkbenchOriginFor(oriented, hit);
                    foreach (var pair in WorldCells(oriented, origin))
                    {
                        Check(!actual.ContainsKey(pair.Key), "each module owns a disjoint set of cells");
                        actual.Add(pair.Key, pair.Value);
                    }
                    var plan = BuildPlanner.Plan(oriented, origin, fixture.Host.Palette, fixture.Terrain, false, false);
                    Check(plan.Success, "module assembles without clearing or overwrite: " + oriented.Name + " " + plan.FailureReason);
                    Check(fixture.Host.StartDirect(player, plan, oriented, origin, false, null), "module uses normal terrain pipeline");
                    fixture.Drain();
                }
                Check(fixture.Terrain.Occupied == whole.CellCount, "finished module terrain matches the integrated build");
                fixture.Host.UndoDirect(player);
                fixture.Drain();
                Check(fixture.Terrain.Occupied == whole.CellCount - modules[modules.Count - 1].CellCount &&
                    beforeLastModule.All(pair => fixture.Terrain.TryGetCellValue(pair.Key, out int value) && value == pair.Value),
                    "undoing the last module preserves the previous terrain values");
            }
            Check(expected.Count == actual.Count, "module union covers whole building");
            foreach (var pair in expected)
            {
                BlueprintCell cell;
                Check(actual.TryGetValue(pair.Key, out cell) && cell.MaterialKey == pair.Value.MaterialKey &&
                    cell.Family == pair.Value.Family && cell.Data == pair.Value.Data, "module union preserves geometry and exact state");
            }
        }
        Console.WriteLine($"Assembly: {modules.Count} disjoint modules, normal ordered placement with clear OFF and last-module undo in all 8 transforms.");
    }

    private static void ValidatePalaceDoorThreshold(Blueprint whole, VanillaBlockPalette palette)
    {
        var threshold = new BlueprintBuilder();
        foreach (BlueprintCell cell in whole.Cells)
        {
            CellPos p = cell.Relative;
            if ((p.X == 19 || p.X == 20) && (p.Y == 3 || p.Y == 4) && p.Z == 7)
                threshold.SetOriented(p.X - 19, p.Y - 3, 0, cell.MaterialKey, cell.Family, cell.Data);
        }
        Check(threshold.Count == 4, "both original door leaves and thresholds are present");
        Blueprint repaired = threshold.ToBlueprint("宫殿门槛", 3);
        threshold.SetOriented(0, 0, 0, "AzureStairBlock", BlockFamily.Detail, 24);
        threshold.SetOriented(1, 0, 0, "AzureStairBlock", BlockFamily.Detail, 24);
        Blueprint old = threshold.ToBlueprint("旧宫殿门槛", 3);

        BlocksManager.Blocks[AzureStairBlock.Index].IsTransparent = true;
        BlocksManager.Blocks[AirBlock.Index].IsTransparent = true;
        BlocksManager.Blocks[WoodenDoorBlock.Index].IsTransparent = true;
        var savedMode = CommonLib.WorkType;
        using (var fixture = new Fixture())
        using (var terrain = new Terrain())
        {
            try
            {
                CommonLib.WorkType = WorkType.Local;
                var chunk = terrain.AllocateChunk(0, 0);
                chunk.State = TerrainChunkState.Valid;
                var subsystem = NativeTerrain(terrain);
                var doors = new SubsystemDoorBlockBehavior();
                Put(doors, "SubsystemTerrain", subsystem);
                subsystem.m_subsystemBlockBehaviors.m_blockBehaviorsByContents[WoodenDoorBlock.Index] =
                    new SubsystemBlockBehavior[] { doors };
                var gateway = new GameTerrainGateway(subsystem);
                var origin = new CellPos(4, 64, 4);
                var rejected = BlueprintPlacementPreview.Inspect(old, origin, palette, gateway, false);
                Check(!rejected.Ready && rejected.Plan.FailureReason.Contains("门下方"), "old palace threshold is rejected before writes");
                Check(chunk.ModificationCounter == 0, "failed preview never writes terrain");
                var accepted = BlueprintPlacementPreview.Inspect(repaired, origin, palette, gateway, false);
                Check(accepted.Ready, "repaired threshold passes the actual terrain gateway");
                var task = new BuildTask(repaired.Name, origin, accepted.Plan.Changes, false);
                for (int i = 0; i < 10 && !task.IsFinished; i++)
                {
                    chunk.State = TerrainChunkState.Valid;
                    task.Advance(gateway, 32);
                }
                Check(task.State == BuildTaskState.Completed && task.AppliedCount == 6,
                    "native door behavior writes and journals both upper halves");
                for (int x = 4; x <= 5; x++)
                    Check(terrain.GetCellContents(x, 66, 4) == WoodenDoorBlock.Index, "native upper door exists");
            }
            finally { CommonLib.WorkType = savedMode; }
        }
    }

    private static Dictionary<CellPos, BlueprintCell> WorldCells(Blueprint blueprint, CellPos origin)
    {
        var cells = new Dictionary<CellPos, BlueprintCell>();
        foreach (BlueprintCell cell in blueprint.Cells)
            cells.Add(cell.Relative.Add(origin), cell);
        return cells;
    }
}
