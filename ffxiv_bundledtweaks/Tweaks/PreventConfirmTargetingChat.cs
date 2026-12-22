using FFXIVClientStructs.FFXIV.Client.System.Input;
using FFXIVClientStructs.FFXIV.Client.UI;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace ComplexTweaks.Tweaks;

public partial class PreventConfirmTargetingChat : Tweak {
    public override string Name => "Prevent Confirm Targeting Chat";
    public override string Description => TcLoc.T("If the confirm keybind would target the chat window, prevent it.");

    // porting-note(api13): AtkModule.HandleInput is absent from CS 6966; hooked through upstream CS's own signature (one match on TC client 2026.11.05).
    [SigHook("E8 ?? ?? ?? ?? 41 B6 01 40 B5 02")]
    public unsafe byte HandleInput(AtkModule* atkModule, UIInputData* inputData, bool isPadMouseModeEnabled) {
        try {
            if (atkModule is not null && inputData is not null
                && atkModule->AtkUnitManager is not null && atkModule->AtkUnitManager->FocusedAddon is not null
                && inputData->IsInputIdPressed(InputId.OK)
                && atkModule->AtkUnitManager->FocusedAddon->NameString == "ChatLog"
                && !atkModule->IsTextInputActive()) { // don't lose focus if you're actually typing in the chat
                atkModule->AtkUnitManager->FocusedAddon = null;
                if (atkModule->AtkStage is not null)
                    atkModule->AtkStage->ClearFocus();
            }
        }
        catch (Exception ex) {
            Error(ex, "Error clearing chat focus");
        }
        return HandleInputHook.Original(atkModule, inputData, isPadMouseModeEnabled);
    }
}
