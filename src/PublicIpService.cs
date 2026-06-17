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
        Timeout = TimeSpan.FromSeconds(10)
    };

    private readonly ILogger<PublicIpService>? _log;

    public PublicIpService(ILogger<PublicIpService>? log) => _log = log;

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

        // 2️⃣  Resolve reverse DNS with multiple fallback methods and comprehensive approach
        string? host = null;
        Exception? lastException = null;
        
        // Primary method: Direct async reverse DNS lookup
        try
        {
            _log?.LogInformation("Attempting primary reverse DNS lookup for {Ip}", ip);
            var entry = await Dns.GetHostEntryAsync(ip);
            host = entry.HostName;
            _log?.LogInformation("Primary reverse DNS lookup succeeded for {Ip}: {Hostname}", ip, host);
        }
        catch (Exception ex)
        {
            lastException = ex;
            _log?.LogWarning(ex, "Primary reverse DNS lookup failed for {Ip}", ip);
            
            // Secondary method: Synchronous call with timeout handling
            try
            {
                _log?.LogInformation("Attempting secondary reverse DNS lookup for {Ip}", ip);
                // Parse the IP address to ensure it's valid
                IPAddress ipAddress = IPAddress.Parse(ip);
                // Use synchronous method instead of async
                IPHostEntry hostEntry = Dns.GetHostEntry(ipAddress);
                host = hostEntry.HostName;
                _log?.LogInformation("Secondary reverse DNS lookup succeeded for {Ip}: {Hostname}", ip, host);
            }
            catch (Exception ex2)
            {
                lastException = ex2;
                _log?.LogWarning(ex2, "Secondary reverse DNS lookup failed for {Ip}", ip);
                
                // Tertiary method: Another approach using the string version
                try
                {
                    _log?.LogInformation("Attempting tertiary reverse DNS lookup for {Ip}", ip);
                    IPHostEntry hostEntry3 = Dns.GetHostEntry(ip);
                    host = hostEntry3.HostName;
                    _log?.LogInformation("Tertiary reverse DNS lookup succeeded for {Ip}: {Hostname}", ip, host);
                }
                catch (Exception ex3)
                {
                    lastException = ex3;
                    _log?.LogWarning(ex3, "Tertiary reverse DNS lookup failed for {Ip}", ip);
                    
                    // Quaternary method: Try with a small delay to allow DNS propagation
                    try
                    {
                        _log?.LogInformation("Attempting quaternary reverse DNS lookup for {Ip}", ip);
                        await Task.Delay(1000); // Wait 1 second
                        var entry4 = await Dns.GetHostEntryAsync(ip);
                        host = entry4.HostName;
                        _log?.LogInformation("Quaternary reverse DNS lookup succeeded for {Ip}: {Hostname}", ip, host);
                    }
                    catch (Exception ex4)
                    {
                        lastException = ex4;
                        _log?.LogWarning(ex4, "Quaternary reverse DNS lookup failed for {Ip}", ip);
                        
                        // Final method: Try using the system's resolver directly
                        try
                        {
                            _log?.LogInformation("Attempting final reverse DNS lookup for {Ip}", ip);
                            // Using a different approach entirely
                            var addresses = await Dns.GetHostAddressesAsync(ip);
                            if (addresses.Length > 0)
                            {
                                foreach (var addr in addresses)
                                {
                                    if (addr.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork || 
                                        addr.AddressFamily == System.Net.Sockets.AddressFamily.InterNetworkV6)
                                    {
                                        var tempEntry = await Dns.GetHostEntryAsync(addr);
                                        host = tempEntry.HostName;
                                        _log?.LogInformation("Final reverse DNS lookup succeeded for {Ip}: {Hostname}", ip, host);
                                        break;
                                    }
                                }
                            }
                        }
                        catch (Exception ex5)
                        {
                            lastException = ex5;
                            _log?.LogWarning(ex5, "Final reverse DNS lookup failed for {Ip}", ip);
                        }
                    }
                }
            }
        }

        // Log the final status of reverse DNS lookup
        if (host != null)
        {
            _log?.LogInformation("Reverse DNS lookup completed successfully for {Ip}: {Hostname}", ip, host);
        }
        else
        {
            _log?.LogInformation("All reverse DNS lookup methods failed for {Ip}. This is common if the IP has no PTR record. Last error: {Error}", ip, lastException?.Message);
        }

        return (ip, host);
    }
}