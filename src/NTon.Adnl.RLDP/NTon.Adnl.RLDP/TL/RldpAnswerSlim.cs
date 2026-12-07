using NTon.TL;

namespace NTon.Adnl.RLDP.TL;

public readonly ref struct RldpAnswerSlim
{
    public Hash QueryId { get; }
    public ReadOnlySpan<byte> Data { get; }
    public RldpAnswerSlim(ref TLReader reader)
    {
        QueryId = new(ref reader);
        Data = reader.ReadTLArray();
    }
}