using NTon.Base.TLB.AccountInfo;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Dex.DeDust.TLB;
using NTon.Jetton.Dex;
using NTon.TonClient;
using NTon.Utils;
using NTon.Wallets;

namespace NTon.Dex.DeDust;

/// <inheritdoc/>
/// <remarks>
/// Handles the native coin (Toncoin).
/// </remarks>
public class DeDustNativeVault : DeDustVault
{
    public static IAddress ContractAddress { get; } = NTon.Address.FromString("0:dae153a74d894bbc32748198cd626e4f5df4a69ad2fa56ce80fc2644b5708d20");

    /// <inheritdoc cref="WalletManagedSmartContract(ITonClient, IAddress, AccountStatus)"/>
    public DeDustNativeVault(ITonClient client, IAddress address) : base(client, address, Asset.Native) { }

    /// <inheritdoc cref="WalletManagedSmartContract(IWallet, IAddress, AccountStatus)"/>
    public DeDustNativeVault(IWallet wallet, IAddress address) : base(wallet, address, Asset.Native) { }

    /// <inheritdoc cref="WalletManagedSmartContract(ITonClient, IAddress, AccountStatus)"/>
    public DeDustNativeVault(ITonClient client) : base(client, ContractAddress, Asset.Native) { }

    /// <inheritdoc cref="WalletManagedSmartContract(IWallet, IAddress, AccountStatus)"/>
    public DeDustNativeVault(IWallet wallet) : base(wallet, ContractAddress, Asset.Native) { }
    public override WalletTransfer GetDepositLiquidityMessage(DepositLiquidityParams @params)
    {
        return new WalletTransfer(Address)
        {
            Amount = @params.Asset0TargetBalance + DefaultGas,
            Data = new NativeDepositLiquidity
            {
                QueryId = @params.QueryId ?? QueryIdGenerator.GetUInt64(),
                Amount = @params.Asset0TargetBalance.ToGrams(),
                PoolParams = @params.PoolParams,
                Asset0TargetBalance = @params.Asset0TargetBalance,
                Asset1TargetBalance = @params.Asset1TargetBalance,
                MinLpAmount = @params.MinLpAmount,
                FulfillPayload = @params.FulfillPayload,
                RejectPayload = @params.RejectPayload
            }
        };
    }
    public override Task<Message> Swap(
        IAddress poolAddress,
        DexSwapParams swapParams,
        Grams? gas = null,
        CancellationToken cancellationToken = default
    )
    {
        return Swap(new NativeVaultSwap
        {
            QueryId = swapParams.QueryId,
            Amount = swapParams.Amount.ToGrams(),
            Step = new()
            {
                PoolAddress = new MsgAddressStd(poolAddress),
                Params = new()
                {
                    Limit = swapParams.MinimumOut
                }
            },
            Params = new()
            {
                Deadline = swapParams.GetTxDeadline()
            }
        }, gas, cancellationToken);
    }

    /// <param name="request">The native swap request.</param>
    /// <inheritdoc cref="DeDustVault.Swap(IAddress, Coins, ulong?, Grams?, CancellationToken)"/>
    public Task<Message> Swap(NativeVaultSwap request, Grams? gas = null, CancellationToken cancellationToken = default)
        => SendMessageViaWallet(request, request.Amount + (gas ?? DefaultGas), cancellationToken);
}