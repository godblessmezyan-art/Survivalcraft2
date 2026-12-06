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
        public override string ToString() => Name + (Preview ? "（预发布）" : "");
    }

    internal static class ReleaseUpdates
    {
        internal const string ExplorerRepo = "godblessmezyan-art/Survivalcraft2";
        internal const string GameRepo = "survivalcraft-net/survivalcraft-net";
        internal const long ModLimit = 256L * 1024 * 1024;
        internal const long GameLimit = 512L * 1024 * 1024;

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
                Match match = Regex.Match(tag, game
                    ? @"\A[xX]([0-9]+(?:\.[0-9]+){2,3})\z"
                    : @"(?:\A|[-_])[vV]?([0-9]+(?:\.[0-9]+){1,3})\z");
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
            using (HttpResponseMessage response = await GetAsync(client, asset.Download, true, token).ConfigureAwait(false))
            using (Stream input = await response.Content.ReadAsStreamAsync().ConfigureAwait(false))
            using (var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                long count = await CopyAsync(input, output, asset.Size, token).ConfigureAwait(false);
                if (count != asset.Size)
                    throw new InvalidDataException("下载文件大小不符");
                output.Flush();
            }
            using (FileStream input = File.OpenRead(path))
            using (SHA256 sha = SHA256.Create())
            {
                string hash = BitConverter.ToString(sha.ComputeHash(input)).Replace("-", "");
                if (!string.Equals(hash, asset.Digest, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException("下载文件校验失败");
            }
        }

        private static HttpClient CreateClient()
        {
            var client = new HttpClient(HttpHandlerPolicy.Create());
            client.DefaultRequestHeaders.Add("User-Agent", "SCIEPort-UpdateCenter");
            return client;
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

        private static async Task<long> CopyAsync(Stream input, Stream output, long limit, CancellationToken token)
        {
            var buffer = new byte[64 * 1024];
            long total = 0;
            int count;
            while ((count = await input.ReadAsync(buffer, 0, buffer.Length, token).ConfigureAwait(false)) != 0)
            {
                total += count;
                if (total > limit)
                    throw new InvalidDataException("文件超过下载限制");
                await output.WriteAsync(buffer, 0, count, token).ConfigureAwait(false);
            }
            return total;
        }
    }
}
