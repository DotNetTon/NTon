using NTon.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.transactionId3 account:int256 lt:long = liteServer.TransactionId3")]
public record TransactionId3 : TLSchema<TransactionId3>, ILiteServerResponse
{
    public Hash Account { get; init; } = Hash.Zero;
    public long Lt { get; init; }

    /// <inheritdoc/>
    public TransactionId3() { }

    /// <inheritdoc/>
    public TransactionId3(ref TLReader reader)
    {
        Account = new(ref reader);
        Lt = reader.ReadInt64();
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Account.GetPayloadSize(false) + 8;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Account, false);
        writer.Write(Lt);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new TransactionId3(ref reader);
}