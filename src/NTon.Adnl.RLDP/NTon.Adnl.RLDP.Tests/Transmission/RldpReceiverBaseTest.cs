using Moq;
using NTon.Adnl.RLDP.TL;
using NTon.FEC.Tests;
using NTon.TL;

namespace NTon.Adnl.RLDP.Tests.Transmission;

public abstract class RldpReceiverBaseTest : FecTransmitterBaseTest
{
    public RldpReceiver Receiver { get; }
    public RldpReceiverBaseTest()
    {
        Hash transferId = Hash.CreateRandom();
        int dataSize = 1024;

        Receiver = CreateInstance(transferId, dataSize);

        Assert.Equal(transferId, Receiver.TransferId);
        Assert.Equal(dataSize, Receiver.DataSize);
        Assert.Equal(0, Receiver.ReceivedCount);
        Assert.Equal(0, Receiver.MaxSeqNo);
        Assert.Equal(0, Receiver.OverloadCount);
        Assert.Equal(0, Receiver.OverloadSeqNo);
        Assert.False(Receiver.IsCompleted);
    }
    protected abstract RldpReceiver CreateInstance(Hash transferId, int dataSize);
    protected abstract IRldpMessagePart GetMessagePart(int seqNo);
    protected abstract void AssertConfirm(ITLSchema response, int seqNo);
    protected abstract void AssertComplete(ITLSchema response);

    [Fact]
    public void BeforeComplete()
    {
        Decoder
            .Setup(x => x.AddSymbol(It.IsAny<int>(), It.IsAny<ReadOnlyMemory<byte>>(), It.IsAny<bool>()))
            .Returns(false);

        for (int i = 0; i < 3; i++)
        {
            IRldpMessagePart part = GetMessagePart(i);

            Assert.False(Receiver.AddPart(part, out ITLSchema response));
            AssertConfirm(response, i);
        }
    }

    [Fact]
    public void AfterComplete()
    {
        Decoder
            .Setup(x => x.AddSymbol(It.IsAny<int>(), It.IsAny<ReadOnlyMemory<byte>>(), It.IsAny<bool>()))
            .Returns(true);

        for (int i = 0; i < 3; i++)
        {
            IRldpMessagePart part = GetMessagePart(i);

            Assert.Equal(i == 0, Receiver.AddPart(part, out ITLSchema response));
            AssertComplete(response);
        }
    }
}