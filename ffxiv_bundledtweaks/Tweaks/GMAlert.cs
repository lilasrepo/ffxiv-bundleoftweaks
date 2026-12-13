using clib.Ui;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Components;
using FFXIVClientStructs.FFXIV.Client.Game.Character;
using FFXIVClientStructs.FFXIV.Client.Game.Control;
using FFXIVClientStructs.FFXIV.Client.Game.Network;
using System.Threading.Tasks;

namespace ComplexTweaks.Tweaks;

public class GMAlertConfiguration {
    [BoolConfig] public bool Toast = false;
    [BoolConfig] public bool ChatMessage = false;
    [BoolConfig] public bool Sound = false;
    [IntConfig(DependsOn = nameof(Sound))] public int BeepCount = 3;
    [IntConfig(DependsOn = nameof(Sound))] public int BeepDuration = 250;
    [IntConfig(DependsOn = nameof(Sound))] public int BeepFrequency = 900;
    [BoolConfig] public bool KillGame = false;
    public HashSet<string> Commands = [];
}

public partial class GMAlert : Tweak<GMAlertConfiguration> {
    public override string Name => "GM Alert";
    public override string Description => TcLoc.T("Various alerts for when a GM is nearby.");

    private string _cmd = string.Empty;
    public override void DrawConfig() {
        ImGui.DrawSection(TcLoc.T("Upon GM Appearance"));

        ImGui.Checkbox(TcLoc.L("Send Toast Alert"), ref Config.Toast);
        ImGui.Checkbox(TcLoc.L("Send Chat Alert"), ref Config.ChatMessage);
        ImGui.Checkbox(TcLoc.L("Send Sound Alert"), ref Config.Sound);
        if (Config.Sound) {
            ImGui.SameLine();
            if (ImGui.IconButton(FontAwesomeIcon.Music, "##SoundPreview", TcLoc.T("Preview Beeps")))
                for (var i = 0; i < Config.BeepCount; i++)
                    Task.Run(() => Console.Beep(Config.BeepFrequency, Config.BeepDuration));

            ImGui.Indent();
            ImGui.SliderInt(TcLoc.L("Beep Count"), ref Config.BeepCount, 1, 100);
            ImGui.SameLine();
            ImGui.ResetButton(ref Config.BeepCount, 3);

            ImGui.SliderInt(TcLoc.L("Beep Duration"), ref Config.BeepDuration, 1, 1000);
            ImGui.SameLine();
            ImGui.ResetButton(ref Config.BeepDuration, 250);

            ImGui.SliderInt(TcLoc.L("Beep Frequency"), ref Config.BeepFrequency, 100, 5000);
            ImGui.SameLine();
            ImGui.ResetButton(ref Config.BeepFrequency, 900);
            ImGui.Unindent();
        }

        ImGui.Checkbox(TcLoc.L("Kill Game"), ref Config.KillGame);

        ImGui.TextColoredWrapped(Color.Gold, TcLoc.T("Execute Commands"));
        if (ImGui.InputText($"##Commands", ref _cmd, 50, ImGuiInputTextFlags.EnterReturnsTrue))
            Config.Commands.Add(_cmd.StartsWith('/') ? _cmd : $"/{_cmd}");

        foreach (var cmd in Config.Commands) {
            ImGui.TextV(cmd);
            ImGui.SameLine();
            if (ImGuiComponents.IconButton(cmd, FontAwesomeIcon.Trash))
                Config.Commands.Remove(cmd);
        }
    }

    // porting-note(api13): upstream hooks CharacterSetupContainer.InitPlayer with a game-7.5 signature
    // and reads SpawnPlayerPacket.GMRank; FFXIVClientStructs 6966 has no SpawnPlayerPacket and the
    // signature is unverified on TC 7.20. The TC build polls the object table for the GM online
    // statuses instead (the pre-HEAD TC behaviour), alerting once per GM appearance.
    private readonly HashSet<ulong> _seenGms = [];
    public override void OnEnable() => IFramework.Get().Update += OnUpdate;
    public override void OnDisable() { IFramework.Get().Update -= OnUpdate; _seenGms.Clear(); }

    private unsafe void OnUpdate(IFramework framework) {
        if (!IClientState.Get().IsLoggedIn) return;
        var local = Control.GetLocalPlayer();
        foreach (var obj in IObjectTable.Get()) {
            if (obj is not Dalamud.Game.ClientState.Objects.SubKinds.IPlayerCharacter pc) continue;
            var player = (Character*)pc.Address;
            if (player == null || (FFXIVClientStructs.FFXIV.Client.Game.Object.GameObject*)player == (FFXIVClientStructs.FFXIV.Client.Game.Object.GameObject*)local) continue;
            if (player->CharacterData.OnlineStatus is not (>= 1 and <= 3)) continue;
            if (!_seenGms.Add(pc.GameObjectId)) continue;
            Alert(player);
        }
    }

    private unsafe void Alert(Character* player) {
        {
            if (Config.Toast)
                IToastGui.Get().ShowNormal($"GM {player->NameString} is nearby!");
            if (Config.ChatMessage)
                ModuleMessage($"GM {player->NameString} is nearby!");
            if (Config.Sound)
                for (var i = 0; i < Config.BeepCount; i++)
                    Task.Run(() => Console.Beep(Config.BeepFrequency, Config.BeepDuration));

            if (Config.Commands.Count > 0)
                foreach (var cmd in Config.Commands)
                    IChatGui.Get().ExecuteCommand(cmd);
            if (Config.KillGame)
                IChatGui.Get().ExecuteCommand("/xlkill");
        }
    }
}
