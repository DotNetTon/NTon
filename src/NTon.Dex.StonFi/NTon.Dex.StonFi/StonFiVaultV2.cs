using NTon.Base.TLB.AccountInfo;
using NTon.Base.TLB.Stack;
using NTon.Contracts;
using NTon.Dex.StonFi.TLB;
using NTon.TonClient;
using NTon.Wallets;

namespace NTon.Dex.StonFi;

public class StonFiVaultV2 : WalletManagedSmartContract
{
    /// <inheritdoc cref="WalletManagedSmartContract(ITonClient, IAddress, AccountStatus)"/>
    public StonFiVaultV2(ITonClient client, IAddress address) : base(client, address) { }

    /// <inheritdoc cref="WalletManagedSmartContract(IWallet, IAddress, AccountStatus)"/>
    public StonFiVaultV2(IWallet wallet, IAddress address) : base(wallet, address) { }

    /// <summary>
    /// Returns VaultData structure containing current state of the Vault.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the new instance of the <see cref="VaultV2Data"/> class.</returns>
    /// <inheritdoc cref="SmartContract.RunGetMethod(string, VmStack?, CancellationToken)" path="/exception"/>
    /// <seealso href="https://docs.ston.fi/developer-section/api-reference-v2/vault#get_vault_data"/>
    public async Task<VaultV2Data> GetVaultData(CancellationToken cancellationToken = default)
    {
        VmStack stack = await RunGetMethod("get_vault_data", cancellationToken: cancellationToken).ConfigureAwait(false);

        return stack.LoadVmStackSchema<VaultV2Data>();
    }
}