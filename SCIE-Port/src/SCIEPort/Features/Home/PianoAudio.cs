using System;
using Engine;
using Engine.Audio;
using Game;

namespace SCIEPort.Features.Home
{
    // One lifetime per seat revision. All methods run on the game thread.
    internal sealed class PianoAudio : IDisposable
    {
        private uint sequence;
        private bool received;
        private double lastBudget, frameBudget = 6, keyBudget = 10;
        private PianoBroadcast sender;
        private double nextKeys, repeatKeys, lastKeys, lastFrame, retry;
        private ulong sent, pending;
        private readonly bool[] pressed = new bool[128];
        private PianoVoices voices;
        private PianoStream stream;
        private StreamingSound sound;

        internal bool Active => voices != null || stream != null;

        internal bool Accept(PianoAudioPackage q, double now)
        {
            if (received && !HomeSeatRules.Newer(q.Sequence, sequence)) return false;
            double elapsed = Math.Max(0, now - lastBudget);
            lastBudget = now;
            frameBudget = Math.Min(6, frameBudget + elapsed * 14);
            keyBudget = Math.Min(10, keyBudget + elapsed * 32);
            if (q.Kind == PianoAudioPackage.Frame)
            {
                if (frameBudget < 1) return false;
                frameBudget--;
            }
            else
            {
                if (keyBudget < 1) return false;
                keyBudget--;
            }
            sequence = q.Sequence;
            received = true;
            return true;
        }

        private PianoAudioPackage Packet(byte kind, ushort actor, uint revision)
            => new PianoAudioPackage { Kind = kind, Actor = actor, Revision = revision, Sequence = unchecked(++sequence) };

        internal void Send(PianoDialog dialog, double now, ushort actor, uint revision, Action<PianoAudioPackage> submit)
        {
            ulong keys = dialog?.Notes ?? 0;
            if (dialog?.Sharing != true) pending = 0;
            else if (keys != 0 && keys != sent) pending = keys;
            if (now >= nextKeys || dialog?.Sharing != true)
            {
                // Preserve a tap shorter than the transmission interval.
                ulong mask = pending != 0 ? pending : keys;
                pending = 0;
                if (mask != sent || mask != 0 && now >= repeatKeys)
                {
                    var q = Packet(PianoAudioPackage.Keys, actor, revision);
                    q.Notes = sent = mask;
                    submit(q);
                    nextKeys = now + .035;
                    repeatKeys = now + .4;
                }
            }
            var music = dialog?.BroadcastMusic;
            if (music != null)
            {
                try
                {
                    if (sender == null) sender = music.StartBroadcast();
                    for (int i = 0; i < 3; i++)
                    {
                        byte[] frame = sender.Next(music.PositionMs);
                        if (frame == null) break;
                        var q = Packet(PianoAudioPackage.Frame, actor, revision);
                        q.Data = frame;
                        submit(q);
                    }
                    return;
                }
                catch (Exception e)
                {
                    Log.Warning("[SCIEPort:Piano] Share " + (e.InnerException ?? e).GetType().Name);
                    dialog.SharingFailed();
                }
            }
            if (sender != null)
            {
                sender.Dispose();
                sender = null;
                // At natural EOF let the receiver drain its prebuffer before the timeout.
                if (dialog?.DrainBroadcast != true) submit(Packet(PianoAudioPackage.Stop, actor, revision));
            }
        }

        internal static float Gain(Vector3 listener, Vector3 origin)
        {
            float distance = Vector3.Distance(listener, origin);
            return distance < 32 ? Math.Min(1, (32 - distance) / 28) : 0;
        }

        internal void Listen(PianoAudioPackage q, float gain, double now)
        {
            if (now < retry) return;
            try
            {
                if (q?.Kind == PianoAudioPackage.Stop) StopMusic();
                if (gain <= 0 || now - lastFrame > 1 || SettingsManager.MusicVolume <= 0) StopMusic();
                if (gain <= 0 || now - lastKeys > 1.3 || SettingsManager.SoundsVolume <= 0) StopKeys();
                if (gain <= 0) return;
                if (q?.Kind == PianoAudioPackage.Frame && SettingsManager.MusicVolume > 0)
                {
                    lastFrame = now;
                    if (stream == null) stream = new PianoStream();
                    stream.Append(q.Data);
                    if (sound == null && stream.Ready)
                    {
                        sound = new StreamingSound(stream, SettingsManager.MusicVolume * gain, 1, 0, false, false, .12f);
                        sound.Play();
                    }
                }
                if (sound != null) sound.Volume = SettingsManager.MusicVolume * gain;
                if (q?.Kind == PianoAudioPackage.Keys && SettingsManager.SoundsVolume > 0 && (voices != null || q.Notes != 0))
                {
                    lastKeys = now;
                    if (voices == null) voices = new PianoVoices();
                    voices.Gain = gain;
                    for (int i = 36; i <= 96; i++)
                    {
                        bool down = (q.Notes & (1UL << (i - 36))) != 0;
                        if (down && !pressed[i]) voices.Strike(i, now);
                        pressed[i] = down;
                    }
                }
                if (voices != null)
                {
                    voices.Gain = gain;
                    if (now - lastKeys > .95) Array.Clear(pressed, 0, pressed.Length);
                    voices.Update(pressed, now);
                }
            }
            catch (Exception e)
            {
                retry = now + 3;
                Log.Warning("[SCIEPort:Piano] Listen " + e.GetType().Name);
                StopMusic();
                StopKeys();
            }
        }

        private void StopMusic()
        {
            sound?.Dispose();
            sound = null;
            stream = null;
        }

        private void StopKeys()
        {
            if (voices == null) return;
            voices.Dispose();
            voices = null;
            Array.Clear(pressed, 0, pressed.Length);
        }

        public void Dispose()
        {
            sender?.Dispose();
            sender = null;
            StopMusic();
            StopKeys();
        }
    }
}
