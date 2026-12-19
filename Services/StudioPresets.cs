namespace StudioCollections;

public static class StudioPresets
{
    public static readonly string[] Names =
    {
        "columbia-pictures", "dc", "disney", "dreamworks-animation", "lucasfilm-ltd", "marvel-studios",
        "netflix", "paramount-pictures", "pixar", "universal", "walt-disney-pictures", "warner-bros-pictures"
    };

    private static readonly (string Key, string Preset)[] Aliases =
    {
        ("marvel", "marvel-studios"), ("dreamworks", "dreamworks-animation"),
        ("lucasfilm", "lucasfilm-ltd"), ("warner", "warner-bros-pictures"),
        ("paramount", "paramount-pictures"), ("columbia", "columbia-pictures"),
        ("walt disney", "walt-disney-pictures"), ("disney", "disney")
    };

    public static IReadOnlyList<(string Key, string Preset)> CatalogAliases => Aliases;

    public static bool Contains(string? name) => Names.Contains(name, StringComparer.Ordinal);

    public static string Resolve(string? name)
    {
        var normalized = name?.ToLowerInvariant() ?? "";
        foreach (var (key, preset) in Aliases)
            if (normalized.Contains(key, StringComparison.Ordinal)) return preset;
        return Contains(normalized) ? normalized : "";
    }

    public static string[] Folders()
    {
        var pluginFolder = Path.GetDirectoryName(typeof(Plugin).Assembly.Location);
        // Preserve all three legacy locations, including the parent of Jellyfin DataPath.
        var dataPath = Path.GetDirectoryName(Plugin.MediaRoot);
        var parentDataPath = dataPath == null ? null : Directory.GetParent(dataPath)?.FullName;
        return new[] { pluginFolder == null ? null : Path.Combine(pluginFolder, "presets"), Path.Combine(Plugin.MediaRoot, "presets"),
            parentDataPath == null ? null : Path.Combine(parentDataPath, "StudioCollectionsMedia", "presets") }
            .Where(folder => !string.IsNullOrEmpty(folder)).Select(folder => folder!)
            .Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
    }
}
