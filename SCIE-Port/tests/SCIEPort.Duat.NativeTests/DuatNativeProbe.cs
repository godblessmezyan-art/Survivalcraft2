using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Engine;
using Game;
using Game.NetWork;

public static class DuatNativeProbe
{
    private const BindingFlags Static = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
    private const int Stone = 827, Brick = 828, Light = 829, River = 830, Reed = 831, Altar = 832, Glyph = 833, Scale = 834;
    private const int FloorY = 6, FeetY = 7, BaseY = 80, Height = 40, Region = 80;
    private const int BossX = 40, BossZ = 20, AltarX = 40, AltarZ = 15, RiverMinZ = 68;
    private static int checks;

    private static void Check(bool condition, string name)
    {
        checks++;
        if (!condition) throw new InvalidOperationException("Duat: " + name);
    }

    private static T Field<T>(object target, string name)
    {
        var field = target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        if (field == null) throw new MissingFieldException(target.GetType().Name, name);
        return (T)field.GetValue(target);
    }

    public static void Run(Assembly mod, string duatCsv)
    {
        CommonLib.WorkType = WorkType.Local;
        RegisterBlocks(mod, duatCsv);
        MeasureArena(mod);
        Blocks();
        Layout(mod);
        Console.WriteLine("Duat native: " + checks + " checks passed.");
    }

    private static void RegisterBlocks(Assembly mod, string duatCsv)
    {
        for (int i = 0; i < BlocksManager.Blocks.Length; i++) BlocksManager.Blocks[i] = new AirBlock();
        int registered = 0;
        foreach (Type type in mod.GetTypes())
        {
            if (type.IsAbstract || !type.IsSubclassOf(typeof(Block))) continue;
            FieldInfo index = type.GetField("Index", Static | BindingFlags.DeclaredOnly);
            if (index == null || !index.IsLiteral) continue;
            int id = (int)index.GetRawConstantValue();
            if (id < Stone || id > Scale) continue;
            var block = (Block)Activator.CreateInstance(type);
            block.BlockIndex = id;
            BlocksManager.Blocks[id] = block;
            registered++;
        }
        Check(registered == 8, "eight Duat block classes registered");
        BlocksManager.LoadBlocksData(duatCsv);
        for (int id = Stone; id <= Scale; id++)
        {
            Block block = BlocksManager.Blocks[id];
            Check(block != null && block.GetType().Name.StartsWith("Duat"), "duat class at " + id);
            Check(block.BlockIndex == id, "block index " + id);
        }
    }

