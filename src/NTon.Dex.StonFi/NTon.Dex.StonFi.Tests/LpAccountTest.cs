using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Dex.StonFi.TLB;
using NTon.Jetton.PTon.TLB;
using NTon.Wallets.Tests.Mocks;

namespace NTon.Dex.StonFi.Tests;

public class LpAccountTest : WalletTransferAssert
{
    private readonly StonFiLpAccount _lpAccount;
    private readonly Address _address1 = Address.CreateRandom();
    private readonly Address _address2 = Address.CreateRandom();
    public LpAccountTest()
    {
        SourceContract = _lpAccount = new(Wallet.Object, Address.CreateRandom());

        Assert.Equal(Grams.FromCoins(0.3M), SourceContract.DefaultGas);
    }

    [Fact]
    public async Task GetLpAccountData()
    {
        LpAccountData result = new()
        {
            UserAddress = new MsgAddressStd(_address1),
            PoolAddress = new MsgAddressStd(_address2),
            Amount0 = new(1),
            Amount1 = new(2)
        };
        SetupRunSmcMethod(result);

        LpAccountData data = await _lpAccount.GetLpAccountData(TestContext.Current.CancellationToken);

        VerifyRunSmcMethod("get_lp_account_data");
        Client.VerifyNoOtherCalls();

        Assert.Equal(result, data);
    }

    [Fact]
    public async Task RefundMe()
    {
        Message message = await _lpAccount.RefundMe(TestContext.Current.CancellationToken);
        RefundMe refundMe = AssertMessage<RefundMe>(message);

        Assert.True(refundMe.QueryId > 0);
    }

    [Fact]
    public async Task ResetGas()
    {
        Message message = await _lpAccount.ResetGas(TestContext.Current.CancellationToken);
        ResetGas resetGas = AssertMessage<ResetGas>(message);

        Assert.True(resetGas.QueryId > 0);
    }
}