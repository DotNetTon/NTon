using NTon.TLB;

namespace NTon.Base.TLB.AccountInfo;

/// <summary>
/// Address has some data, which contains balance and meta info.
/// At this state address doesn't have any smart contract code/persistent data yet.
/// An address enters this state, for example, when it was in a nonexist state, and another address sent tokens to it.
/// </summary>
/// <seealso href="https://docs.ton.org/learn/overviews/addresses#addresses-state"/>
[TLBSchema("account_uninit$00 = AccountState")]
public record AccountUninit : AccountState
{
    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static AccountUninit Instance { get; } = new();

    /// <inheritdoc/>
    public AccountUninit() { }
    public override int GetPayloadSize() => 2;
    public override void Serialize(ref CellBuilder builder) => builder.StoreUInt8(0x00, 2); // account_uninit$00
}