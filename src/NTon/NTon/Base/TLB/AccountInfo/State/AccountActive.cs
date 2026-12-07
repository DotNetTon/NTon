using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TLB.Messages;
using NTon.TLB;

namespace NTon.Base.TLB.AccountInfo;

/// <summary>
/// Address has smart contract code, persistent data and balance.
/// At this state it can perform some logic during the transaction and change its persistent data.
/// An address enters this state when it was uninitialized and there was an incoming message with state_init param
/// (note, that to be able to deploy this address, hash of state_init and code must be equal to address).
/// </summary>
/// <seealso href="https://docs.ton.org/learn/overviews/addresses#addresses-state"/>
[TLBSchema("account_active$1 _:StateInit = AccountState")]
public record AccountActive : AccountState
{
    [JsonPropertyName("_")]
    public required StateInit StateInit { get; init; }

    /// <inheritdoc/>
    public AccountActive() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal AccountActive(ref CellSlice slice) : base(ref slice) => StateInit = new(ref slice);
    public override int GetPayloadSize() => 1 + StateInit.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreBit(true); // account_active$1
        builder.StoreSchema(StateInit);
    }
}