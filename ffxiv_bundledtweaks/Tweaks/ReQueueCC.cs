using FFXIVClientStructs.FFXIV.Client.Game.UI;
using FFXIVClientStructs.FFXIV.Client.UI.Agent;
using Lumina.Extensions;

namespace ComplexTweaks.Tweaks;

public class ReQueueCC : Tweak {
    public override string Name => "CC Error Requeue";
    public override string Description => TcLoc.T("Requeues for Crystalline Conflict when your registration was cancelled due to a map change.");

    public override void OnEnable() => ChatMessageCompat.Subscribe(CheckForMessage);
    public override void OnDisable() => ChatMessageCompat.Unsubscribe(CheckForMessage);

    private unsafe void CheckForMessage(IHandleableChatMessage message) {
        // porting-note(api13): IChatGui.LogMessage is API15-only; match the printed line against LogMessage row 7392 instead
        if (Lumina.Excel.Sheets.LogMessage.GetRow(7392).Text.ExtractText() is { Length: > 0 } text && message.Message.TextValue == text) {
            Log($"Requeueing for CC due to map change.");
            if (AgentContentsFinder.Instance()->SelectedContent.FirstOrNull(x => x.ContentType is ContentsId.ContentsType.Roulette) is { Id: (40 or 41) and var id }) {
                Log($"Requeueing for CC with id {id}.");
                ContentsFinder.Instance()->QueueInfo.QueueRoulette((byte)id);
            }
            else {
                Log($"Requeueing for casual CC. Unable to detect selected content.");
                ContentsFinder.Instance()->QueueInfo.QueueRoulette(40);
            }
        }
    }
}
