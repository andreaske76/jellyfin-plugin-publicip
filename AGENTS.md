# AGENTS.md – Jellyfin Public IP + Reverse DNS Plugin

- **Build command**: `dotnet publish -c Release -o out` – produces the plugin DLL (and embedded HTML) ready for Jellyfin's `plugins/` folder.
- **Run a single test** (if test project added): `dotnet test PublicIpPlugin.Tests`.
- **Dashboard page**: added via `IHasWebPages`; HTML is embedded as `src/Resources/publicip.html`.
- **API endpoint**: `/PublicIp/info` returns JSON `{ ip: "x.x.x.x", hostname: "host.example" }`. UI page calls this relative path.
- **Reverse DNS** is resolved with `Dns.GetHostEntryAsync`; failures are logged but do not abort the request.
- **Docker behavior**: HTTP request to `https://api.ipify.org` exits the container, thus returns the host’s public IP.
- **CI**: GitHub Action `build.yml` builds the DLL on every push and uploads `out/` as an artifact.
- **Manifest fields** in `PublicIpPlugin.csproj` (`PackageId`, `Version`, `RepositoryUrl`, etc.) are required for Jellyfin to display plugin metadata.
- **Logger**: created via `LoggerFactory.Create(builder => builder.AddConsole())` – ensures logs appear in Jellyfin’s log output.
- **Embedded resource**: `<EmbeddedResource Include="src/Resources/publicip.html" />` – required for the page to be served.
- **Configuration placeholder**: `PluginConfiguration` exists for future settings; currently no user‑editable options.
