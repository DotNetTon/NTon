using NTon.Adnl.DHT.TL;

namespace NTon.Adnl.DHT.Tests.TLSchemas;

public class DhtKeyTest
{
    [Theory]
    [InlineData(0, false)]
    [InlineData(1, true)]
    [InlineData(DhtKey.MaxNameLength, true)]
    [InlineData(DhtKey.MaxNameLength + 1, false)]
    public void NameConstraints(int length, bool isValid)
    {
        void CreateInstance()
        {
            _ = new DhtKey
            {
                Id = Hash.Zero,
                Name = new string('1', length)
            };
        }

        if (isValid)
            CreateInstance();
        else
            Assert.Throws<ArgumentOutOfRangeException>(CreateInstance);
    }

    [Theory]
    [InlineData(-1, false)]
    [InlineData(0, true)]
    [InlineData(DhtKey.MaxIndex, true)]
    [InlineData(DhtKey.MaxIndex + 1, false)]
    public void IndexConstraints(int value, bool isValid)
    {
        void CreateInstance()
        {
            _ = new DhtKey
            {
                Id = Hash.Zero,
                Name = DhtKey.NameAddress,
                Index = value
            };
        }

        if (isValid)
            CreateInstance();
        else
            Assert.Throws<ArgumentOutOfRangeException>(CreateInstance);
    }
}