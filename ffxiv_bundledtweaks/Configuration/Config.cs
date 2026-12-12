using Dalamud.Configuration;
using System.Collections.ObjectModel;
using System.Text.Json.Serialization;

namespace ComplexTweaks.Configuration;

public class Config : IPluginConfiguration {
    [JsonIgnore] public const int CURRENT_CONFIG_VERSION = 6;

    public int Version { get; set; } = CURRENT_CONFIG_VERSION;
    public ObservableCollection<string> EnabledTweaks = [];
    public Dictionary<string, object> Tweaks = new(StringComparer.Ordinal); // porting-note(api13): C# 14 collection-expression argument
    public bool ShowDebug;
    public List<TweakRepo> Repos = [];
}
