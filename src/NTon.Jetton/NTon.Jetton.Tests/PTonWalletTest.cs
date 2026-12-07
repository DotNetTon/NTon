using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Jetton.PTon;
using NTon.Jetton.PTon.TLB;
using NTon.Wallets.Tests.Mocks;

namespace NTon.Jetton.Tests;

public class PTonWalletTest : WalletTransferAssert
{
    private readonly PTonMaster _jettonMaster;
    private readonly PTonWallet _jettonWallet;
    public PTonWalletTest()
    {
        _jettonMaster = new(Wallet.Object);
        SourceContract = _jettonWallet = new(Wallet.Object, Address.CreateRandom(), _jettonMaster);
    }

    [Fact]
    public async Task DeployWallet()
    {
        Grams amount = Grams.One;
        Message message = await _jettonWallet.TonTransfer(
            amount,
            cancellationToken: TestContext.Current.CancellationToken
        );
        PTonTransfer tonTransfer = AssertMessage<PTonTransfer>(
            message,
            amount + _jettonWallet.DefaultGas
        );

        Assert.True(tonTransfer.QueryId > 0);
        Assert.Equal(new PTonTransfer
        {
            QueryId = tonTransfer.QueryId,
            TonAmount = amount,
            RefundAddress = new MsgAddressStd(Wallet.Object.Address)
        }, tonTransfer);
    }
}