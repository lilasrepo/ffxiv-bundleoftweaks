using FFXIVClientStructs.FFXIV.Client.Game;
using FFXIVClientStructs.FFXIV.Client.Game.UI;
using FFXIVClientStructs.FFXIV.Component.GUI;
using InteropGenerator.Runtime;
using Lumina.Excel.Sheets;
using CSAchievement = FFXIVClientStructs.FFXIV.Client.Game.UI.Achievement;

namespace ComplexTweaks.Utilities;

// TC-only members upstream reads from a newer FFXIVClientStructs / Dalamud. The functions exist in the
// TC client; CS 6966 just doesn't declare them. Signatures are upstream CS's own, each with one match
// on TC client 2026.11.05. Written as extensions so the upstream tweak files stay unmodified.
internal static unsafe class TcClientStructsCompat {
    private static delegate* unmanaged<CSAchievement*, void> requestCompletedAchievements;
    private static delegate* unmanaged<UIState*, uint, byte> isTripleTriadNpcBeaten;

    public static void RequestCompletedAchievements(ref this CSAchievement achievement) {
        if (requestCompletedAchievements == null)
            requestCompletedAchievements = (delegate* unmanaged<CSAchievement*, void>)ISigScanner.Get().ScanText("E8 ?? ?? ?? ?? 8B C3 48 8B 5C 24 ?? 48 8B 74 24 ?? 48 83 C4 20 5F C3 83 F8 02");
        fixed (CSAchievement* p = &achievement)
            requestCompletedAchievements(p);
    }

    public static bool IsTripleTriadNpcBeaten(ref this UIState uiState, uint residentId) {
        if (isTripleTriadNpcBeaten == null)
            isTripleTriadNpcBeaten = (delegate* unmanaged<UIState*, uint, byte>)ISigScanner.Get().ScanText("40 53 48 83 EC 20 8D 82 FE FF DC FF");
        fixed (UIState* p = &uiState)
            return isTripleTriadNpcBeaten(p, residentId) != 0;
    }

    extension(ref StringArrayData data) {
        public Span<CStringPointer> Span => new(data.StringArray, data.Size);
    }

    public static bool IsLeveCompleted(this IUnlockState _, Leve row) => QuestManager.Instance()->IsLevequestComplete((ushort)row.RowId);
    public static bool IsQuestCompleted(this IUnlockState _, Quest row) => QuestManager.IsQuestComplete(row.RowId);
    public static bool IsAchievementComplete(this IUnlockState _, Lumina.Excel.Sheets.Achievement row)
        => CSAchievement.Instance()->IsLoaded() && CSAchievement.Instance()->IsComplete((int)row.RowId);
}
