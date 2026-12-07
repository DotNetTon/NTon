using NTon.Base.TLB;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;
using NTon.NFT.TLB;
using NTon.Wallets.Tests.Mocks;

namespace NTon.NFT.Tests;

public class NftCollectionTest : WalletTransferAssert
{
    private readonly NftCollection _nftCollection;
    private readonly Address _nftItemAddress = Address.CreateRandom();
    public NftCollectionTest()
    {
        SourceContract = _nftCollection = new(Wallet.Object, Address.CreateRandom());
    }

    [Fact]
    public async Task GetCollectionData()
    {
        NftCollectionData compareData = new()
        {
            NextItemIndex = 1,
            OwnerAddress = new MsgAddressStd(Wallet.Object.Address),
            Content = new()
            {
                Name = "Name",
                Symbol = "Symbol",
                Image = "Image",
                Description = "Description"
            }
        };

        SetupRunSmcMethod(compareData);

        NftCollectionData data = await _nftCollection.GetCollectionData(TestContext.Current.CancellationToken);

        VerifyRunSmcMethod("get_collection_data");
        Client.VerifyNoOtherCalls();

        Assert.Equal(compareData, data);
    }

    [Fact]
    public async Task GetNftAddressByIndex()
    {
        MsgAddressStd result = new(_nftItemAddress);
        VmStackWriter writer = VmStack.BeginStack();
        writer.StoreInteger(1);
        VmStack @params = writer.EndStack();

        SetupRunSmcMethod(result.AsValueCellSlice().EndStack());

        IAddress address = await _nftCollection.GetNftAddressByIndex(1, TestContext.Current.CancellationToken);

        VerifyRunSmcMethod("get_nft_address_by_index", @params);
        Client.VerifyNoOtherCalls();

        Assert.True(result.AddressEquals(address));
    }

    [Fact]
    public async Task GetRoyaltyParams()
    {
        NftRoyaltyParams compareData = new()
        {
            Numerator = 1,
            Denominator = 2,
            Destination = new MsgAddressStd(Wallet.Object.Address)
        };

        SetupRunSmcMethod(compareData);

        INftRoyaltyParams data = await _nftCollection.GetRoyaltyParams(TestContext.Current.CancellationToken);

        VerifyRunSmcMethod("royalty_params");
        Client.VerifyNoOtherCalls();

        Assert.Equal(compareData, data);
    }

    [Fact]
    public async Task GetNftContent()
    {
        Any result = Any.Empty;
        VmStackWriter writer = VmStack.BeginStack();
        writer.StoreStackValue(VmValueTinyInt.One);
        writer.StoreCell(result);
        VmStack @params = writer.EndStack();

        SetupRunSmcMethod(result.AsValueCell().EndStack());

        Any content = await _nftCollection.GetNftContent(1, result, TestContext.Current.CancellationToken);

        VerifyRunSmcMethod("get_nft_content", @params);
        Client.VerifyNoOtherCalls();

        Assert.Equal(result, content);
    }
}