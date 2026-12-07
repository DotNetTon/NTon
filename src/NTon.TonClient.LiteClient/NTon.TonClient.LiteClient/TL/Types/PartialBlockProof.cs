using System.Diagnostics.CodeAnalysis;
using NTon.TL;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.partialBlockProof " +
    "complete:Bool " +
    "from:tonNode.blockIdExt " +
    "to:tonNode.blockIdExt " +
    "steps:(vector liteServer.BlockLink) " +
    "= liteServer.PartialBlockProof"
)]
public record PartialBlockProof : TLSchema<PartialBlockProof>, ILiteServerResponse
{
    public bool Complete { get; init; }
    public required TonNodeBlockIdExt From { get; init; }
    public required TonNodeBlockIdExt To { get; init; }
    public required IReadOnlyList<IBlockLink> Steps { get; init; }

    /// <inheritdoc/>
    public PartialBlockProof() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public PartialBlockProof(ref TLReader reader)
    {
        Complete = reader.ReadBool();
        From = new(ref reader);
        To = new(ref reader);
        Steps = reader.ReadSchemas<IBlockLink>().AsReadOnly();
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            4 +
            From.GetPayloadSize(false) +
            To.GetPayloadSize(false) +
            ITLSchema.GetPayloadSize(Steps, true);
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write(Complete);
        writer.WriteSchema(From, false);
        writer.WriteSchema(To, false);
        writer.WriteSchemas(Steps, true);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new PartialBlockProof(ref reader);
}