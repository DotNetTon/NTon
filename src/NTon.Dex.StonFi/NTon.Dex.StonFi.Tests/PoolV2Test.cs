using System.Text;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;
using NTon.Dex.StonFi.TLB;
using NTon.Wallets.Tests.Mocks;

namespace NTon.Dex.StonFi.Tests;

public class PoolV2Test : WalletTransferAssert
{
    private readonly StonFiPoolV2 _pool;
    private readonly Address _address1 = Address.CreateRandom();
    private readonly Address _address2 = Address.CreateRandom();
    public PoolV2Test()
    {
        SourceContract = _pool = new(Wallet.Object, Address.CreateRandom());

        Assert.Equal(Grams.FromCoins(0.2M), SourceContract.DefaultGas);
    }

    [Fact]
    public async Task GetPoolData()
    {
        PoolV2Data result = new()
        {
            IsLocked = true,
            RouterAddress = new MsgAddressStd(_pool.Address),
            TotalSupply = new(1),
            Reserve0 = new(2),
            Reserve1 = new(3),
            Token0WalletAddress = new MsgAddressStd(_address1),
            Token1WalletAddress = new MsgAddressStd(_address2),
            LpFee = 4,
            ProtocolFee = 5,
            ProtocolFeeAddress = new MsgAddressStd(Wallet.Object.Address),
            CollectedToken0ProtocolFee = new(6),
            CollectedToken1ProtocolFee = new(7)
        };
        SetupRunSmcMethod(result);

        PoolV2Data data = await _pool.GetPoolData(TestContext.Current.CancellationToken);

        VerifyRunSmcMethod("get_pool_data");
        Client.VerifyNoOtherCalls();

        Assert.Equal(result, data);
    }

    [Fact]
    public async Task GetLpAccountAddress()
    {
        MsgAddressStd result = new(_address2);
        VmStackWriter writer = VmStack.BeginStack();
        writer.StoreCellSlice(new MsgAddressStd(Wallet.Object.Address));
        VmStack @params = writer.EndStack();

        SetupRunSmcMethod(result.AsValueCellSlice().EndStack());

        IAddress address = await _pool.GetLpAccountAddress(
            Wallet.Object.Address,
            TestContext.Current.CancellationToken
        );

        VerifyRunSmcMethod("get_lp_account_address", @params);
        Client.VerifyNoOtherCalls();

        Assert.Equal(result, address);
    }

    [Fact]
    public async Task GetPoolType()
    {
        string result = "PoolType";
        VmStackWriter writer = VmStack.BeginStack();
        writer.StoreString(result, Encoding.ASCII);

        SetupRunSmcMethod(writer.EndStack());

        string data = await _pool.GetPoolType(TestContext.Current.CancellationToken);

        VerifyRunSmcMethod("get_pool_type");
        Client.VerifyNoOtherCalls();

        Assert.Equal(result, data);
    }
}