using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace StudioCollections;

[ApiController, Route("StudioCollections")]
public sealed partial class StudiosController(ILogger<StudiosController> logger) : ControllerBase
{
    private static readonly object Gate = new();
    private static Plugin P => Plugin.Instance!;

    [HttpGet("script"), AllowAnonymous]
    public IActionResult Script() => File(typeof(Plugin).Assembly.GetManifestResourceStream("StudioCollections.studio.js")!, "text/javascript");

    private static Group Normalize(Group source) => new()
    {
        Id = source.Id,
        Name = source.Name,
        StudioIds = source.StudioIds.ToList(),
        Visible = source.Visible,
        Order = source.Order,
        Logo = source.Logo,
        Video = source.Video,
        Preset = string.IsNullOrEmpty(source.Preset) ? StudioPresets.Resolve(source.Name) : source.Preset,
        LogoMode = string.IsNullOrEmpty(source.LogoMode) ? (string.IsNullOrEmpty(source.Logo) ? "default" : "url") : source.LogoMode,
        VideoMode = string.IsNullOrEmpty(source.VideoMode) ? (string.IsNullOrEmpty(source.Video) ? "default" : "url") : source.VideoMode
    };

    private static Group[] OrderedGroups(Config config, DailyStudioSnapshot snapshot)
    {
        var groups = config.Groups.Where(group => group.Visible).Select(Normalize);
        if (!config.RandomOrder) return groups.OrderBy(group => group.Order).ToArray();
        var ranking = snapshot.Order.Select((id, i) => (id, i)).ToDictionary(x => x.id, x => x.i);
        return groups.OrderBy(group => ranking.GetValueOrDefault(group.Id, int.MaxValue))
            .ThenBy(group => group.Order).ToArray();
    }

    // One coherent snapshot: groups, settings, order and only the colors actually needed.
    [HttpGet("home"), Authorize]
    public IActionResult Home()
    {
        lock (Gate)
        {
            var config = P.Configuration;
            var snapshot = DailyStudioRotation.Current(logger: logger);
            var groups = OrderedGroups(config, snapshot);
            Response.Headers["Cache-Control"] = "no-store";
            return Ok(new { groups, settings = Settings.From(config), revision = snapshot.Revision,
                palette = snapshot.Palette.Take(groups.Length).ToArray() });
        }
    }

    // Retained for native group navigation and existing integrations.
    [HttpGet("groups"), Authorize]
    public IActionResult Groups()
    {
        lock (Gate) return Ok(OrderedGroups(P.Configuration, DailyStudioRotation.Current(logger: logger)));
    }

    [HttpGet("daily"), Authorize]
    public IActionResult Daily()
    {
        var snapshot = DailyStudioRotation.Current(logger: logger);
        Response.Headers["Cache-Control"] = "no-store";
        return Ok(new { day = snapshot.Day, revision = snapshot.Revision, generatedAtUtc = snapshot.GeneratedAtUtc,
            order = snapshot.Order, palette = snapshot.Palette });
    }

    [HttpGet("daily/status"), Authorize]
    public IActionResult DailyStatus()
    {
        Response.Headers["Cache-Control"] = "no-store";
        var snapshot = DailyStudioRotation.Current(logger: logger);
        return Ok(new { day = snapshot.Day, revision = snapshot.Revision, generatedAtUtc = snapshot.GeneratedAtUtc });
    }

    [HttpGet("admin/groups"), Authorize(Policy = "RequiresElevation")]
    public IActionResult All()
    {
        lock (Gate) return Ok(P.Configuration.Groups.Select(Normalize).OrderBy(group => group.Order).ToArray());
    }

    public sealed class Settings
    {
        public string SectionTitle { get; set; } = "Studios";
        public string VideoDevices { get; set; } = "desktop";
        public int HoverDelayMs { get; set; } = 180;
        public bool ShowCounts { get; set; }
        public bool HideEmptyGroups { get; set; }
        public bool RandomOrder { get; set; }

        public static Settings From(Config config) => new()
        {
            SectionTitle = config.SectionTitle, VideoDevices = config.VideoDevices,
            HoverDelayMs = config.HoverDelayMs, ShowCounts = config.ShowCounts,
            HideEmptyGroups = config.HideEmptyGroups, RandomOrder = config.RandomOrder
        };

