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

    extension(Item item) {
        public ItemHandle Handle => new(item.RowId);
    }
}
