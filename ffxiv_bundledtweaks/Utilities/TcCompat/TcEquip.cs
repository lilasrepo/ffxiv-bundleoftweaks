using clib.Utils;
using FFXIVClientStructs.FFXIV.Client.Game;
using FFXIVClientStructs.FFXIV.Client.UI.Agent;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace ComplexTweaks.Utilities;

// porting-note(api13): upstream equips through clib's ItemHandle.CanEquip()/Equip(), which the TC
// vendored clib drops (they need Item.EquipSlot / ClassJobCategory extensions that do not build
// against FFXIVClientStructs 6966 / api13 Lumina - see clib.csproj). This is the pre-HEAD TC
// Automaton's PlayerEx.Equip, moved off ECommons: open the item's context menu and fire the
// entry whose event id is 25 ("Equip"). Same data path TC shipped, so no new game-axis values.
internal static unsafe class TcEquip {
    private static readonly InventoryType[] Armory = [
        InventoryType.ArmoryMainHand, InventoryType.ArmoryOffHand, InventoryType.ArmoryHead, InventoryType.ArmoryBody,
        InventoryType.ArmoryHands, InventoryType.ArmoryWaist, InventoryType.ArmoryLegs, InventoryType.ArmoryFeets,
        InventoryType.ArmoryEar, InventoryType.ArmoryNeck, InventoryType.ArmoryWrist, InventoryType.ArmoryRings,
        InventoryType.ArmorySoulCrystal,
    ];

    /// <summary>Opens the item's context menu and presses "Equip". Returns false with a reason when it cannot.</summary>
    public static bool TryEquip(ItemHandle item, out string? error) {
        error = null;
        if (item.IsEquipped) return true;
        if (!item.TrySetItemLocation() || item.ItemLocation is not { } loc) {
            error = "item is not in the inventory or armoury";
            return false;
        }

        var agentId = Armory.Contains(loc.Container) ? AgentId.ArmouryBoard : AgentId.Inventory;
        var addonId = AgentModule.Instance()->GetAgentByInternalId(agentId)->GetAddonId();
        var ctx = AgentInventoryContext.Instance();
        ctx->OpenForItemSlot(loc.Container, loc.Slot, 0, addonId);

        var contextMenu = (AtkUnitBase*)IGameGui.Get().GetAddonByName("ContextMenu").Address;
        if (contextMenu == null) {
            error = "context menu did not open";
            return false;
        }

        for (var i = 0; i < contextMenu->AtkValuesCount; i++) {
            if (ctx->EventIds[i] != 25) continue; // entry i fires event id 7+i; 25 is "Equip"
            Fire(contextMenu, i - 7);
            return true;
        }

        Fire(contextMenu, -1); // close
        error = "the context menu has no Equip entry";
        return false;
    }

    private static void Fire(AtkUnitBase* addon, int entry) {
        var values = stackalloc AtkValue[5];
        values[0].SetInt(0);
        values[1].SetInt(entry);
        values[2].SetInt(0);
        values[3].SetInt(0);
        values[4].SetInt(0);
        addon->FireCallback(5, values, true);
    }
}
