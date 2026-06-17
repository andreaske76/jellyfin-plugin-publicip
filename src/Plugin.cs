using System;
using System.Collections.Generic;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Model.Plugins;
using MediaBrowser.Model.Serialization;

namespace PublicIpPlugin;

public class Plugin : BasePlugin<PluginConfiguration>, IHasWebPages
{
    private PublicIpService? _service;

    public Plugin(IApplicationPaths applicationPaths, IXmlSerializer xmlSerializer)
        : base(applicationPaths, xmlSerializer)
    {
        Instance = this;
        
        // Initialize the service - logger will be created by Jellyfin's DI
        _service = new PublicIpService(null!);
    }

    public override string Name => "Public IP + Reverse DNS";
    
    public override string Description => "Shows the server’s external IP address and its reverse DNS hostname in the Jellyfin dashboard.";
    
    public override Guid Id => Guid.Parse("5e57e530-889e-4ffb-b240-94e898d6d8f1");

    public static Plugin? Instance { get; private set; }

    public IEnumerable<PluginPageInfo> GetPages()
    {
        yield return new PluginPageInfo
        {
            Name = "PublicIp",
            EmbeddedResourcePath = GetType().Namespace + ".Resources.publicip.html"
        };
    }

    public PublicIpService GetService()
    {
        return _service ?? throw new InvalidOperationException("Service not initialized");
    }
}
