using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.MessageQueue;

[TLBSchema("processed_upto$_ last_msg_lt:uint64 last_msg_hash:bits256 = ProcessedUpto")]
public record ProcessedUpto : TLBSchema, IDeserializableTLBSchema<ProcessedUpto>
{
    [JsonPropertyName("last_msg_lt")]
    public ulong LastMsgLt { get; init; }

    [JsonPropertyName("last_msg_hash")]
    public Hash LastMshHash { get; init; } = Hash.Zero;

    /// <inheritdoc/>
    public ProcessedUpto() { }

    /// <inheritdoc/>
    public ProcessedUpto(ref CellSlice slice) : base(ref slice)
    {
        LastMsgLt = slice.LoadUInt64();
        LastMshHash = new(ref slice);
    }
    public override int GetPayloadSize() => 320;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt64(LastMsgLt);
        builder.StoreSchema(LastMshHash);
    }
    public static ProcessedUpto Deserialize(ref CellSlice slice) => new(ref slice);
}