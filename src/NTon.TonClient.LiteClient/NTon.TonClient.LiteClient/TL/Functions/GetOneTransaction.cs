using System.Diagnostics.CodeAnalysis;
using NTon.TL;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.getOneTransaction " +
    "id:tonNode.blockIdExt " +
    "account:liteServer.accountId " +
    "lt:long " +
    "= liteServer.TransactionInfo"
)]
public record GetOneTransaction : TLSchema<GetOneTransaction>, ILiteServerRequest<TransactionInfo>
{
    public required TonNodeBlockIdExt Id { get; init; }
    public required AccountId AccountId { get; init; }
    public ulong Lt { get; init; }

    /// <inheritdoc/>
    public GetOneTransaction() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public GetOneTransaction(ref TLReader reader)
    {
        Id = new(ref reader);
        AccountId = new(ref reader);
        Lt = reader.ReadUInt64();
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            Id.GetPayloadSize(false) +
            AccountId.GetPayloadSize(false) +
            8;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, false);
        writer.WriteSchema(AccountId, false);
        writer.Write(Lt);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new GetOneTransaction(ref reader);
}