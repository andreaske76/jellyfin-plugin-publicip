using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace PublicIpPlugin.Api;

[ApiController]
[Route("PublicIp")]
public class PublicIpController : ControllerBase
{
    private readonly ILogger<PublicIpController> _logger;

    public PublicIpController(ILogger<PublicIpController> logger)
    {
        _logger = logger;
    }

    [HttpGet("info")]
    public async Task<ActionResult> GetPublicIpInfo()
    {
        try
        {
            var plugin = PublicIpPlugin.Plugin.Instance;
            if (plugin == null)
            {
                return StatusCode(500, new { error = "Plugin not loaded" });
            }

            var service = plugin.GetService();
            var info = await service.GetPublicIpInfoAsync();

            if (info == null)
            {
                return StatusCode(500, new { error = "Unable to retrieve IP" });
            }

            return Ok(new
            {
                ip = info.Value.Ip,
                hostname = info.Value.Hostname
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving public IP info");
            return StatusCode(500, new { error = "Internal server error" });
        }
    }
}