    private static void Blocks()
    {
        var stone = BlocksManager.Blocks[Stone];
        var brick = BlocksManager.Blocks[Brick];
        var light = BlocksManager.Blocks[Light];
        var river = BlocksManager.Blocks[River];
        var reed = BlocksManager.Blocks[Reed];
        var altar = BlocksManager.Blocks[Altar];
        var glyph = BlocksManager.Blocks[Glyph];
        var scale = BlocksManager.Blocks[Scale];
        Block[] all = { stone, brick, light, river, reed, altar, glyph, scale };
        foreach (Block block in all)
        {
            Check(!block.GetCreativeValues().Any(), "no creative values " + block.BlockIndex);
            Check(!block.IsEditable_(Terrain.MakeBlockValue(block.BlockIndex, 0, 0)), "not editable " + block.BlockIndex);
            Check(!block.IsPlaceable_(Terrain.MakeBlockValue(block.BlockIndex, 0, 0)), "not placeable " + block.BlockIndex);
        }
        Check(!river.IsCollidable_(Terrain.MakeBlockValue(River, 0, 0)), "river non-collidable");
        Check(!river.IsFluidBlocker_(Terrain.MakeBlockValue(River, 0, 0)), "river no fluid block");
        Check(river.IsFaceTransparent(null, 0, Terrain.MakeBlockValue(River, 0, 0)), "river transparent face");
        Check(!reed.IsCollidable_(Terrain.MakeBlockValue(Reed, 0, 0)), "reed non-collidable");
        Check(!reed.IsFluidBlocker_(Terrain.MakeBlockValue(Reed, 0, 0)), "reed no fluid block");
        Check(stone.IsCollidable_(Terrain.MakeBlockValue(Stone, 0, 0)), "stone collidable");
        Check(!stone.IsInteractive(null, Terrain.MakeBlockValue(Stone, 0, 0)), "stone not interactive");
        Check(!altar.IsInteractive(null, Terrain.MakeBlockValue(Altar, 0, 0)), "altar core not interactive");

        Slots(stone, 0, new[] { 0, 1, 2, 3 });
        Slots(brick, 0, new[] { 4, 5, 6 });
        Slots(light, 0, new[] { 7, 8, 9, 10 });
        Slots(river, 0, new[] { 11, 12, 13 });
        Slots(reed, 0, new[] { 14, 15 });
        Slots(altar, 0, new[] { 16, 17, 18 });
        Slots(glyph, 0, Enumerable.Range(19, 12).ToArray());
        Slots(scale, 0, Enumerable.Range(31, 9).ToArray());

        Emits(stone, new[] { 0, 0, 0, 4 });
        Emits(brick, new[] { 0, 0, 0 });
        Emits(light, new[] { 15, 15, 15, 14 });
        Emits(river, new[] { 0, 0, 0 });
        Emits(reed, new[] { 3, 5 });
        Emits(altar, new[] { 5, 8, 14 });
        Emits(glyph, Enumerable.Repeat(3, 12).ToArray());
        Emits(scale, new[] { 6, 9, 10, 7, 8, 8, 14, 13, 15 });
        Check(stone.DefaultEmittedLightAmount == 4 && light.DefaultEmittedLightAmount == 15 &&
            reed.DefaultEmittedLightAmount == 5 && altar.DefaultEmittedLightAmount == 14 &&
            glyph.DefaultEmittedLightAmount == 3 && scale.DefaultEmittedLightAmount == 15, "csv default emission");
        Type altarType = altar.GetType();
        Check((int)altarType.GetField("Idle", Static).GetValue(null) == 0 &&
            (int)altarType.GetField("Weighing", Static).GetValue(null) == 1 &&
            (int)altarType.GetField("Done", Static).GetValue(null) == 2, "altar constants");
        object altarValue = altarType.GetMethod("Value", Static).Invoke(null, new object[] { 2 });
        Check(altarValue is int && Terrain.ExtractContents((int)altarValue) == Altar && Terrain.ExtractData((int)altarValue) == 2, "altar value helper");
    }

    private static int DuatRulesData(Block block, int data)
    {
        return Terrain.ExtractData(Terrain.MakeBlockValue(block.BlockIndex, 0, data));
    }

    private static void Slots(Block block, int firstData, int[] expected)
    {
        for (int i = 0; i < expected.Length; i++)
        {
            int value = Terrain.MakeBlockValue(block.BlockIndex, 0, firstData + i);
            Check(block.GetFaceTextureSlot(0, value) == expected[i], "slot " + block.BlockIndex + " data " + i);
            Check(block.GetFaceTextureSlot(2, value) == expected[i], "slot side " + block.BlockIndex + " data " + i);
        }
        int overflow = Terrain.MakeBlockValue(block.BlockIndex, 0, 15);
        int overflowSlot = block.GetFaceTextureSlot(0, overflow);
        Check(overflowSlot >= 0 && overflowSlot < 64, "overflow slot bounded " + block.BlockIndex);
    }

    private static void Emits(Block block, int[] expected)
    {
        for (int data = 0; data < expected.Length; data++)
        {
            int value = Terrain.MakeBlockValue(block.BlockIndex, 0, data);
            Check(block.GetEmittedLightAmount(value) == expected[data], "emission " + block.BlockIndex + " data " + data);
        }
    }

