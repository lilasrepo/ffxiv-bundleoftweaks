using Dalamud.Game.Text;
using Dalamud.Game.Text.SeStringHandling;

namespace ComplexTweaks.Utilities;

// porting-note(api13): upstream's chat handlers take Dalamud API15's IHandleableChatMessage.
// api13 only has IChatGui.ChatMessage (XivChatType, int, ref SeString, ref SeString, ref bool),
// so this TC-only shim gives the upstream handler bodies the shape they expect and writes
// their edits back through the ref parameters. Keeping the bodies untouched keeps refreshes
// merge-clean; only the subscribe/unsubscribe lines differ from upstream.
public interface IHandleableChatMessage {
    XivChatType LogKind { get; }
    int Timestamp { get; }
    SeString Sender { get; set; }
    SeString Message { get; set; }
    bool IsHandled { get; }
    void PreventOriginal();
}

internal sealed class TcChatMessage(XivChatType logKind, int timestamp, SeString sender, SeString message, bool isHandled) : IHandleableChatMessage {
    public XivChatType LogKind { get; } = logKind;
    public int Timestamp { get; } = timestamp;
    public SeString Sender { get; set; } = sender;
    public SeString Message { get; set; } = message;
    public bool IsHandled { get; private set; } = isHandled;
    public void PreventOriginal() => IsHandled = true;
}

public static class ChatMessageCompat {
    private static readonly Dictionary<Action<IHandleableChatMessage>, IChatGui.OnMessageDelegate> Subscriptions = [];

    public static void Subscribe(Action<IHandleableChatMessage> handler) {
        if (Subscriptions.ContainsKey(handler)) return;
        IChatGui.OnMessageDelegate adapter = (XivChatType type, int timestamp, ref SeString sender, ref SeString message, ref bool isHandled) => {
            var msg = new TcChatMessage(type, timestamp, sender, message, isHandled);
            handler(msg);
            sender = msg.Sender;
            message = msg.Message;
            isHandled = msg.IsHandled;
        };
        Subscriptions[handler] = adapter;
        IChatGui.Get().ChatMessage += adapter;
    }

    public static void Unsubscribe(Action<IHandleableChatMessage> handler) {
        if (!Subscriptions.Remove(handler, out var adapter)) return;
        IChatGui.Get().ChatMessage -= adapter;
    }
}
