using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using Game;
using GameEntitySystem;
using Game.NetWork;
using Game.NetWork.Packages;
using SCIEPort.Features.Blueprints;
using SCIEPort.Features.Blueprints.Core;
using SCIEPort.Features.Blueprints.Core.BuildEngine;

internal static partial class BlueprintTests
{
    private static SubsystemTerrain NativeTerrain(Terrain cells)
    {
        var native=Bare<SubsystemTerrain>();Put(native,"<Terrain>k__BackingField",cells);
        native.m_modifiedCells=new Dictionary<Engine.Point3,bool>();
        var updater=Bare<TerrainUpdater>();Put(updater,"m_terrain",cells);Put(native,"<TerrainUpdater>k__BackingField",updater);
        native.m_subsystemBlockBehaviors=new SubsystemBlockBehaviors();
        native.m_subsystemBlockBehaviors.m_blockBehaviorsByContents=new SubsystemBlockBehavior[BlocksManager.Blocks.Length][];
        for(int i=0;i<BlocksManager.Blocks.Length;i++)native.m_subsystemBlockBehaviors.m_blockBehaviorsByContents[i]=new SubsystemBlockBehavior[0];
        return native;
    }
    private static void NativeDirectTests(int[] values = null)
    {
        var mode=CommonLib.WorkType;var net=CommonLib.Net;
        using(var clientCells=new Terrain())using(var serverCells=new Terrain())
        {
            try
            {
                TerrainChunk clientChunk=clientCells.AllocateChunk(0,0);
                clientChunk.State=TerrainChunkState.Valid;
                clientChunk.AreBehaviorsNotified=true;
                serverCells.AllocateChunk(0,0).State=TerrainChunkState.Valid;
                var client=NativeTerrain(clientCells);var server=NativeTerrain(serverCells);
                var project=new Project();Put(server,"m_project",project);project.m_subsystems.Add(server);
                var proxy=Bare<ProjectNet>();foreach(var field in typeof(Project).GetFields(Fields))field.SetValue(proxy,field.GetValue(project));
                CommonLib.Net=Bare<NetNode>();Put(CommonLib.Net,"PendingPackages",new List<IPackage>());
                var gateway=new GameTerrainGateway(client);var cell=new CellPos(8,64,8);
                foreach(int value in values ?? new[]{3,0})
                {
                    CommonLib.WorkType=WorkType.Client;
                    Check(gateway.SetCellValue(cell,value),"native client prediction updates the local terrain");
                    Check(clientCells.GetCellValue(8,64,8)==value,"predicted client cell matches requested value");
                    var pending=Pending;Check(pending.Count==1&&pending[0] is SubsystemTerrainPackage,"exactly one native terrain packet, no mod handshake");
                    var request=(SubsystemTerrainPackage)pending[0];Check(request.m_type==SubsystemTerrainPackage.DataType.RequestChangeCell&&request.ID==7,"native request flag and packet ID7");
                    using(var writer=new PackageStreamWriter())
                    {
                        request.WriteData(writer);using(var reader=new PackageStreamReader(writer.Data()))
                        {
                            var received=new SubsystemTerrainPackage();received.ReadData(reader);pending.Clear();CommonLib.WorkType=WorkType.Server;
                            received.Handle(proxy,CommonLib.Net,true);
                            Check(serverCells.GetCellValue(8,64,8)==value,"actual native handler applies build/undo request on host");
                            Check(Pending.Count==1&&((SubsystemTerrainPackage)Pending[0]).m_type==SubsystemTerrainPackage.DataType.ChangeCell,"actual host handler broadcasts authoritative terrain result");
                            Pending.Clear();
                        }
                    }
                }
            }
            finally {CommonLib.WorkType=mode;CommonLib.Net=net;}
        }
    }

    private static void NativeBatchReadinessTests()
    {
        var previousMode = CommonLib.WorkType;
        var previousNet = CommonLib.Net;
        using (var cells = new Terrain())
        try
        {
            CommonLib.WorkType = WorkType.Local;
            CommonLib.Net = Bare<NetNode>();
            Put(CommonLib.Net, "PendingPackages", new List<IPackage>());
            TerrainChunk chunk = cells.AllocateChunk(0, 0);
            var gateway = new GameTerrainGateway(NativeTerrain(cells));
            var origin = new CellPos(4, 64, 4);
            chunk.State = TerrainChunkState.InvalidLight;
            Check(!gateway.IsCellEditable(origin), "first lighting pass still waits for block behavior initialization");
            chunk.AreBehaviorsNotified = true;
            chunk.State = TerrainChunkState.InvalidContents4;
            Check(!gateway.IsCellEditable(origin), "unfinished contents never accept build writes");
            chunk.State = TerrainChunkState.Valid;

            var changes = new List<PlannedChange>();
            for (int x = 4; x < 9; x++)
                changes.Add(new PlannedChange(new CellPos(x, 64, 4), GraniteBlock.Index));
            var task = new BuildTask("native batch", origin, changes, false);
            Check(task.Advance(gateway, 5, Stopwatch.GetTimestamp() - 1) == 1,
                "elapsed time slice still makes one write and then yields");
            Check(chunk.State == TerrainChunkState.InvalidLight, "real write schedules native relighting");
            Check(task.Advance(gateway, 5) == 4 && task.State == BuildTaskState.Completed,
                "remaining writes proceed in native relighting state without a fake mesh refresh");
            task.Undo(gateway);
            Check(task.PendingUndoCount == 0 && task.LastRestoreCount == 5,
                "native undo restores every journaled block during relighting");
            foreach (PlannedChange change in changes)
                Check(gateway.IsCellAir(change.Absolute), "native undo restores original air");
        }
        finally
        {
            CommonLib.WorkType = previousMode;
            CommonLib.Net = previousNet;
        }
    }
}
