using System.Diagnostics.CodeAnalysis;
using NTon.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.dispatchQueueMessage " +
    "addr:int256 " +
    "lt:long " +
    "hash:int256 " +
    "metadata:liteServer.transactionMetadata " +
    "= liteServer.DispatchQueueMessage"
)]
public record DispatchQueueMessage : TLSchema<DispatchQueueMessage>, IDeserializableTLSchema
{
    public Hash Address { get; init; } = Hash.Zero;
    public long Lt { get; init; }
    public Hash Hash { get; init; } = Hash.Zero;
    public required TransactionMetadata Metadata { get; init; }

    /// <inheritdoc/>
    public DispatchQueueMessage() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public DispatchQueueMessage(ref TLReader reader)
    {
        Address = new(ref reader);
        Lt = reader.ReadInt64();
        Hash = new(ref reader);
        Metadata = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            Address.GetPayloadSize(false) +
            Hash.GetPayloadSize(false) +
            Metadata.GetPayloadSize(false) +
            8;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Address, false);
        writer.Write(Lt);
        writer.WriteSchema(Hash, false);
        writer.WriteSchema(Metadata, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new DispatchQueueMessage(ref reader);
}