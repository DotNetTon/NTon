using System.Diagnostics.CodeAnalysis;
using NTon.TL;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

/// <summary>
/// The account state request.
/// </summary>
[TLSchema("liteServer.getAccountState id:tonNode.blockIdExt account:liteServer.accountId = liteServer.AccountState")]
public record GetAccountState : TLSchema<GetAccountState>, ILiteServerRequest<AccountState>
{
    /// <summary>
    /// The block ID, as of which the account data will be returned.
    /// </summary>
    public required TonNodeBlockIdExt Id { get; init; }

    /// <summary>
    /// The requested account.
    /// </summary>
    public required AccountId AccountId { get; init; }

    /// <inheritdoc/>
    public GetAccountState() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public GetAccountState(ref TLReader reader)
    {
        Id = new(ref reader);
        AccountId = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Id.GetPayloadSize(false) + AccountId.GetPayloadSize(false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, false);
        writer.WriteSchema(AccountId, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new GetAccountState(ref reader);
}