using NTon.Base.TLB.Messages;
using NTon.Crypto.Ed25519;
using NTon.TLB.Cells;
using NTon.TonClient;
using NTon.Wallets.V4.TLB;

namespace NTon.Wallets.V4;

/// <summary>
/// Represents a wallet V4 R1 (wallet_v4r1) smart contract.
/// </summary>
/// <seealso href="https://docs.ton.org/participate/wallets/contracts#wallet-v4"/>
/// <inheritdoc/>
public class WalletV4R1(ITonClient client, Address address, Ed25519KeyPair keyPair, uint walletId = IWallet.DefaultId)
    : WalletV4(client, address, keyPair, walletId)
{
    /// <summary>
    /// The wallet V4 R1 smart contract code.
    /// </summary>
    private static readonly Cell ContractCode = Cell.FromBase64(Properties.Resources.WalletV4R1);

    /// <summary>
    /// Initializes a new instance of the <see cref="WalletV4R1"/> class with syncing data from the network.
    /// </summary>
    /// <param name="options">The options to create a wallet.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the new instance of the <see cref="WalletV4R1"/> class.</returns>
    public static async Task<WalletV4R1> InitAsync(WalletCreationOptions options, CancellationToken cancellationToken = default)
    {
        WalletV4R1 wallet = InitNonexists(options);
        await wallet.SyncData(cancellationToken).ConfigureAwait(false);

        return wallet;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="WalletV4R1"/> class without syncing data from the network.
    /// </summary>
    /// <param name="options">The options to create a wallet.</param>
    /// <returns>The new instance of the <see cref="WalletV4R1"/> class.</returns>
    public static WalletV4R1 InitNonexists(WalletCreationOptions options)
    {
        StateInit stateInit = new()
        {
            Code = ContractCode,
            Data = new WalletStorage(options).ToCell()
        };
        Address address = stateInit.CalculateAddress(options.Workchain);
        WalletV4R1 wallet = new(options.Client, address, options.KeyPair, options.WalletId)
        {
            DeployStateInit = stateInit
        };

        return wallet;
    }
}