using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SCIEPort.Compatibility;
using SCIEPort.Features.CelestialCodex.Networking;

namespace SCIEPort.Features.Updates
{
    internal sealed class ReleaseAsset
    {
        internal Version Version;
        internal string Name;
        internal string Digest;
        internal long Size;
        internal Uri Download;
        internal bool Preview;
        internal bool FromCloudRealm;
        public override string ToString() => Name + (Preview ? "（预发布）" : "");
    }

    internal static class ReleaseUpdates
    {
        internal const string GameRepo = "survivalcraft-net/survivalcraft-net";
        internal const string CloudRealmName = "云天幻境";
        private const string CloudRealmHost = "wxhappylife.top";
        private const string CloudRealmPath = "/digital-study/api/game-mods/v1/releases";
        private const long CloudModLimit = 24L * 1024 * 1024;
        internal const long ModLimit = 256L * 1024 * 1024;
        internal const long GameLimit = 512L * 1024 * 1024;
        private static readonly Regex GameTag = new Regex(@"\A[xX]([0-9]+(?:\.[0-9]+){2,3})\z");
        private static readonly Regex ModTag = new Regex(@"(?:\A|[-_])[vV]?([0-9]+(?:\.[0-9]+){1,3})\z");

        internal static string Repository(string input)
        {
            string value = (input ?? "").Trim().TrimEnd('/');
            if (Uri.TryCreate(value, UriKind.Absolute, out Uri uri))
            {
                if (!TrustedHttps(uri, "github.com"))
                    return null;
                string[] parts = uri.AbsolutePath.Trim('/').Split('/');
                value = parts.Length >= 2 ? parts[0] + "/" + parts[1] : "";
            }
            return Regex.IsMatch(value, @"\A[A-Za-z0-9][A-Za-z0-9-]{0,38}/[A-Za-z0-9_.-]{1,100}\z")
                && !value.EndsWith("/.", StringComparison.Ordinal)
                && !value.EndsWith("/..", StringComparison.Ordinal) ? value : null;
        }

        internal static Version ReadVersion(string version)
        {
            if (string.IsNullOrEmpty(version) || version.Length > 43)
                return null;
            string[] parts = version.Split('.');
            if (parts.Length < 2 || parts.Length > 4)
                return null;
            var numbers = new int[4];
            for (int i = 0; i < parts.Length; i++)
            {
                if (!LegacyParsing.TryInt32(parts[i], NumberStyles.None, CultureInfo.InvariantCulture, out numbers[i]))
                    return null;
            }
            return new Version(numbers[0], numbers[1], numbers[2], numbers[3]);
        }

        internal static async Task<List<ReleaseAsset>> CheckAsync(string repository, Version installed,
            bool game, bool explorer, CancellationToken token)
        {
            if (Repository(repository) != repository)
                throw new InvalidDataException("发布源无效");
            using (var client = CreateClient())
            using (HttpResponseMessage response = await GetAsync(client,
                new Uri("https://api.github.com/repos/" + repository + "/releases?per_page=20"), false, token).ConfigureAwait(false))
            using (Stream input = await response.Content.ReadAsStreamAsync().ConfigureAwait(false))
            using (var bytes = new MemoryStream())
            {
                await CopyAsync(input, bytes, 2 * 1024 * 1024, token).ConfigureAwait(false);
                using (var reader = new JsonTextReader(new StringReader(Encoding.UTF8.GetString(bytes.ToArray()))))
                {
                    reader.MaxDepth = 24;
                    return FindAssets(JArray.Load(reader), repository, installed, game, explorer);
                }
            }
        }

        internal static bool IsPackageName(string name) =>
            Regex.IsMatch(name ?? "", @"\A[A-Za-z0-9][A-Za-z0-9._-]{0,127}\z");

        internal static async Task<List<ReleaseAsset>> CheckCloudAsync(string package, Version installed,
            string apiVersion, string scVersion, CancellationToken token)
        {
            if (!IsPackageName(package)) throw new InvalidDataException("模组标识无效");
            var endpoint = new Uri("https://" + CloudRealmHost + CloudRealmPath + "?packageName=" + Uri.EscapeDataString(package));
            using (var client = CreateClient())
            using (HttpResponseMessage response = await GetCloudAsync(client, endpoint, token).ConfigureAwait(false))
            using (Stream input = await response.Content.ReadAsStreamAsync().ConfigureAwait(false))
            using (var bytes = new MemoryStream())
            {
                await CopyAsync(input, bytes, 2 * 1024 * 1024, token).ConfigureAwait(false);
                using (var reader = new JsonTextReader(new StringReader(Encoding.UTF8.GetString(bytes.ToArray()))))
                {
                    reader.MaxDepth = 12;
                    var feed = JObject.Load(reader, new JsonLoadSettings
                    {
                        DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error
                    });
                    return FindCloudAssets(feed, package, installed, apiVersion, scVersion);
                }
            }
        }

