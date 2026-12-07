using NTon.Base.TLB.AccountInfo;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;
using NTon.Contracts;
using NTon.Dex.DeDust.TLB;
using NTon.Jetton;
using NTon.Jetton.Dex;
using NTon.TLB;
using NTon.TonClient;
using NTon.Wallets;

namespace NTon.Dex.DeDust;

/// <summary>
/// A DeDust's vault smart contract that accepts incoming transfers and informs Pool.
/// </summary>
/// <seealso href="https://docs.dedust.io/docs/concepts#vault"/>
public abstract class DeDustVault : WalletManagedSmartContract
{
    /// <summary>
    /// The asset of the vault.
    /// </summary>
    public Asset Asset { get; }
    public override Grams DefaultGas { get; set; } = Grams.FromCoins(0.25M);

    /// <param name="asset"><inheritdoc cref="Asset" path="/summary"/></param>
    /// <inheritdoc cref="WalletManagedSmartContract(ITonClient, IAddress, AccountStatus)"/>
    protected DeDustVault(ITonClient client, IAddress address, Asset asset) : base(client, address) => Asset = asset;

    /// <inheritdoc cref="WalletManagedSmartContract(IWallet, IAddress, AccountStatus)"/>
    protected DeDustVault(IWallet wallet, IAddress address, Asset asset) : base(wallet, address) => Asset = asset;

    /// <summary>
    /// Creates a message that will be used to make a deposit of a liquidity.
    /// </summary>
    /// <param name="params"><inheritdoc cref="DepositLiquidityParams" path="/summary"/></param>
    /// <returns>The wallet message that will be used to make a deposit of a liquidity.</returns>
    public abstract WalletTransfer GetDepositLiquidityMessage(DepositLiquidityParams @params);

    /// <summary>
    /// Sends message to the blockchain that will make a swap.
    /// </summary>
    /// <param name="poolAddress">The address of the <see cref="DeDustPool"/>.</param>
    /// <param name="swapParams">The DEX swap parameters.</param>
    /// <inheritdoc cref="IWalletManagedSmartContract.SendMessageViaWallet(ITLBSchema, Grams?, CancellationToken)"/>
    public abstract Task<Message> Swap(
        IAddress poolAddress,
        DexSwapParams swapParams,
        Grams? gas = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns asset of which the vault consists.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the asset of which the vault consists.</returns>
    /// <inheritdoc cref="SmartContract.RunGetMethod(string, VmStack?, CancellationToken)" path="/exception"/>
    public async Task<Asset> GetAsset(CancellationToken cancellationToken = default)
    {
        VmStack stack = await RunGetMethod("get_asset", cancellationToken: cancellationToken).ConfigureAwait(false);

        return stack.LoadTLBSchema<Asset>();
    }
    public static async Task<DeDustVault> InitAsync(
        IWallet wallet,
        IAddress address,
        Asset asset,
        CancellationToken cancellationToken = default
    )
    {
        switch (asset)
        {
            case NativeAsset:
                return new DeDustNativeVault(wallet);
            case JettonAsset jettonAsset:
            {
                JettonWallet jettonWallet = await JettonWallet.InitAsync(
                    wallet,
                    jettonAsset,
                    cancellationToken
                ).ConfigureAwait(false);

                return new DeDustJettonVault(jettonWallet, address);
            }
            default:
                throw new NotImplementedException();
        }
    }
}