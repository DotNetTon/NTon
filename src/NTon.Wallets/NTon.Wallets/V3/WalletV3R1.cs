using NTon.Base.TLB.Messages;
using NTon.Crypto.Ed25519;
using NTon.TLB.Cells;
using NTon.TonClient;
using NTon.Wallets.V3.TLB;

namespace NTon.Wallets.V3;

/// <summary>
/// Represents a wallet V3 R1 (wallet_v3r1) smart contract.
/// </summary>
/// <seealso href="https://docs.ton.org/participate/wallets/contracts#wallet-v3"/>
/// <inheritdoc/>
public class WalletV3R1(ITonClient client, Address address, Ed25519KeyPair keyPair, uint walletId = IWallet.DefaultId)
    : WalletV3(client, address, keyPair, walletId)
{
    /// <summary>
    /// The wallet V3 R1 smart contract code.
    /// </summary>
    private static readonly Cell ContractCode = Cell.FromBase64(Properties.Resources.WalletV3R1);

    /// <summary>
    /// Initializes a new instance of the <see cref="WalletV3R1"/> class with syncing data from the network.
    /// </summary>
    /// <param name="options">The options to create a wallet.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the new instance of the <see cref="WalletV3R1"/> class.</returns>
    public static async Task<WalletV3R1> InitAsync(WalletCreationOptions options, CancellationToken cancellationToken = default)
    {
        WalletV3R1 wallet = InitNonexists(options);
        await wallet.SyncData(cancellationToken).ConfigureAwait(false);

        return wallet;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="WalletV3R1"/> class without syncing data from the network.
    /// </summary>
    /// <param name="options">The options to create a wallet.</param>
    /// <returns>The new instance of the <see cref="WalletV3R1"/> class.</returns>
    public static WalletV3R1 InitNonexists(WalletCreationOptions options)
    {
        StateInit stateInit = new()
        {
            Code = ContractCode,
            Data = new WalletStorage(options).ToCell()
        };
        Address address = stateInit.CalculateAddress(options.Workchain);
        WalletV3R1 wallet = new(options.Client, address, options.KeyPair, options.WalletId)
        {
            DeployStateInit = stateInit,
        };

        return wallet;
    }
    public override Task<Hash> GetPublicKey(CancellationToken cancellationToken = default) => throw new NotSupportedException();
}