using NTon.Adnl.RLDP.TL;
using NTon.TL;

namespace NTon.Adnl.RLDP.Tests.Transmission;

public class RldpSenderV1Test : RldpSenderBaseTest
{
    protected override RldpSender CreateInstance(Hash transferId, byte[] data)
    {
        return new RldpSenderV1(transferId, FecProtocol.Object, data);
    }
    protected override void AssertMessagePart(ITLSchema message, int seqNo)
    {
        RldpMessagePartV1 part = Assert.IsType<RldpMessagePartV1>(message);

        Assert.Equal(Sender.TransferId, part.TransferId);
        Assert.Equal(Sender.FecType, part.FecType);
        Assert.Equal(seqNo, part.SeqNo);
        Assert.Equal(0, part.Part);
        Assert.Equal(Sender.DataSize, part.TotalSize);
        AssertMessagePartData(seqNo, part.Data);
    }
}