using NTon.Base.TLB.AccountInfo;
using NTon.Base.TLB.Messages;
using NTon.Dex.DeDust.TLB;
using NTon.TonClient;
using NTon.Utils;
using NTon.Wallets;

namespace NTon.Dex.DeDust;

public class DeDustLiquidityDeposit : WalletManagedSmartContract
{
    /// <inheritdoc cref="WalletManagedSmartContract(ITonClient, IAddress, AccountStatus)"/>
    public DeDustLiquidityDeposit(ITonClient client, IAddress address) : base(client, address) { }

    /// <inheritdoc cref="WalletManagedSmartContract(IWallet, IAddress, AccountStatus)"/>
    public DeDustLiquidityDeposit(IWallet wallet, IAddress address) : base(wallet, address) { }
    public virtual Task<Message> CancelPendingDeposits(CancellationToken cancellationToken = default)
        => CancelPendingDeposits(new CancelPendingDeposits { QueryId = QueryIdGenerator.GetUInt64() }, cancellationToken);
    public virtual Task<Message> CancelPendingDeposits(
        CancelPendingDeposits request,
        CancellationToken cancellationToken = default
    ) => SendMessageViaWallet(request, cancellationToken: cancellationToken);
}