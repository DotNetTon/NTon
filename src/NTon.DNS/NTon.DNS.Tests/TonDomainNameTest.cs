using NTon.Base.TLB.Stack;

namespace NTon.DNS.Tests;

public class TonDomainNameTest
{
    [Theory]
    [InlineData("foundation.ton", "746F6E00666F756E646174696F6E00")]
    [InlineData("sub.example.ton", "746F6E006578616D706C650073756200")]
    [InlineData(".", "00")]
    public void ToValueCellSlice(string domain, string hex)
    {
        int bytesLength = hex.Length * 4;
        VmValueCellSlice slice = TonDomainName.ToVmStackValue(domain);
        ReadOnlySpan<byte> bytes = slice.Cell.BeginParse().LoadBitsAsBytes();

        Assert.Equal(bytesLength, slice.Cell.BitsCount);
        Assert.Equal(hex, Convert.ToHexString(bytes));
    }

    [Fact]
    public void InvalidDomainThrows()
    {
        Assert.Throws<ArgumentException>(() => TonDomainName.ToVmStackValue(string.Empty));
        Assert.Throws<ArgumentNullException>(() => TonDomainName.ToVmStackValue(null!));
        Assert.Throws<ArgumentException>(() => TonDomainName.ToVmStackValue(".ton"));
    }
}