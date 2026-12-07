using NTon.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema(0xB12F65AF, "liteServer.transactionId#b12f65af " +
    "mode:# " +
    "account:mode.0?int256 " +
    "lt:mode.1?long " +
    "hash:mode.2?int256 " +
    "metadata:mode.8?liteServer.transactionMetadata " +
    "= liteServer.TransactionId"
)]
public record TransactionId : TLSchema<TransactionId>, ILiteServerResponse
{
    public TransactionIdMode Mode { get; init; }
    public Hash Account { get; init; } = Hash.Zero;
    public long Lt { get; init; }
    public Hash Hash { get; init; } = Hash.Zero;
    public TransactionMetadata? Metadata { get; init; }

    /// <inheritdoc/>
    public TransactionId() { }

    /// <inheritdoc/>
    public TransactionId(ref TLReader reader)
    {
        Mode = (TransactionIdMode)reader.ReadUInt32();
        Account = (Mode & TransactionIdMode.Account) != 0 ? new(ref reader) : Hash.Zero;
        Lt = (Mode & TransactionIdMode.Lt) != 0 ? reader.ReadInt64() : 0;
        Hash = (Mode & TransactionIdMode.Hash) != 0 ? new(ref reader) : Hash.Zero;

        if ((Mode & TransactionIdMode.WithMetadata) != 0)
            Metadata = new(ref reader);
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write((uint)Mode);

        if ((Mode & TransactionIdMode.Account) != 0)
            writer.WriteSchema(Account, false);

        if ((Mode & TransactionIdMode.Lt) != 0)
            writer.Write(Lt);

        if ((Mode & TransactionIdMode.Hash) != 0)
            writer.WriteSchema(Hash, false);

        if ((Mode & TransactionIdMode.WithMetadata) != 0)
        {
            if (Metadata == null)
                throw new TLWriterException($"Need to pass the parament {nameof(Metadata)}.", ref writer);

            writer.WriteSchema(Metadata, false);
        }
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new TransactionId(ref reader);
}