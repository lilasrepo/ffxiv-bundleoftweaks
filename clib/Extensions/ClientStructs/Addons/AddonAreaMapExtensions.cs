using Dalamud.Game.Text.SeStringHandling.Payloads;
using FFXIVClientStructs.FFXIV.Client.UI;
using FFXIVClientStructs.FFXIV.Client.UI.Agent;
using Lumina.Excel.Sheets;
using System.Text;
using System.Text.RegularExpressions;

namespace clib.Extensions;

public static unsafe partial class AddonAreaMapExtensions {
    // porting-note(api13): CS 6966 leaves AddonAreaMap.MouseCoords unnamed; same struct size (0x7E0) and offset (0x7B0) as
    // upstream CS, and the offset Lifestream reads.
    private static Vector2 GetMouseCoords(ref AddonAreaMap areaMap) {
        fixed (AddonAreaMap* ptr = &areaMap) {
            var c = (ushort*)((byte*)ptr + 0x7B0);
            return new(c[0] + c[1] / 100f, c[2] + c[3] / 100f);
        }
    }

    public static Vector2? GetMouseWorldCoords(ref this AddonAreaMap areaMap)
        => MapToWorld(GetMouseCoords(ref areaMap), Map.GetRowRef(AgentMap.Instance()->SelectedMapId).Value);

    private static string ConvertSubscriptToNumber(string input) {
        var result = new StringBuilder();
        foreach (var c in input) {
            if (c is >= '\u2080' and <= '\u2089') {
                result.Append((char)('0' + (c - '\u2080'))); // subscripts to regular
            }
            else if (char.IsDigit(c) || c == '.') {
                result.Append(c); // keep digits and dots
            }
            else if (c == '\uE03F') {
                result.Append('.'); // convert special dot to dot
            }
        }
        return result.ToString();
    }

    private static Vector2 MapToWorld(Vector2 pos, Map zone) {
        MapLinkPayload maplink = new(zone.TerritoryType.Value.RowId, zone.RowId, pos.X, pos.Y);
        return new(maplink.RawX / 1000f, maplink.RawY / 1000f);
    }

    [GeneratedRegex(@"X:\s*(.*?)\s+Y:\s*(.*)", RegexOptions.IgnoreCase, "en-US")]
    private static partial Regex ExtractCoords();
}
