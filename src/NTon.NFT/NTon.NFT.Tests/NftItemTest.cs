using NTon.Base.TLB;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.NFT.TLB;
using NTon.Wallets.Tests.Mocks;

namespace NTon.NFT.Tests;

public class NftItemTest : WalletTransferAssert
{
    private readonly NftItem _nftItem;
    private readonly Address _destination = Address.CreateRandom();
    private readonly Address _collectionAddress = Address.CreateRandom();
    public NftItemTest()
    {
        SourceContract = _nftItem = new(Wallet.Object, Address.CreateRandom());
    }

    [Fact]
    public async Task Transfer()
    {
        Message message = await _nftItem.Transfer(
            _destination,
            cancellationToken: TestContext.Current.CancellationToken
        );
        NftTransfer nftTransfer = AssertMessage<NftTransfer>(message);

        Assert.True(nftTransfer.QueryId > 0);
        Assert.Equal(new NftTransfer
        {
            QueryId = nftTransfer.QueryId,
            NewOwner = new MsgAddressStd(_destination),
            ResponseDestination = new MsgAddressStd(Wallet.Object.Address),
            ForwardAmount = Grams.OneNano,
            ForwardPayload = Any.Empty
        }, nftTransfer);
    }

    [Fact]
    public async Task GetStaticData()
    {
        Message message = await _nftItem.GetStaticData(cancellationToken: TestContext.Current.CancellationToken);
        NftGetStaticData staticData = AssertMessage<NftGetStaticData>(message);

        Assert.True(staticData.QueryId > 0);
    }

    [Fact]
    public async Task GetNftData()
    {
        NftItemData compareData = new()
        {
            Inited = true,
            Index = 1,
            CollectionAddress = new MsgAddressStd(_collectionAddress),
            OwnerAddress = new MsgAddressStd(Wallet.Object.Address),
            Content = Any.Empty
        };

        SetupRunSmcMethod(compareData);

        NftItemData data = await _nftItem.GetNftData(TestContext.Current.CancellationToken);

        VerifyRunSmcMethod("get_nft_data");
        Client.VerifyNoOtherCalls();

        Assert.Equal(compareData, data);
    }
}