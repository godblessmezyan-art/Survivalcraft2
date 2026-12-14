using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace SCIEPort.Features.Home
{
    // Only constructed on Windows. MCI streams through the system MPEG audio decoder.
    internal sealed class PianoMp3 : IDisposable
    {
        [DllImport("winmm.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
        private static extern int mciSendStringW(string command, StringBuilder result, int size, IntPtr window);

        private readonly string alias = "sciepiano" + Guid.NewGuid().ToString("N");
        private readonly StringBuilder response = new StringBuilder(64);
        private bool opened;
        internal string Title { get; }
        internal int DurationMs { get; }
        internal int PositionMs => Number("position");
        internal bool Ended => Command("status " + alias + " mode") == "stopped";

        internal PianoMp3(string path)
        {
            if (Environment.OSVersion.Platform != PlatformID.Win32NT) throw new PlatformNotSupportedException();
            // Hold the read handle through open. Pass only a checked, quoted file name to MCI.
            using (var file = File.OpenRead(path))
            {
                Title = Inspect(file);
                try
                {
                    Command("open \"" + file.Name + "\" type mpegvideo alias " + alias);
                    opened = true;
                    Command("set " + alias + " time format milliseconds");
                    DurationMs = Number("length");
                    if (DurationMs == 0) throw new InvalidDataException();
                }
                catch { Dispose(); throw; }
            }
        }

        internal void Play(float volume, bool resume)
        {
            int level = Math.Max(0, Math.Min(1000, (int)Math.Round(volume * 1000)));
            Command("setaudio " + alias + " volume to " + level.ToString(CultureInfo.InvariantCulture));
            Command((resume ? "resume " : "play ") + alias);
        }

        internal void Pause() => Command("pause " + alias);

        public void Dispose()
        {
            if (!opened) return;
            opened = false;
            mciSendStringW("close " + alias, null, 0, IntPtr.Zero);
        }

        private int Number(string field)
        {
            if (!Compatibility.LegacyParsing.TryInt32(Command("status " + alias + " " + field), NumberStyles.None,
                CultureInfo.InvariantCulture, out int result)) throw new InvalidDataException();
            return result;
        }

        private string Command(string command)
        {
            response.Clear();
            if (mciSendStringW(command, response, response.Capacity, IntPtr.Zero) != 0)
                throw new InvalidDataException("MP3 播放失败");
            return response.ToString();
        }

        // Avoid opening video/playlist content renamed .mp3. Skip ID3v2 without buffering cover art.
        internal static string Inspect(FileStream file)
        {
            if (file.Name.IndexOf('"') >= 0 || !file.Name.EndsWith(".mp3", StringComparison.OrdinalIgnoreCase) ||
                file.Length < 16 || file.Length > 96L * 1024 * 1024) throw new InvalidDataException();
            var reader = new BinaryReader(file);
            byte[] head = reader.ReadBytes(10);
            string title = null;
            long start = 0;
            if (head[0] == 'I' && head[1] == 'D' && head[2] == '3')
            {
                int size = TagSize(head, 6, true);
                if (size < 0 || size > file.Length - 14) throw new InvalidDataException();
                start = 10 + size;
                if ((head[3] == 3 || head[3] == 4) && (head[5] & 0xC0) == 0)
                    title = ReadTitle(reader, start, head[3] == 4);
                if (head[3] == 4 && (head[5] & 16) != 0) start += 10;
            }
            file.Position = start;
            byte[] frame = reader.ReadBytes(4);
            // MPEG 1 / 2 / 2.5, Layer III. Reject reserved version, bitrate and sample rate.
            if (frame.Length < 4 || frame[0] != 255 || (frame[1] & 0xE6) != 0xE2 ||
                (frame[1] & 24) == 8 || (frame[2] & 0xF0) == 0xF0 || (frame[2] & 12) == 12)
                throw new InvalidDataException();
            return title ?? Path.GetFileName(file.Name);
        }

        private static int TagSize(byte[] header, int offset, bool synchsafe)
        {
            int size = 0;
            for (int i = offset; i < offset + 4; i++)
            {
                if (synchsafe && header[i] > 127) return -1;
                size = (size << (synchsafe ? 7 : 8)) | header[i];
            }
            return size;
        }

        // Read only ordinary TIT2 frames. Unsupported flags or encodings fall back to the file name.
        private static string ReadTitle(BinaryReader reader, long end, bool version4)
        {
            Stream file = reader.BaseStream;
            for (int i = 0; i < 128 && end - file.Position >= 10; i++)
            {
                byte[] frame = reader.ReadBytes(10);
                bool title = frame[0] == 'T' && frame[1] == 'I' && frame[2] == 'T' && frame[3] == '2' && frame[9] == 0;
                int size = TagSize(frame, 4, version4);
                if (size <= 0 || size > end - file.Position) return null;
                if (title && size > 1 && size <= 512)
                {
                    int encoding = reader.ReadByte();
                    byte[] data = reader.ReadBytes(size - 1);
                    if (encoding > 3) return null;
                    Encoding codec = encoding == 0 ? Encoding.GetEncoding(28591) :
                        encoding == 3 ? Encoding.UTF8 : encoding == 2 || data[0] == 0xFE ?
                        Encoding.BigEndianUnicode : Encoding.Unicode;
                    string text = codec.GetString(data).Trim('\uFEFF', '\0', ' ');
                    if (text.Length == 0 || text.Length > 128) return null;
                    foreach (char c in text) if (char.IsControl(c) || c == '\uFFFD') return null;
                    return text;
                }
                file.Position += size;
            }
            return null;
        }
    }
}
