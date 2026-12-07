using System.Buffers.Binary;
using System.Security.Cryptography;
using NTon.FEC.Tests;
using NTon.FEC.TL;
using NTon.TL;

namespace NTon.Adnl.RLDP.Tests.Transmission;

public abstract class RldpSenderBaseTest : FecTransmitterBaseTest
{
    public RldpSender Sender { get; }
    public RldpSenderBaseTest()
    {
        Hash transferId = Hash.CreateRandom();
        byte[] data = RandomNumberGenerator.GetBytes(1024);

        Sender = CreateInstance(transferId, data);

        Assert.Equal(transferId, Sender.TransferId);
        Assert.Equal(data.Length, Sender.DataSize);
        Assert.Equal(data.Length, Sender.FecType.DataSize);
        Assert.Equal(0, Sender.MaxConfirmedSeqNo);
        Assert.False(Sender.IsCompleted);
    }
    protected abstract RldpSender CreateInstance(Hash transferId, byte[] data);
    protected abstract void AssertMessagePart(ITLSchema message, int seqNo);
    protected void AssertMessagePartData(int seqNo, ByteArray data)
    {
        Assert.Equal(IFecType.DefaultSymbolSize, data.Length);
        Assert.Equal(seqNo, BinaryPrimitives.ReadInt32LittleEndian(data.Span));
    }

    [Fact]
    public void GetNextMessage()
    {
        for (int i = 0; i < 3; i++)
            AssertMessagePart(Sender.GetNextMessage(), i);
    }

    [Fact]
    public void GetNextMessageWithBuffer()
    {
        byte[] buffer = new byte[Sender.FecType.SymbolSize];

        for (int i = 0; i < 3; i++)
            AssertMessagePart(Sender.GetNextMessage(buffer), i);
    }
}