using System.Net;
using System.Text;
using Core;
using Microsoft.Extensions.Hosting;

namespace GaryBotServer;

public class HTTPServerService(WorkspaceManager workspace) : BackgroundService
{
    //RUN: netsh http add urlacl url=http://+:8080/ user=Everyone
    private const string Prefix = "http://+:8080/";

    protected override async Task ExecuteAsync(CancellationToken stoppingToken) {

        using var listener = new HttpListener();
        listener.Prefixes.Add(Prefix);
        listener.Start();

        Console.WriteLine($"[DownloadServer] Serving {workspace.GetBuildsFolderPath()} at {Prefix}");

        try {
            while (!stoppingToken.IsCancellationRequested) {
                var context = await listener.GetContextAsync().WaitAsync(stoppingToken);
                _ = HandleAsync(context);
            }
        }
        catch (OperationCanceledException) { }
        finally { listener.Stop(); }
    }

    private async Task HandleAsync(HttpListenerContext context) {
        using var response = context.Response;

        string path = Uri.UnescapeDataString(context.Request.Url?.AbsolutePath ?? "/").TrimStart('/');
        if (string.IsNullOrWhiteSpace(path))
        {
            await SendTextAsync(response, HttpStatusCode.OK, "No download specified!");
            return;
        }

        string fullPath = Path.GetFullPath(Path.Combine(workspace.GetBuildsFolderPath(), path));
        if (!fullPath.StartsWith(workspace.GetBuildsFolderPath() + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
        {
            await SendTextAsync(response, HttpStatusCode.Forbidden, "Forbidden");
            return;
        }

        if (!File.Exists(fullPath))
        {
            await SendTextAsync(response, HttpStatusCode.NotFound, "Not found");
            return;
        }

        var file = new FileInfo(fullPath);
        response.StatusCode = (int)HttpStatusCode.OK;
        response.ContentType = "application/octet-stream";
        response.ContentLength64 = file.Length;
        response.AddHeader("Content-Disposition", $"attachment; filename=\"{file.Name}\"");

        await using var stream = File.OpenRead(fullPath);
        await stream.CopyToAsync(response.OutputStream);
    }

    private static async Task SendTextAsync(HttpListenerResponse response, HttpStatusCode status, string text)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(text);
        response.StatusCode = (int)status;
        response.ContentType = "text/plain; charset=utf-8";
        response.ContentLength64 = bytes.Length;
        await response.OutputStream.WriteAsync(bytes);
    }
}