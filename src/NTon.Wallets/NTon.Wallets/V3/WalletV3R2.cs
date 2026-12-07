using NTon.Base.TLB.Messages;
using NTon.Crypto.Ed25519;
using NTon.TLB.Cells;
using NTon.TonClient;
using NTon.Wallets.V3.TLB;

namespace NTon.Wallets.V3;

/// <summary>
/// Represents a wallet V3 R2 (wallet_v3r2) smart contract.
/// </summary>
/// <seealso href="https://docs.ton.org/participate/wallets/contracts#wallet-v3"/>
/// <inheritdoc/>
public class WalletV3R2(ITonClient client, Address address, Ed25519KeyPair keyPair, uint walletId = IWallet.DefaultId)
    : WalletV3(client, address, keyPair, walletId)
{
    private static readonly Cell ContractCode = Cell.FromBase64(Properties.Resources.WalletV3R2);
    public static async Task<WalletV3R2> InitAsync(WalletCreationOptions options, CancellationToken cancellationToken = default)
    {
        WalletV3R2 wallet = InitNonexists(options);
        await wallet.SyncData(cancellationToken).ConfigureAwait(false);

        return wallet;
    }
    public static WalletV3R2 InitNonexists(WalletCreationOptions options)
    {
        StateInit stateInit = new()
        {
            Code = ContractCode,
            Data = new WalletStorage(options).ToCell()
        };
        Address address = stateInit.CalculateAddress(options.Workchain);
        WalletV3R2 wallet = new(options.Client, address, options.KeyPair, options.WalletId)
        {
            DeployStateInit = stateInit,
        };

        return wallet;
    }
}