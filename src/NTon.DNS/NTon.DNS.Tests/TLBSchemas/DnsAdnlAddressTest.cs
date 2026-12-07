using NTon.DNS.TLB;

namespace NTon.DNS.Tests.TLBSchemas;

public class DnsAdnlAddressTest
{
    [Fact]
    public void RecordType()
    {
        Assert.Equal(DnsRecordType.Site, DnsAdnlAddress.RecordType);
        Assert.Equal(DnsRecordType.Site.ToHash(), DnsAdnlAddress.RecordTypeHash);
    }

    [Fact]
    public void Serialize()
    {
        DnsAdnlAddress record = new() { AdnlAddress = Hash.MaxValue };

        Assert.Equal(
            "xulKbUTFldyU591G+SnK65qMl7YCMU175koeu1Z+Mew=",
            record.GetHash().ToString(Utils.BytesEncoding.Base64)
        );
    }
}