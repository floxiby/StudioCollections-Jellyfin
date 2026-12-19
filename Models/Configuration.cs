using MediaBrowser.Model.Plugins;

namespace StudioCollections;

public sealed class Group
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public List<Guid> StudioIds { get; set; } = new();
    public bool Visible { get; set; } = true;
    public int Order { get; set; }
    public string Logo { get; set; } = "";
    public string Video { get; set; } = "";
    public string Preset { get; set; } = "";
    public string LogoMode { get; set; } = "";
    public string VideoMode { get; set; } = "";
}

public sealed class Config : BasePluginConfiguration
{
    public string SectionTitle { get; set; } = "Studios";
    public string VideoDevices { get; set; } = "desktop";
    public int HoverDelayMs { get; set; } = 180;
    public bool ShowCounts { get; set; }
    public bool HideEmptyGroups { get; set; }
    public bool RandomOrder { get; set; }
    public List<Group> Groups { get; set; } = new();
}
