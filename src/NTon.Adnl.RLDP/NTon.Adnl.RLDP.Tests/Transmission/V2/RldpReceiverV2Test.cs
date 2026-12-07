using NTon.Adnl.RLDP.TL;
using NTon.FEC.TL;
using NTon.TL;

namespace NTon.Adnl.RLDP.Tests.Transmission;

public class RldpReceiverV2Test : RldpReceiverBaseTest
{
    protected override RldpReceiver CreateInstance(Hash transferId, int dataSize)
    {
        return new RldpReceiverV2(transferId, FecProtocol.Object, dataSize);
    }
    protected override IRldpMessagePart GetMessagePart(int seqNo)
    {
        return new RldpMessagePartV2
        {
            TransferId = Receiver.TransferId,
            FecType = new FecRaptorQ
            {
                DataSize = 0,
                SymbolSize = 0,
                SymbolsCount = 0
            },
            Part = 0,
            TotalSize = 0,
            SeqNo = seqNo,
            Data = ByteArray.Empty
        };
    }
    protected override void AssertConfirm(ITLSchema response, int seqNo)
    {
        RldpConfirmV2 confirm = Assert.IsType<RldpConfirmV2>(response);
        Assert.Equal(Receiver.TransferId, confirm.TransferId);
        Assert.Equal(0, confirm.Part);
        Assert.Equal(seqNo, confirm.SeqNo);
    }
    protected override void AssertComplete(ITLSchema response)
    {
        RldpCompleteV2 complete = Assert.IsType<RldpCompleteV2>(response);
        Assert.Equal(Receiver.TransferId, complete.TransferId);
        Assert.Equal(0, complete.Part);
    }
}