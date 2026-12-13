using FFXIVClientStructs.FFXIV.Client.UI.Misc;

namespace ComplexTweaks.Tweaks;

public partial class AntiAFK : Tweak {
    public override string Name => "Anti-AFK";
    public override string Description => TcLoc.T("Prevents being kicked for being AFK.");

    // porting-note(api13): upstream hooks InputTimerModule's update through a game-7.4+ signature that is
    // unverified on TC 7.20. The TC build resets the same timers every frame through
    // UIModule.GetInputTimerModule() (FFXIVClientStructs 6966), which is what the pre-HEAD TC tweak did.
    public override void OnEnable() => IFramework.Get().Update += OnUpdate;
    public override void OnDisable() => IFramework.Get().Update -= OnUpdate;

    private unsafe void OnUpdate(IFramework framework)
        => FFXIVClientStructs.FFXIV.Client.UI.UIModule.Instance()->GetInputTimerModule()->ResetAfkTimer();
}
