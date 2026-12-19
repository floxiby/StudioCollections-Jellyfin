# Studio Collections 1.1.1

**Maintainer: [floxiby](https://github.com/floxiby)** · GPL-3.0-only · Jellyfin 12.4 / .NET 10

[Documentation française](README.fr.md) | [Release history](CHANGELOG.md) | [Security review](SECURITY-REVIEW.md)

Studio Collections adds customizable production-studio groups as a Home Screen Sections section on the Jellyfin web home screen. Combine multiple studio IDs in one card, choose logos and hover videos with automatic gradient colors, and open the native movie/series list. Optional counts and empty-group filtering use the signed-in user's accessible library. Random ordering never changes the saved group order.

## Installation and upgrade (Windows)

Install and enable **Home Screen Sections 3.0.4.0**, its requirements (File Transformation and Plugin Pages), and JavaScript Injector. Install the .NET 10 SDK for building. Extract the source archive, optionally copy your own licensed `presets` directory, then run in PowerShell:

```powershell
dotnet restore
dotnet build -c Release
```

Stop Jellyfin. Back up the previous plugin directory **outside** the plugins directory. Keep the existing XML configuration and `StudioCollectionsMedia` data directory. Copy only `bin/Release/net10.0/Jellyfin.Plugin.StudioCollections.dll`, `meta.json`, `thumb.png` and `icon.png` into a new `StudioCollections_1.1.1.0` directory under the Jellyfin plugins directory (typically `%ProgramData%\Jellyfin\Server\plugins`). Restart Jellyfin and refresh the browser with Ctrl+F5. The plugin registers its loader with JavaScript Injector automatically.


## Required Home Screen Sections integration

In the Home Screen Sections admin section settings, locate **Studio Collections**, enable it if necessary, choose its placement, and save. In Modular Home, enable the new section for each user when user overrides are allowed. Refresh the web client. HSS owns section presence and order; Studio Collections only mounts the custom cards within its registered slot, including lazy-loaded pages. Native HSS item preview can be empty because studio groups are not Jellyfin items; no fake items are created. HSS native card-view settings do not change the custom studio cards. The Studio Collections diagnostics tab reports registration and detected HSS version.

JavaScript Injector remains necessary for the custom renderer and group navigation. No standalone section is rendered without HSS.

## Rotation quotidienne: rotation and video

- JMSFusion-inspired HSL gradients are fully automatic. Previous manual colors are ignored, including on configuration import.
- The native Jellyfin daily rotation task creates a new palette and order on each scheduled (00:01 local time) or manual run. The latest draw persists in `StudioCollectionsMedia/daily-studios.json` until the next execution, even after restart. If the server was offline at the scheduled time, run the task manually or wait for the next trigger.
- If the previous version registered a persisted startup trigger, remove it in Jellyfin's task settings, keeping the daily trigger only.
- Random ordering remains optional; the positional gradient palette always changes. New groups are appended to the shuffle until the next rotation.
- Active web home screens check for a new revision about every 30 seconds. Diagnostics show the last generation timestamp.
- The global hover playback delay is configurable from 0 to 5000 ms (default: 180 ms). Leaving the card cancels pending playback. The delay also applies to the admin preview and is included in backups.

## Configuration

Open Dashboard > Plugins > Studio Collections > Settings. Create groups, select associated studios, choose preset/local/HTTPS media or no media, and configure the hover delay. Reorder groups by dragging or using the arrows. Save changes. General settings control the section title, hover videos and their delay, counts, random order and empty-group filtering. Counts and filtering use native API requests and a short per-user memory cache. API errors do not hide groups.

## Backup and recovery

The Backup tab exports JSON or a ZIP containing saved configuration and local media. Presets and caches are excluded. To restore, back up current data, import `configuration.json` and save, stop Jellyfin, then copy the archive's `media/` contents into `StudioCollectionsMedia` under Jellyfin's DataPath. Restart and verify. ZIP restoration is manual; do not overwrite existing data without a backup.

## Metadata and distribution

The local thumbnail is `thumb.png` (1280 × 720); `meta.json` references it via `imagePath`. The developer is floxiby. A manually installed plugin can still show an empty native catalog description or unknown repository because Jellyfin fetches catalog details from a repository. The source repository is https://github.com/floxiby/StudioCollections-Jellyfin. The generated manifest is not installable until a matching compiled release ZIP is publicly available and its MD5 checksum is recorded. Use `Publish-Repository.ps1` to produce the distributable ZIP and manifest after a clean build. See `RELEASING.md`.

## Security and credits

See SECURITY-REVIEW.md for the previous static review and remaining limitations. Local media URLs are publicly readable; do not upload confidential files. Code is GPL-3.0-only; see LICENSE. Inspired by ParticularFlix-JMSFusion (https://github.com/hebolysouza/ParticularFlix-JMSFusion), including the multi-studio navigation shim. Third-party preset media are never bundled by default. To use media from another project, verify the applicable license and trademark rights before distributing them. Do not publish a binary containing those assets without checking rights. The 1.0.0 build and runtime must be validated on the target server. Preset media are not bundled in the public source and are excluded from clean CI builds.

## Code and assets

This repository contains source code under GPL-3.0-only. It does **not** redistribute third-party studio logos or videos. To use presets with a personal build, copy media you are allowed to use to `presets/` before running `dotnet build`. Build without that folder to obtain a preset-free DLL. Upload your own media through the admin interface. The source references the GPL-licensed ParticularFlix-JMSFusion implementation for compatible multi-studio navigation.
