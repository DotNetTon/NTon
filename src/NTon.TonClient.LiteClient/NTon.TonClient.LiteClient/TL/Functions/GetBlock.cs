using System.Diagnostics.CodeAnalysis;
using NTon.TL;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

/// <summary>
/// A full block data request.
/// </summary>
[TLSchema("liteServer.getBlock id:tonNode.blockIdExt = liteServer.BlockData")]
public record GetBlock : TLSchema<GetBlock>, ILiteServerRequest<BlockData>
{
    /// <summary>
    /// The requested block.
    /// </summary>
    public required TonNodeBlockIdExt Id { get; init; }

    /// <inheritdoc/>
    public GetBlock() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public GetBlock(ref TLReader reader) => Id = new(ref reader);
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Id.GetPayloadSize(false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new GetBlock(ref reader);
}