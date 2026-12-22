using FFXIVClientStructs.FFXIV.Client.UI.Info;

namespace clib.Extensions;

public static unsafe class InfoProxyCrossRealmExtensions {
    // porting-note(api13): CS 6966 lacks these two statics; signatures are upstream CS' (one match each on TC client 2026.11.05).
    private static readonly delegate* unmanaged<byte> isLocalPlayerInParty
        = (delegate* unmanaged<byte>)Dalamud.Game.ISigScanner.Get().ScanText("E8 ?? ?? ?? ?? 88 9F ?? ?? ?? ?? 0F B6 F0");
    private static readonly delegate* unmanaged<byte> isLocalPlayerPartyLeader
        = (delegate* unmanaged<byte>)Dalamud.Game.ISigScanner.Get().ScanText("E8 ?? ?? ?? ?? 84 C0 75 3F 33 D2");

    extension(InfoProxyCrossRealm) {
        public static bool IsLocalPlayerInParty() => isLocalPlayerInParty() != 0;
        public static bool IsLocalPlayerPartyLeader() => isLocalPlayerPartyLeader() != 0;
    }
}