        public bool IsValid() => !string.IsNullOrWhiteSpace(SectionTitle) && SectionTitle.Length <= 100
            && VideoDevices is ("desktop" or "all" or "none") && HoverDelayMs is >= 0 and <= 5000;

        public void Apply(Config config)
        {
            config.SectionTitle = SectionTitle.Trim();
            config.VideoDevices = VideoDevices;
            config.HoverDelayMs = HoverDelayMs;
            config.ShowCounts = ShowCounts;
            config.HideEmptyGroups = HideEmptyGroups;
            config.RandomOrder = RandomOrder;
        }
    }

    public sealed class ConfigurationPayload
    {
        public Settings? Settings { get; set; }
        public List<Group>? Groups { get; set; }
    }

    [HttpPut("admin/configuration"), Authorize(Policy = "RequiresElevation")]
    public IActionResult SaveConfiguration([FromBody] ConfigurationPayload payload)
    {
        if (payload?.Settings is not { } settings || !settings.IsValid() || !ValidGroups(payload.Groups))
            return BadRequest("Configuration invalide.");
        lock (Gate)
        {
            var config = P.Configuration;
            config.Groups = PrepareGroups(payload.Groups!);
            settings.Apply(config);
            P.UpdateConfiguration(config);
        }
        return Ok();
    }

    [HttpPut("admin/groups"), Authorize(Policy = "RequiresElevation")]
    public IActionResult Save([FromBody] List<Group> groups)
    {
        if (!ValidGroups(groups)) return BadRequest();
        lock (Gate)
        {
            var config = P.Configuration;
            config.Groups = PrepareGroups(groups);
            P.UpdateConfiguration(config);
        }
        return Ok();
    }

    private static List<Group> PrepareGroups(IEnumerable<Group> groups) => groups.Select(group =>
    {
        var normalized = Normalize(group);
        normalized.StudioIds = normalized.StudioIds.Distinct().ToList();
        return normalized;
    }).ToList();

    private static bool ValidGroups(List<Group>? groups) => groups != null && groups.Count <= 200
        && groups.All(group => group != null && group.StudioIds != null && group.Id != Guid.Empty
            && !string.IsNullOrWhiteSpace(group.Name) && group.Name.Length <= 120
            && group.StudioIds.Count is > 0 and <= 100 && !group.StudioIds.Contains(Guid.Empty)
            && Safe(group.Logo) && Safe(group.Video) && ValidMedia(group))
        && groups.Select(group => group.Id).Distinct().Count() == groups.Count;

    [HttpGet("settings"), Authorize]
    public IActionResult GetSettings()
    {
        lock (Gate) return Ok(Settings.From(P.Configuration));
    }

    [HttpPut("admin/settings"), Authorize(Policy = "RequiresElevation")]
    public IActionResult SetSettings([FromBody] Settings settings)
    {
        if (settings == null || !settings.IsValid()) return BadRequest();
        lock (Gate)
        {
            var config = P.Configuration;
            settings.Apply(config);
            P.UpdateConfiguration(config);
        }
        return Ok();
    }

    [HttpGet("presets"), Authorize]
    public IActionResult PresetIndex() => Ok(StudioPresets.Names.OrderBy(name => name).ToArray());

    [HttpGet("presets/catalog"), Authorize]
    public IActionResult PresetCatalog() => Ok(new
    {
        names = StudioPresets.Names,
        aliases = StudioPresets.CatalogAliases.Select(pair => new { key = pair.Key, preset = pair.Preset }).ToArray()
    });

    private static bool ValidMedia(Group group) =>
        (string.IsNullOrEmpty(group.Preset) || StudioPresets.Contains(group.Preset))
        && new[] { group.LogoMode, group.VideoMode }.All(mode => mode is "" or "default" or "local" or "url" or "none");

    private static bool Safe(string? value) => string.IsNullOrEmpty(value) ||
        (value.Length < 2048 && Uri.TryCreate(value, UriKind.Absolute, out var uri)
            && uri.Scheme == "https" && string.IsNullOrEmpty(uri.UserInfo));
}
