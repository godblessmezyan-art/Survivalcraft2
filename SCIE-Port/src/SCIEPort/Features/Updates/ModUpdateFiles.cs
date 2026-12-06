using System;
using System.IO;
using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Game;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ModArchive = Game.ZipArchive;

namespace SCIEPort.Features.Updates
{
    internal static class ModUpdateFiles
    {
        internal static string InstalledPath(string root, string path)
        {
            string directory = Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
            string file = Path.GetFullPath(path);
            StringComparison comparison = Path.DirectorySeparatorChar == '\\'
                ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
            if (!file.StartsWith(directory, comparison) ||
                !file.EndsWith(".netmod", StringComparison.OrdinalIgnoreCase) || !File.Exists(file))
                throw new InvalidDataException("已安装模组路径无效");
            return file;
        }

        internal static string WorkDirectory(string modRoot)
        {
            string parent = Path.GetDirectoryName(Path.GetFullPath(modRoot).TrimEnd(Path.DirectorySeparatorChar));
            if (parent == null)
                throw new IOException("无法创建更新目录");
            string path = Path.Combine(parent, "SCIEPortUpdates");
            Directory.CreateDirectory(path);
            return path;
        }

        internal static void Install(string pending, string installed, string directory, string package,
            Version current, Version expected)
        {
            CheckPackage(pending, package, expected);
            CheckPackage(installed, package, current, false);
            if (expected <= current)
                throw new InvalidDataException("更新版本必须高于已安装版本");

            string backup = Path.Combine(directory, package + ".previous");
            string temporaryBackup = pending + ".backup";
            try
            {
                File.Copy(installed, temporaryBackup, false);
                Replace(temporaryBackup, backup);
                Replace(pending, installed);
            }
            finally
            {
                File.Delete(temporaryBackup);
            }
        }

        private static void CheckPackage(string file, string package, Version version, bool checkTarget = true)
        {
            using (FileStream input = File.OpenRead(file))
            using (ModArchive archive = ModArchive.Open(input, true))
            {
                var entries = archive.ReadCentralDir();
                ZipArchiveEntry manifest = null;
                int manifestCount = 0;
                if (entries.Count > 20000)
                    throw new InvalidDataException("模组包项目过多");
                bool hasContent = false;
                foreach (ZipArchiveEntry entry in entries)
                {
                    if (string.Equals(entry.FilenameInZip, "modinfo.json", StringComparison.OrdinalIgnoreCase))
                    {
                        if (entry.FilenameInZip == "modinfo.json")
                            manifest = entry;
                        manifestCount++;
                    }
                    else if (entry.FileSize > 0)
                        hasContent = true;
                }
                if (manifestCount != 1 || !hasContent || manifest == null ||
                    manifest.FileSize == 0 || manifest.FileSize > 65536)
                    throw new InvalidDataException("模组包布局无效");

                using (Stream content = ReadManifest(input, manifest))
                {
                    using (var reader = new JsonTextReader(new StreamReader(content)))
                    {
                        reader.MaxDepth = 12;
                        JObject info = JObject.Load(reader, new JsonLoadSettings
                        {
                            DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error
                        });
                        if (!string.Equals((string)info["PackageName"], package, StringComparison.Ordinal) ||
                            ReleaseUpdates.ReadVersion((string)info["Version"]) != version ||
                            (checkTarget && ((string)info["ApiVersion"] != ModsManager.APIVersion ||
                                (string)info["ScVersion"] != ModsManager.SCVersion)))
                            throw new InvalidDataException("模组标识、版本或游戏 API 不匹配");
                    }
                }
            }
        }

        private static Stream ReadManifest(Stream archive, ZipArchiveEntry manifest)
        {
            if (manifest.CompressedSize == 0 || manifest.CompressedSize > 131072 ||
                manifest.FileOffset + (long)manifest.CompressedSize > archive.Length)
                throw new InvalidDataException("模组包元数据超出范围");
            archive.Position = manifest.FileOffset;
            var compressed = new byte[(int)manifest.CompressedSize];
            ReadExactly(archive, compressed);
            using (var data = new MemoryStream(compressed))
            {
                if (manifest.Method == ModArchive.Compression.Store && compressed.Length == manifest.FileSize)
                    return new MemoryStream(compressed);
                if (manifest.Method != ModArchive.Compression.Deflate)
                    throw new InvalidDataException("模组包元数据压缩方式无效");
                using (var deflate = new DeflateStream(data, CompressionMode.Decompress, true))
                {
                    var json = new byte[(int)manifest.FileSize];
                    ReadExactly(deflate, json);
                    if (deflate.ReadByte() != -1)
                        throw new InvalidDataException("模组包元数据长度无效");
                    return new MemoryStream(json);
                }
            }
        }

        private static void ReadExactly(Stream source, byte[] bytes)
        {
            int filled = 0;
            while (filled < bytes.Length)
            {
                int read = source.Read(bytes, filled, bytes.Length - filled);
                if (read == 0)
                    throw new InvalidDataException("模组包元数据不完整");
                filled += read;
            }
        }

        // Same-volume rename lets the loader see the previous complete file or the new complete file.
        private static void Replace(string source, string destination)
        {
            if (Path.DirectorySeparatorChar == '/')
            {
                if (AndroidRename(source, destination) != 0)
                    throw new IOException("无法替换模组文件（" + Marshal.GetLastWin32Error() + "）");
            }
            else
                ReplaceWindows(source, destination);
        }

        // Android's linked mscorlib has no File.Replace.
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void ReplaceWindows(string source, string destination)
        {
            if (File.Exists(destination))
                File.Replace(source, destination, null);
            else
                File.Move(source, destination);
        }

        [DllImport("libc.so", EntryPoint = "rename", SetLastError = true)]
        private static extern int AndroidRename(string source, string destination);
    }
}
