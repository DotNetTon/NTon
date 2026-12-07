using NTon.TL;
using NTon.TL.Lazy;

namespace NTon.Adnl.RLDP.TL;

public readonly ref struct RldpQuerySlim
{
    public Hash QueryId { get; }
    public long MaxAnswerSize { get; }
    public int Timeout { get; }
    public LazyTLSchema Data { get; }
    public RldpQuerySlim(ref TLReader reader)
    {
        QueryId = new(ref reader);
        MaxAnswerSize = reader.ReadInt64();
        Timeout = reader.ReadInt32();
        Data = new(ref reader);
    }
}