using NTon.Adnl.TL;

namespace NTon.Adnl.Tests.Helpers;

public static class AssertPacketContents
{
    public static void Equal(PacketContents expected, PacketContents actual)
    {
        Assert.Equal(expected.Rand1.Span, actual.Rand1.Span);
        Assert.Equal(expected.Flags, actual.Flags);
        Assert.Equal(expected.From, actual.From);
        Assert.Equal(expected.FromShort, actual.FromShort);
        Assert.Equal(expected.Message, actual.Message);
        Assert.Equal(expected.Messages, actual.Messages);
        Assert.Equal(expected.Addresses, actual.Addresses);
        Assert.Equal(expected.PriorityAddresses, actual.PriorityAddresses);
        Assert.Equal(expected.SeqNo, actual.SeqNo);
        Assert.Equal(expected.ConfirmSeqNo, actual.ConfirmSeqNo);
        Assert.Equal(expected.RecvAddrListVersion, actual.RecvAddrListVersion);
        Assert.Equal(expected.RecvPriorityAddrListVersion, actual.RecvPriorityAddrListVersion);
        Assert.Equal(expected.ReinitDate, actual.ReinitDate);
        Assert.Equal(expected.DstReinitDate, actual.DstReinitDate);
        Assert.Equal(expected.Signature, actual.Signature);
        Assert.Equal(expected.Rand2.Span, actual.Rand2.Span);
    }
}