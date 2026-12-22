using clib.Utils;
using Lumina.Excel.Sheets;

namespace ComplexTweaks.Utilities;

// TC-only extension members for what FateToolKit reads through clib extensions that the TC clib
// cannot build (Extensions/Lumina/ClassJobExtensions.cs and ItemExtensions.cs need ClassJob.JobType /
// ClassJobCategory.ContainsJob / newer Lumina columns absent from api13's Lumina.Excel), or through a
// Lumina column the api13 sheet does not have at all (TerritoryType.IsInUse).
internal static class TcLuminaCompat {
    extension(ClassJob classJob) {
        // Role column: 1 tank, 2 melee DPS, 3 ranged DPS, 4 healer (unchanged since 2.0).
        public bool IsTank => classJob.Role == 1;
        public bool IsDps => classJob.Role is 2 or 3;
        public bool IsHealer => classJob.Role == 4;
    }

    extension(TerritoryType territory) {
        // porting-note(api13): api13 Lumina has no IsInUse column. Every caller also filters on
        // TerritoryIntendedUse.Overworld + ExVersion, so "has a place name, a map and an aetheryte" is
        // enough to drop the unused/test overworld rows that column exists to exclude.
        public bool IsInUse => territory.PlaceName.RowId != 0 && territory.Map.RowId != 0 && territory.Aetheryte.RowId != 0;
    }

    // ClassJob row id -> ClassJobCategory column. api13 Lumina exposes the columns as named bools only.
    private static readonly string[] JobColumns = [
        "ADV", "GLA", "PGL", "MRD", "LNC", "ARC", "CNJ", "THM", "CRP", "BSM", "ARM", "GSM", "LTW", "WVR", "ALC", "CUL",
        "MIN", "BTN", "FSH", "PLD", "MNK", "WAR", "DRG", "BRD", "WHM", "BLM", "ACN", "SMN", "SCH", "ROG", "NIN", "MCH",
        "DRK", "AST", "SAM", "RDM", "BLU", "GNB", "DNC", "RPR", "SGE", "VPR", "PCT",
    ];
    private static readonly System.Reflection.PropertyInfo?[] JobProperties = [.. JobColumns.Select(c => typeof(ClassJobCategory).GetProperty(c))];

    /// <summary>The job in a single-job category, e.g. PLD rather than GLA for "PLD" (upstream clib's GetJob).</summary>
    public static ClassJob GetJob(this ClassJobCategory row) {
        object boxed = row;
        return ClassJob.GetRow((uint)Math.Max(0, Array.FindLastIndex(JobProperties, p => p?.GetValue(boxed) is true)));
    }

    extension(Item item) {
        public ItemHandle Handle => new(item.RowId);
    }
}
