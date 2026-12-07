using NTon.Base.TLB;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Jetton.TLB;
using NTon.TLB.Cells;
using NTon.Wallets.Tests.Mocks;

namespace NTon.Jetton.Tests;

public class JettonWalletTest : WalletTransferAssert
{
    private readonly JettonMaster _jettonMaster;
    private readonly JettonWallet _jettonWallet;
    private readonly Address _destination = Address.CreateRandom();
    public JettonWalletTest()
    {
        _jettonMaster = new(Client.Object, Address.CreateRandom());
        SourceContract = _jettonWallet = new(Wallet.Object, Address.CreateRandom(), _jettonMaster);
    }

    [Fact]
    public async Task Transfer()
    {
        Coins amount = Coins.FromCoins(1M);
        Message message = await _jettonWallet.Transfer(
            _destination,
            amount,
            cancellationToken: TestContext.Current.CancellationToken
        );
        JettonTransfer jettonTransfer = AssertMessage<JettonTransfer>(message);

        Assert.True(jettonTransfer.QueryId > 0);
        Assert.Equal(new JettonTransfer
        {
            QueryId = jettonTransfer.QueryId,
            Amount = amount,
            Destination = new MsgAddressStd(_destination),
            ResponseDestination = new MsgAddressStd(Wallet.Object.Address),
            ForwardAmount = Grams.OneNano,
            ForwardPayload = Any.Empty
        }, jettonTransfer);
    }

    [Fact]
    public async Task Burn()
    {
        Coins amount = Coins.FromCoins(1M);
        Message message = await _jettonWallet.Burn(
            amount,
            cancellationToken: TestContext.Current.CancellationToken
        );
        JettonBurn jettonBurn = AssertMessage<JettonBurn>(message);

        Assert.True(jettonBurn.QueryId > 0);
        Assert.Equal(new JettonBurn
        {
            QueryId = jettonBurn.QueryId,
            Amount = amount,
            ResponseDestination = new MsgAddressStd(Wallet.Object.Address)
        }, jettonBurn);
    }

    [Fact]
    public async Task TopUp()
    {
        Grams amount = Grams.FromCoins(1M);
        Message message = await _jettonWallet.TopUp(amount, TestContext.Current.CancellationToken);
        JettonTopUp jettonTopUp = AssertMessage<JettonTopUp>(message, amount);

        Assert.True(jettonTopUp.QueryId > 0);
    }

    [Fact]
    public async Task GetWalletData()
    {
        Coins balance = _jettonWallet.CreateCoins(1);
        JettonWalletData compareData = new()
        {
            Balance = Coins.One,
            OwnerAddress = new MsgAddressStd(_jettonMaster.Address),
            JettonMasterAddress = new MsgAddressStd(_jettonMaster.Address),
            JettonWalletCode = Cell.Empty
        };

        SetupRunSmcMethod(compareData);

        JettonWalletData data = await _jettonWallet.GetWalletData(TestContext.Current.CancellationToken);

        VerifyRunSmcMethod("get_wallet_data");
        Client.VerifyNoOtherCalls();

        Assert.Equal(compareData, data);
        Assert.Equal(balance, _jettonWallet.JettonBalance);
        Assert.False(_jettonWallet.WalletIsValid);
    }
}