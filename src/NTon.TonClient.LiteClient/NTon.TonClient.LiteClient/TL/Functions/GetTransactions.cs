using System.Diagnostics.CodeAnalysis;
using NTon.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.getTransactions " +
    "count:# " +
    "account:liteServer.accountId " +
    "lt:long " +
    "hash:int256 " +
    "= liteServer.TransactionList"
)]
public record GetTransactions : TLSchema<GetTransactions>, ILiteServerRequest<TransactionList>
{
    public uint Count { get; init; }
    public required AccountId AccountId { get; init; }
    public ulong Lt { get; init; }
    public Hash Hash { get; init; } = Hash.Zero;

    /// <inheritdoc/>
    public GetTransactions() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public GetTransactions(ref TLReader reader)
    {
        Count = reader.ReadUInt32();
        AccountId = new(ref reader);
        Lt = reader.ReadUInt64();
        Hash = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            AccountId.GetPayloadSize(false) +
            Hash.GetPayloadSize(false) +
            12;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write(Count);
        writer.WriteSchema(AccountId, false);
        writer.Write(Lt);
        writer.WriteSchema(Hash, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new GetTransactions(ref reader);
}