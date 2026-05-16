using System.Net.Http.Headers;
using System.Text.Json;

namespace SyncFolderApp.Mobile.Services;

public sealed class SyncClient
{
    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromMinutes(10) };
    private Uri? _baseUri;

    public void Configure(string? serverUrl, string? token)
    {
        if (string.IsNullOrWhiteSpace(serverUrl))
            throw new InvalidOperationException("Server URL is not configured.");
        if (string.IsNullOrWhiteSpace(token))
            throw new InvalidOperationException("Auth token is not configured.");

        string normalized = serverUrl.TrimEnd('/') + "/";
        _baseUri = new Uri(normalized);
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    private Uri BuildUri(string relative)
    {
        if (_baseUri == null) throw new InvalidOperationException("Call Configure() first.");
        return new Uri(_baseUri, relative);
    }

    public async Task<IReadOnlyList<RemoteFile>> ListAsync(CancellationToken ct = default)
    {
        using var resp = await _http.GetAsync(BuildUri("api/files"), ct);
        resp.EnsureSuccessStatusCode();
        await using var stream = await resp.Content.ReadAsStreamAsync(ct);
        var files = await JsonSerializer.DeserializeAsync<List<RemoteFile>>(stream,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }, ct);
        return files ?? new List<RemoteFile>();
    }

    public async Task UploadAsync(string name, Stream content, CancellationToken ct = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Put, BuildUri($"api/files/{Uri.EscapeDataString(name)}"))
        {
            Content = new StreamContent(content)
        };
        request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
        using var resp = await _http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct);
        resp.EnsureSuccessStatusCode();
    }

    public async Task<Stream> DownloadAsync(string name, CancellationToken ct = default)
    {
        var resp = await _http.GetAsync(BuildUri($"api/files/{Uri.EscapeDataString(name)}"),
            HttpCompletionOption.ResponseHeadersRead, ct);
        resp.EnsureSuccessStatusCode();
        return await resp.Content.ReadAsStreamAsync(ct);
    }

    public async Task DeleteAsync(string name, CancellationToken ct = default)
    {
        using var resp = await _http.DeleteAsync(BuildUri($"api/files/{Uri.EscapeDataString(name)}"), ct);
        resp.EnsureSuccessStatusCode();
    }
}

public sealed class RemoteFile
{
    public string Name { get; set; } = string.Empty;
    public long Size { get; set; }
    public string ModifiedUtc { get; set; } = string.Empty;

    public string SizeDisplay => Size switch
    {
        < 1024 => $"{Size} B",
        < 1024 * 1024 => $"{Size / 1024.0:0.0} KB",
        < 1024L * 1024 * 1024 => $"{Size / (1024.0 * 1024):0.0} MB",
        _ => $"{Size / (1024.0 * 1024 * 1024):0.0} GB"
    };
}
