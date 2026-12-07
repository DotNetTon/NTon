using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Shard;

[TLBSchema("validator_info$_ " +
    "validator_list_hash_short:uint32 " +
    "catchain_seqno:uint32 " +
    "nx_cc_updated:Bool " +
    "= ValidatorInfo"
)]
public record ValidatorInfo : TLBSchema, IDeserializableTLBSchema<ValidatorInfo>
{
    [JsonPropertyName("validator_list_hash_short")]
    public uint ValidatorListHashShort { get; init; }

    [JsonPropertyName("catchain_seqno")]
    public uint CatchainSeqNo { get; init; }

    [JsonPropertyName("nx_cc_updated")]
    public bool NextCatchainUpdated { get; init; }

    /// <inheritdoc/>
    public ValidatorInfo() { }

    /// <inheritdoc/>
    public ValidatorInfo(ref CellSlice slice) : base(ref slice)
    {
        ValidatorListHashShort = slice.LoadUInt32();
        CatchainSeqNo = slice.LoadUInt32();
        NextCatchainUpdated = slice.LoadBit();
    }
    public override int GetPayloadSize() => 65;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt32(ValidatorListHashShort);
        builder.StoreUInt32(CatchainSeqNo);
        builder.StoreBit(NextCatchainUpdated);
    }
    public static ValidatorInfo Deserialize(ref CellSlice slice) => new(ref slice);
}