        internal static List<ReleaseAsset> FindCloudAssets(JObject feed, string package, Version installed,
            string apiVersion, string scVersion)
        {
            if (!IsPackageName(package) || !(feed["releases"] is JArray releases))
                throw new InvalidDataException("云天幻境版本清单无效");
            var result = new List<ReleaseAsset>();
            var seen = new HashSet<Version>();
            foreach (JToken token in releases)
            {
                if (!(token is JObject release) || (string)release["packageName"] != package ||
                    (string)release["apiVersion"] != apiVersion || (string)release["scVersion"] != scVersion)
                    continue;
                string rawVersion = (string)release["version"] ?? "";
                Version version = ReadVersion(rawVersion);
                string name = (string)release["filename"] ?? "";
                string digest = (string)release["sha256"] ?? "";
                long size = (long?)release["size"] ?? 0;
                if (version == null || version <= installed ||
                    !Regex.IsMatch(rawVersion, @"\A[0-9]+(?:\.[0-9]+){1,3}\z") ||
                    !name.EndsWith(".netmod", StringComparison.OrdinalIgnoreCase) || name.Length > 180 ||
                    !Regex.IsMatch(digest, @"\A[a-fA-F0-9]{64}\z") || size <= 0 || size >= CloudModLimit ||
                    !seen.Add(version))
                    continue;
                var url = new Uri("https://" + CloudRealmHost + CloudRealmPath + "/" + package + "/" + rawVersion + "/netmod");
                result.Add(new ReleaseAsset { Version = version, Name = name, Digest = digest, Size = size,
                    Download = url, Preview = (bool?)release["preview"] == true, FromCloudRealm = true });
            }
            result.Sort((a, b) => b.Version.CompareTo(a.Version));
            return result;
        }

        internal static List<ReleaseAsset> FindAssets(JArray releases, string repository, Version installed,
            bool game, bool explorer)
        {
            var result = new List<ReleaseAsset>();
            foreach (JToken token in releases)
            {
                if (!(token is JObject release) || (bool?)release["draft"] != false)
                    continue;
                string tag = (string)release["tag_name"] ?? "";
                if (explorer && !tag.StartsWith("wilderness-explorer-v", StringComparison.OrdinalIgnoreCase))
                    continue;
                Match match = (game ? GameTag : ModTag).Match(tag);
                Version version = match.Success ? ReadVersion(match.Groups[1].Value) : null;
                if (version == null || version <= installed || !(release["assets"] is JArray assets))
                    continue;
                bool preview = (bool?)release["prerelease"] == true;
                if (game && preview)
                    continue;

                foreach (JToken item in assets)
                {
                    if (!(item is JObject asset))
                        continue;
                    string name = (string)asset["name"] ?? "";
                    string digest = (string)asset["digest"] ?? "";
                    long size = (long?)asset["size"] ?? 0;
                    if (!Regex.IsMatch(digest, @"\Asha256:[a-fA-F0-9]{64}\z") ||
                        !name.EndsWith(game ? ".apk" : ".netmod", StringComparison.OrdinalIgnoreCase) ||
                        name.Length > 140 || size <= 0 || size > (game ? GameLimit : ModLimit))
                        continue;
                    if (explorer && !name.StartsWith("荒野探险家", StringComparison.Ordinal) &&
                        !name.StartsWith("WildernessExplorer", StringComparison.OrdinalIgnoreCase) &&
                        !string.Equals(name, "-" + match.Groups[1].Value + ".netmod", StringComparison.OrdinalIgnoreCase))
                        continue;
                    string expectedPath = "/" + repository + "/releases/download/" +
                        Uri.EscapeDataString(tag) + "/" + Uri.EscapeDataString(name);
                    if (!Uri.TryCreate((string)asset["browser_download_url"], UriKind.Absolute, out Uri url) ||
                        !TrustedHttps(url, "github.com") || url.Query.Length != 0 ||
                        !string.Equals(Uri.UnescapeDataString(url.AbsolutePath),
                            Uri.UnescapeDataString(expectedPath), StringComparison.OrdinalIgnoreCase))
                        continue;
                    result.Add(new ReleaseAsset { Version = version, Name = name,
                        Digest = digest.Substring(7), Size = size, Download = url, Preview = preview });
                }
            }
            result.Sort((a, b) =>
            {
                int order = b.Version.CompareTo(a.Version);
                return order != 0 ? order : string.CompareOrdinal(a.Name, b.Name);
            });
            return result;
        }

