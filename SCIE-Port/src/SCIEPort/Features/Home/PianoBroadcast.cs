using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using SCIEPort.Features.CelestialCodex.Mod;

namespace SCIEPort.Features.Home
{
    // Only the performer opens the selected track. Workers never touch game or network state.
    internal sealed class PianoBroadcast : IDisposable
    {
        private readonly Queue<byte[]> frames = new Queue<byte[]>();
        private readonly bool android;
        private readonly short[] mono = new short[PianoCodec.Samples];
        private int used, phase, sum, count;
        private volatile Exception error;
        private int nextMs;
        internal volatile bool Closed;

        internal PianoBroadcast(string path, int start)
        {
            android = path == null;
            nextMs = start;
            if (android) AndroidBookPicker.StartBroadcast(start);
            else new Thread(() => Decode(path, start)) { IsBackground = true, Name = "Piano PCM" }.Start();
        }

        private void Decode(string path, int start)
        {
            try
            {
                if (path.EndsWith(".mp3", StringComparison.OrdinalIgnoreCase))
                    PianoWindowsDecoder.Read(path, start, this);
                else
                {
                    using (var source = PianoMusic.Open(path))
                    {
                        int rate = source.SamplingFrequency, channels = source.ChannelsCount;
                        if (start > 0) source.Position = (long)start * rate / 1000;
                        var raw = new byte[8192];
                        var pcm = new short[raw.Length / 2];
                        int n;
                        while (!Closed && (n = source.Read(raw, 0, raw.Length)) > 0)
                        {
                            Buffer.BlockCopy(raw, 0, pcm, 0, n);
                            Samples(pcm, 0, n / 2, channels, rate);
                        }
                    }
                }
                if (used > 0 && !Closed)
                {
                    Array.Clear(mono, used, mono.Length - used);
                    Push();
                }
            }
            catch (Exception e) { error = e; }
        }

        internal void Samples(short[] pcm, int begin, int end, int channels, int rate)
        {
            for (int i = begin; i + channels <= end && !Closed; i += channels)
            {
                int sample = channels == 1 ? pcm[i] : (pcm[i] + pcm[i + 1]) / 2;
                sum += sample; count++;
                phase += PianoKeys.Rate;
                while (phase >= rate)
                {
                    mono[used++] = (short)(count > 0 ? sum / count : sample);
                    count = sum = 0;
                    phase -= rate;
                    if (used == mono.Length) Push();
                }
            }
        }

        private void Push()
        {
            used = 0;
            byte[] data = PianoCodec.Encode(mono);
            lock (frames)
            {
                while (frames.Count >= 8 && !Closed) Monitor.Wait(frames);
                if (!Closed) frames.Enqueue(data);
            }
        }

        private byte[] Take()
        {
            if (android)
            {
                string part = AndroidBookPicker.BroadcastFrame();
                if (string.IsNullOrEmpty(part)) return null;
                if (part == "!") throw new InvalidDataException();
                byte[] pcm = Convert.FromBase64String(part);
                if (pcm.Length != mono.Length * 2) throw new InvalidDataException();
                Buffer.BlockCopy(pcm, 0, mono, 0, pcm.Length);
                return PianoCodec.Encode(mono);
            }
            if (error != null) throw new InvalidDataException("Piano decoder", error);
            lock (frames)
            {
                if (frames.Count == 0) return null;
                Monitor.Pulse(frames);
                return frames.Dequeue();
            }
        }

        // 100 ms clock granularity. Leave a little headroom for relay and listener prebuffer.
        internal byte[] Next(int position)
        {
            for (int n = 0; n < 4 && (long)nextMs <= (long)position + 160; n++)
            {
                byte[] data = Take();
                if (data == null) return null;
                nextMs += PianoCodec.Milliseconds;
                // Preserve the attack while the system decoder warms up. Longer stalls
                // must not replay a backlog older than the listener's ring buffer.
                if (nextMs > position - 480) return data;
            }
            return null;
        }

        public void Dispose()
        {
            if (Closed) return;
            Closed = true;
            if (android)
            {
                try { AndroidBookPicker.StopBroadcast(); }
                catch (Exception e) { Engine.Log.Warning("[SCIEPort:Piano] " + e.GetType().Name); }
            }
            else lock (frames) Monitor.PulseAll(frames);
        }
    }
}
