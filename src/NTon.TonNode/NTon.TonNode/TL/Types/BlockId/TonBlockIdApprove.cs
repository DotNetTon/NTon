using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("ton.blockIdApprove root_cell_hash:int256 file_hash:int256 = ton.BlockId")]
public record TonBlockIdApprove : TLSchema<TonBlockIdApprove>, IDeserializableTLSchema
{
    [JsonPropertyName("root_cell_hash")]
    public Hash RootCellHash { get; init; } = Hash.Zero;

    [JsonPropertyName("file_hash")]
    public Hash FileHash { get; init; } = Hash.Zero;

    /// <inheritdoc/>
    public TonBlockIdApprove() { }

    /// <inheritdoc/>
    public TonBlockIdApprove(ref TLReader reader)
    {
        RootCellHash = new(ref reader);
        FileHash = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + RootCellHash.GetPayloadSize(false) + FileHash.GetPayloadSize(false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(RootCellHash, false);
        writer.WriteSchema(FileHash, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new TonBlockIdApprove(ref reader);
}