    // Run the target's actual light flood with the sky disabled, including the 3x3 source window.
    private static void MeasureArena(Assembly mod)
    {
        var cells = new Terrain();
        BlocksManager.Blocks[0].IsTransparent = true;
        BlocksManager.Blocks[0].LightAttenuation = 0;
        var flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
        var t = typeof(TerrainUpdater);
        object updater = System.Runtime.Serialization.FormatterServices.GetUninitializedObject(t);
        t.GetField("m_terrain", flags).SetValue(updater, cells);
        var lightField = t.GetField("m_lightSources", flags);
        var queue = Activator.CreateInstance(lightField.FieldType);
        lightField.SetValue(updater, queue);
        var height = t.GetMethod("GenerateChunkSunLightAndHeight", flags);
        var sources = t.GetMethod("GenerateChunkLightSources", flags);
        var spread = t.GetMethod("PropagateLight", flags);
        var layout = mod.GetType("SCIEPort.Features.Creatures.DuatLayout", true).GetMethod("At", Static);
        var at = (Func<int, int, int, int>)layout.CreateDelegate(typeof(Func<int, int, int, int>));
        for (int i = 0; i < 5; i++)
        for (int j = 0; j < 5; j++)
        {
            var chunk = cells.AllocateChunk(i, j);
            for (int x = 0; x < 16; x++)
            for (int z = 0; z < 16; z++)
            for (int y = 0; y < Height; y++)
                chunk.SetCellValueFast(x, BaseY + y, z, at(i * 16 + x, y, j * 16 + z));
            height.Invoke(updater, new object[] { chunk, 0 });
        }
        var seen = new HashSet<TerrainChunk>();
        for (int i = 0; i < 5; i++)
        for (int j = 0; j < 5; j++)
        {
            queue.GetType().GetMethod("Clear").Invoke(queue, null);
            for (int dx = -1; dx <= 1; dx++)
            for (int dz = -1; dz <= 1; dz++)
            {
                var c = cells.GetChunkAtCoords(i + dx, j + dz);
                if (c != null && seen.Add(c)) sources.Invoke(updater, new object[] { c });
            }
            spread.Invoke(updater, null);
        }
        int minFeet = 15, minEye = 15, total = 0, samples = 0, dark = 0;
        for (int x = 10; x <= 69; x++)
        for (int z = 14; z <= 67; z++)
        {
            int value = at(x, FeetY, z);
            if (value != 0 && BlocksManager.Blocks[Terrain.ExtractContents(value)].IsCollidable_(value)) continue;
            int feet = cells.GetCellLight(x, BaseY + FeetY, z);
            int eye = cells.GetCellLight(x, BaseY + FeetY + 1, z);
            minFeet = Math.Min(minFeet, feet);
            minEye = Math.Min(minEye, eye);
            samples++;
            total += eye;
            if (eye == 0) dark++;
        }
        Console.WriteLine("Duat native light: samples={0}, minFeet={1}, minEye={2}, meanEye={3:F2}, unlit={4}",
            samples, minFeet, minEye, (double)total / samples, dark);
        Check(samples == 3236 && minFeet >= 8 && minEye >= 7 && total >= samples * 10, "arena light coverage");
        cells.Dispose();
    }

