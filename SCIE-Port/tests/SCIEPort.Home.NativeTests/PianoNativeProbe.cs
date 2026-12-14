using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using Engine;
using Engine.Audio;
using Engine.Graphics;
using Engine.Input;
using Engine.Media;
using Game;
using Game.NetWork;
using ZipArchive = System.IO.Compression.ZipArchive;

public static class PianoNativeProbe
{
    const BindingFlags F = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;
    static Type Home(Assembly mod, string name) { return mod.GetType("SCIEPort.Features.Home." + name, true); }
    static object Field(object obj, string name) { return obj.GetType().GetField(name, F).GetValue(obj); }
    static object Invoke(object obj, string name, params object[] args)
    { return (obj as Type ?? obj.GetType()).GetMethod(name, F).Invoke(obj is Type ? null : obj, args); }
    static void Check(bool ok, string reason) { if (!ok) throw new Exception("Piano: " + reason); }

    public static void Run(Assembly mod, ZipArchive zip)
    {
        var type = Home(mod, "PianoBlock");
        var item = (Block)Activator.CreateInstance(type);
        item.BlockIndex = (int)type.GetField("Index").GetRawConstantValue();
        Check(item.BlockIndex == 826 && item.GetCreativeValues().Single() == Terrain.MakeBlockValue(826), "creative item");
        Check(item.GetIconViewOffset(0, null).Z < 0, "icon faces keyboard");
        var behavior = (SubsystemBlockBehavior)Activator.CreateInstance(Home(mod, "SubsystemHomeFurniture"));
        Check(behavior.HandledBlocks.Contains(826), "interaction registered");
        var icon = (BlockMesh)Invoke(item, "CreateMesh", 12, 0);
        BoundingBox iconBox = icon.CalculateBoundingBox();
        Check(iconBox.Min.X >= 0 && iconBox.Max.X <= 1 && iconBox.Max.X - iconBox.Min.X >= .97f &&
            iconBox.Max.Y < .6f && icon.Vertices.Array.Take(icon.Vertices.Count).Any(v => v.Position.X < .1f && v.Position.Y < .03f) &&
            icon.Vertices.Array.Take(icon.Vertices.Count).Any(v => v.Position.X > .9f && v.Position.Y < .03f), "complete two-legged inventory model");
        for (int turn = 0; turn < 4; turn++)
        for (int role = 0; role < 3; role++)
        {
            BlockMesh mesh = (BlockMesh)Invoke(item, "CreateMesh", role * 4, turn);
            BoundingBox bounds = mesh.CalculateBoundingBox();
            Check(mesh.Indices.Count / 3 >= 600 && mesh.Indices.Count / 3 <= 1800 &&
                bounds.Min.X >= 0 && bounds.Min.Y >= 0 && bounds.Min.Z >= 0 &&
                bounds.Max.X <= 1 && bounds.Max.Y <= 1 && bounds.Max.Z <= 1, "upright geometry");
            if (role > 0)
            {
                var tops = mesh.Vertices.Array.Take(mesh.Vertices.Count).Where(v => v.Face == 4);
                Check(tops.Count(v => v.Position.Y == .556f && v.Color.R == 255) == 26 * 4 &&
                    tops.Count(v => v.Position.Y == .582f && v.Color.R == 17) == 18 * 4, "44 key tops per half");
            }
            var boxes = (BoundingBox[])Invoke(Home(mod, "HomeBlock"), "Boxes", 826, role, turn, false, false);
            Check(boxes.Length == (role == 0 ? 5 : 4) && boxes.All(b => b.Min.X >= 0 && b.Min.Y >= 0 && b.Min.Z >= 0 &&
                b.Max.X <= 1 && b.Max.Y <= 1 && b.Max.Z <= 1), "collision within cell");
            var drops = new List<BlockDropValue>();
            bool debris;
            item.GetDropValues(null, Terrain.MakeBlockValue(826, 0, role * 4 + turn), 0, 0, drops, out debris);
            Check(role == 2 ? drops.Count == 0 && !debris :
                drops.Single().Value == Terrain.MakeBlockValue(826) && drops[0].Count == 1, "drop normalization");
        }
        var old = (Block[])BlocksManager.Blocks.Clone();
        try
        {
            var air = new AirBlock();
            for (int i = 0; i < old.Length; i++) BlocksManager.Blocks[i] = air;
            foreach (Block b in new Block[] { new PlanksBlock(), new IronIngotBlock(), new CopperIngotBlock() })
            {
                b.BlockIndex = (int)b.GetType().GetField("Index").GetRawConstantValue();
                BlocksManager.Blocks[b.BlockIndex] = b;
            }
            var table = zip.Entries.First(e => new[] { "Blocks.csv", "BlocksData.csv", "Blocks.txt", "BlocksData.txt" }
                .Contains(e.Name, StringComparer.OrdinalIgnoreCase));
            using (var reader = new StreamReader(table.Open()))
            {
                var rows = new List<string> { reader.ReadLine() };
                string line;
                while ((line = reader.ReadLine()) != null)
                    if (line.StartsWith("PlanksBlock;") || line.StartsWith("IronIngotBlock;") || line.StartsWith("CopperIngotBlock;"))
                        rows.Add(line);
                Check(rows.Count == 4, "native ingredient table");
                BlocksManager.LoadBlocksData(string.Join("\n", rows));
            }
            var recipe = item.GetProceduralCraftingRecipes().Single();
            string[] slots = new[] { 21, 21, 21, 40, 42, 40, 21, 0, 21 }
                .Select(id => id == 0 ? null : BlocksManager.Blocks[id].GetCraftingId(0) + ":0").ToArray();
            Check(recipe.ResultValue == Terrain.MakeBlockValue(826) && recipe.ResultCount == 1 &&
                CraftingRecipesManager.MatchRecipe(recipe.Ingredients, slots), "three by three recipe");
            slots[4] = null;
            Check(!CraftingRecipesManager.MatchRecipe(recipe.Ingredients, slots), "missing copper");
        }
        finally { old.CopyTo(BlocksManager.Blocks, 0); }
        Music(mod);
        var cache = (IDictionary)typeof(ContentManager).GetField("Caches", F).GetValue(null);
        object oldFont = cache["Fonts/Pericles"];
        var oldRole = CommonLib.WorkType;
        try
        {
            cache["Fonts/Pericles"] = new List<object> { Metrics(zip) };
            foreach (Vector2 size in new[] { new Vector2(320,240), new Vector2(360,640), new Vector2(414,896),
                new Vector2(506,280), new Vector2(568,320), new Vector2(800,480),
                new Vector2(1024,768), new Vector2(1560,720) })
            {
                CommonLib.WorkType = WorkType.Local;
                Keyboard(mod, size);
                CommonLib.WorkType = WorkType.Client;
                Keyboard(mod, size);
            }
        }
        finally { CommonLib.WorkType = oldRole; if (oldFont != null) cache["Fonts/Pericles"] = oldFont; else cache.Remove("Fonts/Pericles"); }
        Console.WriteLine("Piano native: creative, recipe, 4 rotations, collision/drop, 8 widget layouts, transport, all keys, chord, slide, release, PCM and local playback passed.");
    }

