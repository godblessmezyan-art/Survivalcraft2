using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using Engine;
using Engine.Graphics;
using Engine.Media;
using Game;
using Game.NetWork;
using GameEntitySystem;
using SCIEPort.Features.Santa;

public static class ChristmasProbe
{
    const BindingFlags Members = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    static int count;
    static void Check(bool valid, string name)
    {
        if (!valid) throw new Exception("Christmas: " + name);
        count++;
    }
    static T Bare<T>() { return (T)FormatterServices.GetUninitializedObject(typeof(T)); }
    static void Put(object obj, string name, object value)
    {
        for (var t = obj.GetType(); t != null; t = t.BaseType)
        {
            FieldInfo f = t.GetField(name,Members) ?? t.GetField("<" + name + ">k__BackingField",Members);
            if (f != null) { f.SetValue(obj, value); return; }
        }
        throw new MissingFieldException(name);
    }

    // Use the native importer and real CPU mesh buffers. The graphics handles are not sent to a GPU.
    static void LoadModels(string assets)
    {
        var cache = (Dictionary<string,List<object>>)typeof(ContentManager)
            .GetField("Caches", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
        using (var image = File.OpenRead(Path.Combine(assets,"Textures/Christmas.png")))
        {
            var atlas = Image.Load(image);
            Check(atlas.Width == 128 && atlas.Height == 128,"shared atlas");
        }
        cache["Textures/Christmas"] = new List<object> { Bare<Texture2D>() };
        foreach (var name in new[] { "ChristmasPresent","ChristmasStocking","ChristmasStockingFull","CandyCane" })
        using (var file = File.OpenRead(Path.Combine(assets,"Models/" + name + ".dae")))
        {
            ModelData data = ModelData.Load(file);
            Check(data.Bones.Count == 1 && data.Meshes.Count == 1, name + " root");
            var model = new Model();
            var bone = model.NewBone("Body",data.Bones[0].Transform,null);
            var source = data.Meshes[0];
            var mesh = model.NewMesh(name,bone,source.BoundingBox);
            model.AddMesh(mesh);
            foreach (var part in source.MeshParts)
            {
                var buffers = data.Buffers[part.BuffersDataIndex];
                var vb = Bare<VertexBuffer>();
                var ib = Bare<IndexBuffer>();
                Put(vb,"VertexDeclaration",buffers.VertexDeclaration);
                Put(vb,"VerticesCount",buffers.Vertices.Length / buffers.VertexDeclaration.VertexStride);
                Put(ib,"IndicesCount",buffers.Indices.Length / 2);
                vb.Tag = buffers.Vertices;
                ib.Tag = buffers.Indices;
                Check(part.IndicesCount > 0 && part.IndicesCount <= 3600,name + " mobile budget");
                mesh.NewMeshPart(vb, ib, part.StartIndex, part.IndicesCount, part.BoundingBox);
            }
            cache["Models/" + name] = new List<object> { model };
        }
        for (int i=0;i<BlocksManager.Blocks.Length;i++) BlocksManager.Blocks[i] = new AirBlock();
        BlocksManager.Blocks[3] = new GraniteBlock { BlockIndex=3, IsCollidable=true };
        BlocksManager.Blocks[842] = new ChristmasPresentBlock { BlockIndex=842 };
        BlocksManager.Blocks[843] = new ChristmasStockingBlock { BlockIndex=843 };
        BlocksManager.Blocks[844] = new CandyCaneBlock { BlockIndex=844 };
        BlocksManager.LoadBlocksData(File.ReadAllText(Path.Combine(assets,"Blocks/Christmas.csv")));
        for (int id=842;id<=844;id++)
        {
            Block block = BlocksManager.Blocks[id];
            block.Initialize();
            Check(block.GetCreativeValues().Single() == id,"only base creative value");
            Check(block.DefaultCategory == (id == 844 ? "SCIEPort.Nature" : "SCIEPort.Structures"),"creative tab");
            Check(id == 844 ? !block.IsPlaceable && block.GetNutritionalValue(844) > .1f :
                block.IsPlaceable && block.DefaultIsInteractive,"use contract");
            for (int data=0;data<=(id==843 ? 51 : 0);data++)
            {
                var box = block.GetCustomInteractionBoxes(null,Terrain.MakeBlockValue(id,0,data)).Single();
                Check(box.Min.X >= 0 && box.Min.Y >= 0 && box.Min.Z >= 0 &&
                    box.Max.X <= 1 && box.Max.Y <= 1 && box.Max.Z <= 1,"interaction bounds " + id + "/" + data);
            }
        }
    }

    static void Add(Project project, Subsystem s)
    {
        Put(s,"m_project",project);
        project.m_subsystems.Add(s);
    }
    static ComponentPlayer Player(Project project, SubsystemTerrain terrain, SubsystemGameInfo info)
    {
        var e = Bare<Entity>();
        Put(e,"m_project",project);
        Put(e,"m_isAddedToProject",true);
        var player = new ComponentPlayer { m_entity=e, PlayerGuid=Guid.NewGuid() };
        player.ComponentHealth = new ComponentHealth { m_entity=e, Health=1f };
        player.ComponentBody = new ComponentBody { m_entity=e, Position=new Vector3(8.5f,64,6.5f) };
        player.ComponentCreatureModel = new ComponentHumanModel { m_entity=e, m_eyePosition=new Vector3(8.5f,65.3f,6.5f) };
        player.ComponentSleep = new ComponentSleep { m_entity=e, m_componentPlayer=player, m_subsystemGameInfo=info };
        player.ComponentMiner = new ComponentMiner { m_entity=e, ComponentPlayer=player, ComponentCreature=player,
            m_subsystemGameInfo=info, m_subsystemTerrain=terrain, m_subsystemBodies=new SubsystemBodies(),
            m_subsystemMovingBlocks=new SubsystemMovingBlocks(), m_subsystemBlockBehaviors=terrain.m_subsystemBlockBehaviors };
        project.FindSubsystem<SubsystemPlayers>(true).m_componentPlayers.Add(player);
        return player;
    }

    static TerrainRaycastResult Hit(int x, int y, int z, int face)
    {
        return new TerrainRaycastResult { CellFace=new CellFace(x,y,z,face) };
    }

    static void Sleep(SubsystemSantaVisit visit, ComponentPlayer p, SubsystemGameInfo info, float factor)
    {
        info.TotalElapsedGameTime += 10;
        p.ComponentSleep.m_sleepStartTime = info.TotalElapsedGameTime;
        p.ComponentSleep.m_sleepFactor = factor;
        visit.Update(.05f);
        info.TotalElapsedGameTime += 10;
        p.ComponentSleep.m_sleepStartTime = null;
        p.ComponentSleep.m_sleepFactor = 0;
        for (int i=0;i<20;i++) visit.Update(.05f);
    }

    static void Rewards()
    {
        var rules = typeof(ChristmasBlock).Assembly.GetType("SCIEPort.Features.Santa.ChristmasRewards");
        const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Static;
        var open = (Func<System.Random,BlockDropValue[]>)Delegate.CreateDelegate(
            typeof(Func<System.Random,BlockDropValue[]>),rules.GetMethod("Open",flags));
        var refill = (Func<int,System.Random,int>)Delegate.CreateDelegate(
            typeof(Func<int,System.Random,int>),rules.GetMethod("Refill",flags));
        var item = (Func<int,int>)Delegate.CreateDelegate(typeof(Func<int,int>),rules.GetMethod("StockingItem",flags));
        var expected = new HashSet<int>();
        var actual = new HashSet<int>();
        var counts = new HashSet<int>();
        var random = new System.Random(121225);
        for (int data=0;data<52;data++)
        {
            int result = refill(data,random);
            Check((result & 3)==(data & 3) && result>=4 && result<52 && item(result)!=item(data),
                "orientation and replacement");
            if (data>=4) expected.Add(item(data));
        }
        Check(expected.Count==12 && !expected.Contains(0) && item(52)==0 && refill(52,random)==52,"persistent codes");
        for (int i=0;i<1000;i++)
        {
            var reward = open(random);
            Check(reward.Length==3 && reward[0].Value==940 && reward[0].Count>=1 && reward[0].Count<=3
                && reward[1].Value==844 && reward[1].Count==1 && reward[2].Count==1 &&
                expected.Contains(reward[2].Value),"fixed contents and approved random item");
            counts.Add(reward[0].Count);
            actual.Add(reward[2].Value);
        }
        Check(counts.Count==3 && actual.SetEquals(expected),"apple range and all rewards reachable");
    }

    static void Exercise(Terrain cells)
    {
        var project = new Project();
        var terrain = Bare<SubsystemTerrain>();
        var updater = Bare<TerrainUpdater>();
        Put(updater,"m_terrain",cells);
        Put(terrain,"Terrain",cells);
        Put(terrain,"TerrainUpdater",updater);
        terrain.m_modifiedCells = new Dictionary<Point3,bool>();
        terrain.m_subsystemBlockBehaviors = new SubsystemBlockBehaviors();
        var registry = new SubsystemBlockBehavior[BlocksManager.Blocks.Length][];
        terrain.m_subsystemBlockBehaviors.m_blockBehaviorsByContents = registry;
        for (int i=0;i<registry.Length;i++) registry[i] = new SubsystemBlockBehavior[0];
        var visit = new SubsystemSantaVisit();
        foreach (int id in visit.HandledBlocks) registry[id] = new SubsystemBlockBehavior[] { visit };
        var info = new SubsystemGameInfo { WorldSettings=Bare<WorldSettings>() };
        info.WorldSettings.GameMode = GameMode.Survival;
        info.WorldSettings.DisableBlocks = "";
        var drops = new SubsystemPickables { m_subsystemGameInfo=info };
        Add(project,terrain); Add(project,info); Add(project,new SubsystemPlayers());
        Add(project,new SubsystemBodies()); Add(project,new SubsystemSeasons()); Add(project,drops); Add(project,visit);
        visit.Load(new TemplatesDatabase.ValuesDictionary());
        Put(visit,"nextVisit",1e9);
        var player = Player(project,terrain,info);
        var miner = player.ComponentMiner;
        var present = BlocksManager.Blocks[842];
        var sock = BlocksManager.Blocks[843];
        cells.SetCellValueFast(8,63,8,3);
        Check(present.GetPlacementValue(terrain,miner,842,Hit(8,63,8,4)).Value == 842,"floor placement");
        Check(sock.GetPlacementValue(terrain,miner,843,Hit(8,63,8,4)).Value == 0,"wall only");
        for (int face=0;face<4;face++)
        {
            Point3 wall = new Point3(8,64,8) - CellFace.FaceToPoint3(face);
            cells.SetCellValueFast(wall.X,64,wall.Z,3);
            int value = sock.GetPlacementValue(terrain,miner,Terrain.MakeBlockValue(843,0,17),Hit(wall.X,64,wall.Z,face)).Value;
            int data = Terrain.ExtractData(value);
            var box = sock.GetCustomInteractionBoxes(null,value).Single();
            Check(Terrain.ExtractContents(value)==843 && data < 4 &&
                Vector3.Dot(box.Center()-new Vector3(.5f),new Vector3(CellFace.FaceToPoint3(face))) < -.3f,"mount on correct wall");
            cells.SetCellValueFast(wall.X,64,wall.Z,0);
        }
        var hit = Hit(8,64,8,4);
        cells.SetCellValueFast(8,64,8,842);
        Check(present.GetPlacementValue(terrain,miner,842,Hit(8,63,8,4)).Value == 0,"no overwrite");
        CommonLib.WorkType = WorkType.Client;
        Check(visit.OnInteract(hit,miner) && drops.Pickables.Count == 0 && cells.GetCellContents(8,64,8)==842,"client read only");
        CommonLib.WorkType = WorkType.Server;
        cells.SetCellValueFast(8,65,7,3);
        cells.SetCellValueFast(8,64,7,3);
        visit.OnInteract(hit,miner);
        Check(drops.Pickables.Count == 0 && cells.GetCellContents(8,64,8)==842,"no opening through wall");
        cells.SetCellValueFast(8,65,7,0);
        cells.SetCellValueFast(8,64,7,0);
        visit.OnInteract(hit,miner);
        visit.OnInteract(hit,miner);
        Check(cells.GetCellContents(8,64,8)==0 && drops.Pickables.Count==3,"single open on repeated tap");
        Check(drops.Pickables[0].Value==940 && drops.Pickables[0].Count>=1 && drops.Pickables[0].Count<=3 &&
            drops.Pickables[1].Value==844 && drops.Pickables[1].Count==1 && drops.Pickables[2].Count==1,"contents");
        var fx = ((List<IPackage>)typeof(NetNode).GetField("PendingPackages",Members).GetValue(CommonLib.Net)).OfType<SantaVisitPackage>().Single();
        var writer = new PackageStreamWriter();
        fx.WriteData(writer);
        var copy = new SantaVisitPackage();
        using (var reader = new PackageStreamReader(writer.Data())) copy.ReadData(reader);
        Check((Point3)typeof(SantaVisitPackage).GetField("Point",Members).GetValue(copy) == hit.CellFace.Point,"ribbon packet round trip");
        writer.Dispose();

        CommonLib.WorkType = WorkType.Local;
        var bursts = (System.Collections.IList)typeof(SubsystemSantaVisit).GetField("ribbons",Members).GetValue(visit);
        var enqueue = typeof(SubsystemSantaVisit).GetMethod("QueueRibbons",Members);
        visit.Update(.01f);
        Check(bursts.Count==1,"one local ribbon burst per gift");
        for (int i=0;i<24;i++) enqueue.Invoke(visit,new object[]{hit.CellFace.Point});
        visit.Update(.01f);
        Check(bursts.Count==8,"ribbon budget");
        for (int i=0;i<16;i++) visit.Update(.1f);
        Check(bursts.Count==0,"ribbon expiry");
        cells.SetCellValueFast(8,64,9,3);
        cells.SetCellValueFast(8,64,8,843);
        cells.SetCellValueFast(21,64,6,843);
        Sleep(visit,player,info,.15f);
        Check(cells.GetCellValue(8,64,8)==843,"short interrupted nap");
        Sleep(visit,player,info,1f);
        int filled = cells.GetCellValue(8,64,8);
        Check(Terrain.ExtractData(filled)>=4 && cells.GetCellValue(21,64,6)==843,"only nearby socks refill");
        for (int i=0;i<25;i++) visit.Update(.05f);
        Check(cells.GetCellValue(8,64,8)==filled,"stable contents while awake");
        Sleep(visit,player,info,1f);
        int next = cells.GetCellValue(8,64,8);
        Check(next!=filled && Terrain.ExtractData(next)>=4,"replace rather than stack");
        var broken = new List<BlockDropValue>();
        bool debris;
        sock.GetDropValues(terrain,next,0,1,broken,out debris);
        Check(broken.Count==2 && broken[0].Value==843 && broken[1].Count==1,"safe removal when full");
        visit.OnInteract(hit,miner);
        visit.OnInteract(hit,miner);
        Check(drops.Pickables.Count==4 && drops.Pickables[3].Value==broken[1].Value &&
            cells.GetCellValue(8,64,8)==843,"exactly one withdrawal");
        CommonLib.WorkType = WorkType.Client;
        Sleep(visit,player,info,1f);
        Check(cells.GetCellValue(8,64,8)==843,"client cannot refill");
        CommonLib.WorkType = WorkType.Server;
        var neighbor = Player(project,terrain,info);
        info.TotalElapsedGameTime += 100;
        foreach (var p in new[] { player, neighbor })
        {
            p.ComponentSleep.m_sleepStartTime = info.TotalElapsedGameTime;
            p.ComponentSleep.m_sleepFactor = 1;
        }
        visit.Update(.05f);
        info.TotalElapsedGameTime += 200;
        player.ComponentSleep.m_sleepStartTime = neighbor.ComponentSleep.m_sleepStartTime = null;
        for (int i=0;i<12;i++) visit.Update(.05f);
        Check(Terrain.ExtractData(cells.GetCellValue(8,64,8))>=4,"first shared wake");
        visit.OnInteract(hit,miner);
        visit.OnInteract(hit,neighbor.ComponentMiner);
        for (int i=0;i<25;i++) visit.Update(.05f);
        Check(cells.GetCellValue(8,64,8)==843 && drops.Pickables.Count==5,
            "shared stocking collected once during overlapping wakes");
        // Exercise the per-update write limit and cancellation at a player removal/death.
        CommonLib.WorkType = WorkType.Local;
        for (int x=4;x<=12;x++)
        {
            cells.SetCellValueFast(x,64,9,3);
            cells.SetCellValueFast(x,64,8,843);
        }
        info.TotalElapsedGameTime += 50;
        player.ComponentSleep.m_sleepStartTime = info.TotalElapsedGameTime;
        player.ComponentSleep.m_sleepFactor = 1;
        visit.Update(.05f);
        player.ComponentSleep.m_sleepStartTime = null;
        int filledCount = 0;
        for (int step=0;step<20;step++)
        {
            visit.Update(.05f);
            int total = Enumerable.Range(4,9).Count(x=>Terrain.ExtractData(cells.GetCellValue(x,64,8))>=4);
            Check(total-filledCount<=4,"wake write limit");
            filledCount = total;
        }
        Check(filledCount==9,"all nearby stockings reached");
        cells.SetCellValueFast(8,64,8,843);
        info.TotalElapsedGameTime += 100;
        player.ComponentSleep.m_sleepStartTime = info.TotalElapsedGameTime;
        visit.Update(.05f);
        player.ComponentSleep.m_sleepStartTime = null;
        visit.Update(.05f);
        player.ComponentHealth.Health = 0;
        for (int i=0;i<20;i++) visit.Update(.05f);
        Check(cells.GetCellValue(8,64,8)==843,"dead player cancels queued work");
        visit.Dispose();
    }

    public static void Run(string assets)
    {
        CommonLib.WorkType = WorkType.Local;
        CommonLib.Net = Bare<NetNode>();
        Put(CommonLib.Net,"PendingPackages",new List<IPackage>());
        CommonLib.Net.Clients = new Dictionary<int,Client>();
        ModsManager.ModHooks = new Dictionary<string,ModsManager.ModHook>();
        SubsystemBedrockBlockBehavior.Territories = new Dictionary<Guid,Territoriy>();
        Rewards();
        LoadModels(assets);
        using (var cells = new Terrain())
        {
            for (int x=-1;x<=1;x++) for (int z=-1;z<=1;z++) cells.AllocateChunk(x,z).State=TerrainChunkState.Valid;
            Exercise(cells);
        }
        Console.WriteLine("Christmas native placement, drops, sleep, client isolation and ribbon event: " + count + " checks passed.");
    }
}
