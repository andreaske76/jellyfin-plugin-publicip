using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace PublicIpPlugin;

/// <summary>
/// Retrieves the external IP address and its reverse‑DNS hostname.
/// </summary>
public sealed class PublicIpService
{
    private static readonly HttpClient _http = new HttpClient
    {
        Timeout = TimeSpan.FromSeconds(5)
    };

    private readonly ILogger _log;

    public PublicIpService(ILogger log) => _log = log;

    /// <summary>
    /// Returns (IP, reverse‑DNS name) or null on failure.
    /// </summary>
    public async Task<(string Ip, string? Hostname)?> GetPublicIpInfoAsync()
    {
        // 1️⃣  Get IP from a simple JSON endpoint
        string ip;
        try
        {
            var resp = await _http.GetStringAsync("https://api.ipify.org?format=json");
            ip = System.Text.Json.JsonDocument.Parse(resp).RootElement.GetProperty("ip").GetString()
                 ?? throw new InvalidOperationException("Missing ip field");
        }
        catch (Exception ex)
        {
            _log?.LogError(ex, "Failed to obtain public IP");
            return null;
        }

        // 2️⃣  Resolve reverse DNS (may throw, so guard)
        string? host = null;
        try
        {
            var entry = await Dns.GetHostEntryAsync(ip);
            host = entry.HostName;
        }
        catch (Exception ex)
        {
            _log?.LogWarning(ex, "Reverse DNS lookup failed for {Ip}", ip);
        }

        return (ip, host);
    }
}
