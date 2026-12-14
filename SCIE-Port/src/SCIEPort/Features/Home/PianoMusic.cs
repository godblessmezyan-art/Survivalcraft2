using System;
using System.IO;
using Engine.Audio;
using Engine.Media;
using Game;
using SCIEPort.Features.CelestialCodex.Mod;

namespace SCIEPort.Features.Home
{
    // The local player owns transport and selection. Sharing follows its playhead.
    internal sealed class PianoMusic : IDisposable
    {
        internal enum Phase { Stopped, Preparing, Playing, Paused, Failed }

        private readonly bool android = AndroidBookPicker.Available;
        private readonly Action<string> chosen;
        private bool ready;
        private static string desktopPath, desktopTitle;
        private static int desktopDuration;
        private string selectedPath;
        private int lastPoll;
        private PianoMp3 mp3;
        private StreamingSound stream;
        internal int PositionMs { get; private set; }
        internal int DurationMs { get; private set; }
        internal bool Choosing { get; private set; }
        internal string Title { get; private set; }
        internal string Message { get; private set; }
        internal Phase State { get; private set; }
        internal bool Finished { get; private set; }
        internal PianoBroadcast StartBroadcast() => new PianoBroadcast(android ? null : selectedPath, PositionMs);

        internal PianoMusic()
        {
            chosen = Receive;
            try
            {
                if (android)
                {
                    Title = AndroidBookPicker.PianoTitle();
                    ready = true;
                    if (Title != null) DurationMs = AndroidDuration();
                }
                else if (File.Exists(desktopPath))
                {
                    selectedPath = desktopPath;
                    Title = desktopTitle ?? Path.GetFileName(selectedPath);
                    DurationMs = desktopDuration;
                }
            }
            catch (Exception) { Message = "音乐暂不可用"; }
        }

        internal void Import()
        {
            if (Choosing) return;
            Stop();
            Message = null;
            if (android)
            {
                BookFilePicker.LastError = null;
                Choosing = AndroidBookPicker.TryChooseMusic(chosen);
                if (!Choosing) Message = BookFilePicker.LastError ?? "无法选择音乐";
                return;
            }

            // Net_x25.01.17 on Windows has an STA entry point and uses WinForms dialogs.
            // Keep the desktop dependency out of the Android assembly references.
            Type type = Type.GetType("System.Windows.Forms.OpenFileDialog, System.Windows.Forms, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089", true);
            using (var dialog = (IDisposable)Activator.CreateInstance(type))
            {
                type.GetProperty("Filter").SetValue(dialog, "音乐 (*.mp3, *.wav, *.ogg)|*.mp3;*.wav;*.ogg");
                type.GetProperty("RestoreDirectory").SetValue(dialog, true);
                if (type.GetMethod("ShowDialog", Type.EmptyTypes).Invoke(dialog, null).ToString() != "OK") return;
                SelectDesktop((string)type.GetProperty("FileName").GetValue(dialog));
            }
        }

        private void SelectDesktop(string path)
        {
            string title = Path.GetFileName(path);
            int duration;
            if (path.EndsWith(".mp3", StringComparison.OrdinalIgnoreCase))
            {
                using (var audio = new PianoMp3(path))
                {
                    title = audio.Title;
                    duration = audio.DurationMs;
                }
            }
            else
            {
                using (StreamingSource source = Open(path))
                {
                    byte[] probe = new byte[1024];
                    if (source.Read(probe, 0, probe.Length) <= 0) throw new InvalidDataException();
                    duration = SourceDuration(path, source);
                }
            }
            desktopPath = selectedPath = path;
            desktopTitle = Title = title;
            desktopDuration = DurationMs = duration;
        }

        private static int SourceDuration(string path, StreamingSource source)
        {
            // x25 Vorbis reports TotalSamples * 2, WAV reports interleaved PCM bytes.
            int channels = path.EndsWith(".wav", StringComparison.OrdinalIgnoreCase) ? source.ChannelsCount : 1;
            return (int)Math.Min(int.MaxValue, source.BytesCount / 2 / channels * 1000 / source.SamplingFrequency);
        }

        private void Receive(string title)
        {
            Choosing = false;
            if (string.IsNullOrEmpty(title)) Message = BookFilePicker.LastError;
            else { Title = title; DurationMs = AndroidDuration(); Message = null; ready = true; }
        }

        // Metadata can be missing for a track imported by an earlier picker.
        private static int AndroidDuration()
        {
            try { return Math.Max(0, AndroidBookPicker.PianoDuration()); }
            catch (Exception) { return 0; }
        }

