using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.Messages;
using NTon.TLB;

namespace NTon.Wallets.HighloadV3.TLB;

[TLBSchema("_ {n:#} " +
    "subwallet_id:uint32 " +
    "message_to_send:^Cell " +
    "send_mode:uint8 " +
    "query_id:QueryId " +
    "created_at:uint64 " +
    "timeout:uint22 " +
    "= MsgInner"
)]
public record MsgInner : TLBSchema, IDeserializableTLBSchema<MsgInner>
{
    public override int GetPayloadSize() => 126 + QueryId.GetPayloadSize();
    public uint SubWalletId { get; init; }
    public required MessageRelaxed Message { get; init; }
    public MessageMode Mode { get; init; }
    public required QueryId QueryId { get; init; }
    public ulong CreatedAt { get; init; }
    public uint Timeout { get; init; }

    /// <inheritdoc/>
    public MsgInner() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public MsgInner(ref CellSlice slice) : base(ref slice)
    {
        SubWalletId = slice.LoadUInt32();
        Message = slice.LoadRef<MessageRelaxed>();
        Mode = (MessageMode)slice.LoadUInt8();
        QueryId = slice.Load<QueryId>();
        CreatedAt = slice.LoadUInt64();
        Timeout = slice.LoadUInt32(22);
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt32(SubWalletId);
        builder.StoreRefSchema(Message);
        builder.StoreUInt8((byte)Mode);
        builder.StoreSchema(QueryId);
        builder.StoreUInt64(CreatedAt);
        builder.StoreUInt32(Timeout, 22);
    }
    public static MsgInner Deserialize(ref CellSlice slice) => new(ref slice);
}