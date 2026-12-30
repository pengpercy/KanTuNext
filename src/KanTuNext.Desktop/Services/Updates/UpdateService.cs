using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text.Json.Serialization;

namespace KanTuNext.Desktop.Services.Updates;

/// <summary>
/// Looks for a newer release on GitHub and downloads its package for this platform. The only network access the
/// app makes; off when the user turns automatic checks off and never presses 检查更新.
/// </summary>
internal sealed class UpdateService : IDisposable
{
    public const string ReleasesPage = "https://github.com/pengpercy/KanTuNext/releases";
    private const string ReleasesApi = "https://api.github.com/repos/pengpercy/KanTuNext/releases";
    private const string ReleaseDownloadPrefix = "https://github.com/pengpercy/KanTuNext/releases/download/";
    private const string CountryLookupUrl = "https://ipinfo.io/country";
    private static readonly string[] ChinaMirrorPrefixes = ["https://githubproxy.cc/", "https://gh-proxy.com/", "https://ghfast.top/"];

    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(15) };

    public UpdateService()
    {
        _http.DefaultRequestHeaders.Add("User-Agent", "KanTuNext");
        _http.DefaultRequestHeaders.Add("Accept", "application/vnd.github+json");
    }

    /// <summary>The running version, from the VERSION file via the assembly.</summary>
    public static Version CurrentVersion =>
        typeof(UpdateService).Assembly.GetName().Version is { } v ? new Version(v.Major, v.Minor, Math.Max(0, v.Build)) : new Version(0, 0, 0);

    /// <summary>The newest published, non-prerelease release if it is newer than this build; null if up to date.</summary>
    public async Task<ReleaseInfo?> FindNewerAsync(CancellationToken cancel = default)
    {
        var releases = await _http.GetFromJsonAsync(ReleasesApi, UpdateJson.Default.ListReleaseInfo, cancel) ?? [];
        var newest = releases
            .Where(r => r is { Draft: false, Prerelease: false } && r.Version is not null)
            .MaxBy(r => r.Version);
        return newest?.Version > CurrentVersion ? newest : null;
    }

    /// <summary>
    /// Streams the asset to <paramref name="destination"/>, reporting (bytes so far, total or -1), and checks it
    /// against the SHA-256 digest GitHub publishes for release assets.
    /// </summary>
    public async Task DownloadAsync(ReleaseAsset asset, string destination, IProgress<(long Received, long Total)> progress,
        CancellationToken cancel)
    {
        using var client = new HttpClient { Timeout = TimeSpan.FromMinutes(10) };
        client.DefaultRequestHeaders.Add("User-Agent", "KanTuNext");
        await DownloadAsync(client, asset, destination, progress, cancel, UpdateMirror.Current);
    }

    private static bool HasValidSha256Digest(string? digest)
    {
        if (digest is not { Length: 71 } || !digest.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase))
            return false;
        foreach (var ch in digest.AsSpan(7))
        {
            if (!Uri.IsHexDigit(ch))
                return false;
        }
        return true;
    }

    private static async Task<bool> IsMainlandChinaAsync(HttpClient client, CancellationToken token)
    {
        using var probe = CancellationTokenSource.CreateLinkedTokenSource(token);
        probe.CancelAfter(TimeSpan.FromSeconds(2));
        try
        {
            var country = await client.GetStringAsync(CountryLookupUrl, probe.Token);
            return country.Trim().Equals("CN", StringComparison.OrdinalIgnoreCase);
        }
        catch (Exception ex) when (ex is HttpRequestException or IOException or OperationCanceledException)
        {
            token.ThrowIfCancellationRequested();
            return false;
        }
    }

    internal static async Task DownloadAsync(HttpClient client, ReleaseAsset asset, string destination,
        IProgress<(long Received, long Total)> progress, CancellationToken cancel, string? customMirror = null)
    {
        var url = asset.DownloadUrl;
        var mirror = UpdateMirror.Normalize(customMirror);
        // Only proxy this repository's public release assets that carry a valid SHA-256 digest from GitHub.
        if (url.StartsWith(ReleaseDownloadPrefix, StringComparison.OrdinalIgnoreCase)
            && HasValidSha256Digest(asset.Digest)
            && (mirror != null || await IsMainlandChinaAsync(client, cancel)))
        {
            foreach (var prefix in mirror == null ? ChinaMirrorPrefixes : new[] { mirror })
            {
                cancel.ThrowIfCancellationRequested();
                try
                {
                    await DownloadFromAsync(client, prefix + url, asset, destination, progress, mirror: true, cancel);
                    return;
                }
                catch (Exception ex) when (ex is HttpRequestException or IOException or InvalidDataException or OperationCanceledException)
                {
                    cancel.ThrowIfCancellationRequested();
                    progress.Report((0, asset.Size));
                }
            }
        }

        await DownloadFromAsync(client, url, asset, destination, progress, mirror: false, cancel);
    }

    private static async Task DownloadFromAsync(HttpClient client, string url, ReleaseAsset asset, string destination,
        IProgress<(long Received, long Total)> progress, bool mirror, CancellationToken cancel)
    {
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancel);
        deadline.CancelAfter(TimeSpan.FromMinutes(mirror ? 2 : 10));
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(deadline.Token);
        timeout.CancelAfter(mirror ? TimeSpan.FromSeconds(6) : TimeSpan.FromMinutes(10));
        using var response = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, timeout.Token);
        response.EnsureSuccessStatusCode();
        var length = response.Content.Headers.ContentLength;
        if (asset.Size > 0 && length.HasValue && length != asset.Size)
            throw new InvalidDataException($"下载的安装包长度不匹配：{asset.Name}。");

        var total = asset.Size > 0 ? asset.Size : length ?? -1;
        var partial = destination + "." + Guid.NewGuid().ToString("N") + ".part";
        try
        {
            using var sha256 = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            await using var source = await response.Content.ReadAsStreamAsync(timeout.Token);
            long received = 0;
            await using (var file = new FileStream(partial, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                var buffer = new byte[81920];
                while (true)
                {
                    // ResponseHeadersRead needs a separate timeout for stalled bodies.
                    timeout.CancelAfter(TimeSpan.FromSeconds(mirror ? 10 : 60));
                    var read = await source.ReadAsync(buffer, timeout.Token);
                    if (read == 0) break;
                    received += read;
                    if (total > 0 && received > total)
                        throw new InvalidDataException($"下载的安装包长度不匹配：{asset.Name}。");
                    await file.WriteAsync(buffer.AsMemory(0, read), cancel);
                    sha256.AppendData(buffer, 0, read);
                    progress.Report((received, total));
                }
            }

            if (total > 0 && received != total)
                throw new InvalidDataException($"下载的安装包不完整：{asset.Name}。");
            const string prefix = "sha256:";
            if (asset.Digest?.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) == true
                && !Convert.ToHexStringLower(sha256.GetHashAndReset()).Equals(asset.Digest[prefix.Length..], StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("下载的安装包校验失败。");

            cancel.ThrowIfCancellationRequested();
            File.Move(partial, destination, overwrite: true);
        }
        catch (OperationCanceledException ex) when (!cancel.IsCancellationRequested)
        {
            throw new HttpRequestException($"下载超时：{asset.Name}。", ex);
        }
        finally
        {
            File.Delete(partial);
        }
    }

    public void Dispose() => _http.Dispose();
}

internal sealed class ReleaseInfo
{
    [JsonPropertyName("tag_name")] public string TagName { get; set; } = "";
    [JsonPropertyName("html_url")] public string HtmlUrl { get; set; } = "";
    [JsonPropertyName("body")] public string? Body { get; set; }
    [JsonPropertyName("draft")] public bool Draft { get; set; }
    [JsonPropertyName("prerelease")] public bool Prerelease { get; set; }
    [JsonPropertyName("assets")] public List<ReleaseAsset> Assets { get; set; } = [];

    [JsonIgnore]
    public Version? Version => System.Version.TryParse(TagName.TrimStart('v'), out var v) ? v : null;

    [JsonIgnore]
    public string VersionText => TagName.TrimStart('v');
}

internal sealed class ReleaseAsset
{
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("browser_download_url")] public string DownloadUrl { get; set; } = "";
    [JsonPropertyName("size")] public long Size { get; set; }
    /// <summary>"sha256:&lt;hex&gt;", published by GitHub for release assets.</summary>
    [JsonPropertyName("digest")] public string? Digest { get; set; }
}

[JsonSerializable(typeof(List<ReleaseInfo>))]
internal sealed partial class UpdateJson : JsonSerializerContext;
