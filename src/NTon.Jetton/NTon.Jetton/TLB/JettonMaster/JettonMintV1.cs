using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.Jetton.TLB;

/// <summary>
/// A Jettons mint request.
/// </summary>
[TLBSchema("mint#15 " +
    "query_id:uint64 " +
    "to_address:MsgAddress " +
    "amount:VarUInteger 16 " +
    "master_msg:^InternalTransferMsg " +
    "= InternalMsgBody"
)]
public record JettonMintV1 : TLBSchema, IDeserializableTLBSchema<JettonMintV1>, IQuerySchema
{
    internal const uint OpCode = 0x00000015;
    public ulong QueryId { get; init; }

    /// <summary>
    /// The receiver of Jettons.
    /// </summary>
    public MsgAddress ToAddress { get; init; } = MsgAddress.None;

    /// <summary>
    /// The amount of TON to send to Jetton wallet of the <see cref="ToAddress">Jettons receiver</see>.
    /// </summary>
    public Grams Amount { get; init; } = Grams.Zero;

    /// <summary>
    /// The message to send to the <see cref="ToAddress">Jettons receiver</see>.
    /// </summary>
    public required JettonInternalTransfer MasterMsg { get; init; }

    /// <inheritdoc/>
    public JettonMintV1() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public JettonMintV1(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt32(), ref slice);

        QueryId = slice.LoadUInt64();
        ToAddress = slice.Load<MsgAddress>();
        Amount = new(ref slice);
        MasterMsg = slice.LoadRef<JettonInternalTransfer>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt32(OpCode);
        builder.StoreUInt64(QueryId);
        builder.StoreSchema(ToAddress);
        builder.StoreSchema(Amount);
        builder.StoreRefSchema(MasterMsg);
    }
    public static JettonMintV1 Deserialize(ref CellSlice slice) => new(ref slice);
}