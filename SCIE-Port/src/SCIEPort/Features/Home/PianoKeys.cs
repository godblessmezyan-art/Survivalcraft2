using System;
using Engine;
using Engine.Audio;
using Game;

namespace SCIEPort.Features.Home
{
    // The same coordinates drive both the keyboard and its hit test.
    internal static class PianoKeys
    {
        private static readonly int[] Notes = { 0, 2, 4, 5, 7, 9, 11 };
        internal const float BlackWidth = .65f, BlackHeight = .61f;
        internal static int White(int i) => 12 * (i / 7) + Notes[i % 7];
        internal static bool HasBlackAfter(int i) => White(i + 1) - White(i) == 2;
        internal static int Count(float width) => width < 720 ? 8 : 15;

        internal static int Hit(float x, float y, float width, float height)
        {
            if (!(x >= 0 && x < width && y >= 0 && y < height)) return -1;
            int count = Count(width);
            float u = x * count / width;
            int edge = (int)(u + .5f);
            if (y < BlackHeight * height && edge > 0 && edge < count &&
                Math.Abs(u - edge) <= BlackWidth * .5f && HasBlackAfter(edge - 1))
                return White(edge - 1) + 1;
            return White(Math.Min((int)u, count - 1));
        }

        internal const int Rate = 24000;
        internal static double Frequency(int note) => 440 * Math.Pow(2, (note - 69) / 12.0);

        // Damped partials with a soft hammer transient and a slightly detuned second string.
        // Oscillator recurrence keeps trigonometry out of the per-sample loop.
        internal static short[] Render(int note)
        {
            double frequency = Frequency(note);
            var samples = new short[Rate * 3];
            var mix = new double[samples.Length];
            double[] partials = { 1, 1.0021, 2.0008, 3.003, 4.008, 5.016, 7.04, 10.11 };
            double[] weights = { .42, .19, .20, .095, .055, .044, .026, .021 };
            for (int k = 0; k < partials.Length; k++)
            {
                double f = frequency * partials[k];
                if (f >= Rate * .48) continue;
                double a = 2 * Math.PI * f / Rate;
                double decay = Math.Exp(-(.98 + .11 * partials[k] * partials[k] + frequency / 1100) / Rate);
                double step = 2 * decay * Math.Cos(a), feedback = decay * decay;
                double prev = 0, cur = weights[k] * Math.Sin(a);
                for (int i = 0; i < mix.Length; i++)
                {
                    mix[i] += cur;
                    double next = step * cur - feedback * prev;
                    prev = cur;
                    cur = next;
                }
            }
            for (int i = 0; i < samples.Length; i++)
            {
                double fade = Math.Min(1, Math.Min(i / 96.0, (samples.Length - 1 - i) / 2400.0));
                samples[i] = (short)(mix[i] * 28200 * fade);
            }
            return samples;
        }
    }

    internal sealed class PianoVoices : IDisposable
    {
        private sealed class Voice
        {
            internal Sound Sound;
            internal int Note;
            internal double Start, Released;
        }

        private readonly Voice[] voices = new Voice[8];
        private readonly SoundBuffer[] strings = new SoundBuffer[11];
        private int next;
        internal float Gain = 1;
        internal void Strike(int note, double now)
        {
            int slot = next;
            for (int i = 0; i < voices.Length; i++)
            {
                int index = (next + i) % voices.Length;
                if (voices[index] == null) { slot = index; break; }
                if (voices[index].Released > 0 && voices[slot].Released == 0) slot = index;
            }
            next = (slot + 1) % voices.Length;
            voices[slot]?.Sound.Dispose();
            voices[slot] = null;
            int bank = (note - 36 + 3) / 6;
            int root = 36 + bank * 6;
            if (strings[bank] == null)
            {
                short[] pcm = PianoKeys.Render(root);
                strings[bank] = new SoundBuffer(pcm, 0, pcm.Length, 1, PianoKeys.Rate);
            }
            float ratio = (float)(PianoKeys.Frequency(note) / PianoKeys.Frequency(root));
            var sound = new Sound(strings[bank], SettingsManager.SoundsVolume * Gain * .50f, ratio);
            voices[slot] = new Voice { Sound = sound, Note = note, Start = now };
            sound.Play();
        }

        internal void Update(bool[] pressed, double now)
        {
            for (int i = 0; i < voices.Length; i++)
            {
                Voice v = voices[i];
                if (v == null) continue;
                if (!pressed[v.Note] && v.Released == 0) v.Released = now;
                double gain = v.Released > 0 ? Math.Max(0, 1 - (now - v.Released) / .24) : 1;
                if (gain == 0 || now - v.Start > 3.7 || v.Sound.State == SoundState.Stopped)
                {
                    v.Sound.Dispose();
                    voices[i] = null;
                }
                else v.Sound.Volume = (float)(.50 * SettingsManager.SoundsVolume * Gain * gain * gain);
            }
        }
        public void Dispose()
        {
            for (int i = 0; i < voices.Length; i++) { voices[i]?.Sound.Dispose(); voices[i] = null; }
            for (int i = 0; i < strings.Length; i++) { strings[i]?.Dispose(); strings[i] = null; }
        }
    }
}
