using FFXIVClientStructs.FFXIV.Client.Graphics.Render;

namespace ComplexTweaks.Tweaks;

public partial class CommandsConfiguration {
    [BoolConfig(Label = "/norender")]
    public bool DisableRender = false;
}

public partial class Commands : Tweak<CommandsConfiguration> {
    [CommandHandler("/norender", "Toggle 3D rendering", nameof(Config.DisableRender))]
    // TODO(api13): Render.Manager.Is3DRenderingDisabled is absent from FFXIVClientStructs 6966 (game-7.5 field).
    internal unsafe void OnCommmandNoRender(string command, string arguments) => ModuleMessage("/norender is not available on this client version.");
}