    private static void Layout(Assembly mod)
    {
        Type layoutType = mod.GetType("SCIEPort.Features.Creatures.DuatLayout", true);
        MethodInfo method = layoutType.GetMethod("At", Static);
        var at = (Func<int, int, int, int>)method.CreateDelegate(typeof(Func<int, int, int, int>));
        int air = 0, solids = 0, river = 0, reeds = 0, lights = 0, altars = 0;
        int glyphCount = 0;
        var glyphHours = new HashSet<int>();
        var lightData = new HashSet<int>();
        int scaleBase = 0, scalePillar = 0, scaleBeam = 0, scaleChain = 0, scalePans = 0, scaleHeart = 0, scaleFeather = 0, scaleFulcrum = 0;
        int minScaleX = int.MaxValue, maxScaleX = int.MinValue, maxScaleY = int.MinValue;
        bool badContent = false;
        bool interiorSolid = false;

        for (int z = 0; z < Region; z++)
        for (int x = 0; x < Region; x++)
        for (int y = 0; y < Height; y++)
        {
            int value = at(x, y, z);
            Check(value >= 0, "layout returns a value");
            int contents = Terrain.ExtractContents(value);
            int data = Terrain.ExtractData(value);
            if (contents == 0) { air++; continue; }
            solids++;
            if (contents < Stone || contents > Scale) badContent = true;
            bool interior = x >= 8 && x <= 71 && z >= 8 && z <= 71 && y >= 7 && y <= 32;
            if (interior && contents == Stone) interiorSolid = true;
            if (contents == River) { river++; Check(y == FloorY, "river surface at floor level"); }
            if (contents == Reed) reeds++;
            if (contents == Light) { lights++; lightData.Add(data); }
            if (contents == Altar) { altars++; Check(x == AltarX && z == AltarZ && y == FloorY && data == 0, "altar core position and idle data"); }
            if (contents == Glyph) { glyphCount++; glyphHours.Add(data); Check(x == 7 || x == 72, "glyph embedded in side wall"); }
            if (contents == Scale)
            {
                if (data == 0) { scaleBase++; }
                else if (data == 1) { scalePillar++; }
                else if (data == 2) { scaleBeam++; }
                else if (data == 3) { scaleChain++; }
                else if (data == 4 || data == 5) { scalePans++; }
                else if (data == 6) { scaleHeart++; }
                else if (data == 7) { scaleFeather++; }
                else if (data == 8) { scaleFulcrum++; }
                minScaleX = Math.Min(minScaleX, x); maxScaleX = Math.Max(maxScaleX, x); maxScaleY = Math.Max(maxScaleY, y);
                Check(z >= 8 && z <= 10, "scale in northern apse");
            }
        }

        Check(!badContent, "only Duat blocks or air inside region");
        Check(!interiorSolid, "boss spawn and landing clearance kept");
        Check(air > 90000, "interior carved open");
        Check(river > 200, "night river covers south");
        Check(reeds > 20, "soul reeds along banks and river");
        Check(lights > 20 && lightData.Count == 4, "all four light variants used");
        Check(glyphCount == 12 && glyphHours.Count == 12, "twelve distinct hour gates");
        Check(altars == 1, "single altar core");
        Check(scaleBeam == 13, "scale beam is 13 blocks wide");
        Check(scalePillar == 7, "scale pillar present");
        Check(scaleBase == 54, "tiered scale pedestal present");
        Check(scaleChain == 12, "four chains hang both pans");
        Check(scalePans == 18, "two 3x3 pans present");
        Check(scaleHeart == 1 && scaleFeather == 1 && scaleFulcrum == 1, "heart, feather and fulcrum present");
        Check(maxScaleX - minScaleX + 1 >= 13, "scale spans at least 13 blocks");
        Check(maxScaleY - FeetY + 1 >= 10, "scale stands at least 10 blocks tall");

        Check(Terrain.ExtractContents(at(BossX, FeetY, BossZ)) == 0 &&
            Terrain.ExtractContents(at(BossX, FeetY + 1, BossZ)) == 0 &&
            Terrain.ExtractContents(at(BossX, FeetY + 2, BossZ)) == 0, "boss landing column clear");
        Check(SolidFloor(at, BossX, BossZ), "boss floor solid");
        Check(Terrain.ExtractContents(at(AltarX, FloorY, AltarZ)) == Altar, "altar flush floor");
        for (int i = 0; i < 64; i++)
        {
            int slot = i;
            int row = slot / 13, col = slot % 13;
            int lx = 33 + col * 2 - (row & 1), lz = 63 + row;
            Check(Terrain.ExtractContents(at(lx, FeetY, lz)) == 0 && Terrain.ExtractContents(at(lx, FeetY + 1, lz)) == 0, "landing clear " + i);
            Check(SolidFloor(at, lx, lz), "landing floor solid " + i);
        }
        for (int z = 8; z <= 71; z++)
        for (int x = 8; x <= 71; x++)
            Check(at(x, 33, z) != 0, "roof seals interior");
        for (int x = 0; x < Region; x++)
        for (int y = 0; y < Height; y++)
            Check(at(x, y, 0) != 0 && at(x, y, 79) != 0, "region north/south shell");
        for (int z = 0; z < Region; z++)
        for (int y = 0; y < Height; y++)
            Check(at(0, y, z) != 0 && at(79, y, z) != 0, "region west/east shell");
        for (int z = 8; z <= 71; z++)
        for (int y = 7; y <= 32; y++)
            Check(at(7, y, z) != 0 && at(72, y, z) != 0, "side walls sealed");
        for (int x = 8; x <= 71; x++)
        for (int y = 7; y <= 32; y++)
            Check(at(x, y, 7) != 0 && at(x, y, 72) != 0, "front walls sealed");
        Check(Terrain.ExtractContents(at(40, FloorY, 40)) == Brick && Terrain.ExtractData(at(40, FloorY, 40)) == 2, "center sun disc inlay");
        Check(Terrain.ExtractContents(at(12, FeetY, 16)) == Brick, "corner pillar base");
        foreach (int landing in new[] { 48, 32 })
        for (int x = landing - 1; x <= landing + 1; x++)
        for (int z = 25; z <= 27; z++)
            Check(SolidFloor(at, x, z) && at(x, FeetY, z) == 0 && at(x, FeetY + 1, z) == 0,
                "Ammit flank has a clear 3x3 footprint");
        Check(Terrain.ExtractContents(at(12, FeetY + 5, 16)) == Light, "corner brazier");
        Check(Terrain.ExtractContents(at(40, FloorY, RiverMinZ - 1)) == Brick, "south bank inlay");
        Check(Terrain.ExtractContents(at(40, FloorY - 1, RiverMinZ)) == Stone, "river bed carved stone");
        Check(Terrain.ExtractContents(at(40, Height - 1, 40)) != 0, "top shell under world ceiling");

        Type rulesType = mod.GetType("SCIEPort.Features.Creatures.DuatRules", true);
        FieldInfo timeoutField = rulesType.GetField("LoadTimeout", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
        Check(timeoutField != null && (double)timeoutField.GetRawConstantValue() >= 20.0, "load timeout covers bounded repair");
        Type subType = mod.GetType("SCIEPort.Features.Creatures.SubsystemAnubis", true);
        BindingFlags anyStatic = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        MethodInfo validKey = subType.GetMethod("ValidGuidKey", anyStatic);
        MethodInfo fromKey = subType.GetMethod("GuidFromKey", anyStatic);
        Guid probeGuid = new Guid("00112233-4455-6677-8899-aabbccddeeff");
        string probeKey = probeGuid.ToString("N");
        Check(validKey != null && fromKey != null, "saved guid helpers present");
        Check((bool)validKey.Invoke(null, new object[] { probeKey }), "saved guid key validates");
        Check((Guid)fromKey.Invoke(null, new object[] { probeKey }) == probeGuid, "saved guid key roundtrip");
        Check(!(bool)validKey.Invoke(null, new object[] { "xyz" }), "saved guid key rejects junk");
    }

    private static bool SolidFloor(Func<int, int, int, int> at, int x, int z)
    {
        int contents = Terrain.ExtractContents(at(x, FloorY, z));
        return contents == Stone || contents == Brick;
    }
}
