using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Text;
using NTon.Wallets.Tests.Mocks;

namespace NTon.DNS.Domain.Tests;

public class TonDomainCollectionTest : WalletTransferAssert
{
    private readonly TonDomainCollection _collection;
    public TonDomainCollectionTest()
    {
        SourceContract = _collection = new(Wallet.Object, Address.CreateRandom());
    }

    [Fact]
    public async Task StartAuction()
    {
        string domain = "example";
        Grams bid = Grams.One;
        Message message = await _collection.StartAuction(domain, bid, TestContext.Current.CancellationToken);
        TextComment schema = AssertMessage<TextComment>(message, bid);

        Assert.Equal(domain, schema.Text);
    }
}