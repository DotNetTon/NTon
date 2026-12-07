using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.Blocks;
using NTon.TL;
using NTon.TL.Lazy;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

/// <summary>
/// <para>Response to a <see cref="GetBlock">request</see> to send a message.</para>
/// </summary>
[TLSchema("liteServer.blockData id:tonNode.blockIdExt data:bytes = liteServer.BlockData")]
public record BlockData : TLSchema<BlockData>, ILiteServerResponse
{
    /// <summary>
    /// The requested block.
    /// </summary>
    public required TonNodeBlockIdExt Id { get; init; }

    /// <summary>
    /// The full block data.
    /// </summary>
    public required LazyTLBSchema<Block> Data { get; init; }

    /// <inheritdoc/>
    public BlockData() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public BlockData(ref TLReader reader)
    {
        Id = new(ref reader);
        Data = new(ref reader);
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, false);
        Data.Serialize(ref writer);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new BlockData(ref reader);
}