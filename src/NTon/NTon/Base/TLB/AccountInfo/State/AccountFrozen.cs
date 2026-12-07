using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.AccountInfo;

/// <summary>
/// Address cannot perform any operations, this state contains only two hashes of the previous state (code and state cells respectively).
/// When an address's storage charge exceeds its balance, it goes into this state.
/// To unfreeze it, you can send an internal message with state_init and code which store the hashes described earlier and some Toncoin.
/// It can be difficult to recover it, so you should not allow this situation.
/// </summary>
/// <seealso href="https://docs.ton.org/learn/overviews/addresses#addresses-state"/>
[TLBSchema("account_frozen$01 state_hash:bits256 = AccountState")]
public record AccountFrozen : AccountState
{
    [JsonPropertyName("state_hash")]
    public Hash StateHash { get; init; } = Hash.Zero;

    /// <inheritdoc/>
    public AccountFrozen() { }

    /// <inheritdoc/>
    internal AccountFrozen(ref CellSlice slice) : base(ref slice) => StateHash = new(ref slice);
    public override int GetPayloadSize() => 258;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(0b01, 2); // account_frozen$01
        builder.StoreSchema(StateHash);
    }
}