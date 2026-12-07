using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;
using NTon.Dex.StonFi.TLB;
using NTon.TLB.Cells;
using NTon.Wallets.Tests.Mocks;

namespace NTon.Dex.StonFi.Tests;

public class RouterV2Test : WalletTransferAssert
{
    private readonly StonFiRouterV2 _router;
    private readonly Address _address1 = Address.CreateRandom();
    private readonly Address _address2 = Address.CreateRandom();
    public RouterV2Test()
    {
        SourceContract = _router = new(Wallet.Object, Address.CreateRandom());

        Assert.Equal(Grams.FromCoins(0.2M), SourceContract.DefaultGas);
    }

    [Fact]
    public async Task GetVaultAddress()
    {
        MsgAddressStd result = new(_address2);
        VmStackWriter writer = VmStack.BeginStack();
        writer.StoreCellSlice(new MsgAddressStd(Wallet.Object.Address));
        writer.StoreCellSlice(new MsgAddressStd(_address1));
        VmStack @params = writer.EndStack();

        SetupRunSmcMethod(result.AsValueCellSlice().EndStack());

        IAddress address = await _router.GetVaultAddress(
            Wallet.Object.Address,
            _address1,
            TestContext.Current.CancellationToken
        );

        VerifyRunSmcMethod("get_vault_address", @params);
        Client.VerifyNoOtherCalls();

        Assert.Equal(result, address);
    }

    [Fact]
    public async Task GetPoolAddress()
    {
        MsgAddressStd result = new(_address2);
        VmStackWriter writer = VmStack.BeginStack();
        writer.StoreCellSlice(new MsgAddressStd(Wallet.Object.Address));
        writer.StoreCellSlice(new MsgAddressStd(_address1));
        VmStack @params = writer.EndStack();

        SetupRunSmcMethod(result.AsValueCellSlice().EndStack());

        IAddress address = await _router.GetPoolAddress(
            Wallet.Object.Address,
            _address1,
            TestContext.Current.CancellationToken
        );

        VerifyRunSmcMethod("get_pool_address", @params);
        Client.VerifyNoOtherCalls();

        Assert.Equal(result, address);
    }

    [Fact]
    public async Task GetRouterData()
    {
        RouterV2Data result = new()
        {
            Id = 1,
            DexType = "DexType",
            IsLocked = true,
            AdminAddress = new MsgAddressStd(Wallet.Object.Address),
            TempUpgrade = Cell.Empty,
            PoolCode = Cell.Empty,
            JettonLpWalletCode = Cell.Empty,
            LpAccountCode = Cell.Empty,
            VaultCode = Cell.Empty
        };
        SetupRunSmcMethod(result);

        RouterV2Data data = await _router.GetRouterData(TestContext.Current.CancellationToken);

        VerifyRunSmcMethod("get_router_data");
        Client.VerifyNoOtherCalls();

        Assert.Equal(result, data);
    }

    [Fact]
    public async Task GetRouterVersion()
    {
        RouterV2Version result = new()
        {
            Major = 1,
            Minor = 2,
            Development = "Development"
        };
        SetupRunSmcMethod(result);

        RouterV2Version data = await _router.GetRouterVersion(TestContext.Current.CancellationToken);

        VerifyRunSmcMethod("get_router_version");
        Client.VerifyNoOtherCalls();

        Assert.Equal(result, data);
    }
}