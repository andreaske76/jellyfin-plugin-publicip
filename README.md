# Public IP + Reverse DNS Jellyfin Plugin

## What it does
- Shows the server’s external/public IP address in the Jellyfin dashboard.
- Resolves the reverse‑DNS hostname for that IP (if available).
- Provides a tiny JSON endpoint (`/PublicIp/info`) used by the embedded HTML page.

## Prerequisites
- Jellyfin **10.x** (or any version that runs on **.NET 6**).
- .NET **6 SDK** installed (`dotnet --version` should print `6.x`).
- For Docker users: the container must have outbound network access to the public IP service.

## Building the plugin
```bash
# Clone the repo (or use your existing clone)
git clone https://github.com/andreas/jellyfin-plugin-publicip.git
cd jellyfin-plugin-publicip

# Build and publish (creates the DLL + embedded HTML)
# Requires the .NET 6 SDK
dotnet publish -c Release -o out

# For specific architectures (e.g., x86):
dotnet publish -c Release -o out -r win-x86
```
The `out/` folder now contains `PublicIpPlugin.dll` (and the embedded HTML) ready to be dropped into Jellyfin's plugins directory.

## Installation into Jellyfin
1. Locate Jellyfin's plugin folder:
   - **Linux**: `/opt/jellyfin/plugins/` or `$JELLYFIN_DATA/plugins/`
   - **macOS**: `/usr/local/jellyfin/plugins/`
   - **Docker**: mount a volume to `/config/plugins/`
2. Create a subdirectory named `PublicIpPlugin` (or similar) in the plugins folder:
   ```
   plugins/
   └── PublicIpPlugin/
       └── PublicIpPlugin.dll
   ```
3. Copy `PublicIpPlugin.dll` from the `out/` folder into the newly created subdirectory.
4. Restart Jellyfin.
5. Open the dashboard → **Plugins → Public IP + Reverse DNS** (or the page under *Dashboard → Public IP*).

## Usage in the UI
The plugin adds a dashboard page that shows:
```
IP: [IP_ADDRESS] / Hostname: example.host.com
```
If reverse DNS lookup fails, only the IP is shown.

## CI / GitHub Actions
A simple workflow builds the plugin on every push to `main` and uploads the `out/` folder as an artifact. No manual steps required.

## Development
- To run unit tests (if you add them): `dotnet test`
- Change the IP provider by editing `PublicIpService.cs` (replace the URL).
- Add custom configuration options by extending `PluginConfiguration.cs` and exposing them via the Jellyfin UI.

## License
MIT © Andreas
