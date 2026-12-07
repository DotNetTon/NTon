using NTon.Adnl.RLDP.TL;
using NTon.FEC;
using NTon.FEC.TL;

namespace NTon.Adnl.RLDP.Tests.Transmission;

public class RldpReceiverCollectionTest
{
    private static readonly TimeSpan _ttl = TimeSpan.FromSeconds(30);
    private readonly RldpReceiverCollection _collection = new(_ttl);
    private readonly Hash _transferId = Hash.CreateRandom();

    [Fact]
    public void GetOrAddReceiverV1()
    {
        RldpMessagePartV1 part = new()
        {
            TransferId = _transferId,
            FecType = new FecRaptorQ(IFecType.DefaultSymbolSize)
        };

        RldpReceiverV1 receiver = Assert.IsType<RldpReceiverV1>(_collection.ValueFactory(part));

        Assert.Equal(part.TransferId, receiver.TransferId);
        Assert.Equal(part.FecType.DataSize, receiver.DataSize);
    }

    [Fact]
    public void GetOrAddReceiverV2()
    {
        RldpMessagePartV2 part = new()
        {
            TransferId = _transferId,
            FecType = new FecRaptorQ(IFecType.DefaultSymbolSize)
        };

        RldpReceiverV2 receiver = Assert.IsType<RldpReceiverV2>(_collection.ValueFactory(part));

        Assert.Equal(part.TransferId, receiver.TransferId);
        Assert.Equal(part.FecType.DataSize, receiver.DataSize);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    public void PartInvalidDataSize(int dataSize)
    {
        RldpMessagePartV1 part = new()
        {
            TransferId = _transferId,
            FecType = new FecRaptorQ
            {
                DataSize = dataSize,
                SymbolSize = IFecType.DefaultSymbolSize,
            }
        };

        Assert.Throws<ArgumentOutOfRangeException>(() => _collection.ValueFactory(part));
    }

    [Fact]
    public void PartInvalidSymbolSize()
    {
        RldpMessagePartV1 part = new()
        {
            TransferId = _transferId,
            FecType = new FecRaptorQ { SymbolSize = 1 }
        };

        ArgumentException ex = Assert.Throws<ArgumentException>(() => _collection.ValueFactory(part));
        Assert.Equal(
            $"The property '{nameof(IFecType.SymbolSize)}' is not equals to '{IFecType.DefaultSymbolSize}'. " +
            $"(Parameter 'part')",
            ex.Message
        );
    }

    [Fact]
    public void GetExpirationTime()
    {
        RldpReceiverV1 receiver = new(_transferId, TonRaptorQ.Instance, 128);
        DateTime expireAt = _collection.GetExpirationTime(receiver);

        Assert.Equal(receiver.StartTime.Add(_ttl), expireAt);
    }
}