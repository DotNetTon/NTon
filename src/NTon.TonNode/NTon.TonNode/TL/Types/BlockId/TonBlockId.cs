using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("ton.blockId root_cell_hash:int256 file_hash:int256 = ton.BlockId")]
public record TonBlockId :
    TLSchema<TonBlockId>,
    ISlimSerializableTLSchema<TonBlockId, IBlockIdExt>,
    IDeserializableTLSchema
{
    public static int PayloadSize => 68;

    [JsonPropertyName("root_cell_hash")]
    public Hash RootCellHash { get; init; } = Hash.Zero;

    [JsonPropertyName("file_hash")]
    public Hash FileHash { get; init; } = Hash.Zero;

    /// <inheritdoc/>
    public TonBlockId() { }

    /// <inheritdoc/>
    public TonBlockId(ref TLReader reader)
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
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new TonBlockId(ref reader);
    public static void Serialize(IBlockIdExt blockIdExt, ref TLWriter writer)
    {
        writer.Write(OpCode);
        writer.WriteSchema(blockIdExt.RootHash, false);
        writer.WriteSchema(blockIdExt.FileHash, false);
    }
}