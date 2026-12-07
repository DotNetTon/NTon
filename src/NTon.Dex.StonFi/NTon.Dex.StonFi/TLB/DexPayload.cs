using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.Messages;
using NTon.TLB;

namespace NTon.Dex.StonFi.TLB;

public abstract record DexPayload<TBody> : TLBSchema, IDexPayload
    where TBody : IDeserializableTLBSchema<TBody>
{
    protected abstract uint InternalOpCode { get; }
    public MsgAddress OtherTokenWallet { get; init; } = MsgAddress.None;
    public MsgAddress RefundAddress { get; init; } = MsgAddress.None;
    public MsgAddress ExcessesAddress { get; init; } = MsgAddress.None;
    public ulong TxDeadline { get; init; }

    /// <summary>
    /// Additional data.
    /// </summary>
    public required TBody Body { get; init; }

    /// <inheritdoc/>
    public DexPayload() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public DexPayload(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(InternalOpCode, slice.LoadUInt32(), ref slice);

        OtherTokenWallet = slice.Load<MsgAddress>();
        RefundAddress = slice.Load<MsgAddress>();
        ExcessesAddress = slice.Load<MsgAddress>();
        TxDeadline = slice.LoadUInt64();
        Body = slice.LoadRef<TBody>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt32(InternalOpCode);
        builder.StoreSchema(OtherTokenWallet);
        builder.StoreSchema(RefundAddress);
        builder.StoreSchema(ExcessesAddress);
        builder.StoreUInt64(TxDeadline);
        builder.StoreRefSchema(Body);
    }
}