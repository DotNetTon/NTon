using NTon.Base.TLB.AccountInfo;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;
using NTon.Contracts;
using NTon.Dex.StonFi.TLB;
using NTon.Jetton.PTon.TLB;
using NTon.TonClient;
using NTon.Utils;
using NTon.Wallets;

namespace NTon.Dex.StonFi;

public class StonFiLpAccount : WalletManagedSmartContract
{
    public override Grams DefaultGas { get; set; } = Grams.FromCoins(0.3M);

    /// <inheritdoc cref="WalletManagedSmartContract(ITonClient, IAddress, AccountStatus)"/>
    public StonFiLpAccount(ITonClient client, IAddress address) : base(client, address) { }

    /// <inheritdoc cref="WalletManagedSmartContract(IWallet, IAddress, AccountStatus)"/>
    public StonFiLpAccount(IWallet wallet, IAddress address) : base(wallet, address) { }

    /// <summary>
    /// Returns current state of the LpAccount.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the new instance of the <see cref="LpAccountData"/> class.</returns>
    /// <inheritdoc cref="SmartContract.RunGetMethod(string, VmStack?, CancellationToken)" path="/exception"/>
    public async Task<LpAccountData> GetLpAccountData(CancellationToken cancellationToken = default)
    {
        VmStack stack = await RunGetMethod("get_lp_account_data", cancellationToken: cancellationToken).ConfigureAwait(false);

        return stack.LoadVmStackSchema<LpAccountData>();
    }
    public Task<Message> RefundMe(CancellationToken cancellationToken = default)
        => RefundMe(new RefundMe { QueryId = QueryIdGenerator.GetUInt64() }, cancellationToken);
    public Task<Message> RefundMe(RefundMe request, CancellationToken cancellationToken = default)
        => SendMessageViaWallet(request, cancellationToken: cancellationToken);
    public Task<Message> ResetGas(CancellationToken cancellationToken = default)
    {
        return SendMessageViaWallet(new ResetGas
        {
            QueryId = QueryIdGenerator.GetUInt64()
        }, cancellationToken: cancellationToken);
    }
}