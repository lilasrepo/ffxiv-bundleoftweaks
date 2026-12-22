using Dalamud.Game.Text;
using FFXIVClientStructs.FFXIV.Client.Game;
using Lumina.Excel.Sheets;

namespace clib.Extensions;

public static class XivChatTypeExtensions {
    extension(XivChatType type) {
        public unsafe byte? CurrentChatRule
            => TerritoryIntendedUse.GetRowOrNull((uint)GameMain.Instance()->CurrentTerritoryIntendedUseId)?.ChatRule.ValueNullable is { } rule ? GetRuleValue(rule, type) : null;

        public bool CanSend(TerritoryType territory) => territory.GetChatRule(type) is null or 2;
        public byte? GetChatRule(TerritoryType territory) => territory.GetChatRule(type);
    }

    // porting-note(api13): TC's Lumina leaves TerritoryChatRule's columns unnamed; same column layout as upstream:
    // 0 Public, 1 Shout, 2 DutyTell, 3 PublicTell, 4 Party, 5 Global, 6 Pvp.
    // see ShellCommandChat*_ExecuteCommand handlers
    internal static byte? GetRuleValue(TerritoryChatRule rule, XivChatType type) => type switch {
        XivChatType.Say or XivChatType.Yell or XivChatType.StandardEmote or XivChatType.CustomEmote => rule.Unknown0,
        XivChatType.Shout => rule.Unknown1,
        XivChatType.TellOutgoing or XivChatType.TellIncoming => rule.Unknown3, // the game swaps to DutyTell in some duties
        XivChatType.Party or XivChatType.CrossParty or XivChatType.Alliance => rule.Unknown4,
        XivChatType.PvPTeam => rule.Unknown6,
        XivChatType.FreeCompany or XivChatType.NoviceNetwork or >= XivChatType.Ls1 and <= XivChatType.Ls8 or XivChatType.CrossLinkShell1 or >= XivChatType.CrossLinkShell2 and <= XivChatType.CrossLinkShell8 => rule.Unknown5,
        _ => null,
    };
}
