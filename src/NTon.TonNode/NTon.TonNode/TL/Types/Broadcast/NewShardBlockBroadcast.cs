using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.newShardBlockBroadcast block:tonNode.newShardBlock = tonNode.Broadcast")]
public record NewShardBlockBroadcast : TLSchema<NewShardBlockBroadcast>, ITonNodeBroadcast
{
    [JsonPropertyName("block")]
    public required NewShardBlock Block { get; init; }

    /// <inheritdoc/>
    public NewShardBlockBroadcast() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public NewShardBlockBroadcast(ref TLReader reader) => Block = new(ref reader);
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Block.GetPayloadSize(false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Block, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader)
        => new NewShardBlockBroadcast(ref reader);
}