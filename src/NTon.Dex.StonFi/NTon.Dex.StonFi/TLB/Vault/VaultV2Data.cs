using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;

namespace NTon.Dex.StonFi.TLB;

/// <summary>
/// The structure containing current state of the <see cref="StonFiVaultV2"/>.
/// </summary>
/// <seealso href="https://docs.ston.fi/docs/developer-section/api-reference-v2/vault#get_vault_data"/>
public record VaultV2Data : VmStackSchema, IDeserializableVmStackSchema<VaultV2Data>
{
    /// <summary>
    /// Owner of this Vault.
    /// </summary>
    public MsgAddress OwnerAddress { get; init; } = MsgAddress.None;

    /// <summary>
    /// Address of Router's jetton wallet for tokens.
    /// </summary>
    public MsgAddress TokenAddress { get; init; } = MsgAddress.None;

    /// <summary>
    /// Router's address.
    /// </summary>
    public MsgAddress RouterAddress { get; init; } = MsgAddress.None;

    /// <summary>
    /// Amount of tokens collected.
    /// </summary>
    public Coins DepositedAmount { get; init; } = Coins.Zero;

    /// <inheritdoc/>
    public VaultV2Data() { }

    /// <inheritdoc/>
    public VaultV2Data(ref VmStackReader reader) : base(ref reader)
    {
        OwnerAddress = reader.LoadTLBSchema<MsgAddress>();
        TokenAddress = reader.LoadTLBSchema<MsgAddress>();
        RouterAddress = reader.LoadTLBSchema<MsgAddress>();
        DepositedAmount = reader.LoadCoins();
    }
    public override void Serialize(ref VmStackWriter writer)
    {
        writer.StoreCellSlice(OwnerAddress);
        writer.StoreCellSlice(TokenAddress);
        writer.StoreCellSlice(RouterAddress);
        writer.StoreCoins(DepositedAmount);
    }
    public static VaultV2Data Deserialize(ref VmStackReader reader) => new(ref reader);
}