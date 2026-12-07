using System.Diagnostics.CodeAnalysis;
using NTon.TL;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

/// <summary>
/// A block's header request.
/// </summary>
[TLSchema("liteServer.getBlockHeader id:tonNode.blockIdExt mode:# = liteServer.BlockHeader")]
public record GetBlockHeader : TLSchema<GetBlockHeader>, ILiteServerRequest<BlockHeader>
{
    /// <summary>
    /// The requested block.
    /// </summary>
    public required TonNodeBlockIdExt Id { get; init; }

    /// <summary>
    /// The request mode.
    /// </summary>
    public BlockHeaderMode Mode { get; init; }

    /// <inheritdoc/>
    public GetBlockHeader() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public GetBlockHeader(ref TLReader reader)
    {
        Id = new(ref reader);
        Mode = (BlockHeaderMode)reader.ReadUInt32();
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Id.GetPayloadSize(false) + 4;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, false);
        writer.Write((uint)Mode);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new GetBlockHeader(ref reader);
}