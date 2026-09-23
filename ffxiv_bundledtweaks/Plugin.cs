using clib;
using Dalamud.Plugin;
using FFXIVClientStructs.FFXIV.Client.Game.Event;
using System.Threading;
using System.Threading.Tasks;

namespace ComplexTweaks;

// porting-note(api13): IAsyncDalamudPlugin is API15-only. The TC build is a synchronous
// IDalamudPlugin (same bootstrap shape as TC's YesAlready/Questionable): the constructor does what
// LoadAsync did and starts tweak initialisation without blocking the loader; Dispose blocks on
// clib's async disposal (CLibMain.Dispose awaits Svc.DisposeAsync).
public sealed class Plugin : IDalamudPlugin {
    public Plugin(IDalamudPluginInterface dalamud) {
        CLibMain.Init(dalamud, this, CLibModule.Automation);

        ICommandManager.Get().AddHandler("/cbt", new(OnCommand) { HelpMessage = $"Opens the {dalamud.Manifest.Name} menu" });
        TweakService.Get().InitializeTweaksAsync(CancellationToken.None).ContinueWith(
            t => IPluginLog.Get().Error(t.Exception!, "Tweak initialisation failed"),
            TaskContinuationOptions.OnlyOnFaulted);
    }

    public void Dispose() {
        ICommandManager.Get().RemoveHandler("/cbt");
        ConfigService.Get().Save();
        CLibMain.Dispose();
    }

    private void OnCommand(string command, string args) {
        if (args.Length == 0)
            WindowsService.Get().ToggleMain();
        else {
            var arguments = args.Split(' ');
            var subcommand = arguments[0];
            var @params = arguments.Skip(1).ToArray();
            var cfg = ConfigService.Get().Config;
            switch (subcommand) {
                case string cmd when cmd.StartsWith('d') && !cmd.EqualsIgnoreCase("disable"):
                    WindowsService.Get().ToggleDebug();
                    break;
                case "enable":
                    if (TweakService.Get().Tweaks.FirstOrDefault(t => t.InternalName == @params[0]) is { } tweak && !cfg.EnabledTweaks.Contains(tweak.InternalName) && (!tweak.IsDebug || cfg.ShowDebug))
                        cfg.EnabledTweaks.Add(tweak.InternalName);
                    break;
                case "disable":
                    cfg.EnabledTweaks.Remove(@params[0]);
                    break;
                case "toggle":
                    if (cfg.EnabledTweaks.Contains(@params[0]))
                        cfg.EnabledTweaks.Remove(@params[0]);
                    else
                        cfg.EnabledTweaks.Add(@params[0]);
                    break;
                case "stop":
                    Svc.Automation.Stop();
                    foreach (var t in TweakService.Get().Tweaks)
                        t.StopAutomation();
                    foreach (var t in TweakService.Get().Tweaks.OfType<ARTweak>())
                        t.AutoRetainer.FinishCharacterPostProcess();
                    break;
                case "leave":
                    EventFramework.LeaveCurrentContent(true);
                    break;
            }
        }
    }
}
