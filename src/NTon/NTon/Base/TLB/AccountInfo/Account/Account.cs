using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Json;

namespace NTon.Base.TLB.AccountInfo;

/// <summary>
/// Smart contract information.
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(AccountExist), "account")]
[JsonDerivedType(typeof(AccountNone), "account_none")]
public abstract record Account : TLBSchema, IDeserializableTLBSchema<Account>
{
    /// <inheritdoc cref="AccountNone"/>
    public static AccountNone None => AccountNone.Instance;

    /// <inheritdoc/>
    internal Account() { }

    /// <inheritdoc/>
    internal Account(ref CellSlice slice) : base(ref slice) { }
    public static Account Deserialize(ref CellSlice slice) => slice.LoadBit() ? new AccountExist(ref slice) : None;
}