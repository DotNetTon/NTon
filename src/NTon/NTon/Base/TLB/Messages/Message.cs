using System.Diagnostics.CodeAnalysis;
using NTon.TLB;

namespace NTon.Base.TLB.Messages;

/// <inheritdoc/>
[TLBSchema("message$_ {X:Type} " +
    "info:CommonMsgInfo " +
    "init:(Maybe (Either StateInit ^StateInit)) " +
    "body:(Either X ^X) " +
    "= Message X"
)]
public record Message : MessageBase<CommonMsgInfo>, IDeserializableTLBSchema<Message>
{
    /// <inheritdoc/>
    public Message() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public Message(ref CellSlice slice) : base(ref slice) { }
    public override ulong GetCreatedLt()
    {
        return Info switch
        {
            ExtOutMsgInfo extOutMsgInfo => extOutMsgInfo.CreatedLt,
            IntMsgInfo intMsgInfo => intMsgInfo.CreatedLt,
            ExtInMsgInfo => 0,
            _ => throw new NotImplementedException(Info.GetType().Name)
        };
    }
    public static Message Deserialize(ref CellSlice slice) => new(ref slice);
}