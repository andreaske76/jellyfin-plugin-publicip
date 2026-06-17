using System;
using System.Collections.Generic;
using Jellyfin.Plugin.SDK;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace PublicIpPlugin;

public class Plugin : BasePlugin<PluginConfiguration>, IHasWebPages, IHasRoutes
{
    private PublicIpService? _service;
    private ILogger? _logger;

    public override string Name => "Public IP + Reverse DNS";
    public override string Description => "Shows the server’s external IP address and its reverse DNS hostname in the Jellyfin dashboard.";

    public void Load()
    {
        // Create logger for our service
        var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());
        _logger = loggerFactory.CreateLogger<PublicIpService>();
        _service = new PublicIpService(_logger);
    }

    // IHasWebPages – adds a simple page to the Dashboard
    public IEnumerable<PluginPageInfo> GetPages()
    {
        yield return new PluginPageInfo
        {
            Name = "PublicIp",
            EmbeddedResourcePath = GetType().Namespace + ".Resources.publicip.html",
            IsMainPage = false
        };
    }

    // IHasRoutes – expose a tiny JSON endpoint for the UI
    public void RegisterRoutes(IApplicationBuilder app)
    {
        app.MapGet("/PublicIp/info", async ctx =>
        {
            if (_service == null) throw new InvalidOperationException("Service not initialized");
            var info = await _service.GetPublicIpInfoAsync();

            if (info == null)
            {
                ctx.Response.StatusCode = 500;
                await ctx.Response.WriteAsync("{\"error\":\"Unable to retrieve IP\"}");
                return;
            }

            await ctx.Response.WriteAsJsonAsync(new
            {
                ip = info.Value.Ip,
                hostname = info.Value.Hostname
            });
        });
    }
}