    static void Music(Assembly mod)
    {
        Type keys = Home(mod, "PianoKeys"), music = Home(mod, "PianoMusic");
        Check(Math.Abs((double)Invoke(keys, "Frequency", 69) - 440) < .001, "concert A");
        short[] pcm = (short[])Invoke(keys, "Render", 60);
        Check(pcm.Length == 72000 && pcm[0] == 0 && pcm.Last() == 0 &&
            pcm.Take(6000).Max() > 10000 && pcm.Skip(66000).Max() < 1300, "attack and decay");
        string dir = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"))).FullName;
        string path = Path.Combine(dir, "本地测试.wav");
        object player = null;
        float savedVolume = SettingsManager.MusicVolume;
        try
        {
            using (var writer = new BinaryWriter(File.Create(path)))
            {
                writer.Write(0x46464952); writer.Write(36 + pcm.Length * 2); writer.Write(0x45564157);
                writer.Write(0x20746d66); writer.Write(16); writer.Write(0x00010001);
                writer.Write(24000); writer.Write(48000); writer.Write(0x00100002);
                writer.Write(0x61746164); writer.Write(2 * pcm.Length);
                foreach (short sample in pcm) writer.Write(sample);
            }
            using (var source = (StreamingSource)Invoke(music, "Open", path))
            {
                Check(source.ChannelsCount == 1 && source.SamplingFrequency == 24000 && source.BytesCount == 144000, "decoded format");
                byte[] sample = new byte[4096];
                Check(source.Read(sample, 0, sample.Length) == sample.Length && BitConverter.ToInt16(sample, 400) == pcm[200], "decoded data");
            }
            music.GetField("desktopPath", F).SetValue(null, path);
            player = Activator.CreateInstance(music, true);
            SettingsManager.MusicVolume = .3f;
            foreach (string state in new[] { "Playing", "Paused", "Playing", "Stopped" })
            {
                Invoke(player, state == "Stopped" ? "Stop" : "Toggle");
                Check(music.GetProperty("State", F).GetValue(player, null).ToString() == state, "transport " + state);
            }
            Check(File.ReadAllBytes(path).Length == 144044, "original preserved");
            using (var file = File.OpenWrite(path)) file.SetLength(60);
            try { Invoke(music, "Open", path); throw new Exception("truncated WAV accepted"); }
            catch (TargetInvocationException e) { Check(e.InnerException is InvalidDataException, "reject truncated WAV"); }
        }
        finally
        {
            SettingsManager.MusicVolume = savedVolume;
            if (player != null) ((IDisposable)player).Dispose();
            music.GetField("desktopPath", F).SetValue(null, null);
            File.Delete(path); Directory.Delete(dir);
        }
    }

