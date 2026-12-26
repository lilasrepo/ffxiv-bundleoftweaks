using System.Collections.Generic;

namespace ComplexTweaks.IPC;

/// <summary>
/// porting-note: TC-only. Plugins that have a TC build on lilasrepo are offered from there; the international builds
/// upstream links to do not load on this client.
/// </summary>
internal static class LilasRepo
{
    internal const string Url = "https://raw.githubusercontent.com/lilasrepo/DalamudPlugins/main/pluginmaster.json";

    /// <summary>InternalNames of the plugins on lilasrepo.</summary>
    private static readonly HashSet<string> Plugins =
    [
        "AntiAfkKick-Dalamud",
        "Artisan",
        "AutoDuty",
        "AutoHook",
        "Automaton",
        "AutoRetainer",
        "BossMod",
        "GatherBuddyReborn",
        "Gearsetter",
        "ICE",
        "Lifestream",
        "MappingTheRealm",
        "NoClippy",
        "NotificationMaster",
        "Orbwalker",
        "PalacePal",
        "PandorasBox",
        "PriceInsight",
        "Questionable",
        "Saucy",
        "SkipCutscene",
        "SomethingNeedDoing",
        "Splatoon",
        "Stylist",
        "TextAdvance",
        "vnavmesh",
        "WrathCombo",
        "YesAlready",
    ];

    internal static bool Has(string internalName) => Plugins.Contains(internalName);

    /// <summary>The repository to offer for a plugin: lilasrepo if it is there, else upstream's.</summary>
    internal static string? Redirect(string internalName, string? upstreamUrl) => Has(internalName) ? Url : upstreamUrl;
}
