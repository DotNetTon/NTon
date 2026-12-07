using NTon.Base.TLB.Messages;
using NTon.Jetton.PTon;
using NTon.Jetton.PTon.TLB;
using NTon.Wallets.Tests.Mocks;

namespace NTon.Jetton.Tests;

public class PTonMasterTest : WalletTransferAssert
{
    private readonly PTonMaster _jettonMaster;
    public PTonMasterTest()
    {
        SourceContract = _jettonMaster = new(Wallet.Object);
    }

    [Fact]
    public async Task DeployWallet()
    {
        Message message = await _jettonMaster.DeployWallet(
            Wallet.Object.Address,
            cancellationToken: TestContext.Current.CancellationToken
        );
        DeployWallet deployWallet = AssertMessage<DeployWallet>(message);

        Assert.True(deployWallet.QueryId > 0);
        Assert.Equal(new DeployWallet
        {
            QueryId = deployWallet.QueryId,
            ExcessesAddress = new MsgAddressStd(Wallet.Object.Address),
            OwnerAddress = new MsgAddressStd(Wallet.Object.Address)
        }, deployWallet);
    }

    [Fact]
    public async Task GetVersion()
    {
        PTonVersion compareData = new()
        {
            Major = 1,
            Minor = 2,
            Development = "Development"
        };

        SetupRunSmcMethod(compareData);

        PTonVersion data = await _jettonMaster.GetVersion(TestContext.Current.CancellationToken);

        VerifyRunSmcMethod("get_version");
        Client.VerifyNoOtherCalls();

        Assert.Equal(compareData, data);
    }
}