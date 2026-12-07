using System.Text;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;
using NTon.Base.TLB.Text;
using NTon.DNS.Domain.TLB;
using NTon.DNS.TLB;
using NTon.Wallets.Tests.Mocks;

namespace NTon.DNS.Domain.Tests;

public class TonDomainItemTest : WalletTransferAssert
{
    private readonly TonDomainItem _domain;
    public TonDomainItemTest()
    {
        SourceContract = _domain = new(Wallet.Object, Address.CreateRandom());
    }

    [Fact]
    public async Task PlaceBid()
    {
        Grams bid = Grams.One;
        Message message = await _domain.PlaceBid(bid, TestContext.Current.CancellationToken);
        TextComment schema = AssertMessage<TextComment>(message, bid);

        Assert.True(string.IsNullOrEmpty(schema.Text));
    }

    [Fact]
    public async Task ReleaseBalance()
    {
        Message message = await _domain.ReleaseBalance(Grams.One, TestContext.Current.CancellationToken);
        DnsBalanceRelease schema = AssertMessage<DnsBalanceRelease>(message, Grams.One);

        Assert.True(schema.QueryId > 0);
    }

    public static IEnumerable<TheoryDataRow<IDnsRecord>> DnsRecord =>
    [
        new DnsAdnlAddress { AdnlAddress = Hash.CreateRandom() },
        new DnsNextResolver { Resolver = new MsgAddressStd(Address.CreateRandom()) },
        new DnsSmcAddress { SmcAddress = new MsgAddressStd(Address.CreateRandom()) },
        new DnsStorageAddress { BagId = Hash.CreateRandom() }
    ];

    [Theory]
    [MemberData(nameof(DnsRecord))]
    public async Task ChangeDnsRecord(IDnsRecord record)
    {
        Message message = await _domain.ChangeDnsRecord(record, TestContext.Current.CancellationToken);
        ChangeDnsRecord schema = AssertMessage<ChangeDnsRecord>(message, SourceContract.DefaultGas);

        Assert.True(schema.QueryId > 0);
        Assert.Equal(record.RecordType.ToHash(), schema.Key);
        Assert.NotNull(schema.Value);
        Assert.Equal(record, schema.Value);
    }

    [Theory]
    [InlineData(DnsRecordType.NextResolver)]
    [InlineData(DnsRecordType.Wallet)]
    [InlineData(DnsRecordType.Site)]
    [InlineData(DnsRecordType.Storage)]
    public async Task RemoveDnsRecord(DnsRecordType recordType)
    {
        Message message = await _domain.RemoveDnsRecord(recordType, TestContext.Current.CancellationToken);
        ChangeDnsRecord schema = AssertMessage<ChangeDnsRecord>(message, SourceContract.DefaultGas);

        Assert.True(schema.QueryId > 0);
        Assert.Equal(recordType.ToHash(), schema.Key);
        Assert.Null(schema.Value);
    }

    public static IEnumerable<TheoryDataRow<MsgAddress>> OwnerAddress =>
    [
        MsgAddress.None,
        new MsgAddressStd(Address.CreateRandom())
    ];

    [Theory]
    [MemberData(nameof(OwnerAddress))]
    public async Task GetOwnerAddress(MsgAddress returnsAddress)
    {
        SetupRunSmcMethod(returnsAddress.AsValueCellSlice().EndStack());

        MsgAddress data = await _domain.GetOwnerAddress(TestContext.Current.CancellationToken);

        VerifyRunSmcMethod("get_editor");
        Client.VerifyNoOtherCalls();

        Assert.Equal(returnsAddress, data);
    }

    [Fact]
    public async Task GetDomainName()
    {
        string result = "test";
        VmStackWriter writer = VmStack.BeginStack();
        writer.StoreString(result, Encoding.ASCII);

        SetupRunSmcMethod(writer.EndStack());

        string data = await _domain.GetDomainName(TestContext.Current.CancellationToken);

        VerifyRunSmcMethod("get_domain");
        Client.VerifyNoOtherCalls();

        Assert.Equal(result, data);
    }

    public static IEnumerable<TheoryDataRow<DomainAuctionInfo>> AuctionInfo =>
    [
        new DomainAuctionInfo
        {
            MaxBidAddress = MsgAddress.None,
            MaxBidAmount = Grams.One,
            AuctionEndTime = 1234567890U
        },
        new DomainAuctionInfo
        {
            MaxBidAddress = null,
            MaxBidAmount = Grams.Zero,
            AuctionEndTime = 0
        }
    ];

    [Theory]
    [MemberData(nameof(AuctionInfo))]
    public async Task GetAuctionInfo(DomainAuctionInfo auctionInfo)
    {
        SetupRunSmcMethod(auctionInfo);

        DomainAuctionInfo data = await _domain.GetAuctionInfo(TestContext.Current.CancellationToken);

        VerifyRunSmcMethod("get_auction_info");
        Client.VerifyNoOtherCalls();

        Assert.Equal(auctionInfo, data);
    }

    [Fact]
    public async Task GetLastFillUpTime()
    {
        uint result = 1234567890U;
        VmStackWriter writer = VmStack.BeginStack();
        writer.StoreInteger(result);

        SetupRunSmcMethod(writer.EndStack());

        uint data = await _domain.GetLastFillUpTime(TestContext.Current.CancellationToken);

        VerifyRunSmcMethod("get_last_fill_up_time");
        Client.VerifyNoOtherCalls();

        Assert.Equal(result, data);
    }
}