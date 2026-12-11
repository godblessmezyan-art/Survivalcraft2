using System;
using System.Collections.Generic;
using System.IO;
using Engine;
using Game;
using Game.NetWork;
using Game.NetWork.Packages;
using SCIEPort.Features.Architecture;
using SCIEPort.Features.Blueprints;
using SCIEPort.Features.Blueprints.Core;
using SCIEPort.Features.Blueprints.Core.Blueprints;
using SCIEPort.Features.Blueprints.Core.BuildEngine;
using SCIEPort.Features.Home;

internal static partial class BlueprintTests
{
    private static void ArchitectureTests()
    {
        var rising = FountainParticles.Offset(.3f, 0f);
        var falling = FountainParticles.Offset(1.5f, 0f);
        Check(rising.Y > 0 && falling.Y < -1.5f && falling.X > rising.X && falling.X < 1.5f,
            "fountain droplets rise, spread and fall within the bounded basin");
        var previous = new Dictionary<int, Block>();
        int forms = 0, meshes = 0, maxTriangles = 0;
        var cells = new List<BlueprintCell>();
        try
        {
            foreach (string type in ArchitectureRules.Types)
            {
                int id = ArchitectureRules.Id(type); previous[id] = BlocksManager.Blocks[id];
                var block = (ArchitectureBlock)Activator.CreateInstance(typeof(ArchitectureBlock).Assembly.GetType("SCIEPort.Features.Architecture." + type, true));
                block.BlockIndex = id; BlocksManager.Blocks[id] = block;
                var formsSeen = new HashSet<int>();
                foreach (int value in block.GetCreativeValues())
                {
                    int data = Terrain.ExtractData(value), form = ArchitectureRules.Form(id, data);
                    Check(Terrain.ExtractContents(value) == id && ArchitectureRules.Valid(id, data) && (data == form * 8 ||
                        data == form * 8 + 4 && AzureArchitecture.HasMirroredItem(id, form)), "creative architectural DATA");
                    formsSeen.Add(form);
                }
                int variants = formsSeen.Count;
                Check(variants == ArchitectureRules.Variants(id), "all architectural forms visible");
                Check(block.GetEmittedLightAmount(Terrain.MakeBlockValue(id)) == ArchitectureRules.Light(id, 0), "native architecture light");
                for (int data = -1; data <= 255; data++)
                {
                    VanillaBlockCapability cap; Check(VanillaBlockCapabilities.TryGetByTypeName(type, out cap), "owned authoring catalog");
                    Check(cap.IsValidData(data) == ArchitectureRules.Valid(id, data), "type-qualified DATA rejects unused variants");
                }
                for (int variant = 0; variant < variants; variant++)
                {
                    forms++;
                    for (int state = 0; state < 8; state++)
                    {
                        int data = (variant << 3) | state;
                        var shape = ArchitectureGeometry.Build(id, data); meshes++;
                        Check(shape.Bounds.Min.X >= -.0001 && shape.Bounds.Min.Y >= -.0001 && shape.Bounds.Min.Z >= -.0001 && shape.Bounds.Max.X <= 1.0001 && shape.Bounds.Max.Y <= 1.0001 && shape.Bounds.Max.Z <= 1.0001, "geometry stays inside one journalled cell " + id + "/" + data + " " + shape.Bounds);
                        Check(shape.Collision.Length <= 128 && shape.Interaction.Length == 1, "bounded collision and touch selection");
                        foreach (BoundingBox box in shape.Collision) Check(box.Min.X >= -.0001 && box.Min.Y >= -.0001 && box.Min.Z >= -.0001 && box.Max.X <= 1.0001 && box.Max.Y <= 1.0001 && box.Max.Z <= 1.0001 && box.Max.X > box.Min.X && box.Max.Y > box.Min.Y && box.Max.Z > box.Min.Z, "nonempty bounded collision");
                        int triangles = (shape.Opaque.Indices.Count + shape.Glass.Indices.Count) / 3;
                        maxTriangles = Math.Max(maxTriangles, triangles); Check(triangles > 0 && triangles <= 1600, "Android per-part triangle budget");
                        foreach (BlockMesh mesh in new[] { shape.Opaque, shape.Glass })
                        {
                            Check(mesh.Vertices.Count < ushort.MaxValue && mesh.Indices.Count % 3 == 0, "16-bit mesh indices");
                            for (int i = 0; i < mesh.Indices.Count; i += 3)
                            {
                                int a = mesh.Indices.Array[i], b = mesh.Indices.Array[i + 1], c = mesh.Indices.Array[i + 2];
                                Check(a < mesh.Vertices.Count && b < mesh.Vertices.Count && c < mesh.Vertices.Count, "indices reference vertices");
                                Vector3 p = mesh.Vertices.Array[a].Position, q = mesh.Vertices.Array[b].Position, r = mesh.Vertices.Array[c].Position;
                                Vector3 cross = Vector3.Cross(q - p, r - p);
                                Check(cross.Length() > .0000001f, "nondegenerate authored triangle");
                                Check(Vector3.Dot(cross, CellFace.FaceToVector3(mesh.Vertices.Array[a].Face)) < 0, "native clockwise winding survives mirror " + id + "/" + data + "/" + i);
                            }
                            for (int i = 0; i < mesh.Vertices.Count; i++)
                            {
                                var vertex = mesh.Vertices.Array[i];
                                Check(!float.IsNaN(vertex.Position.X) && !float.IsInfinity(vertex.Position.Y) && vertex.Face <= 5, "finite vertex and native lighting face");
                                Vector2 uv = vertex.TextureCoordinates;
                                bool opacityUv = id == AzureArchitecture.Glass && ReferenceEquals(mesh,shape.Glass);
                                Check(opacityUv ? uv.X > 0 && uv.X < 1 && uv.Y == .5f : AzureArchitecture.Owns(id)
                                    ? uv.X >= 1.5f / 64 && uv.X <= 62.5f / 64 && uv.Y >= 1.5f / 16 && uv.Y <= 14.5f / 16
                                    : uv.X == .5f && uv.Y == .5f, "bounded architecture UV");
                            }
                        }
                        Check(shape.Glass.Vertices.Count > 0 == ((id == 1016 && variant == 0) || id == AzureArchitecture.Glass), "glass goes only into transparent mesh");
                        bool glow = false; foreach (var vertex in shape.Opaque.Vertices) glow |= vertex.IsEmissive;
                        Check(glow == (ArchitectureRules.Light(id, data) > 0), "emissive panels match native terrain light");
                        for (int turn = 0; turn < 4; turn++) foreach (bool mirrored in new[] { false, true })
                        {
                            int transformed = BlockOrientation.Rotate(BlockFamily.Detail, data, turn);
                            if (mirrored) transformed = BlockOrientation.MirrorX(BlockFamily.Detail, transformed);
                            var other = ArchitectureGeometry.Build(id, transformed);
                            Check(other.Opaque.Vertices.Count == shape.Opaque.Vertices.Count, "orientation preserves mesh topology");
                            // Sample every part, including its off-centre/chiral features.
                            for (int i = 0; i < shape.Opaque.Vertices.Count; i += 17)
                            {
                                Vector3 p = shape.Opaque.Vertices.Array[i].Position;
                                for (int j = 0; j < turn; j++) p = new Vector3(1 - p.Z, p.Y, p.X);
                                if (mirrored) p.X = 1 - p.X;
                                Check((p - other.Opaque.Vertices.Array[i].Position).Length() < .00001f, "DATA transform matches blueprint geometric transform");
                            }
                        }
                        cells.Add(new BlueprintCell(new CellPos(cells.Count % 24, cells.Count / 24, 0), type, BlockFamily.Detail, data));
                    }
                }
            }
            CheckPalaceDetails();
            CheckPalaceGlazing();
            CheckAzureCurtains();
            VanillaBlockRegistry.Reset();
            var palette = new VanillaBlockPalette();
            var bp = SCIEPort.Features.Blueprints.Core.Blueprints.Blueprint.Normalize("古建细节套件", 3, cells);
            var imported = BlueprintImportService.FromString(BlueprintJson.Serialize(bp), null);
            Check(imported.Success && imported.Blueprint.CellCount == cells.Count, "detail JSON serialization and import");
            Check(!BlueprintImportService.FromString("{\"schemaVersion\":3,\"cells\":[{\"x\":0,\"y\":0,\"z\":0,\"key\":\"AncientRoofBlock\",\"f\":\"detail\",\"d\":48}]}", null).Success, "undefined roof variant rejected at import");
            foreach (BlueprintCell cell in cells) { string error; Check(palette.TryValidateCell(cell, out error), "exact owned CLR type activates material"); }
            foreach (var role in new[] { WorkType.Local, WorkType.Server, WorkType.Client })
            {
                CommonLib.WorkType = role;
                using (var f = new Fixture())
                {
                    CommonLib.WorkType = role;
                    var player = f.Player(1); Check(f.Start(player, imported.Blueprint), "detail construction starts per role"); f.Drain();
                    Check(f.Terrain.Cells.Count == cells.Count, "all architectural states placed");
                    f.Host.UndoDirect(player); f.Drain();
                    foreach (var value in f.Terrain.Cells.Values) Check(Terrain.ExtractContents(value) == 0, "detail undo restores terrain");
                    Check(f.Start(player, imported.Blueprint), "detail restart for cancel"); f.Tick(); f.Host.CancelDirect(player); f.Drain();
                    Check(f.Terrain.Occupied == 0, "partial architectural construction rolls back on cancel");
                    Check(f.Start(player, imported.Blueprint), "detail restart for exception"); f.Terrain.FailAt = f.Terrain.Writes + 9; f.Drain();
                    Check(f.Terrain.Occupied == 0, "partial architectural construction rolls back on write failure");
                }
            }
            foreach(string template in new[]{"AncientMoonWindow_A","AncientTeaCorner_A","AncientObservatory_A"})
            {
                string json="{\"schemaVersion\":3,\"cells\":[],\"furniturePlacements\":[{\"templateId\":\""+template+"\",\"x\":0,\"y\":0,\"z\":0,\"rotation\":0}]}";
                var result=BlueprintImportService.FromString(json,null); Check(result.Success,"architectural assembly template imports");
                for(int r=0;r<4;r++)foreach(bool m in new[]{false,true})
                {
                    var transformed=result.Blueprint.Reorient(r,m); Check(BlueprintImportService.FromString(BlueprintJson.Serialize(transformed),null).Success,"assembly template rotation mirror and save");
                    using(var f=new Fixture()){var player=f.Player(1);Check(f.Start(player,transformed),"assembly builds");f.Drain();f.Host.UndoDirect(player);f.Drain();Check(f.Terrain.Occupied==0,"assembly undo");}
                }
            }
            foreach(string name in new[]{"ancient-detail-kit.json","ancient-bookhouse-corners.json"})
            {
                var result=BlueprintImportService.FromString(File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"ArchitectureExamples",name)),null);
                Check(result.Success,"delivered example parses: "+name);
                for(int r=0;r<4;r++)foreach(bool m in new[]{false,true})
                {
                    using(var f=new Fixture()){var player=f.Player(1);Check(f.Start(player,result.Blueprint.Reorient(r,m)),"delivered example plans");f.Drain();f.Host.UndoDirect(player);f.Drain();Check(f.Terrain.Occupied==0,"delivered example undo");}
                }
            }
            // Native ID7 journal/write/undo (actual terrain fixture, no live room).
            var requests = new List<int>();
            foreach (string type in ArchitectureRules.Types)
            {
                int id = ArchitectureRules.Id(type);
                requests.Add(Terrain.MakeBlockValue(id, 0, ((ArchitectureRules.Variants(id)-1)<<3)|7)); requests.Add(0);
            }
            NativeDirectTests(requests.ToArray());
            var native = new Terrain();
            try
            {
                native.AllocateChunk(0,0).State = TerrainChunkState.Valid;
                CommonLib.WorkType = WorkType.Local;
                var terrain = NativeTerrain(native);
                var gateway = new GameTerrainGateway(terrain);
                var copyGrid = native;
                for (int i=0;i<cells.Count;i++) copyGrid.SetCellValueFast(i % 12, 64 + i / 12, 0, Terrain.MakeBlockValue(ArchitectureRules.Id(cells[i].MaterialKey), 0, cells[i].Data));
                var job = new BlueprintCopier.CopyJob(gateway, new CellPos(0,64,0),new CellPos(11,64+(cells.Count-1)/12,0),"古建复制");
                while(!job.Advance(32)) { }
                Check(!job.Result.HasFailure && job.Result.Copied == cells.Count, "native copier preserves detail states and mirrors");
            }
            finally { native.Dispose(); }
            Console.WriteLine("Architecture: " + forms + " forms / " + meshes + " states; max " + maxTriangles + " triangles; codec, geometry, copy, Local/Server/Client and undo passed.");
        }
        finally { foreach (var pair in previous) BlocksManager.Blocks[pair.Key] = pair.Value; VanillaBlockRegistry.Reset(); }
    }

    private static void CheckAzureCurtains()
    {
        const int id = AzureArchitecture.Canopy;
        const int closed = AzureArchitecture.CurtainClosed;
        var block = (AzureCanopyBlock)BlocksManager.Blocks[id];
        foreach (int form in new[] { 5, 6, 7, 8, 11, 12 })
        for (int pose = 0; pose < 8; pose++)
        {
            int openData = form * 8 | pose, closedData = openData | closed;
            Check(ArchitectureRules.Form(id, closedData) == form && ArchitectureRules.Valid(id, closedData),
                "curtain state keeps the legacy form and pose");
            foreach (int data in new[] { openData, closedData })
            {
                var shape = ArchitectureGeometry.Build(id, data);
                var aim = AzureCurtain.InteractionTarget(new Point3(0, 0, 0), data);
                Check(shape.Collision.Length == 0 && shape.Interaction[0].Contains(aim),
                    "both curtain states are non-solid and have a valid touch target");
                Vector3 size = shape.Bounds.Max - shape.Bounds.Min;
                float width = (pose & 1) == 0 ? size.X : size.Z;
                Check(AzureCurtain.IsClosed(data) ? width > .99f : width < .38f,
                    "closed cloth spans the pane and open cloth gathers at the edge");
            }
            int value = Terrain.MakeBlockValue(id, 0, closedData);
            Check(block.IsInteractive(null, value) && Terrain.ExtractData(value) == closedData, "native curtain DATA and interaction");
            using (var writer = new PackageStreamWriter())
            {
                new SubsystemTerrainPackage(8, 64, 8, value).WriteData(writer);
                using (var reader = new PackageStreamReader(writer.Data()))
                {
                    var packet = new SubsystemTerrainPackage();
                    packet.ReadData(reader);
                    using (var roundTrip = new PackageStreamWriter())
                    {
                        packet.WriteData(roundTrip);
                        Check(System.Linq.Enumerable.SequenceEqual(writer.Data(), roundTrip.Data()), "curtain state survives the native wire format");
                    }
                }
            }
            var drops = new List<BlockDropValue>();
            block.GetDropValues(null, value, 0, 0, drops, out _);
            Check(drops.Count == 1 && Terrain.ExtractData(drops[0].Value) == (openData & ~3), "curtain item resets state and keeps mirror");
        }
        foreach (int form in new[] { 0, 1, 2, 3, 4, 9, 10 })
        {
            Check(!block.IsInteractive(null, Terrain.MakeBlockValue(id, 0, form * 8)) &&
                !ArchitectureRules.Valid(id, form * 8 | closed), "bed canopies and valances stay decorative");
        }

        var backs = new[] { new Point3(0, 0, 1), new Point3(1, 0, 0), new Point3(0, 0, -1), new Point3(-1, 0, 0) };
        foreach (int form in new[] { 5, 7 })
        for (int rotation = 0; rotation < backs.Length; rotation++)
        {
            Point3 back = backs[rotation], right = new Point3(back.Z, 0, -back.X);
            var top = new Point3(8, 64, 8);
            var terrain = new Dictionary<Point3, int>();
            var expected = new HashSet<Point3>();
            for (int column = 0; column <= 3; column++)
            {
                if (column == 2) continue; // Different aperture on the far side of the pier.
                Point3 columnTop = new Point3(top.X + column * right.X, top.Y, top.Z + column * right.Z);
                terrain[columnTop + back] = Terrain.MakeBlockValue(AzureArchitecture.Glass);
                for (int down = 0; down <= 2; down++)
                {
                    Point3 part = new Point3(columnTop.X, columnTop.Y - down, columnTop.Z);
                    int variant = down == 0 ? form : down == 2 ? form + 1 : form == 5 ? 11 : 12;
                    int pose = rotation | (column == 1 ? 4 : 0);
                    terrain[part] = Terrain.MakeBlockValue(id, 0, variant * 8 | pose | (column == 0 ? 0 : closed));
                    if (column < 2) expected.Add(part);
                }
            }
            foreach (Point3 part in expected)
                Check(expected.SetEquals(AzureCurtain.Group(part, Terrain.ExtractData(terrain[part]),
                    point => terrain.TryGetValue(point, out int value) ? value : 0)), "all touchable parts find both panels and stop at the pier");
        }
    }

    private static void CheckPalaceDetails()
    {
        foreach (int variant in new[] { 5, 12, 13 })
        {
            var rail = ArchitectureGeometry.Build(AzureArchitecture.Stone, variant << 3);
            foreach (BoundingBox box in rail.Collision)
                Check(box.Max.Z <= .25f || (variant == 12 && box.Max.X <= .19f),
                    "balcony detail preserves walking clearance behind both rails");
            Check(rail.Bounds.Min.X < .0001f && rail.Bounds.Max.X > .9999f,
                "handrail spans its cell for continuous runs");
        }
        for (int variant = 3; variant <= 7; variant++)
        {
            var lamp = ArchitectureGeometry.Build(AzureArchitecture.Lighting, variant << 3);
            if (variant == 4)
                Check(lamp.Bounds.Max.Z > .9999f, "sconce plate touches mounting wall");
            else
                Check(lamp.Bounds.Min.Y < .0001f, "table lamps and extension links reach cell base");
            if (variant == 3)
                Check(lamp.Bounds.Max.Y > .9999f, "chain extensions stack without gaps");
        }
    }

    private static void CheckPalaceGlazing()
    {
        const int x = 8, y = 64, z = 8;
        var terrain = new Terrain();
        float light = LightingManager.LightIntensityByLightValue[15];
        try
        {
            terrain.AllocateChunk(0,0).State = TerrainChunkState.Valid;
            terrain.SetCellValueFast(x,y,z,Terrain.MakeBlockValue(0,15,0));
            LightingManager.LightIntensityByLightValue[15] = 1f;
            var subsystem = NativeTerrain(terrain);
            var generator = new BlockGeometryGenerator(terrain,subsystem,null,null,null,null);
            var block = BlocksManager.Blocks[AzureArchitecture.Glass];
            byte[] texels = AzureGlazingTexture.Pixels();
            for (int variant = 0; variant < ArchitectureRules.Variants(AzureArchitecture.Glass); variant++)
            for (int state = 0; state < 8; state++)
            {
                var pane = ArchitectureGeometry.Build(AzureArchitecture.Glass, (variant << 3) | state).Glass;
                var target = new TerrainGeometrySubset();
                generator.GenerateMeshVertices(block,x,y,z,pane,Color.White,null,target);
                int innerFace = state & 3, outerFace = (innerFace + 2) & 3;
                var inside = new HashSet<Tuple<int,Color>>();
                var outside = new HashSet<Tuple<int,Color>>();
                foreach (int i in target.Indices)
                {
                    var model = pane.Vertices.Array[i];
                    if (model.Face != innerFace && model.Face != outerFace) continue;
                    var vertex = target.Vertices.Array[i];
                    int texel = (int)(vertex.Tx * (AzureGlazingTexture.Width / 32767f));
                    int offset = texel * 4, alpha = texels[offset+3];
                    Check(texels[offset] == alpha && texels[offset+1] == alpha && texels[offset+2] == alpha,
                        "transparent shader receives premultiplied opacity from the neutral texture");
                    Check(vertex.Color.A == 255 && Math.Abs(vertex.Color.B - model.Color.B) <= 1,
                        "pane retains unpremultiplied vertex tint and the native side selector");
                    Check(alpha >= 49 && alpha <= 109, "pane samples the original translucent tint range");
                    if (variant == 4 || variant >= 8)
                        Check(alpha == 102, "panoramic and wide lancet glazing use the same pale blue");
                    (model.Face == innerFace ? inside : outside).Add(Tuple.Create(alpha,vertex.Color));
                }
                Check(inside.Count > 0 && inside.SetEquals(outside), "both optical surfaces match after rotation and mirror");
            }
        }
        finally
        {
            LightingManager.LightIntensityByLightValue[15] = light;
            terrain.Dispose();
        }
    }
}
