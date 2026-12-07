using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Json;

namespace NTon.Base.TLB.AccountInfo;

/// <summary>
/// Represents a state of an address in the blockchain.
/// </summary>
/// <seealso href="https://docs.ton.org/learn/overviews/addresses#addresses-state"/>
[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(AccountActive), "account_active")]
[JsonDerivedType(typeof(AccountFrozen), "account_frozen")]
[JsonDerivedType(typeof(AccountUninit), "account_uninit")]
public abstract record AccountState : TLBSchema, IDeserializableTLBSchema<AccountState>
{
    /// <inheritdoc cref="AccountUninit"/>
    public static AccountUninit Uninit => AccountUninit.Instance;

    /// <inheritdoc/>
    internal AccountState() { }

    /// <inheritdoc/>
    internal AccountState(ref CellSlice slice) : base(ref slice) { }
    public static AccountState Deserialize(ref CellSlice slice)
    {
        if (slice.LoadBit())
            return new AccountActive(ref slice);

        if (slice.LoadBit())
            return new AccountFrozen(ref slice);

        return Uninit;
    }
}