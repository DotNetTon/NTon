using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.Dex.DeDust.TLB;

[TLBSchema(0x21CFE02B, "create_vault#21cfe02b query_id:uint64 asset:Asset = InMsgBody")]
public record CreateVault :
    OpCodeTLBSchema<CreateVault>,
    IDeserializableTLBSchema<CreateVault>,
    IQuerySchema
{
    public ulong QueryId { get; init; }
    public required Asset Asset { get; init; }

    /// <inheritdoc/>
    public CreateVault() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public CreateVault(ref CellSlice slice) : base(ref slice)
    {
        QueryId = slice.LoadUInt64();
        Asset = slice.Load<Asset>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt64(QueryId);
        builder.StoreSchema(Asset);
    }
    public static CreateVault Deserialize(ref CellSlice slice) => new(ref slice);
}