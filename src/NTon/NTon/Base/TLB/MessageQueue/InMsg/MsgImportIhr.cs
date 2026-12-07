using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Transactions;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Base.TLB.MessageQueue;

[TLBSchema("msg_import_ihr$010 " +
    "msg:^(Message Any) " +
    "transaction:^Transaction " +
    "ihr_fee:Grams " +
    "proof_created:^Cell " +
    "= InMsg"
)]
public record MsgImportIhr : InMsg
{
    internal const byte OpCode = 0b010;

    [JsonPropertyName("msg")]
    public required Message Message { get; init; }

    [JsonPropertyName("transaction")]
    public required Transaction Transaction { get; init; }

    [JsonPropertyName("ihr_fee")]
    public Grams IhrFee { get; init; } = Grams.Zero;

    [JsonPropertyName("proof_created")]
    public Cell ProofCreated { get; init; } = Cell.Empty;

    /// <inheritdoc/>
    public MsgImportIhr() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal MsgImportIhr(ref CellSlice slice) : base(ref slice)
    {
        Message = slice.LoadRef<Message>();
        Transaction = slice.LoadRef<Transaction>();
        IhrFee = new(ref slice);
        ProofCreated = slice.LoadRef();
    }
    public override int GetPayloadSize() => 3 + IhrFee.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 3); // msg_import_ihr$010
        builder.StoreRefSchema(Message);
        builder.StoreRefSchema(Transaction);
        builder.StoreSchema(IhrFee);
        builder.StoreRef(ProofCreated);
    }
}