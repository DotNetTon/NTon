using NTon.Base.TLB.Messages;
using NTon.DNS.TLB;

namespace NTon.DNS.Tests.TLBSchemas;

public class DnsNextResolverTest
{
    [Fact]
    public void RecordType()
    {
        Assert.Equal(DnsRecordType.NextResolver, DnsNextResolver.RecordType);
        Assert.Equal(DnsRecordType.NextResolver.ToHash(), DnsNextResolver.RecordTypeHash);
    }

    [Fact]
    public void Serialize()
    {
        DnsNextResolver record = new() { Resolver = new MsgAddressStd(new Address(Hash.MaxValue)) };

        Assert.Equal(
            "+5vwBmvZI0pK9+ifOYP1dpTSM4HQWZPDctIEWo4CtN4=",
            record.GetHash().ToString(Utils.BytesEncoding.Base64)
        );
    }
}