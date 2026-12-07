using System.Diagnostics.CodeAnalysis;
using NTon.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.transactionMetadata " +
    "mode:# " +
    "depth:int " +
    "initiator:liteServer.accountId " +
    "initiator_lt:long " +
    "= liteServer.TransactionMetadata"
)]
public record TransactionMetadata : TLSchema<TransactionMetadata>, IDeserializableTLSchema
{
    public TransactionIdMode Mode { get; init; }
    public int Depth { get; init; }
    public required AccountId Initiator { get; init; }
    public long InitiatorLt { get; init; }

    /// <inheritdoc/>
    public TransactionMetadata() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public TransactionMetadata(ref TLReader reader)
    {
        Mode = (TransactionIdMode)reader.ReadUInt32();
        Depth = reader.ReadInt32();
        Initiator = new(ref reader);
        InitiatorLt = reader.ReadInt64();
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            Initiator.GetPayloadSize(false) +
            16;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write((uint)Mode);
        writer.Write(Depth);
        writer.WriteSchema(Initiator, false);
        writer.Write(InitiatorLt);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new TransactionMetadata(ref reader);
}