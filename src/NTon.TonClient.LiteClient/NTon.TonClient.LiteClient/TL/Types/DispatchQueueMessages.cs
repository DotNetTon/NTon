using System.Diagnostics.CodeAnalysis;
using NTon.Proofs;
using NTon.TL;
using NTon.TLB.Cells;
using NTon.TLB.Cells.Bag;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.dispatchQueueMessages " +
    "mode:# " +
    "id:tonNode.blockIdExt " +
    "messages:(vector liteServer.dispatchQueueMessage) " +
    "complete:Bool " +
    "proof:mode.0?bytes " +
    "messages_boc:mode.2?bytes " +
    "= liteServer.DispatchQueueMessages"
)]
public record DispatchQueueMessages : TLSchema<DispatchQueueMessages>, ILiteServerResponse
{
    /// <summary>
    /// The request mode.
    /// </summary>
    public DispatchQueueMessagesMode Mode { get; init; }

    /// <summary>
    /// The requested block.
    /// </summary>
    public required TonNodeBlockIdExt Id { get; init; }
    public required IReadOnlyList<DispatchQueueMessage> Messages { get; init; }
    public bool Complete { get; init; }
    public MerkleBlockProof? Proof { get; init; }
    public BoC? MessagesBoc { get; init; }

    /// <inheritdoc/>
    public DispatchQueueMessages() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public DispatchQueueMessages(ref TLReader reader)
    {
        Mode = (DispatchQueueMessagesMode)reader.ReadUInt32();
        Id = new(ref reader);
        Messages = reader.ReadSchemas<DispatchQueueMessage>().AsReadOnly();
        Complete = reader.ReadBool();

        if ((Mode & DispatchQueueMessagesMode.WantProof) != 0)
        {
            Proof = new(Cell.FromBoC(reader.ReadTLArray()));
            Proof.Verify(Id.RootHash);
        }

        if ((Mode & DispatchQueueMessagesMode.MessagesBoc) != 0)
        {
            ReadOnlySpan<byte> bytes = reader.ReadTLArray();

            if (bytes.Length > 0)
                MessagesBoc = new(bytes);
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
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new DispatchQueueMessages(ref reader);
}