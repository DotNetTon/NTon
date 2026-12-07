using NTon.Base.TLB.Messages;
using NTon.DNS.TLB;

namespace NTon.DNS.Tests.TLBSchemas;

public class DnsSmcAddressTest
{
    [Fact]
    public void RecordType()
    {
        Assert.Equal(DnsRecordType.Wallet, DnsSmcAddress.RecordType);
        Assert.Equal(DnsRecordType.Wallet.ToHash(), DnsSmcAddress.RecordTypeHash);
    }

    [Fact]
    public void Serialize()
    {
        DnsSmcAddress record = new() { SmcAddress = new MsgAddressStd(new Address(Hash.MaxValue)) };

        Assert.Equal(
            "IQmkkiwsmhOm6JHgal6Zp7ggz2EGm9JHlzKyeqxZtMw=",
            record.GetHash().ToString(Utils.BytesEncoding.Base64)
        );
    }
}