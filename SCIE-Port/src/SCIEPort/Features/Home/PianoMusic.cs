using System;
using System.IO;
using Engine.Audio;
using Engine.Media;
using Game;
using SCIEPort.Features.CelestialCodex.Mod;

namespace SCIEPort.Features.Home
{
    // Import and playback are local to the client. No paths, bytes or player controls on the wire.
    internal sealed class PianoMusic : IDisposable
    {
        internal enum Phase { Stopped, Preparing, Playing, Paused, Failed }

        private readonly bool android = AndroidBookPicker.Available;
        private readonly Action<string> chosen;
        private bool ready;
        private static string desktopPath;
        private StreamingSound stream;
        internal bool Choosing { get; private set; }
        internal string Title { get; private set; }
        internal string Message { get; private set; }
        internal Phase State { get; private set; }

        internal PianoMusic()
        {
            chosen = Receive;
            try
            {
                if (android) { Title = AndroidBookPicker.PianoTitle(); ready = true; }
                else if (File.Exists(desktopPath)) Title = Path.GetFileName(desktopPath);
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
                type.GetProperty("Filter").SetValue(dialog, "音乐 (*.wav, *.ogg)|*.wav;*.ogg");
                if (type.GetMethod("ShowDialog", Type.EmptyTypes).Invoke(dialog, null).ToString() != "OK") return;
                string path = (string)type.GetProperty("FileName").GetValue(dialog);
                using (StreamingSource source = Open(path))
                {
                    byte[] probe = new byte[1024];
                    if (source.Read(probe, 0, probe.Length) <= 0) throw new InvalidDataException();
                }
                desktopPath = path;
                Title = Path.GetFileName(path);
            }
        }

        private void Receive(string title)
        {
            Choosing = false;
            if (string.IsNullOrEmpty(title)) Message = BookFilePicker.LastError;
            else { Title = title; Message = null; ready = true; }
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
            Message = null;
            if (SettingsManager.MusicVolume <= 0) { Message = "音乐已静音"; return; }
            if (android)
            {
                AndroidBookPicker.PlayPiano(SettingsManager.MusicVolume);
                State = Phase.Preparing;
            }
            else
            {
                if (stream == null)
                {
                    StreamingSource source = Open(desktopPath);
                    try { stream = new StreamingSound(source, SettingsManager.MusicVolume); }
                    catch { source.Dispose(); throw; }
                }
                stream.Play();
                State = Phase.Playing;
            }
        }

        internal void Poll()
        {
            if (State != Phase.Playing && State != Phase.Preparing) return;
            if (android)
            {
                State = (Phase)AndroidBookPicker.PianoState();
                if (State == Phase.Failed) Message = "音乐播放失败";
            }
            else if (stream?.State == SoundState.Stopped) Stop();
        }

        internal void Pause()
        {
            if (State != Phase.Playing && State != Phase.Preparing) return;
            if (android)
            {
                AndroidBookPicker.PausePiano();
                State = (Phase)AndroidBookPicker.PianoState();
            }
            else { stream?.Pause(); State = Phase.Paused; }
        }
        internal void Stop()
        {
            State = Phase.Stopped;
            Message = null;
            if (android && ready) AndroidBookPicker.StopPiano();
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
