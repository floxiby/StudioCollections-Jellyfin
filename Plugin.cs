using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Model.Plugins;
using MediaBrowser.Model.Serialization;

namespace StudioCollections;

public sealed class Plugin : BasePlugin<Config>, IHasWebPages
{
    public static string MediaRoot { get; private set; } = "";
    public static Plugin? Instance { get; private set; }

    public Plugin(IApplicationPaths paths, IXmlSerializer serializer) : base(paths, serializer)
    {
        Instance = this;
        MediaRoot = Path.Combine(paths.DataPath, "StudioCollectionsMedia");
    }

    public override string Name => "Studio Collections";
    public override Guid Id => new("73e497d0-5362-4c43-9505-c63f1c1eaa02");
    public IEnumerable<PluginPageInfo> GetPages() => new[]
    {
        new PluginPageInfo { Name = Name, EmbeddedResourcePath = "StudioCollections.config.html" }
    };
}
