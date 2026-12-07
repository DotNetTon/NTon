using System.Diagnostics.CodeAnalysis;
using NTon.TLB;

namespace NTon.Base.TLB.Messages;

/// <inheritdoc/>
[TLBSchema("message$_ {X:Type} " +
    "info:CommonMsgInfoRelaxed " +
    "init:(Maybe (Either StateInit ^StateInit)) " +
    "body:(Either X ^X) " +
    "= MessageRelaxed X"
)]
public record MessageRelaxed : MessageBase<CommonMsgInfoRelaxed>, IDeserializableTLBSchema<MessageRelaxed>
{
    /// <inheritdoc/>
    public MessageRelaxed() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public MessageRelaxed(ref CellSlice slice) : base(ref slice) { }
    public override ulong GetCreatedLt() => Info.CreatedLt;
    public static MessageRelaxed Deserialize(ref CellSlice slice) => new(ref slice);
}