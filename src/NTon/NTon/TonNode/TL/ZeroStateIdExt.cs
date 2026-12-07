using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

/// <summary>
/// Represents a TON zero state block identifier.
/// </summary>
[TLSchema("tonNode.zeroStateIdExt workchain:int root_hash:int256 file_hash:int256 = tonNode.ZeroStateIdExt")]
public record ZeroStateIdExt : TLSchema<ZeroStateIdExt>, IZeroStateIdExt, IDeserializableTLSchema
{
    [JsonPropertyName("workchain")]
    public Workchain Workchain { get; init; }

    [JsonPropertyName("root_hash")]
    public Hash RootHash { get; init; } = Hash.Zero;

    [JsonPropertyName("file_hash")]
    public Hash FileHash { get; init; } = Hash.Zero;

    /// <inheritdoc/>
    public ZeroStateIdExt() { }

    /// <inheritdoc/>
    public ZeroStateIdExt(ref TLReader reader)
    {
        Workchain = (Workchain)reader.ReadInt32();
        RootHash = new(ref reader);
        FileHash = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode) => base.GetPayloadSize(withOpCode) + 68;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write((int)Workchain);
        writer.WriteSchema(RootHash, false);
        writer.WriteSchema(FileHash, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new ZeroStateIdExt(ref reader);
}