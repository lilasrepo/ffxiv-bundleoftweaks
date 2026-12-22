using FFXIVClientStructs.FFXIV.Client.UI.Info;

namespace clib.Extensions;

public static unsafe class IPartyListExtensions {
    // porting-note(api13): CS 6966's InfoProxyPartyMember lacks these two; signatures are upstream CS' (one match each on TC client 2026.11.05).
    private static readonly delegate* unmanaged<InfoProxyPartyMember*, byte> disbandParty
        = (delegate* unmanaged<InfoProxyPartyMember*, byte>)Dalamud.Game.ISigScanner.Get().ScanText("E8 ?? ?? ?? ?? 40 88 B7 ?? ?? ?? ?? EB 0B C6 87 ?? ?? ?? ?? ??");
    private static readonly delegate* unmanaged<InfoProxyPartyMember*, byte> leaveParty
        = (delegate* unmanaged<InfoProxyPartyMember*, byte>)Dalamud.Game.ISigScanner.Get().ScanText("48 89 5C 24 ?? 56 48 81 EC ?? ?? ?? ?? 48 8B 05 ?? ?? ?? ?? 48 33 C4 48 89 84 24 ?? ?? ?? ?? 48 8B F1 48 8B 0D");

    extension(IPartyList party) {
        public bool AllTargetable() => party.All(p => p.GameObject?.IsTargetable ?? false);
        public unsafe bool DisbandParty() => disbandParty(InfoProxyPartyMember.Instance()) != 0;
        public unsafe bool LeaveParty() => leaveParty(InfoProxyPartyMember.Instance()) != 0;
    }
}
