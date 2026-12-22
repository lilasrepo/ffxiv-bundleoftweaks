using Dalamud.Game.Addon.Lifecycle;
using Dalamud.Game.Addon.Lifecycle.AddonArgTypes;
using FFXIVClientStructs.FFXIV.Client.UI.Info;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace ComplexTweaks.Tweaks;

public partial class MultiboxTools {
    private static readonly TimeSpan InviteResultTimeout = TimeSpan.FromSeconds(10);
    private static readonly TimeSpan CrossRealmTimeout = TimeSpan.FromSeconds(10);

    private sealed class PendingInvite(ClientSnapshot peer) {
        public ClientSnapshot Peer { get; } = peer;
        public TaskCompletionSource<InviteResult> Result { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
    }

    private readonly record struct InviteResult(uint ErrorCode, InviteType Type, string Name, ushort HomeWorldId);

    private PendingInvite? _pendingInvite;

    // porting-note(api13): CS 6966 has neither PacketDispatcher.HandleInviteResultPacket nor its packet types. The
    // signature is upstream FFXIVClientStructs' own; it resolves to exactly one function in the TC client 2026.11.05, whose
    // prologue reads the invite type at packet+0x0E, as in the layout below.
    private enum InviteType : byte { Party = 1, CrossRealmParty = 9, InstanceParty = 14 }

    [StructLayout(LayoutKind.Explicit, Size = 0x30)]
    private unsafe struct InviteResultPacket {
        [FieldOffset(0x08)] public uint LogMessageId; // only set on error
        [FieldOffset(0x0C)] public ushort HomeWorldId;
        [FieldOffset(0x0E)] public InviteType Type;
        [FieldOffset(0x10)] private fixed byte _name[32];

        public string NameString {
            get {
                fixed (byte* p = _name) {
                    var bytes = new ReadOnlySpan<byte>(p, 32);
                    var end = bytes.IndexOf((byte)0);
                    return System.Text.Encoding.UTF8.GetString(end < 0 ? bytes : bytes[..end]);
                }
            }
        }
    }

    [SigHook("4C 8B DC 41 56 48 81 EC ?? ?? ?? ?? 48 8B 05 ?? ?? ?? ?? 48 33 C4 48 89 84 24 ?? ?? ?? ?? 0F B6 42 0E 4C 8B F2 FF C8 83 F8 0E")]
    private unsafe void HandleInviteResultPacket(uint targetId, InviteResultPacket* packet) {
        HandleInviteResultPacketHook.Original(targetId, packet);
        try {
            if (packet == null || packet->Type is not (InviteType.Party or InviteType.CrossRealmParty or InviteType.InstanceParty))
                return;

            var result = new InviteResult(packet->LogMessageId, packet->Type, packet->NameString, packet->HomeWorldId);
            Log($"Invite result: {packet->NameString}@{result.HomeWorldId} type={result.Type} error={result.ErrorCode}");

            if (_pendingInvite is { } pending && string.Equals(pending.Peer.Name, packet->NameString, StringComparison.OrdinalIgnoreCase)) {
                _pendingInvite = null;
                pending.Result.TrySetResult(result);
            }
        }
        catch (Exception ex) {
            Error(ex, "Error in invite result hook");
        }
    }

    // B1(api13): upstream's invite-result flow is back except auto-accepting an incoming invite, which needs AgentPartyInvite.ConfirmAddonId and
    // InfoProxyInvitedList.RespondToInvitation; neither is in CS 6966. Incoming invites are accepted by hand.
    private void OnSelectYesnoSetup(AddonEvent type, AddonArgs args) { }

    private void FormParty() {
        var peers = GetPeers().Where(p => p.Cid != 0 && !IsInParty(p.Cid)).ToList();
        if (peers.Count == 0) {
            Log("Form Party: no inviteable clients");
            return;
        }

        _ = Task.Run(async () => {
            var invited = 0;
            foreach (var peer in peers) {
                if (await InviteAndWait(peer))
                    invited++;
            }
            Log($"Form Party: invited {invited}/{peers.Count} client(s)");
        });
    }

    private async Task<bool> InviteAndWait(ClientSnapshot peer) {
        var (pending, wasCrossRealm) = await IFramework.Get().Run(() => {
            var crossRealm = InfoProxyCrossRealm.IsCrossRealmParty();
            var p = new PendingInvite(peer);
            _pendingInvite = p;
            if (TryInviteClient(peer))
                return (p, crossRealm);
            _pendingInvite = null;
            return ((PendingInvite?)null, crossRealm);
        });
        if (pending is null)
            return false;

        var finished = await Task.WhenAny(pending.Result.Task, Task.Delay(InviteResultTimeout));
        if (finished != pending.Result.Task) {
            await IFramework.Get().Run(() => { if (_pendingInvite == pending) _pendingInvite = null; });
            Warning($"No invite result from server for {peer.DisplayName} within {InviteResultTimeout.TotalSeconds}s");
            return false;
        }

        var result = pending.Result.Task.Result;
        if (result.ErrorCode != 0) {
            Warning($"Server rejected invite for {peer.DisplayName} (type {result.Type}, error {result.ErrorCode})");
            return false;
        }

        // the first cross-world invite turns the party cross-world, which cancels anything sent before the switch lands
        if (result.Type is InviteType.CrossRealmParty && !wasCrossRealm) {
            var start = DateTime.UtcNow;
            while (!await IFramework.Get().Run(InfoProxyCrossRealm.IsCrossRealmParty)) {
                if (DateTime.UtcNow - start > CrossRealmTimeout) {
                    Warning($"Party didn't become cross-world within {CrossRealmTimeout.TotalSeconds}s of inviting {peer.DisplayName}");
                    break;
                }
                await IFramework.Get().DelayTicks(1);
            }
        }
        return true;
    }
}
