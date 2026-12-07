using System.Diagnostics.CodeAnalysis;
using NTon.Proofs;
using NTon.TL;
using NTon.TLB.Cells;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.dispatchQueueInfo " +
    "mode:# " +
    "id:tonNode.blockIdExt " +
    "account_dispatch_queues:(vector liteServer.accountDispatchQueueInfo) " +
    "complete:Bool " +
    "proof:mode.0?bytes " +
    "= liteServer.DispatchQueueInfo"
)]
public record DispatchQueueInfo : TLSchema<DispatchQueueInfo>, ILiteServerResponse
{
    /// <summary>
    /// The request mode.
    /// </summary>
    public DispatchQueueInfoMode Mode { get; init; }

    /// <summary>
    /// The requested block.
    /// </summary>
    public required TonNodeBlockIdExt Id { get; init; }
    public required IReadOnlyList<AccountDispatchQueueInfo> Queues { get; init; }
    public bool Complete { get; init; }
    public MerkleBlockProof? Proof { get; init; }

    /// <inheritdoc/>
    public DispatchQueueInfo() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public DispatchQueueInfo(ref TLReader reader)
    {
        Mode = (DispatchQueueInfoMode)reader.ReadUInt32();
        Id = new(ref reader);
        Queues = reader.ReadSchemas<AccountDispatchQueueInfo>().AsReadOnly();
        Complete = reader.ReadBool();

        if ((Mode & DispatchQueueInfoMode.WantProof) != 0)
        {
            Proof = new(Cell.FromBoC(reader.ReadTLArray()));
            Proof.Verify(Id.RootHash);
        }
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        throw new NotImplementedException();
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        throw new NotImplementedException();
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new DispatchQueueInfo(ref reader);
}