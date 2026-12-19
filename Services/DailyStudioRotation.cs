using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace StudioCollections;

// One local-server-day snapshot for every user. Persisted outside versioned plugin folders.
public sealed class DailyStudioColor
{
    public string Bg { get; set; } = "";
    public string Shadow { get; set; } = "";
}

public sealed class DailyStudioSnapshot
{
    public string Day { get; set; } = "";
    public string Revision { get; set; } = "";
    public DateTime GeneratedAtUtc { get; set; }
    public List<Guid> Order { get; set; } = new();
    public List<DailyStudioColor> Palette { get; set; } = new();
}

public static class DailyStudioRotation
{
    private static readonly object Gate = new();
    private static DailyStudioSnapshot? _current;
    private const int MaximumGroups = 200;

    private static string SnapshotPath => Path.Combine(Plugin.MediaRoot, "daily-studios.json");
    private static string Today => DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    public static DailyStudioSnapshot Current(bool force = false, ILogger? logger = null)
    {
        lock (Gate)
        {
            if (Plugin.Instance is null || string.IsNullOrWhiteSpace(Plugin.MediaRoot))
                throw new InvalidOperationException("Studio Collections has not initialized its data directory.");
            var today = Today;
            if (!force && !string.IsNullOrEmpty(_current?.Revision)) return _current;
            // Preserve a daily result across server restarts, and midnight; only the
            // scheduled task rotates a valid snapshot.
            if (_current is null && System.IO.File.Exists(SnapshotPath))
            {
                try
                {
                    var data = JsonSerializer.Deserialize<DailyStudioSnapshot>(System.IO.File.ReadAllText(SnapshotPath));
                    if (data != null && data.Order != null && data.Order.Distinct().Count() == data.Order.Count && data.Palette?.Count == MaximumGroups && data.Palette.All(color => color != null && !string.IsNullOrEmpty(color.Bg) && !string.IsNullOrEmpty(color.Shadow)))
                    {
                        _current = data;
                        if (!force && !string.IsNullOrEmpty(data.Revision)) return data;
                    }
                }
                catch (Exception ex) { logger?.LogWarning(ex, "Studio Collections: cannot restore daily rotation; regenerating."); }
            }
            var groups = (Plugin.Instance?.Configuration.Groups ?? new List<Group>()).ToArray();
            var previous = _current;
            var ordered = groups.OrderBy(g => g.Order).ThenBy(g => g.Id).Select(g => g.Id).Distinct().ToList();
            var seed = RandomNumberGenerator.GetInt32(int.MaxValue);
            var random = new Random(seed);
            for (var i = ordered.Count - 1; i > 0; i--)
            {
                var j = random.Next(i + 1);
                (ordered[i], ordered[j]) = (ordered[j], ordered[i]);
            }
            // Do not repeat the visible sequence when there are at least two visible groups.
            var visible = groups.Where(g => g.Visible).Select(g => g.Id).ToHashSet();
            if (previous != null && visible.Count > 1)
            {
                var oldVisible = previous.Order.Where(visible.Contains)
                    .Concat(groups.OrderBy(g => g.Order).Select(g => g.Id)
                        .Where(id => visible.Contains(id) && !previous.Order.Contains(id)));
                if (ordered.Where(visible.Contains).SequenceEqual(oldVisible))
                {
                    var first = ordered.FindIndex(visible.Contains);
                    var second = ordered.FindIndex(first + 1, visible.Contains);
                    (ordered[first], ordered[second]) = (ordered[second], ordered[first]);
                }
            }

            // Rotate the base hue substantially from the previous first card.
            var hueOffset = random.Next(360);
            var priorHue = System.Text.RegularExpressions.Regex.Match(previous?.Palette.FirstOrDefault()?.Bg ?? "", @"hsla\((\d+),");
            if (priorHue.Success && int.TryParse(priorHue.Groups[1].Value, out var oldHue))
                hueOffset = (oldHue + random.Next(70, 291)) % 360;
            var palette = new List<DailyStudioColor>(MaximumGroups);
            for (var i = 0; i < MaximumGroups; i++)
            {
                // The golden-angle spacing keeps neighboring auto colors far apart.
                // The hue offset and slight jitter change once per day on the server.
                var hue = (int)Math.Round((hueOffset + i * 137.507764 + random.Next(-9, 10)) % 360);
                hue = (hue + 360) % 360;
                var cool = hue >= 200 && hue <= 280;
                var warm = hue < 45 || hue > 300;
                var saturation = cool ? 55 : warm ? 65 : 50;
                palette.Add(new DailyStudioColor {
                    Bg = $"linear-gradient(145deg, hsla({hue}, {saturation}%, 14%, 0.97), hsla({hue}, {saturation-10}%, 9%, 0.98), hsla({(hue+25)%360}, {saturation-15}%, 6%, 1))",
                    Shadow = $"hsla({hue}, {saturation+10}%, 35%, 0.40)"
                });
            }
            var snapshot = new DailyStudioSnapshot { Day = today, Revision = Guid.NewGuid().ToString("N"), GeneratedAtUtc = DateTime.UtcNow, Order = ordered, Palette = palette };
            _current = snapshot;
            try
            {
                Directory.CreateDirectory(Plugin.MediaRoot);
                var temp = SnapshotPath + "." + Guid.NewGuid().ToString("N") + ".tmp";
                try
                {
                    System.IO.File.WriteAllText(temp, JsonSerializer.Serialize(snapshot));
                    System.IO.File.Move(temp, SnapshotPath, true);
                }
                finally { if (System.IO.File.Exists(temp)) System.IO.File.Delete(temp); }
            }
            catch (Exception ex) { logger?.LogWarning(ex, "Studio Collections: rotation could not be persisted; using the in-memory state."); }
            return snapshot;
        }
    }
}

