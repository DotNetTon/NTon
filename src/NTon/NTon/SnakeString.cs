using System.Text;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon;

public readonly record struct SnakeString : IDeserializableTLBSchema<SnakeString>
{
    private const byte OpCode = 0x00;
    public string Value { get; init; }
    public SnakeString(string value)
    {
        Value = value;
    }
    public SnakeString(ref CellSlice slice)
    {
        if (slice.RefsAvailable > 0)
            throw new NotImplementedException(nameof(SnakeString));

        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt8(), ref slice);

        StringBuilder sb = new();
        Decoder decoder = Encoding.UTF8.GetDecoder();
        Span<byte> bytes = stackalloc byte[slice.BytesAvailable];
        Span<char> chars = stackalloc char[bytes.Length * 2];

        slice.LoadBitsAsBytesTo(bytes, slice.BitsAvailable);
        int read = decoder.GetChars(bytes, chars, false);

        sb.Append(chars[..read]);
        Value = sb.ToString();
    }
    public int GetPayloadSize() => -1;
    public void Serialize(ref CellBuilder builder)
    {
        throw new NotImplementedException();
    }
    public Cell ToCell(bool useSourceCell = true) => Cell.FromSchema(this);
    public Hash GetHash(bool useSourceCell = true) => ToCell(useSourceCell).GetHash();
    public override string ToString() => Value;
    public static SnakeString Deserialize(ref CellSlice slice) => new(ref slice);
}