        internal static StreamingSource Open(string path)
        {
            bool wav = string.Equals(Path.GetExtension(path), ".wav", StringComparison.OrdinalIgnoreCase);
            if (!wav && !string.Equals(Path.GetExtension(path), ".ogg", StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException();
            var file = File.OpenRead(path);
            StreamingSource source = null;
            try
            {
                if (file.Length < 44 || file.Length > (wav ? 96 : 24) * 1024 * 1024) throw new InvalidDataException();
                if (wav)
                {
                    // The host WAV reader trusts signed chunk lengths. Check the RIFF structure before opening.
                    CheckWav(file);
                    source = Wav.Stream(file);
                }
                else
                {
                    source = Ogg.Stream(file);
                    file.Dispose(); // The fixed host takes its own compressed copy.
                }
                if (source.ChannelsCount < 1 || source.ChannelsCount > 2 || source.SamplingFrequency < 8000 ||
                    source.SamplingFrequency > 48000 || source.BytesCount <= 0) throw new InvalidDataException();
                return source;
            }
            catch
            {
                source?.Dispose();
                file.Dispose();
                throw;
            }
        }

        private static void CheckWav(Stream file)
        {
            var reader = new BinaryReader(file);
            if (!Wav.IsWavStream(file)) throw new InvalidDataException();
            file.Position = 12;
            bool format = false;
            for (int n = 0; n < 128 && file.Length - file.Position >= 8; n++)
            {
                int id = reader.ReadInt32(), size = reader.ReadInt32();
                if (size < 0 || size > file.Length - file.Position || (size & 1) != 0) throw new InvalidDataException();
                if (id == 0x20746d66)
                {
                    if (size != 16 || format) throw new InvalidDataException();
                    format = true;
                }
                if (id == 0x61746164)
                {
                    if (!format || size == 0) throw new InvalidDataException();
                    file.Position = 0;
                    return;
                }
                file.Position += size;
            }
            throw new InvalidDataException();
        }

        internal void Toggle()
        {
            if (Choosing) return;
            if (Title == null) { Import(); return; }
            if (State == Phase.Playing || State == Phase.Preparing) { Pause(); return; }
            Finished = false;
            Message = null;
            if (SettingsManager.MusicVolume <= 0) { Message = "音乐已静音"; return; }
            if (android)
            {
                AndroidBookPicker.PlayPiano(SettingsManager.MusicVolume);
                State = Phase.Preparing;
            }
            else if (selectedPath.EndsWith(".mp3", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    if (mp3 == null) mp3 = new PianoMp3(selectedPath);
                    mp3.Play(SettingsManager.MusicVolume, State == Phase.Paused);
                    Title = mp3.Title;
                    DurationMs = mp3.DurationMs;
                    State = Phase.Playing;
                }
                catch { Stop(); throw; }
            }
            else
            {
                if (stream == null)
                {
                    StreamingSource source = Open(selectedPath);
                    try
                    {
                        DurationMs = SourceDuration(selectedPath, source);
                        stream = new StreamingSound(source, SettingsManager.MusicVolume);
                    }
                    catch { source.Dispose(); throw; }
                }
                stream.Play();
                State = Phase.Playing;
            }
            lastPoll = Environment.TickCount;
        }

        internal void Poll()
        {
            if (State != Phase.Playing && State != Phase.Preparing) return;
            int now = Environment.TickCount;
            if (unchecked((uint)(now - lastPoll)) < 100) return;
            lastPoll = now;
            if (android)
            {
                State = (Phase)AndroidBookPicker.PianoState();
                Finished = State == Phase.Stopped;
                if (State == Phase.Failed) Message = "音乐播放失败";
                if (State == Phase.Playing)
                {
                    if (DurationMs <= 0) DurationMs = AndroidDuration();
                    PositionMs = AndroidBookPicker.PianoPosition();
                }
                else if (State != Phase.Paused) PositionMs = 0;
            }
            else if (mp3 != null)
            {
                try
                {
                    if (mp3.Ended) { Stop(); Finished = true; }
                    else PositionMs = mp3.PositionMs;
                }
                catch { Stop(); throw; }
            }
            else if (stream?.State == SoundState.Stopped) { Stop(); Finished = true; }
            else if (stream != null)
            {
                StreamingSource source = stream.StreamingSource;
                PositionMs = (int)Math.Min(DurationMs, source.Position * 1000 / source.SamplingFrequency);
            }
        }

        internal void Pause()
        {
            if (State != Phase.Playing && State != Phase.Preparing) return;
            if (android)
            {
                AndroidBookPicker.PausePiano();
                State = (Phase)AndroidBookPicker.PianoState();
            }
            else if (mp3 != null)
            {
                try
                {
                    if (mp3.Ended) { Stop(); return; }
                    mp3.Pause();
                    PositionMs = mp3.PositionMs;
                    State = Phase.Paused;
                }
                catch { Stop(); throw; }
            }
            else { stream?.Pause(); State = Phase.Paused; }
        }
        internal void Stop()
        {
            Finished = false;
            State = Phase.Stopped;
            PositionMs = 0;
            Message = null;
            if (android && ready) AndroidBookPicker.StopPiano();
            mp3?.Dispose();
            mp3 = null;
            stream?.Dispose();
            stream = null;
        }
        public void Dispose()
        {
            if (Choosing) AndroidBookPicker.Cancel(chosen);
            Choosing = false;
            Stop();
        }
    }
}
