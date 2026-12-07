using System.Diagnostics.CodeAnalysis;
using NTon.TL;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.nonfinal.pendingShardBlocks " +
    "signed_blocks:(vector tonNode.blockIdExt) " +
    "candidates:(vector tonNode.blockIdExt) " +
    "= liteServer.nonfinal.PendingShardBlocks"
)]
public record PendingShardBlocks : TLSchema<PendingShardBlocks>, ILiteServerResponse
{
    public required IReadOnlyList<TonNodeBlockIdExt> SignedBlocks { get; init; }
    public required IReadOnlyList<TonNodeBlockIdExt> Candidates { get; init; }

    /// <inheritdoc/>
    public PendingShardBlocks() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public PendingShardBlocks(ref TLReader reader)
    {
        SignedBlocks = reader.ReadSchemas<TonNodeBlockIdExt>().AsReadOnly();
        Candidates = reader.ReadSchemas<TonNodeBlockIdExt>().AsReadOnly();
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            ITLSchema.GetPayloadSize(SignedBlocks, false) +
            ITLSchema.GetPayloadSize(Candidates, false);
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchemas(SignedBlocks, false);
        writer.WriteSchemas(Candidates, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new PendingShardBlocks(ref reader);
}