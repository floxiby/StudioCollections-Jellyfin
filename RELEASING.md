# Release procedure / Procédure de publication

The repository at https://github.com/floxiby/StudioCollections-Jellyfin is public. Do not redistribute proprietary studio logos or hover videos without appropriate rights.

1. Build on Windows with .NET 10: `dotnet restore; dotnet build -c Release`. For a public build, **do not create `presets/`**; all external media can be configured locally by users.
2. Run the tests documented in Tests/README.md. Only after explicit validation, test the DLL on Jellyfin 12.4 with JavaScript Injector enabled, including user-specific library access, admin permissions, native group navigation, backup and video playback.
3. Run `./Publish-Repository.ps1` from PowerShell. This creates `repository/StudioCollections-<version>.zip` and `repository/manifest.json` with the MD5 checksum of the exact ZIP.
4. Create a GitHub Release tagged `v<version-majeure.mineure.correctif>`, and upload **that exact** ZIP. Avoid rebuilding it after computing the checksum.
5. Copy `repository/manifest.json` to the root `manifest.json` of the default `main` branch, then push. `imageUrl` points to the root `thumb.png`.
6. Confirm the release ZIP URL and image URL return HTTP 200 without authentication. Add `https://raw.githubusercontent.com/floxiby/StudioCollections-Jellyfin/main/manifest.json` under Jellyfin > Dashboard > Plugins > Repositories. Restart Jellyfin or refresh the catalog if necessary.
7. Verify catalog installation and the plugin's native page. Existing sideloaded installations may need a reinstall via the repository to resolve repository-related fields reliably. Back up `StudioCollectionsMedia` and XML configuration first.

**French:** Construire sans médias tiers, tester sur Jellyfin 12.4, lancer `Publish-Repository.ps1`, publier l'archive ZIP sous le tag `v<version-majeure.mineure.correctif>`, envoyer `manifest.json` à la racine du dépôt, puis ajouter son URL raw dans les dépôts Jellyfin. Ne pas redistribuer les logos/vidéos tiers sans les droits nécessaires.
