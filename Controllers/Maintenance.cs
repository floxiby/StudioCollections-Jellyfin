using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IO.Compression;
using System.Text.Json;

namespace StudioCollections;

public sealed partial class StudiosController
{
    [HttpGet("admin/diagnostics"), Authorize(Policy = "RequiresElevation")]
    public IActionResult Diagnostics()
    {
        lock (Gate)
        {
            var config = P.Configuration;
            return Ok(new
            {
                hssRegistered = HomeScreenSectionsIntegration.Registered,
                hssVersion = HomeScreenSectionsIntegration.DetectedVersion,
                hssSectionId = HomeScreenSectionsIntegration.SectionId,
                lastRotationUtc = DailyStudioRotation.Current(logger: logger).GeneratedAtUtc,
                groups = config.Groups.Count, visibleGroups = config.Groups.Count(g => g.Visible),
                studioIds = config.Groups.SelectMany(g => g.StudioIds).Distinct().Count()
            });
        }
    }

    [HttpGet("admin/backup"), Authorize(Policy = "RequiresElevation")]
    public IActionResult Backup()
    {
        // Snapshot metadata under the configuration lock; never hold it through the ZIP I/O.
        string configuration;
        lock (Gate)
            configuration = JsonSerializer.Serialize(new { schema = 1, settings = Settings.From(P.Configuration), groups = P.Configuration.Groups });

        var path = Path.Combine(Path.GetTempPath(), "studio-collections-" + Guid.NewGuid().ToString("N") + ".zip");
        try
        {
            using (var zip = ZipFile.Open(path, ZipArchiveMode.Create))
            {
                var entry = zip.CreateEntry("configuration.json");
                using (var writer = new StreamWriter(entry.Open())) writer.Write(configuration);
                if (Directory.Exists(Plugin.MediaRoot))
                {
                    foreach (var dir in Directory.EnumerateDirectories(Plugin.MediaRoot))
                    {
                        if (!Guid.TryParse(Path.GetFileName(dir), out var id)) continue;
                        foreach (var file in Directory.EnumerateFiles(dir))
                        {
                            var name = Path.GetFileName(file);
                            if (name is not ("logo.png" or "logo.jpg" or "logo.webp" or "video.mp4" or "video.webm")) continue;
                            // Open with delete sharing: a concurrent media replacement does not block the archive.
                            using var input = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
                            using var output = zip.CreateEntry("media/" + id.ToString("N") + "/" + name, CompressionLevel.NoCompression).Open();
                            input.CopyTo(output);
                        }
                    }
                }
            }
            return File(new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, FileOptions.DeleteOnClose),
                "application/zip", "studio-collections-backup.zip");
        }
        catch
        {
            try { System.IO.File.Delete(path); } catch (IOException) { } catch (UnauthorizedAccessException) { }
            throw;
        }
    }
}
