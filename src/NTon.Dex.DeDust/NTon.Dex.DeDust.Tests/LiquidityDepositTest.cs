using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Dex.DeDust.TLB;
using NTon.Wallets.Tests.Mocks;

namespace NTon.Dex.DeDust.Tests;

public class LiquidityDepositTest : WalletTransferAssert
{
    private readonly DeDustLiquidityDeposit _liquidityDeposit;
    public LiquidityDepositTest()
    {
        SourceContract = _liquidityDeposit = new(Wallet.Object, Address.CreateRandom());

        Assert.Equal(Grams.FromCoins(0.2M), SourceContract.DefaultGas);
    }

    [Fact]
    public async Task CancelPendingDeposits()
    {
        Message message = await _liquidityDeposit.CancelPendingDeposits(TestContext.Current.CancellationToken);
        CancelPendingDeposits cancelPendingDeposits = AssertMessage<CancelPendingDeposits>(message);

        Assert.True(cancelPendingDeposits.QueryId > 0);
        Assert.Equal(new CancelPendingDeposits
        {
            QueryId = cancelPendingDeposits.QueryId
        }, cancelPendingDeposits);
    }
}