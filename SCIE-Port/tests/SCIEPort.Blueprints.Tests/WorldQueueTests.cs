using System;
using System.Collections.Generic;
using System.Linq;
using Engine;
using Game;
using Game.NetWork;

internal static partial class BlueprintTests
{

    private sealed class RegionSampler : ITerrainContentsGenerator
    {
        public int N;
        public int OceanLevel { get { N++;return 64; } }
        public Vector3 FindCoarseSpawnPosition(){return new Vector3();}
        public float CalculateOceanShoreDistance(float x, float z){N++;return 200;}
        public float CalculateHeight(float x, float z){N++;return 85;}
        public int CalculateTemperature(float x, float z){N++;return 8;}
        public int CalculateHumidity(float x, float z){N++;return 6;}
        public float CalculateMountainRangeFactor(float x, float z){N++;return 0;}
        public void GenerateChunkContentsPass1(TerrainChunk c){}
        public void GenerateChunkContentsPass2(TerrainChunk c){}
        public void GenerateChunkContentsPass3(TerrainChunk c){}
        public void GenerateChunkContentsPass4(TerrainChunk c){}
    }
    private static void CheckWorldQueues()
    {
        var s=new RegionSampler();
        for(int rx=-5;rx<5;rx++){
            var site=SCIEPort.Features.Geology.GeologySites.Choose(s,251,new Point2(rx*192,-192));
            int before=s.N;
            for(int k=0;k<288;k++){
                var current=SCIEPort.Features.Geology.GeologySites.Choose(s,251,new Point2(rx*192+k%12*16,-192+k/12%12*16));
                Check(Object.ReferenceEquals(site,current),"same location");Check(before==s.N,"no more sampling");
            }
        }
        Console.WriteLine("Geology: 10 regions x 288 repeated lookups no new sampling; initial samples="+s.N);
        foreach(var part in new Block[]{new SCIEPort.Features.Home.HomeDiningPartBlock{BlockIndex=969},new SCIEPort.Features.Home.HomeBedPartBlock{BlockIndex=970}}){
            for(int data=4;data<16;data++){
                var val=Terrain.MakeBlockValue(part.BlockIndex,0,data);
                var actual=part.GetCustomCollisionBoxes(null,val);
                var expected=SCIEPort.Features.Home.HomeExtensionGeometry.Boxes(part.BlockIndex==969?965:966,data&3,data>>2);
                Check(expected.SequenceEqual(actual),"geometry");
                Check(Object.ReferenceEquals(actual,part.GetCustomCollisionBoxes(null,val)),"cached boxes");
            }
        }
        Console.WriteLine("All 24 collision configurations preserve corners.");
        using(var terrain=new Terrain())using(var f=new Fixture()){
            CommonLib.WorkType=WorkType.Local;
            var chunk=terrain.AllocateChunk(0,0);
            var subsystem=Bare<SubsystemTerrain>();Put(subsystem,"Terrain",terrain);
            var home=new SCIEPort.Features.Home.SubsystemHomeFurniture();
            Put(home,"SubsystemTerrain",subsystem);Put(home,"clock",f.Clock);Put(home,"m_project",f.Project);

            var v=Terrain.MakeBlockValue(957,0,0);
            for(int i=0;i<96;i++){
                terrain.SetCellValueFast(i%16,64,i/16,v);
                terrain.SetCellValueFast(i%16,65,i/16,Terrain.MakeBlockValue(963,0,0));
                home.OnBlockAdded(v,0,i%16,64,i/16);
            }
            chunk.State=TerrainChunkState.InvalidLight;
            home.Update(.05f);
            Check(home.PlacementCapacity==32,"delayed items kept");
            chunk.State=TerrainChunkState.Valid;
            f.Clock.m_gameTime+=.5;
            for(int n=0;n<3;n++)home.Update(.05f);
            Check(home.PlacementCapacity==128,"all slots freed");
            var scenery = new SCIEPort.Features.Scenery.SubsystemScenery();
            var site = new SCIEPort.Features.Scenery.ScenerySite
                { Kind = SCIEPort.Features.Scenery.SceneryKind.Airship, DisplayX = 1, DisplayY = 150, DisplayZ = 1, Seed = 45 };
            scenery.Note(site);
            var drain = scenery.GetType().GetMethod("Drain", Fields);
            drain.Invoke(scenery, new object[] { 32 });
            var pending = (System.Collections.IDictionary)scenery.GetType().GetField("m_pending", Fields).GetValue(scenery);
            var iterator = pending.Values.GetEnumerator();
            Check(iterator.MoveNext(), "scenery reward accepted");
            site.DisplayX = 100;
            scenery.Note(site);
            scenery.Note(site);
            Check(!iterator.MoveNext(), "producer leaves active reward enumeration intact");
            drain.Invoke(scenery, new object[] { 32 });
            Check(pending.Count == 2, "duplicate scenery notices are merged");

            var particles=new SubsystemParticles();
            Put(particles,"m_project",f.Project);f.Project.m_subsystems.Add(particles);
            var points=(HashSet<Point3>)home.GetType().GetField("fountainPoints",Fields).GetValue(home);
            var active=(System.Collections.IDictionary)home.GetType().GetField("fountainEffects",Fields).GetValue(home);
            for(int cx=1;cx<=4;cx++) terrain.AllocateChunk(cx,0).State=TerrainChunkState.Valid;
            for(int n=0;n<17;n++)
            {
                terrain.SetCellValueFast(4*n,65,2,Terrain.MakeBlockValue(875,0,64));
                points.Add(new Point3(4*n,65,2));
            }
            Put(home,"observer",new Vector3(0,65,2));
            home.Update(.05f);
            Check(active.Count==16 && active.Contains(new Point3(0,65,2)) && !active.Contains(new Point3(64,65,2)),"near initial 16");
            Put(home,"observer",new Vector3(64,65,2));
            f.Clock.m_gameTime+=.6;
            home.Update(.05f);
            Check(active.Count==16 && !active.Contains(new Point3(0,65,2)) && active.Contains(new Point3(64,65,2)),"near after moving");
            Console.WriteLine("17 fountains: 16 slots reassigned across 64 cells.");
            Console.WriteLine("96 pending fridge roots: retained at InvalidLight, processed when Valid.");
        }
    }
}
