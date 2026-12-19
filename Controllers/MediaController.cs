using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace StudioCollections;

public sealed partial class StudiosController
{
    private static readonly string[] LogoExtensions = { ".png", ".jpg", ".webp" };
    private static readonly string[] VideoExtensions = { ".mp4", ".webm" };

    [HttpGet("preset/{name}/{kind}"), AllowAnonymous]
    public IActionResult Preset(string name, string kind)
    {
        if (!StudioPresets.Contains(name) || kind is not ("logo" or "video")) return NotFound();
        var ext = kind == "logo" ? "webp" : "mp4";
        var filename = name + "." + ext;
        var mime = kind == "logo" ? "image/webp" : "video/mp4";
        foreach (var folder in StudioPresets.Folders())
        {
            var path = Path.Combine(folder, filename);
            if (!System.IO.File.Exists(path)) continue;
            Response.Headers["X-Content-Type-Options"] = "nosniff";
            return PhysicalFile(path, mime, enableRangeProcessing: true);
        }
        var stream = typeof(Plugin).Assembly.GetManifestResourceStream($"StudioCollections.presets.{name}.{ext}");
        if (stream == null) return NotFound();
        Response.Headers["X-Content-Type-Options"] = "nosniff";
        return File(stream, mime, enableRangeProcessing: true);
    }

    [HttpGet("admin/preset-diagnostics"), Authorize(Policy = "RequiresElevation")]
    public IActionResult PresetDiagnostics() => Ok(new
    {
        paths = StudioPresets.Folders().Select(folder => new
        {
            directory = folder, exists = Directory.Exists(folder),
            files = StudioPresets.Names.OrderBy(name => name).SelectMany(name => new[] { name + ".webp", name + ".mp4" })
                .Where(name => System.IO.File.Exists(Path.Combine(folder, name))).ToArray()
        }).ToArray(),
        expectedNames = StudioPresets.Names.OrderBy(name => name).ToArray()
    });

    [HttpGet("media/{id:guid}/{kind}"), AllowAnonymous]
    public IActionResult Media(Guid id, string kind)
    {
        if (kind is not ("logo" or "video")) return NotFound();
        var dir = Path.Combine(Plugin.MediaRoot, id.ToString("N"));
        if (!Directory.Exists(dir)) return NotFound();
        var file = Directory.EnumerateFiles(dir, kind + ".*").FirstOrDefault(path =>
            (kind == "logo" ? LogoExtensions : VideoExtensions).Contains(Path.GetExtension(path)));
        if (file == null) return NotFound();
        var mime = Path.GetExtension(file) switch
        {
            ".png" => "image/png", ".jpg" => "image/jpeg", ".webp" => "image/webp",
            ".mp4" => "video/mp4", ".webm" => "video/webm", _ => "application/octet-stream"
        };
        Response.Headers["X-Content-Type-Options"] = "nosniff";
        return PhysicalFile(file, mime, enableRangeProcessing: true);
    }

    [HttpPost("admin/media/{id:guid}/{kind}"), Authorize(Policy = "RequiresElevation"),
        RequestSizeLimit(105000000), RequestFormLimits(MultipartBodyLengthLimit = 105000000)]
    public async Task<IActionResult> Upload(Guid id, string kind, [FromForm] IFormFile file, CancellationToken cancellationToken)
    {
        if (id == Guid.Empty || file == null || kind is not ("logo" or "video")) return BadRequest();
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (ext == ".jpeg") ext = ".jpg";
        if (file.Length == 0 || file.Length > (kind == "logo" ? 10000000 : 100000000)
            || !(kind == "logo" ? LogoExtensions : VideoExtensions).Contains(ext)) return BadRequest("Format ou taille invalide");

        var dir = Path.Combine(Plugin.MediaRoot, id.ToString("N"));
        var temp = Path.Combine(dir, Guid.NewGuid().ToString("N") + ".tmp");
        try
        {
            await using var input = file.OpenReadStream();
            var header = new byte[(int)Math.Min(file.Length, 12)];
            await input.ReadExactlyAsync(header, cancellationToken);
            if (!MediaValidation.IsSupported(ext, header)) return BadRequest("Le contenu ne correspond pas au format annoncé.");
            Directory.CreateDirectory(dir);
            await using (var output = System.IO.File.Create(temp))
            {
                await output.WriteAsync(header, cancellationToken);
                await input.CopyToAsync(output, cancellationToken);
            }
            cancellationToken.ThrowIfCancellationRequested();
            lock (Gate)
            {
                var target = Path.Combine(dir, kind + ext);
                System.IO.File.Move(temp, target, true);
                foreach (var old in Directory.EnumerateFiles(dir, kind + ".*"))
                    if (old != target) System.IO.File.Delete(old);
            }
            return Ok(new { id, kind, size = file.Length });
        }
        catch (IOException) { return StatusCode(500, "Erreur de stockage du média"); }
        catch (UnauthorizedAccessException) { return StatusCode(500, "Accès au stockage refusé"); }
        finally
        {
            try { if (System.IO.File.Exists(temp)) System.IO.File.Delete(temp); }
            catch (IOException) { /* Do not mask an original upload error. */ }
            catch (UnauthorizedAccessException) { }
        }
    }
}
