using NTon.Base.TLB.AccountInfo;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Dex.DeDust.TLB;
using NTon.Jetton;
using NTon.Jetton.Dex;
using NTon.Jetton.TLB;
using NTon.Utils;
using NTon.Wallets;

namespace NTon.Dex.DeDust;

/// <remarks>
/// Manages jettons.
/// </remarks>
/// <param name="jettonWallet"><inheritdoc cref="Jetton.JettonWallet" path="/summary"/></param>
/// <inheritdoc cref="DeDustVault"/>
/// <inheritdoc cref="WalletManagedSmartContract(IWallet, IAddress, AccountStatus)"/>
public class DeDustJettonVault(JettonWallet jettonWallet, IAddress address)
    : DeDustVault(jettonWallet.Wallet, address, new JettonAsset(jettonWallet.JettonMaster.Address))
{
    /// <summary>
    /// The Jetton wallet to interact with the vault.
    /// </summary>
    public JettonWallet JettonWallet { get; } = jettonWallet;
    public override WalletTransfer GetDepositLiquidityMessage(DepositLiquidityParams @params)
    {
        Grams gas = Grams.FromCoins(0.5M);

        return new WalletTransfer(JettonWallet.Address)
        {
            Amount = gas,
            Data = new JettonTransfer
            {
                QueryId = @params.QueryId ?? QueryIdGenerator.GetUInt64(),
                Amount = @params.Asset1TargetBalance,
                Destination = new MsgAddressStd(Address),
                ResponseDestination = new MsgAddressStd(Wallet.Address),
                ForwardAmount = gas - Grams.FromCoins(0.1M),
                ForwardPayload = new JettonDepositLiquidity
                {
                    PoolParams = @params.PoolParams,
                    Asset0TargetBalance = @params.Asset0TargetBalance,
                    Asset1TargetBalance = @params.Asset1TargetBalance,
                    MinLpAmount = @params.MinLpAmount,
                    FulfillPayload = @params.FulfillPayload,
                    RejectPayload = @params.RejectPayload
                }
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
        return Swap(new JettonVaultSwap
        {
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
        }, swapParams.Amount, swapParams.QueryId, gas, cancellationToken);
    }

    /// <param name="request">The jetton swap request.</param>
    /// <inheritdoc cref="DeDustVault.Swap(IAddress, Coins, ulong?, Grams?, CancellationToken)"/>
    public Task<Message> Swap(
        JettonVaultSwap request,
        Coins amount,
        ulong? queryId = null,
        Grams? gas = null,
        CancellationToken cancellationToken = default
    )
    {
        return JettonWallet.Transfer(new JettonTransfer
        {
            QueryId = queryId ?? QueryIdGenerator.GetUInt64(),
            Amount = amount,
            Destination = new MsgAddressStd(Address),
            ResponseDestination = new MsgAddressStd(Wallet.Address),
            ForwardAmount = Grams.FromCoins(0.15M),
            ForwardPayload = request
        }, gas ?? DefaultGas, cancellationToken);
    }
}