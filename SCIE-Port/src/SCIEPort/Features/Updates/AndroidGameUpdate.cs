using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Engine;
using Jni = SCIEPort.Features.CelestialCodex.Mod.AndroidBookPicker.Jni;

namespace SCIEPort.Features.Updates
{
    internal sealed class AndroidGameUpdate
    {
        private readonly IntPtr activity;

        internal AndroidGameUpdate()
        {
            object instance = typeof(Window).GetProperty("Activity", BindingFlags.Public | BindingFlags.Static)
                ?.GetValue(null, null);
            activity = instance == null ? IntPtr.Zero :
                (IntPtr)instance.GetType().GetProperty("Handle").GetValue(instance, null);
            if (activity == IntPtr.Zero)
                throw new InvalidOperationException("游戏本体更新需要 Android 客户端");
        }

        internal string CachePath() => new Jni().Path(activity, "getCacheDir");

        internal bool CanUseKnownRelease(ReleaseAsset asset)
        {
            // This release's AndroidManifest.xml declares the new multiplayer application ID.
            if (!string.Equals(asset.Digest, "a8287176a16c611b697c623c729de44df8dc38b432d0cfa0802d8a2e09a0a9a9",
                StringComparison.OrdinalIgnoreCase))
                return true;
            var jni = new Jni();
            return jni.String(jni.Object(activity, "getPackageName", "()Ljava/lang/String;")) ==
                "com.candy.survivalcraftAPI_Net_2_4_MP";
        }

        internal string Publish(string source, Version version)
        {
            var jni = new Jni();
            CheckPackage(jni, source);
            IntPtr environment = jni.Find("android/os/Environment");
            IntPtr folder = IntPtr.Zero;
            IntPtr name = IntPtr.Zero;
            string directory;
            try
            {
                name = jni.Text("Download");
                folder = jni.StaticObject(environment, "getExternalStoragePublicDirectory",
                    "(Ljava/lang/String;)Ljava/io/File;", name);
                directory = jni.String(jni.Object(folder, "getAbsolutePath", "()Ljava/lang/String;"));
            }
            finally
            {
                jni.DeleteLocal(folder);
                jni.DeleteLocal(name);
                jni.DeleteGlobal(environment);
            }

            Directory.CreateDirectory(directory);
            string path = Path.Combine(directory, "SCNET-" + version + "-" +
                Guid.NewGuid().ToString("N").Substring(0, 8) + ".apk");
            string pending = path + ".download";
            try
            {
                File.Copy(source, pending, false);
                File.Move(pending, path);
            }
            finally
            {
                File.Delete(pending);
            }
            return Path.GetFileName(path);
        }

        private void CheckPackage(Jni jni, string file)
        {
            IntPtr manager = IntPtr.Zero, fileName = IntPtr.Zero, packageName = IntPtr.Zero;
            IntPtr candidate = IntPtr.Zero, installed = IntPtr.Zero;
            try
            {
                const int getSignatures = 64;
                const string packageInfo = "(Ljava/lang/String;I)Landroid/content/pm/PackageInfo;";
                manager = jni.Object(activity, "getPackageManager", "()Landroid/content/pm/PackageManager;");
                packageName = jni.Object(activity, "getPackageName", "()Ljava/lang/String;");
                fileName = jni.Text(file);
                candidate = jni.ObjectWithInt(manager, "getPackageArchiveInfo", packageInfo, fileName, getSignatures);
                installed = jni.ObjectWithInt(manager, "getPackageInfo", packageInfo, packageName, getSignatures);
                if (candidate == IntPtr.Zero || installed == IntPtr.Zero)
                    throw new InvalidDataException("无法读取 APK 安装信息");

                string expected = jni.String(jni.ObjectField(installed, "packageName", "Ljava/lang/String;"));
                string actual = jni.String(jni.ObjectField(candidate, "packageName", "Ljava/lang/String;"));
                if (string.IsNullOrEmpty(expected) || expected != actual ||
                    !Signatures(jni, installed).SetEquals(Signatures(jni, candidate)))
                    throw new InvalidDataException("APK 与当前游戏包名或签名不一致，请选择原渠道");
                if (jni.IntField(candidate, "versionCode") <= jni.IntField(installed, "versionCode"))
                    throw new InvalidDataException("APK 版本号未高于当前游戏");
            }
            finally
            {
                jni.DeleteLocal(installed);
                jni.DeleteLocal(candidate);
                jni.DeleteLocal(fileName);
                jni.DeleteLocal(packageName);
                jni.DeleteLocal(manager);
            }
        }

        private static HashSet<string> Signatures(Jni jni, IntPtr info)
        {
            IntPtr array = jni.ObjectField(info, "signatures", "[Landroid/content/pm/Signature;");
            try
            {
                var result = new HashSet<string>(StringComparer.Ordinal);
                if (array != IntPtr.Zero)
                {
                    int count = jni.ArrayLength(array);
                    for (int i = 0; i < count; i++)
                    {
                        IntPtr signature = jni.ArrayItem(array, i);
                        try
                        {
                            string value = jni.String(jni.Object(signature, "toCharsString", "()Ljava/lang/String;"));
                            if (!string.IsNullOrEmpty(value))
                                result.Add(value);
                        }
                        finally { jni.DeleteLocal(signature); }
                    }
                }
                if (result.Count == 0)
                    throw new InvalidDataException("APK 缺少签名");
                return result;
            }
            finally { jni.DeleteLocal(array); }
        }

        internal void OpenDownloads()
        {
            var jni = new Jni();
            IntPtr intentClass = jni.Find("android/content/Intent");
            IntPtr action = IntPtr.Zero, intent = IntPtr.Zero;
            try
            {
                action = jni.Text("android.intent.action.VIEW_DOWNLOADS");
                intent = jni.New(intentClass, "(Ljava/lang/String;)V", action);
                jni.Void(activity, "startActivity", "(Landroid/content/Intent;)V", intent);
            }
            finally
            {
                jni.DeleteLocal(intent);
                jni.DeleteLocal(action);
                jni.DeleteGlobal(intentClass);
            }
        }
    }
}
