using System;
using System.IO;
using System.Runtime.InteropServices;

namespace SCIEPort.Features.Home
{
    // A separate, seekable PCM reader on the sender. MCI remains the local playback clock.
    internal static class PianoWindowsDecoder
    {
        private const int Audio = -3; // MF_SOURCE_READER_FIRST_AUDIO_STREAM
        private static Guid Major = new Guid("48eba18e-f8c9-4687-bf11-0a74c9f96a8f");
        private static Guid Subtype = new Guid("f7e34c9a-42e8-4714-b74b-cb29d72c35e5");
        private static Guid AudioType = new Guid("73647561-0000-0010-8000-00aa00389b71");
        private static Guid Pcm = new Guid("00000001-0000-0010-8000-00aa00389b71");
        private static Guid Rate = new Guid("5faeeae7-0290-4c31-9e8a-c534f68d9dba");
        private static Guid Channels = new Guid("37e48bf5-645e-4c5b-89de-ada9e29b696a");
        private static Guid Bits = new Guid("f2deb57f-40fa-4764-aa33-ed4f2d1ff669");

        [DllImport("mfplat.dll", PreserveSig = false)] private static extern void MFStartup(int version, int flags);
        [DllImport("mfplat.dll", PreserveSig = false)] private static extern void MFShutdown();
        [DllImport("mfplat.dll", PreserveSig = false)] private static extern void MFCreateMediaType(out IMediaType type);
        [DllImport("mfreadwrite.dll", PreserveSig = false, CharSet = CharSet.Unicode, ExactSpelling = true)]
        private static extern void MFCreateSourceReaderFromURL(string path, IntPtr attrs, out IReader reader);

        [StructLayout(LayoutKind.Explicit, Size = 24)]
        private struct Position
        {
            [FieldOffset(0)] internal short Type;
            [FieldOffset(8)] internal long Time;
        }

        // Uncalled entries reserve the vtable slots defined in mfreadwrite.h / mfobjects.h.
        [ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("70ae66f2-c809-4e4f-8915-bdcb406b7993")]
        private interface IReader
        {
            void GetStreamSelection(); void SetStreamSelection(); void GetNativeMediaType();
            void GetCurrentMediaType(int stream, out IMediaType type);
            void SetCurrentMediaType(int stream, IntPtr reserved, IMediaType type);
            void SetCurrentPosition(ref Guid format, ref Position time);
            void ReadSample(int stream, int control, out int actual, out int flags, out long time, out ISample sample);
        }

        [ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("44ae0fa8-ea31-4109-8d2e-4cae4997c555")]
        private interface IMediaType
        {
            void GetItem(); void GetItemType(); void CompareItem(); void Compare();
            void GetUINT32(ref Guid key, out int value);
            void GetUINT64(); void GetDouble(); void GetGUID(); void GetStringLength(); void GetString();
            void GetAllocatedString(); void GetBlobSize(); void GetBlob(); void GetAllocatedBlob(); void GetUnknown();
            void SetItem(); void DeleteItem(); void DeleteAllItems(); void SetUINT32(); void SetUINT64(); void SetDouble();
            void SetGUID(ref Guid key, ref Guid value);
        }

        [ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("c40a00f2-b93a-4d80-ae8c-5a1c634f58e4")]
        private interface ISample
        {
            void GetItem(); void GetItemType(); void CompareItem(); void Compare();
            void GetUINT32(); void GetUINT64(); void GetDouble(); void GetGUID(); void GetStringLength(); void GetString();
            void GetAllocatedString(); void GetBlobSize(); void GetBlob(); void GetAllocatedBlob(); void GetUnknown();
            void SetItem(); void DeleteItem(); void DeleteAllItems(); void SetUINT32(); void SetUINT64(); void SetDouble();
            void SetGUID(); void SetString(); void SetBlob(); void SetUnknown(); void LockStore(); void UnlockStore();
            void GetCount(); void GetItemByIndex(); void CopyAllItems();
            void GetSampleFlags(); void SetSampleFlags(); void GetSampleTime(); void SetSampleTime();
            void GetSampleDuration(); void SetSampleDuration(); void GetBufferCount(); void GetBufferByIndex();
            void ConvertToContiguousBuffer(out IMediaBuffer buffer);
        }

        [ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("045fa593-8799-42b8-bc8d-8968c6453507")]
        private interface IMediaBuffer
        {
            void Lock(out IntPtr data, out int maximum, out int length);
            void Unlock();
        }

        private static void Release(object value)
        {
            if (value != null) Marshal.ReleaseComObject(value);
        }

        internal static void Read(string path, int start, PianoBroadcast target)
        {
            MFStartup(0x20070, 0);
            IReader reader = null;
            IMediaType request = null, format = null;
            try
            {
                MFCreateSourceReaderFromURL(path, IntPtr.Zero, out reader);
                MFCreateMediaType(out request);
                request.SetGUID(ref Major, ref AudioType);
                request.SetGUID(ref Subtype, ref Pcm);
                reader.SetCurrentMediaType(Audio, IntPtr.Zero, request);
                reader.GetCurrentMediaType(Audio, out format);
                format.GetUINT32(ref Channels, out int channels);
                format.GetUINT32(ref Rate, out int rate);
                format.GetUINT32(ref Bits, out int bits);
                if (bits != 16 || channels < 1 || channels > 2 || rate < 8000 || rate > 48000) throw new InvalidDataException();
                var seek = new Position { Type = 20, Time = start * 10000L };
                Guid empty = Guid.Empty;
                if (start > 0) reader.SetCurrentPosition(ref empty, ref seek);
                var pcm = new short[16384];
                while (!target.Closed)
                {
                    reader.ReadSample(Audio, 0, out _, out int flags, out long time, out ISample sample);
                    IMediaBuffer buffer = null;
                    try
                    {
                        if ((flags & 0x21) != 0) throw new InvalidDataException();
                        if (sample != null)
                        {
                            sample.ConvertToContiguousBuffer(out buffer);
                            buffer.Lock(out IntPtr data, out _, out int bytes);
                            try
                            {
                                if (bytes < 0 || bytes > pcm.Length * 2 || bytes % (channels * 2) != 0)
                                    throw new InvalidDataException();
                                Marshal.Copy(data, pcm, 0, bytes / 2);
                            }
                            finally { buffer.Unlock(); }
                            int skip = (int)Math.Min(bytes / (2 * channels), Math.Max(0, seek.Time - time) * rate / 10000000);
                            target.Samples(pcm, skip * channels, bytes / 2, channels, rate);
                        }
                        if ((flags & 2) != 0) break;
                    }
                    finally { Release(buffer); Release(sample); }
                }
            }
            finally
            {
                Release(format); Release(request); Release(reader);
                MFShutdown();
            }
        }
    }
}
