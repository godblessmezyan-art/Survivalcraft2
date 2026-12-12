using System;
using System.Threading.Tasks;

namespace SCIEPort.Features.CelestialCodex.Core
{
    internal sealed class PositionWriter
    {
        private readonly object gate = new object();
        private readonly Action<byte[]> write;
        private byte[] pending;
        private bool running;
        private readonly Action<Exception> report;
        internal PositionWriter(Action<byte[]> write, Action<Exception> report = null)
        { this.write = write; this.report = report; }
        internal void Save(byte[] snapshot)
        {
            lock (gate)
            {
                pending = snapshot;
                if (running) return;
                running = true;
                Task.Run(() =>
                {
                    while (true)
                    {
                        byte[] bytes;
                        lock (gate) { bytes = pending; pending = null; if (bytes == null) { running = false; return; } }
                        for (int attempt = 0; attempt < 3; attempt++)
                        {
                            try { write(bytes); break; }
                            catch (Exception error)
                            {
                                if (attempt == 2) { try { report?.Invoke(error); } catch (Exception) { } break; }
                                System.Threading.Thread.Sleep(25 << attempt);
                                lock (gate) { if (pending != null) break; }
                            }
                        }
                    }
                });
            }
        }
    }
}
