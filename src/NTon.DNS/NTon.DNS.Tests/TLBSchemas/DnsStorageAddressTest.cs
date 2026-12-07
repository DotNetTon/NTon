using NTon.DNS.TLB;

namespace NTon.DNS.Tests.TLBSchemas;

public class DnsStorageAddressTest
{
    [Fact]
    public void RecordType()
    {
        Assert.Equal(DnsRecordType.Storage, DnsStorageAddress.RecordType);
        Assert.Equal(DnsRecordType.Storage.ToHash(), DnsStorageAddress.RecordTypeHash);
    }

    [Fact]
    public void Serialize()
    {
        DnsStorageAddress record = new() { BagId = Hash.MaxValue };

        Assert.Equal(
            "l6wKYeDTH3nDamWrPQvcJmnTUDamwTPnb29E0wJfBN0=",
            record.GetHash().ToString(Utils.BytesEncoding.Base64)
        );
    }
}