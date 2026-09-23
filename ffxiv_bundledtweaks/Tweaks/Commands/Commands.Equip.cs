namespace ComplexTweaks.Tweaks;

public partial class CommandsConfiguration {
    [BoolConfig(Label = "/equip")]
    public bool EnableEquip = false;
}

public partial class Commands : Tweak<CommandsConfiguration> {
    [CommandHandler("/equip", "Equip an item by ID", nameof(Config.EnableEquip))]
    internal void OnCommmandEquip(string _, string arguments) {
        if (!uint.TryParse(arguments, out var itemId)) return;
        var item = new ItemHandle(itemId);
        if (!item.TrySetItemLocation()) {
            ModuleMessage($"Failed to find item {itemId} in inventory");
            return;
        }
        // porting-note(api13): ItemHandle.CanEquip/Equip are not in the TC clib; see TcEquip.
        if (!TcEquip.TryEquip(item, out var logMessage))
            ModuleMessage($"Unable to equip item {item}: {logMessage}");
    }
}

