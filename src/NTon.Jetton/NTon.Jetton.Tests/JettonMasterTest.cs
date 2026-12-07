using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;
using NTon.Jetton.TLB;
using NTon.TLB.Cells;
using NTon.Wallets.Tests.Mocks;

namespace NTon.Jetton.Tests;

public class JettonMasterTest : WalletTransferAssert
{
    private readonly JettonMaster _jettonMaster;
    private readonly Address _jettonWalletAddress = Address.CreateRandom();
    public JettonMasterTest()
    {
        SourceContract = _jettonMaster = new(Wallet.Object, Address.CreateRandom());
    }

    [Fact]
    public async Task TopUp()
    {
        Grams amount = Grams.FromCoins(1M);
        Message message = await _jettonMaster.TopUp(
            amount,
            TestContext.Current.CancellationToken
        );
        JettonTopUp jettonTopUp = AssertMessage<JettonTopUp>(message, amount);

        Assert.True(jettonTopUp.QueryId > 0);
    }

    [Fact]
    public async Task GetJettonData()
    {
        int decimals = 6;
        JettonMasterData compareData = new()
        {
            AdminAddress = new MsgAddressStd(Wallet.Object.Address),
            JettonWalletCode = Cell.Empty,
            Mintable = false,
            TotalSupply = new(1000, decimals),
            Content = new()
            {
                Name = "Name",
                Symbol = "Symbol",
                Decimals = decimals.ToString(),
                Image = "Image",
                Description = "Description"
            }
        };

        SetupRunSmcMethod(compareData);

        JettonMasterData data = await _jettonMaster.GetJettonData(TestContext.Current.CancellationToken);

        VerifyRunSmcMethod("get_jetton_data");
        Client.VerifyNoOtherCalls();

        Assert.Equal(compareData, data);
        Assert.Equal(_jettonMaster.Symbol, compareData.Content.Symbol);
        Assert.Equal(_jettonMaster.Name, compareData.Content.Name);
        Assert.Equal(_jettonMaster.Image, compareData.Content.Image);
        Assert.Equal(_jettonMaster.Description, compareData.Content.Description);
        Assert.Equal(_jettonMaster.Decimals, decimals);
        Assert.Equal(_jettonMaster.TotalSupply, compareData.TotalSupply);
        Assert.Equal(_jettonMaster.AdminAddress, compareData.AdminAddress);
        Assert.False(_jettonMaster.JettonWalletIsValid);
    }

    [Fact]
    public async Task GetWalletAddress()
    {
        MsgAddressStd result = new(_jettonWalletAddress);
        SetupRunSmcMethod(result.AsValueCellSlice().EndStack());

        IAddress address = await _jettonMaster.GetWalletAddress(
            Wallet.Object.Address,
            TestContext.Current.CancellationToken
        );

        VerifyRunSmcMethod(
            "get_wallet_address",
            new MsgAddressStd(Wallet.Object.Address).AsValueCellSlice().EndStack()
        );
        Client.VerifyNoOtherCalls();

        Assert.True(result.AddressEquals(address));
    }
}