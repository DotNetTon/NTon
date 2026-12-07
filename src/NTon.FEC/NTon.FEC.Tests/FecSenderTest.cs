using System.Security.Cryptography;
using NTon.FEC.Tests.Mocks;

namespace NTon.FEC.Tests;

public class FecSenderTest : FecTransmitterBaseTest
{
    private readonly FecSender _sender;
    public FecSenderTest()
    {
        Hash transferId = Hash.CreateRandom();
        byte[] data = RandomNumberGenerator.GetBytes(1024);

        _sender = new FecSenderMock(transferId, FecProtocol.Object, data);

        Assert.Equal(transferId, _sender.TransferId);
        Assert.Equal(data.Length, _sender.DataSize);
        Assert.Equal(data.Length, _sender.FecType.DataSize);
        Assert.Equal(0, _sender.MaxConfirmedSeqNo);
        Assert.False(_sender.IsCompleted);
    }

    [Fact]
    public void InvalidDataSize()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new FecSenderMock(Hash.CreateRandom(), FecProtocol.Object, ReadOnlyMemory<byte>.Empty)
        );
    }

    [Fact]
    public void MaxConfirmedSeqNo()
    {
        _sender.OnConfirm(1);
        _sender.OnConfirm(2);
        _sender.OnConfirm(1);

        Assert.Equal(2, _sender.MaxConfirmedSeqNo);
    }
}