        internal static async Task DownloadAsync(ReleaseAsset asset, string path, CancellationToken token)
        {
            using (var client = CreateClient())
            using (HttpResponseMessage response = await (asset.FromCloudRealm
                ? GetCloudAsync(client, asset.Download, token)
                : GetAsync(client, asset.Download, true, token)).ConfigureAwait(false))
            using (Stream input = await response.Content.ReadAsStreamAsync().ConfigureAwait(false))
            using (var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            using (SHA256 sha = SHA256.Create())
            {
                long count = await CopyAsync(input, output, asset.Size, token, sha).ConfigureAwait(false);
                if (count != asset.Size)
                    throw new InvalidDataException("下载文件大小不符");
                sha.TransformFinalBlock(new byte[0], 0, 0);
                string hash = BitConverter.ToString(sha.Hash).Replace("-", "");
                if (!string.Equals(hash, asset.Digest, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException("下载文件校验失败");
                output.Flush();
            }
        }

        private static HttpClient CreateClient()
        {
            var client = new HttpClient(HttpHandlerPolicy.Create());
            client.DefaultRequestHeaders.Add("User-Agent", "SCIEPort-UpdateCenter");
            return client;
        }

        private static async Task<HttpResponseMessage> GetCloudAsync(HttpClient client, Uri url, CancellationToken token)
        {
            if (!TrustedHttps(url, CloudRealmHost) ||
                !(url.AbsolutePath == CloudRealmPath || url.AbsolutePath.StartsWith(CloudRealmPath + "/", StringComparison.Ordinal)))
                throw new InvalidDataException("云天幻境发布源地址无效");
            HttpResponseMessage response = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, token)
                .ConfigureAwait(false);
            if (response.IsSuccessStatusCode)
                return response;
            int status = (int)response.StatusCode;
            response.Dispose();
            throw new HttpRequestException("云天幻境请求失败（HTTP " + status.ToString(CultureInfo.InvariantCulture) + "）");
        }

        private static async Task<HttpResponseMessage> GetAsync(HttpClient client, Uri url, bool download,
            CancellationToken token)
        {
            for (int i = 0; i < 5; i++)
            {
                if (!TrustedHttps(url, download ? "github.com" : "api.github.com") &&
                    !(download && (TrustedHttps(url, "release-assets.githubusercontent.com") ||
                    TrustedHttps(url, "objects.githubusercontent.com"))))
                    throw new InvalidDataException("发布源地址无效");
                HttpResponseMessage response = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, token)
                    .ConfigureAwait(false);
                if ((int)response.StatusCode >= 300 && (int)response.StatusCode < 400 && response.Headers.Location != null)
                {
                    url = new Uri(url, response.Headers.Location);
                    response.Dispose();
                    continue;
                }
                if (response.IsSuccessStatusCode)
                    return response;
                int status = (int)response.StatusCode;
                response.Dispose();
                throw new HttpRequestException("发布源请求失败（HTTP " + status.ToString(CultureInfo.InvariantCulture) + "）");
            }
            throw new InvalidDataException("发布源重定向过多");
        }

        private static bool TrustedHttps(Uri url, string host) => url.Scheme == Uri.UriSchemeHttps &&
            url.IsDefaultPort && url.UserInfo.Length == 0 && url.Fragment.Length == 0 &&
            string.Equals(url.Host, host, StringComparison.OrdinalIgnoreCase);

        private static async Task<long> CopyAsync(Stream input, Stream output, long limit, CancellationToken token,
            HashAlgorithm hash = null)
        {
            var buffer = new byte[64 * 1024];
            long total = 0;
            int count;
            while ((count = await input.ReadAsync(buffer, 0, buffer.Length, token).ConfigureAwait(false)) != 0)
            {
                total += count;
                if (total > limit)
                    throw new InvalidDataException("文件超过下载限制");
                hash?.TransformBlock(buffer, 0, count, buffer, 0);
                await output.WriteAsync(buffer, 0, count, token).ConfigureAwait(false);
            }
            return total;
        }
    }
}
