using System;
using Engine.Media;

namespace SCIEPort.Features.Home
{
    // Independently decodable IMA ADPCM blocks. A listener can walk in at any point.
    internal static class PianoCodec
    {
        internal const int Milliseconds = 80, Samples = PianoKeys.Rate * Milliseconds / 1000;
        internal const int Size = 3 + Samples / 2;
        private static readonly int[] Steps =
        {
            7,8,9,10,11,12,13,14,16,17,19,21,23,25,28,31,34,37,41,45,50,55,60,66,73,80,88,97,107,118,
            130,143,157,173,190,209,230,253,279,307,337,371,408,449,494,544,598,658,724,796,876,963,
            1060,1166,1282,1411,1552,1707,1878,2066,2272,2499,2749,3024,3327,3660,4026,4428,4871,
            5358,5894,6484,7132,7845,8630,9493,10442,11487,12635,13899,15289,16818,18500,20350,
            22385,24623,27086,29794,32767
        };
        private static readonly int[] Adjust = { -1,-1,-1,-1,2,4,6,8 };

        private static void Apply(int code, ref int value, ref int index)
        {
            int step = Steps[index], diff = step >> 3;
            if ((code & 4) != 0) diff += step;
            if ((code & 2) != 0) diff += step >> 1;
            if ((code & 1) != 0) diff += step >> 2;
            value = Math.Max(-32768, Math.Min(32767, value + ((code & 8) == 0 ? diff : -diff)));
            index = Math.Max(0, Math.Min(88, index + Adjust[code & 7]));
        }

        internal static byte[] Encode(short[] pcm)
        {
            byte[] data = new byte[Size];
            int value = pcm[0], index = 0;
            while (index < 88 && Steps[index] < Math.Abs(pcm[1] - value)) index++;
            data[0] = (byte)value; data[1] = (byte)(value >> 8); data[2] = (byte)index;
            for (int i = 0; i < Samples; i++)
            {
                int delta = pcm[i] - value;
                int code = (delta < 0 ? 8 : 0) | Math.Min(7, Math.Abs(delta) * 4 / Steps[index]);
                Apply(code, ref value, ref index);
                data[3 + i / 2] |= (byte)(code << ((i & 1) * 4));
            }
            return data;
        }

        internal static void Decode(byte[] data, byte[] buffer, int offset)
        {
            int value = (short)(data[0] | data[1] << 8), index = data[2];
            for (int i = 0; i < Samples; i++)
            {
                int code = (data[3 + i / 2] >> ((i & 1) * 4)) & 15;
                Apply(code, ref value, ref index);
                buffer[offset++] = (byte)value; buffer[offset++] = (byte)(value >> 8);
            }
        }
    }

    // The mixer reads on its own thread. Never wait for the network or signal EOF on a jitter gap.
    internal sealed class PianoStream : StreamingSource
    {
        private const int Block = PianoCodec.Samples * 2;
        private readonly byte[] ring = new byte[Block * 6];
        private int write, queued;
        public override int ChannelsCount => 1;
        public override int SamplingFrequency => PianoKeys.Rate;
        public override long BytesCount => long.MaxValue;
        public override StreamingSource Duplicate() => throw new NotSupportedException();
        internal bool Ready { get { lock (ring) return queued >= Block * 3; } }

        internal void Append(byte[] data)
        {
            lock (ring)
            {
                PianoCodec.Decode(data, ring, write);
                write = (write + Block) % ring.Length;
                queued = Math.Min(ring.Length, queued + Block);
            }
        }

        public override int Read(byte[] buffer, int offset, int count)
        {
            lock (ring)
            {
                int head = (write - queued + ring.Length) % ring.Length;
                int n = Math.Min(queued, count), first = Math.Min(n, ring.Length - head);
                Buffer.BlockCopy(ring, head, buffer, offset, first);
                if (first < n) Buffer.BlockCopy(ring, 0, buffer, offset + first, n - first);
                queued -= n;
                if (n < count) Array.Clear(buffer, offset + n, count - n);
                return count;
            }
        }
    }
}
