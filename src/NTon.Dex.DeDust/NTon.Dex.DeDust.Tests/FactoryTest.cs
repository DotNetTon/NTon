using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;
using NTon.Dex.DeDust.TLB;
using NTon.Wallets.Tests.Mocks;

namespace NTon.Dex.DeDust.Tests;

public class FactoryTest : WalletTransferAssert
{
    private readonly DeDustFactory _factory;
    private readonly NativeAsset _asset0 = Asset.Native;
    private readonly JettonAsset _asset1 = new(Address.CreateRandom());
    private readonly Address _address = Address.CreateRandom();
    public FactoryTest()
    {
        SourceContract = _factory = new(Wallet.Object);

        Assert.Equal(Grams.FromCoins(0.1M), SourceContract.DefaultGas);
    }

    [Fact]
    public async Task CreatePool()
    {
        Message message = await _factory.CreatePool(_asset0, _asset1, TestContext.Current.CancellationToken);
        CreateVolatilePool createPool = AssertMessage<CreateVolatilePool>(message);

        Assert.True(createPool.QueryId > 0);
        Assert.Equal(new CreateVolatilePool
        {
            QueryId = createPool.QueryId,
            Asset0 = _asset0,
            Asset1 = _asset1
        }, createPool);
    }

    [Fact]
    public async Task CreateVault()
    {
        Message message = await _factory.CreateVault(_asset0, TestContext.Current.CancellationToken);
        CreateVault createVault = AssertMessage<CreateVault>(message);

        Assert.True(createVault.QueryId > 0);
        Assert.Equal(new CreateVault
        {
            QueryId = createVault.QueryId,
            Asset = _asset0
        }, createVault);
    }

    [Fact]
    public async Task GetVaultAddress()
    {
        MsgAddressStd result = new(_address);
        SetupRunSmcMethod(result.AsValueCellSlice().EndStack());

        IAddress address = await _factory.GetVaultAddress(_asset0, TestContext.Current.CancellationToken);

        VerifyRunSmcMethod(
            "get_vault_address",
            _asset0.AsValueCellSlice().EndStack()
        );
        Client.VerifyNoOtherCalls();

        Assert.True(result.AddressEquals(address));
    }

    [Fact]
    public async Task GetPoolAddress()
    {
        MsgAddressStd result = new(_address);
        VmStackWriter writer = VmStack.BeginStack();
        writer.StoreInteger((long)PoolType.Volatile);
        writer.StoreCellSlice(_asset0);
        writer.StoreCellSlice(_asset1);
        VmStack @params = writer.EndStack();

        SetupRunSmcMethod(result.AsValueCellSlice().EndStack());

        IAddress address = await _factory.GetPoolAddress(
            PoolType.Volatile,
            _asset0,
            _asset1,
            TestContext.Current.CancellationToken
        );

        VerifyRunSmcMethod("get_pool_address", @params);
        Client.VerifyNoOtherCalls();

        Assert.True(result.AddressEquals(address));
    }

    [Fact]
    public async Task GetLiquidityDepositAddress()
    {
        MsgAddressStd result = new(_address);
        VmStackWriter writer = VmStack.BeginStack();
        writer.StoreCellSlice(new MsgAddressStd(Wallet.Object.Address));
        writer.StoreInteger((long)PoolType.Volatile);
        writer.StoreCellSlice(_asset0);
        writer.StoreCellSlice(_asset1);
        VmStack @params = writer.EndStack();

        SetupRunSmcMethod(result.AsValueCellSlice().EndStack());

        IAddress address = await _factory.GetLiquidityDepositAddress(
            Wallet.Object.Address,
            PoolType.Volatile,
            _asset0,
            _asset1,
            TestContext.Current.CancellationToken
        );

        VerifyRunSmcMethod("get_liquidity_deposit_address", @params);
        Client.VerifyNoOtherCalls();

        Assert.True(result.AddressEquals(address));
    }
}