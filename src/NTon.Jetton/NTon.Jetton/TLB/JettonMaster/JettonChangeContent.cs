using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.Query;
using NTon.Base.TLB.TokenData;
using NTon.TLB;

namespace NTon.Jetton.TLB;

/// <summary>
/// A request to change Jetton master smart contract <see cref="JettonMasterData.Content">content</see>.
/// </summary>
[TLBSchema("change_content#4 query_id:uint64 new_content:^Cell = InternalMsgBody")]
public record JettonChangeContent : TLBSchema, IDeserializableTLBSchema<JettonChangeContent>, IQuerySchema
{
    internal const uint OpCode = 0x00000004;
    public ulong QueryId { get; init; }

    /// <summary>
    /// The new <see cref="JettonMasterData.Content">Jetton content</see> of the Jetton master smart contract.
    /// </summary>
    public required TokenMetadata NewContent { get; init; }

    /// <inheritdoc/>
    public JettonChangeContent() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public JettonChangeContent(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt32(), ref slice);

        QueryId = slice.LoadUInt64();
        NewContent = slice.Load<TokenMetadata>();
    }
    public override int GetPayloadSize() => 96;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt32(OpCode);
        builder.StoreUInt64(QueryId);
        builder.StoreSchema(NewContent);
    }
    public static JettonChangeContent Deserialize(ref CellSlice slice) => new(ref slice);
}