    static void Keyboard(Assembly mod, Vector2 size)
    {
        var game = (GameWidget)FormatterServices.GetUninitializedObject(typeof(GameWidget));
        game.GuiWidget = new CanvasWidget();
        Widget.LayoutWidgetsHierarchy(game.GuiWidget, size);
        var player = (ComponentPlayer)FormatterServices.GetUninitializedObject(typeof(ComponentPlayer));
        player.PlayerData = (PlayerData)FormatterServices.GetUninitializedObject(typeof(PlayerData));
        player.PlayerData.GameWidget = game;
        int closed = 0;
        var d = (Dialog)Activator.CreateInstance(Home(mod, "PianoDialog"), F, null,
            new object[] { player, new Point3(), new Action(() => closed++) }, null);
        try
        {
            d.WidgetsHierarchyInput = new WidgetInput(WidgetInputDevice.Touch);
            Widget.LayoutWidgetsHierarchy(d, size);
            var keyboard = (CanvasWidget)Field(d, "keyboard");
            var keys = (RectangleWidget[])Field(d, "keys");
            var header = (LabelWidget)Field(d, "title");
            if (CommonLib.WorkType == WorkType.Local) Check(header.m_lines.Single() == "钢琴", "title fits " + size);
            else
            {
                var share = (ClickableWidget)Field(d, "share");
                Check(header.m_lines.Single() == "附近" && share.ActualSize.X >= 45 && share.ActualSize.Y >= 48 &&
                    d.HitTestGlobal(share.WidgetToScreen(.5f * share.ActualSize)) == share, "nearby toggle " + size);
                Invoke(d, "ToggleSharing"); Invoke(d, "RefreshPlayer"); Widget.LayoutWidgetsHierarchy(d, size);
                Check(header.m_lines.Single() == "自听", "private mode " + size);
                Invoke(d, "ToggleSharing");
            }
            Check(((LabelWidget)Field(d, "range")).m_lines.Single() == "C3", "octave fits " + size);
            foreach (var label in (LabelWidget[])Field(d, "labels"))
                if (label.IsVisible) Check(label.m_lines.Single() == label.Text, "key name fits " + size);
            int count = keyboard.ActualSize.X < 720 ? 13 : 25;
            Check(keys.Count(k => k.IsVisible) == count, "key count " + size);
            foreach (string name in new[] { "lower", "higher", "import", "play", "stop", "close" })
            {
                var button = (ClickableWidget)Field(d, name);
                var caption = (LabelWidget)button.ParentWidget.Children[1];
                Check(caption.m_lines.Single() == caption.Text, "unclipped " + name + " " + size + " [" + caption.m_lines.Single() + "]");
                if (name == "import") Check(caption.Text.Contains("MP3"), "MP3 import discoverable");
                Check(button.ActualSize.X >= 45 && button.ActualSize.Y >= 48 &&
                    d.HitTestGlobal(button.WidgetToScreen(.5f * button.ActualSize)) == button, name + " touch " + size);
            }
            var progress = (RectangleWidget)Field(d, "progress");
            var track = (RectangleWidget)Field(d, "track");
            var timer = (LabelWidget)Field(d, "time");
            Check(!track.IsVisible && !progress.IsVisible, "empty transport hidden");
            Invoke(d, "SetProgress", 35200, 70400);
            Widget.LayoutWidgetsHierarchy(d, size);
            Check(timer.m_lines.Single() == "0:35 / 1:10" && progress.IsVisible &&
                Math.Abs(progress.ActualSize.X * 2 - track.ActualSize.X) < .01f, "music progress and time " + size);
            Invoke(d, "SetProgress", 75000, 70400);
            Check(progress.Size.X == track.Size.X, "clamp time to end of track");
            Invoke(d, "SetProgress", 0, 0);
            Check(!progress.IsVisible && !track.IsVisible && timer.Text == "", "reset progress");
            for (int n = 0; n < count; n++)
            {
                Vector2 p = keys[n].WidgetToScreen(new Vector2(.5f, .80f) * keys[n].ActualSize);
                Check(d.HitTestGlobal(p) == keyboard && p.X > 0 && p.Y > 0 && p.X < size.X && p.Y < size.Y, "key target");
                Array.Clear((bool[])Field(d, "held"), 0, 128);
                Invoke(d, "Press", p);
                Check(((bool[])Field(d, "held"))[48 + n], "key pitch " + n);
                object gesture = d.GetType().GetProperty("Gesture", F).GetValue(d, null);
                int key = 1 + n * 24 / (count - 1);
                Check((byte)Field(gesture, "Left") == (key <= 12 ? key : 0) &&
                    (byte)Field(gesture, "Right") == (key > 12 ? key : 0), "touch maps to hand " + n);
            }
            Array.Clear((bool[])Field(d, "held"), 0, 128);
            foreach (int n in new[] { 0, 4, 7 }) Touch.m_touchLocations.Add(new TouchLocation {
                Id = n, State = TouchLocationState.Pressed, Position = keys[n].WidgetToScreen(new Vector2(.5f,.8f) * keys[n].ActualSize) });
            Invoke(d, "PlayKeys");
            object voices = Field(d, "voices");
            Array slots = (Array)Field(voices, "voices");
            Check(slots.Cast<object>().Count(v => v != null) == 3, "three note chord");
            Invoke(d, "PlayKeys");
            Check(slots.Cast<object>().Count(v => v != null) == 3, "held keys do not retrigger");
            Touch.m_touchLocations.Clear();
            Touch.m_touchLocations.Add(new TouchLocation { Id = 0, State = TouchLocationState.Moved,
                Position = keys[1].WidgetToScreen(.5f * keys[1].ActualSize) });
            Invoke(d, "PlayKeys");
            Check(((bool[])Field(d, "held"))[49] && slots.Cast<object>().Count(v => v != null) == 4, "slide to black key");
            Touch.m_touchLocations.Clear();
            Invoke(d, "PlayKeys");
            Invoke(voices, "Update", new bool[128], Time.RealTime + .4);
            Check(slots.Cast<object>().All(v => v == null), "damped voices reclaimed");
            Invoke(d, "Close"); Invoke(d, "Close");
            Check(closed == 1, "idempotent dismissal");
        }
        finally { Touch.m_touchLocations.Clear(); d.Dispose(); }
    }
    // Native font metrics are read from the user's audited game package.
    internal static BitmapFont Metrics(ZipArchive zip)
    {
        using (var reader = new StreamReader(zip.GetEntry("Assets/Fonts/Pericles.lst").Open()))
        {
            int n = int.Parse(reader.ReadLine(), CultureInfo.InvariantCulture); var glyphs = new List<BitmapFont.Glyph>();
            for (int i = 0; i < n; i++)
            {
                string[] p = reader.ReadLine().Split(new[] { ' ', '\t' });
                if (p.Length == 9) p = new[] { " " }.Concat(p.Skip(2)).ToArray();
                Func<int, float> number = x => float.Parse(p[x], CultureInfo.InvariantCulture);
                glyphs.Add(new BitmapFont.Glyph(p[0][0], new Vector2(number(1), number(2)), new Vector2(number(3), number(4)), new Vector2(number(5), number(6)), number(7)));
            }
            float height = float.Parse(reader.ReadLine(), CultureInfo.InvariantCulture); string[] spacing = reader.ReadLine().Split(' ', '\t');
            float scale = float.Parse(reader.ReadLine(), CultureInfo.InvariantCulture); char fallback = reader.ReadLine()[0];
            return new BitmapFont(null, glyphs, fallback, height, new Vector2(float.Parse(spacing[0], CultureInfo.InvariantCulture), float.Parse(spacing[1], CultureInfo.InvariantCulture)), scale);
        }
    }
}
