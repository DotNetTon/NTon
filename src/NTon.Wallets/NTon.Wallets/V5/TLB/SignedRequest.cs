using System.Diagnostics.CodeAnalysis;
using NTon.TLB;

namespace NTon.Wallets.V5.TLB;

[TLBSchema("signed_request$_ " +
    "wallet_id:# " +
    "valid_until:# " +
    "msg_seqno:# " +
    "inner:InnerRequest " +
    "signature:bits512 " +
    "= SignedRequest"
)]
public record SignedRequest<TSelf> : TLBSchema
    where TSelf : ITLBSchema
{
    public uint WalletId { get; init; }
    public uint ValidUntil { get; init; }
    public uint SeqNo { get; init; }
    public required InnerRequest Data { get; init; }

    /// <inheritdoc/>
    public SignedRequest() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public SignedRequest(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(TSelf.MetaData.OpCode, slice.LoadUInt32(), ref slice);

        WalletId = slice.LoadUInt32();
        ValidUntil = slice.LoadUInt32();
        SeqNo = slice.LoadUInt32();
        Data = new(ref slice);
    }
    public override int GetPayloadSize() => 96 + Data.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt32(TSelf.MetaData.OpCode);
        builder.StoreUInt32(WalletId);
        builder.StoreUInt32(ValidUntil);
        builder.StoreUInt32(SeqNo);
        builder.StoreSchema(Data);
    }
}