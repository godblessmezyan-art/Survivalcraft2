using System;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading;
using Game;

public static class PianoMp3Probe
{
    const BindingFlags F = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static;
    static void Check(bool ok, string reason) { if (!ok) throw new Exception("Piano MP3: " + reason); }

    static string Inspect(Type type, string path)
    {
        using (var file = File.OpenRead(path))
            return (string)type.GetMethod("Inspect", F).Invoke(null, new object[] { file });
    }

    static void Reject(Type type, string path)
    {
        try { Inspect(type, path); throw new Exception("Accepted invalid MP3"); }
        catch (TargetInvocationException e) { Check(e.InnerException is InvalidDataException, "bad input"); }
    }

    public static void Run(Assembly mod)
    {
        Type type = mod.GetType("SCIEPort.Features.Home.PianoMp3", true);
        string dir = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"))).FullName;
        string path = Path.Combine(dir, "静音 测试.MP3");
        try
        {
            // 48 MPEG-1 Layer III frames, 128 kbps, 44.1 kHz, all spectral coefficients zero.
            byte[] frame = new byte[417];
            frame[0] = 255; frame[1] = 251; frame[2] = 144; frame[3] = 100;
            File.WriteAllBytes(path, frame);
            Check(Inspect(type, path) == Path.GetFileName(path), "untagged name");
            using (var file = File.OpenWrite(path)) file.SetLength(96L * 1024 * 1024 + 1);
            Reject(type, path);
            File.WriteAllBytes(path, new byte[417]);
            Reject(type, path);
            byte[] header = { 73, 68, 51, 3, 0, 0, 0, 0, 0, 17, 84, 73, 84, 50, 0, 0, 0, 7, 0, 0, 1, 255, 254 };
            File.WriteAllBytes(path, header);
            Reject(type, path);
            using (var writer = new BinaryWriter(File.Create(path)))
            {
                writer.Write(header);
                writer.Write(Encoding.Unicode.GetBytes("钢琴"));
                for (int i = 0; i < 48; i++) writer.Write(frame);
            }
            Check(Inspect(type, path) == "钢琴", "ID3v2.3 UTF-16 title");
            Console.WriteLine("Piano MP3 headers, Unicode title and invalid file limits passed.");
            string song = Environment.GetEnvironmentVariable("SCIE_PIANO_MP3");
            if (!string.IsNullOrEmpty(song)) Transport(mod.GetType("SCIEPort.Features.Home.PianoMusic", true), song, path);
        }
        finally { File.Delete(path); Directory.Delete(dir); }
    }

    // Opt in on a Windows machine with an audio device. The external recording stays on disk.
    static void Transport(Type type, string song, string silence)
    {
        float volume = SettingsManager.MusicVolume;
        string[] fields = { "desktopPath", "desktopTitle", "desktopDuration" };
        object[] saved = Array.ConvertAll(fields, key => type.GetField(key, F).GetValue(null));
        using (var player = (IDisposable)Activator.CreateInstance(type, true))
        try
        {
            Action<string> invoke = name => type.GetMethod(name, F).Invoke(player, null);
            Action<string> select = path => type.GetMethod("SelectDesktop", F).Invoke(player, new object[] { path });
            Func<string, object> get = key => type.GetProperty(key, F).GetValue(player, null);
            Func<string> state = () => get("State").ToString();
            SettingsManager.MusicVolume = .0001f; // Rounds to MCI level zero.
            select(song);
            int duration = (int)get("DurationMs");
            Check(duration > 1000, "use an MP3 longer than one second");
            string title = (string)get("Title");
            try { select(silence + ".invalid"); throw new Exception("Accepted unsupported format"); }
            catch (TargetInvocationException e) { Check(e.InnerException is InvalidDataException, "unsupported format"); }
            Check((string)get("Title") == title && (int)get("DurationMs") == duration, "failed import preserves selection");
            invoke("Toggle");
            Thread.Sleep(300);
            invoke("Poll");
            Check(state() == "Playing" && (int)get("PositionMs") > 0, "progress");
            invoke("Toggle");
            int paused = (int)get("PositionMs");
            Thread.Sleep(150);
            invoke("Poll");
            Check(state() == "Paused" && (int)get("PositionMs") == paused, "pause");
            invoke("Toggle");
            Thread.Sleep(250);
            invoke("Poll");
            Check(state() == "Playing" && (int)get("PositionMs") > paused, "resume");
            invoke("Stop");
            Check(state() == "Stopped" && (int)get("PositionMs") == 0, "stop");
            select(silence);
            invoke("Toggle");
            for (int n = 0; n < 25 && state() == "Playing"; n++) { Thread.Sleep(150); invoke("Poll"); }
            Check(state() == "Stopped" && (int)get("PositionMs") == 0, "natural end");
            Console.WriteLine("Piano Windows MP3 import, playback, pause, resume, stop and EOF passed. Input {0} ms.", duration);
        }
        finally
        {
            SettingsManager.MusicVolume = volume;
            for (int i = 0; i < fields.Length; i++) type.GetField(fields[i], F).SetValue(null, saved[i]);
        }
    }
}
