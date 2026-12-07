using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.Messages;
using NTon.TLB;

namespace NTon.Base.TLB.OutActions;

[TLBSchema(0x0EC3C86D, "action_send_msg#0ec3c86d mode:(## 8) out_msg:^(MessageRelaxed Any) = OutAction")]
public record ActionSendMsg :
    OpCodeTLBSchema<ActionSendMsg>,
    IOutAction,
    IDeserializableTLBSchema<ActionSendMsg>
{
    public MessageMode Mode { get; init; }
    public required MessageRelaxed OutMessage { get; init; }

    /// <inheritdoc/>
    public ActionSendMsg() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal ActionSendMsg(ref CellSlice slice)
    {
        Mode = (MessageMode)slice.LoadUInt8();
        OutMessage = slice.LoadRef<MessageRelaxed>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt8((byte)Mode);
        builder.StoreRefSchema(OutMessage);
    }
    public static ActionSendMsg Deserialize(ref CellSlice slice) => new(ref slice);
}