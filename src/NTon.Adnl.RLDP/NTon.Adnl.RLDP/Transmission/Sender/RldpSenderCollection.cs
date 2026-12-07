using NTon.FEC;

namespace NTon.Adnl.RLDP;

public class RldpSenderCollection : TransfersCollection<IRldpSender, Hash>
{
    public override IRldpSender ValueFactory(Hash argument) => throw new NotSupportedException();
    public override DateTime GetExpirationTime(IRldpSender value) => throw new NotSupportedException();
}