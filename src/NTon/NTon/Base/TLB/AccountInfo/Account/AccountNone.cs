using NTon.TLB;

namespace NTon.Base.TLB.AccountInfo;

/// <summary>
/// The state of a non-existent smart contract.
/// </summary>
/// <seealso href="https://docs.ton.org/learn/overviews/addresses#addresses-state"/>
[TLBSchema("account_none$0 = Account")]
public record AccountNone : Account
{
    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static AccountNone Instance { get; } = new();

    /// <inheritdoc/>
    public AccountNone() { }
    public override int GetPayloadSize() => 1;
    public override void Serialize(ref CellBuilder builder) => builder.StoreBit(false); // account_none$0
}