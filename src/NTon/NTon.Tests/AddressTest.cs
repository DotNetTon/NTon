using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Tests;

public class AddressTest
{
    private const string StringHash = "4BDBFDE5322CB2C14D7B83EA2BF0DEEFF610E63C2A6DB7304F1368AC176193CE";
    private static readonly Memory<byte> Hash = Convert.FromHexString(StringHash);

    [Theory]
    [InlineData("")]
    [InlineData("-125:4BDBFDE5322CB2C14D7B83EA2BF0DEEFF610E63C2A6DB7304F1368AC176193CE00")]
    public void UnknownFormat(string stringAddress)
    {
        AddressFormatException ex = Assert.Throws<AddressFormatException>(() => Address.FromString(stringAddress));
        Assert.Equal("Unknown address format.", ex.Message);
        Assert.Equal(stringAddress, ex.InvalidAddress);
    }

    [Fact]
    public void Raw()
    {
        string addressString = $"-1:{StringHash}";
        Address address = Address.FromString(addressString);

        Assert.Equal(Workchain.Masterchain, address.Workchain);
        Assert.True(Hash.Span.SequenceEqual(address.Hash.AsSpan()));
        Assert.Equal(addressString, address.ToString(AddressFormat.Raw));
    }

    [Theory]
    [InlineData("q")]
    [InlineData("0q")]
    [InlineData("")]
    [InlineData("999")]
    public void RawInvalidWorkchain(string workchain)
    {
        string addressString = $"{workchain}:{StringHash}";
        AddressFormatException ex = Assert.Throws<AddressFormatException>(() => Address.FromString(addressString));
        Assert.Equal("Workchain ID is invalid.", ex.Message);
        Assert.Equal(addressString, ex.InvalidAddress);
    }

    [Theory]
    [InlineData("q")]
    [InlineData("QQDBFDE5322CB2C14D7B83EA2BF0DEEFF610E63C2A6DB7304F1368AC176193CE")]
    [InlineData("")]
    [InlineData("999999999999999999999999")]
    [InlineData("99QQDBFDE5322CB2C14D7B83EA2BF0DEEFF610E63C2A6DB7304F1368AC176193CE")]
    public void RawInvalidHex(string stringHash)
    {
        string stringAddress = $"-1:{stringHash}";
        AddressFormatException ex = Assert.Throws<AddressFormatException>(() => Address.FromString(stringAddress));
        Assert.Equal("Hex encoding is invalid.", ex.Message);
        Assert.Equal(stringAddress, ex.InvalidAddress);
    }

    [Fact]
    public void Friendly()
    {
        string stringAddress = "Ef9L2_3lMiyywU17g-or8N7v9hDmPCpttzBPE2isF2GTzm3w";
        Address address = Address.FromString(stringAddress);

        Assert.Equal(Workchain.Masterchain, address.Workchain);
        Assert.True(Hash.Span.SequenceEqual(address.Hash.AsSpan()));
        Assert.Equal(stringAddress, address.ToString(AddressFormat.Friendly));
    }

    [Theory]
    [InlineData("Ef9L2_3lMiyywU17g-or8N7v9hDmPCpttzBPE2isF2GTzm0=")]
    [InlineData("Ef9L2_3lMiyywU17g-or8N7v9hDmPCpttzBPE2isF2GTzm3wAA==")]
    public void FriendlyInvalidLength(string stringAddress)
    {
        AddressFormatException ex = Assert.Throws<AddressFormatException>(() => Address.FromString(stringAddress));
        Assert.Equal("Base64 encoding is invalid.", ex.Message);
        Assert.Equal(stringAddress, ex.InvalidAddress);
    }

    [Fact]
    public void FriendlyInvalidChecksum()
    {
        string stringAddress = "Ef9L2/3lMiyywU17g+or8N7v9hDmPCpttzBPE2isF2GTzm3x";
        AddressFormatException ex = Assert.Throws<AddressFormatException>(() => Address.FromString(stringAddress));
        Assert.Equal("Invalid address checksum.", ex.Message);
        Assert.Equal(stringAddress, ex.InvalidAddress);
    }

    [Fact]
    public void ReadFlags()
    {
        Dictionary<string, bool[]> tests = new()
        {
            { "UQC6KV4zs8TJtSZapOrRFmqSkxzpq-oSCoxekQRKElf4nHCN", [false, false] },
            { "0QC6KV4zs8TJtSZapOrRFmqSkxzpq-oSCoxekQRKElf4nMsH", [false, true] },
            { "EQC6KV4zs8TJtSZapOrRFmqSkxzpq-oSCoxekQRKElf4nC1I", [true, false] },
            { "kQC6KV4zs8TJtSZapOrRFmqSkxzpq-oSCoxekQRKElf4nJbC", [true, true] }
        };

        foreach (KeyValuePair<string, bool[]> test in tests)
        {
            Address address = Address.FromString(test.Key);

            Assert.Equal(test.Value[0], address.Bounceable);
            Assert.Equal(test.Value[1], address.TestNet);
        }
    }

    [Fact]
    public void CellSchema()
    {
        Hash hash = new(Hash);
        Workchain workchain = Workchain.Masterchain;
        byte[] data = Convert.FromHexString("FFFFFFFF" + StringHash);
        Address address = new(hash, workchain);
        Cell cell = address.ToCell();

        Assert.Equal(data, cell.Payload);

        CellSlice slice = cell.BeginParse();
        address = new(ref slice);
        slice.EndParse();

        Assert.Equal(workchain, address.Workchain);
        Assert.Equal(hash, address.Hash);
        Assert.Equal(0, slice.BitsAvailable);

        slice = cell.BeginParse();
        address = slice.Load<Address>();
        slice.EndParse();

        Assert.Equal(workchain, address.Workchain);
        Assert.Equal(hash, address.Hash);
        Assert.Equal(0, slice.BitsAvailable);
    }
}