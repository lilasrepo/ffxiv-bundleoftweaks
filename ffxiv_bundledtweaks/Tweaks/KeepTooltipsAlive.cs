using Dalamud.Bindings.ImGui;
using Dalamud.Hooking;
using FFXIVClientStructs.FFXIV.Client.UI;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace ComplexTweaks.Tweaks;

// porting-note(api13): upstream cancels AddonEvent.PreHide (API15-only), which is Dalamud's wrapper around the
// addon's virtual Hide. TC hooks that same virtual function, taken from ItemDetail's own vtable.
public unsafe class KeepTooltipsAlive : Tweak {
    public override string Name => "Keep Tooltips Alive";
    public override string Description => TcLoc.T("Prevents tooltips from closing when you stop hovering the item if you hold ctrl.");

    private Hook<AtkUnitBase.Delegates.Hide>? _hideHook;

    public override void OnEnable() {
        IAddonLifecycle.Get().RegisterListener(AddonEvent.PostSetup, "ItemDetail", OnSetup);
        TryHook(RaptureAtkUnitManager.Instance()->GetAddonByName("ItemDetail"));
    }

    public override void OnDisable() {
        IAddonLifecycle.Get().UnregisterListener(OnSetup);
        _hideHook?.Dispose();
        _hideHook = null;
    }

    private void OnSetup(AddonEvent type, AddonArgs args) => TryHook((AtkUnitBase*)args.Addon.Address);

    private void TryHook(AtkUnitBase* addon) {
        if (addon == null || _hideHook != null) return;
        _hideHook = IGameInteropProvider.Get().HookFromAddress<AtkUnitBase.Delegates.Hide>((nint)addon->VirtualTable->Hide, HideDetour);
        _hideHook.Enable();
    }

    private void HideDetour(AtkUnitBase* thisPtr, bool unkBool, bool callHideCallback, uint setShowHideFlags) {
        // the function may be shared by other addons
        if (ImGui.GetIO().KeyCtrl && thisPtr->NameString == "ItemDetail") return;
        _hideHook!.Original(thisPtr, unkBool, callHideCallback, setShowHideFlags);
    }
}
