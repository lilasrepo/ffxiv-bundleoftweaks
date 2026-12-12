using Dalamud.Game.Addon.Lifecycle;
using Dalamud.Game.Addon.Lifecycle.AddonArgTypes;

namespace ComplexTweaks.Tweaks;

public partial class MultiboxTools {
    // B1(api13): upstream's invite-result flow (InviteResultHandler [SigHook], AgentPartyInvite auto-accept,
    // InfoProxyPartyInvite.RespondToInvitation / 4-arg Invite) is game-7.5 / CS 7.x only; the sig has no TC
    // 7.20 source. TC keeps the pre-flow behaviour: Form Party sends invites without waiting for a server
    // result, and incoming invites are not auto-accepted.
    private void OnSelectYesnoSetup(AddonEvent type, AddonArgs args) { }

    private void FormParty() {
        var peers = GetPeers().Where(p => p.Cid != 0 && !IsInParty(p.Cid)).ToList();
        if (peers.Count == 0) {
            Log("Form Party: no inviteable clients");
            return;
        }

        _ = IFramework.Get().Run(() => {
            var invited = 0;
            foreach (var peer in peers) {
                if (TryInviteClient(peer))
                    invited++;
            }
            Log($"Form Party: invited {invited} client(s)");
        });
    }
}
