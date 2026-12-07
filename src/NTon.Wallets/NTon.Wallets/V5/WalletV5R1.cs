using NTon.Base.TLB.Messages;
using NTon.Crypto.Ed25519;
using NTon.TLB.Cells;
using NTon.TLB.Cells.Exotic;
using NTon.TonClient;
using NTon.Wallets.V5.TLB;

namespace NTon.Wallets.V5;

/// <summary>
/// Represents a wallet V5 R12 (wallet_v5r1) smart contract.
/// </summary>
/// <seealso href="https://docs.ton.org/participate/wallets/contracts#wallet-v5"/>
/// <inheritdoc/>
public class WalletV5R1(ITonClient client, Address address, Ed25519KeyPair keyPair, uint walletId = WalletV5.DefaultId)
    : WalletV5(client, address, keyPair, walletId)
{
    /// <summary>
    /// The wallet V5 R1 smart contract code.
    /// </summary>
    private static readonly Cell ContractCode;

    /// <summary>
    /// The wallet V5 R1 smart contract library.
    /// </summary>
    private static readonly LibraryCell ContractLibrary;
    static WalletV5R1()
    {
        ContractCode = Cell.FromBase64(Properties.Resources.WalletV5R1);
        ContractLibrary = LibraryCell.FromCell(ContractCode);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="WalletV5R1"/> class with syncing data from the network.
    /// </summary>
    /// <param name="options">The options to create a wallet.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the new instance of the <see cref="WalletV5R1"/> class.</returns>
    public static async Task<WalletV5R1> InitAsync(WalletV5Options options, CancellationToken cancellationToken = default)
    {
        WalletV5R1 wallet = InitNonexists(options);
        await wallet.SyncData(cancellationToken).ConfigureAwait(false);

        return wallet;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="WalletV5R1"/> class without syncing data from the network.
    /// </summary>
    /// <param name="options">The options to create a wallet.</param>
    /// <returns>The new instance of the <see cref="WalletV5R1"/> class.</returns>
    public static WalletV5R1 InitNonexists(WalletV5Options options)
    {
        StateInit stateInit = new()
        {
            Code = options.UseLibrary ? ContractLibrary : ContractCode,
            Data = new WalletStorage(options).ToCell()
        };
        Address address = stateInit.CalculateAddress(options.Workchain);
        WalletV5R1 wallet = new(options.Client, address, options.KeyPair, options.WalletId)
        {
            DeployStateInit = stateInit,
        };

        return wallet;
    }
}