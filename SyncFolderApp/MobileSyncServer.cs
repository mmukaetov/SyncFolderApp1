using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SyncFolderApp
{
    public sealed class MobileSyncServer : IDisposable
    {
        private readonly HttpListener _listener = new HttpListener();
        private CancellationTokenSource _cts;
        private Task _loopTask;
        private string _rootFolder;
        private string _authToken;

        public bool IsRunning { get; private set; }

        public event Action<string> Log;

        public void Start(string rootFolder, int port, string authToken)
        {
            if (IsRunning) return;
            if (string.IsNullOrWhiteSpace(rootFolder) || !Directory.Exists(rootFolder))
                throw new InvalidOperationException("Sync folder is not configured or does not exist.");
            if (port <= 0 || port > 65535)
                throw new ArgumentOutOfRangeException(nameof(port), "Port must be between 1 and 65535.");
            if (string.IsNullOrWhiteSpace(authToken))
                throw new ArgumentException("Auth token is required.", nameof(authToken));

            _rootFolder = Path.GetFullPath(rootFolder);
            _authToken = authToken;

            _listener.Prefixes.Clear();
            _listener.Prefixes.Add($"http://+:{port}/");
            _listener.Start();

            _cts = new CancellationTokenSource();
            IsRunning = true;
            _loopTask = Task.Run(() => AcceptLoopAsync(_cts.Token));
            Log?.Invoke($"Mobile sync server listening on port {port}.");
        }

        public void Stop()
        {
            if (!IsRunning) return;
            IsRunning = false;
            try { _cts?.Cancel(); } catch { }
            try { _listener.Stop(); } catch { }
            try { _loopTask?.Wait(TimeSpan.FromSeconds(2)); } catch { }
            Log?.Invoke("Mobile sync server stopped.");
        }

        public void Dispose()
        {
            Stop();
            try { _listener.Close(); } catch { }
            _cts?.Dispose();
        }

        private async Task AcceptLoopAsync(CancellationToken token)
        {
            while (!token.IsCancellationRequested && _listener.IsListening)
            {
                HttpListenerContext context;
                try
                {
                    context = await _listener.GetContextAsync().ConfigureAwait(false);
                }
                catch (HttpListenerException) { return; }
                catch (ObjectDisposedException) { return; }

                _ = Task.Run(() => HandleRequestAsync(context));
            }
        }

        private async Task HandleRequestAsync(HttpListenerContext context)
        {
            try
            {
                if (!IsAuthorized(context.Request))
                {
                    await WriteJsonAsync(context.Response, 401, "{\"error\":\"unauthorized\"}");
                    return;
                }

                string path = context.Request.Url.AbsolutePath.Trim('/');
                string method = context.Request.HttpMethod.ToUpperInvariant();

                if (path == "api/files" && method == "GET")
                {
                    await ListFilesAsync(context.Response);
                    return;
                }

                const string filesPrefix = "api/files/";
                if (path.StartsWith(filesPrefix, StringComparison.Ordinal))
                {
                    string name = Uri.UnescapeDataString(path.Substring(filesPrefix.Length));
                    string resolved = ResolveSafePath(name);
                    if (resolved == null)
                    {
                        await WriteJsonAsync(context.Response, 400, "{\"error\":\"invalid filename\"}");
                        return;
                    }

                    switch (method)
                    {
                        case "GET":
                            await DownloadFileAsync(context.Response, resolved);
                            return;
                        case "PUT":
                        case "POST":
                            await UploadFileAsync(context.Request, context.Response, resolved);
                            return;
                        case "DELETE":
                            DeleteFile(context.Response, resolved);
                            return;
                    }
                }

                await WriteJsonAsync(context.Response, 404, "{\"error\":\"not found\"}");
            }
            catch (Exception ex)
            {
                Log?.Invoke($"Request error: {ex.Message}");
                try { await WriteJsonAsync(context.Response, 500, "{\"error\":\"server error\"}"); } catch { }
            }
            finally
            {
                try { context.Response.Close(); } catch { }
            }
        }

        private bool IsAuthorized(HttpListenerRequest request)
        {
            string header = request.Headers["Authorization"];
            if (string.IsNullOrEmpty(header)) return false;
            const string scheme = "Bearer ";
            if (!header.StartsWith(scheme, StringComparison.OrdinalIgnoreCase)) return false;
            string token = header.Substring(scheme.Length).Trim();
            return ConstantTimeEquals(token, _authToken);
        }

        private static bool ConstantTimeEquals(string a, string b)
        {
            if (a == null || b == null || a.Length != b.Length) return false;
            int diff = 0;
            for (int i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
            return diff == 0;
        }

        private string ResolveSafePath(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return null;
            if (name.Contains("..") || name.Contains('/') || name.Contains('\\')) return null;
            foreach (char c in Path.GetInvalidFileNameChars())
                if (name.IndexOf(c) >= 0) return null;

            string combined = Path.GetFullPath(Path.Combine(_rootFolder, name));
            string rootWithSep = _rootFolder.EndsWith(Path.DirectorySeparatorChar.ToString())
                ? _rootFolder
                : _rootFolder + Path.DirectorySeparatorChar;
            if (!combined.StartsWith(rootWithSep, StringComparison.OrdinalIgnoreCase)) return null;
            return combined;
        }

        private async Task ListFilesAsync(HttpListenerResponse response)
        {
            var entries = new List<string>();
            foreach (string file in Directory.GetFiles(_rootFolder))
            {
                var info = new FileInfo(file);
                string name = JsonEscape(info.Name);
                long size = info.Length;
                string modified = info.LastWriteTimeUtc.ToString("o");
                entries.Add($"{{\"name\":\"{name}\",\"size\":{size},\"modifiedUtc\":\"{modified}\"}}");
            }
            string body = "[" + string.Join(",", entries) + "]";
            await WriteJsonAsync(response, 200, body);
        }

        private async Task DownloadFileAsync(HttpListenerResponse response, string path)
        {
            if (!File.Exists(path))
            {
                await WriteJsonAsync(response, 404, "{\"error\":\"file not found\"}");
                return;
            }
            response.StatusCode = 200;
            response.ContentType = "application/octet-stream";
            response.Headers["Content-Disposition"] = $"attachment; filename=\"{Path.GetFileName(path)}\"";
            using (var fs = File.OpenRead(path))
            {
                response.ContentLength64 = fs.Length;
                await fs.CopyToAsync(response.OutputStream).ConfigureAwait(false);
            }
        }

        private async Task UploadFileAsync(HttpListenerRequest request, HttpListenerResponse response, string path)
        {
            string tempPath = path + ".uploading";
            try
            {
                using (var fs = File.Create(tempPath))
                {
                    await request.InputStream.CopyToAsync(fs).ConfigureAwait(false);
                }
                if (File.Exists(path)) File.Delete(path);
                File.Move(tempPath, path);
            }
            catch
            {
                try { if (File.Exists(tempPath)) File.Delete(tempPath); } catch { }
                throw;
            }
            await WriteJsonAsync(response, 200, $"{{\"name\":\"{JsonEscape(Path.GetFileName(path))}\",\"status\":\"saved\"}}");
            Log?.Invoke($"Mobile uploaded: {Path.GetFileName(path)}");
        }

        private void DeleteFile(HttpListenerResponse response, string path)
        {
            if (!File.Exists(path))
            {
                _ = WriteJsonAsync(response, 404, "{\"error\":\"file not found\"}");
                return;
            }
            File.Delete(path);
            _ = WriteJsonAsync(response, 200, "{\"status\":\"deleted\"}");
            Log?.Invoke($"Mobile deleted: {Path.GetFileName(path)}");
        }

        private static async Task WriteJsonAsync(HttpListenerResponse response, int status, string body)
        {
            response.StatusCode = status;
            response.ContentType = "application/json; charset=utf-8";
            byte[] bytes = Encoding.UTF8.GetBytes(body);
            response.ContentLength64 = bytes.Length;
            await response.OutputStream.WriteAsync(bytes, 0, bytes.Length).ConfigureAwait(false);
        }

        private static string JsonEscape(string s)
        {
            var sb = new StringBuilder(s.Length);
            foreach (char c in s)
            {
                switch (c)
                {
                    case '\\': sb.Append("\\\\"); break;
                    case '"': sb.Append("\\\""); break;
                    case '\b': sb.Append("\\b"); break;
                    case '\f': sb.Append("\\f"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    default:
                        if (c < 0x20) sb.Append($"\\u{(int)c:X4}");
                        else sb.Append(c);
                        break;
                }
            }
            return sb.ToString();
        }
    }
}
