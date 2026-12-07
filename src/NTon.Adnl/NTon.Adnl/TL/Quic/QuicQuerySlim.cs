using NTon.Utils;

namespace NTon.Adnl.TL;

public readonly ref struct QuicQuerySlim
{
    public int PayloadSize { get; }

    private readonly ITLSchema _data;
    private readonly int _dataSize;
    public QuicQuerySlim(ITLSchema data)
    {
        _data = data;
        _dataSize = data.GetPayloadSize(true);
        PayloadSize = BitsHelper.BytesInInt + TLArray.GetSize(_dataSize);
    }
    public void SerializeTo(Span<byte> buffer)
    {
        TLWriter writer = new(buffer);
        writer.Write(QuicQuery.OpCode);

        TLWriter innerWriter = writer.TLArrayAsWriter(_dataSize);
        _data.Serialize(ref innerWriter, true);
        innerWriter.EndWrite();
    }
}