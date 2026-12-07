using System.Buffers.Binary;
using NTon.Utils;

namespace NTon.TLB.Cells.Bag;

public ref struct BoCWriter(Span<byte> data) : IBytesStream
{
    public int Length { get; } = data.Length;
    public int Position
    {
        readonly get => _pos;
        set
        {
            if (value < 0 || value > Length)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(Position),
                    value,
                    $"Must be between 0 and {Length}."
                );
            }

            _pos = value;
        }
    }
    public readonly int AvailableLength => Length - _pos;

    /// <summary>
    /// The data.
    /// </summary>
    public Span<byte> Data { get; } = data;

    private int _pos;
    public void Write(byte value) => Data[_pos++] = value;
    public void Write(short value)
    {
        BinaryPrimitives.WriteInt16BigEndian(Data[_pos..], value);
        _pos += BitsHelper.BytesInShort;
    }
    public void Write(uint value)
    {
        BinaryPrimitives.WriteUInt32LittleEndian(Data[_pos..], value);
        _pos += BitsHelper.BytesInInt;
    }
    public void Write(int value, int bytesCount = BitsHelper.BytesInInt)
    {
        if (bytesCount is <= 0 or > BitsHelper.BytesInInt)
        {
            throw new ArgumentOutOfRangeException(
                nameof(bytesCount),
                bytesCount,
                $"Must be between 0 and {BitsHelper.BytesInInt}."
            );
        }

        Span<byte> target = Data.Slice(_pos, bytesCount);

        switch (bytesCount)
        {
            case 1:
                target[0] = (byte)value;
                break;
            case 2:
                target[0] = (byte)(value >> 8);
                target[1] = (byte)value;
                break;
            case 3:
                target[0] = (byte)(value >> 16);
                target[1] = (byte)(value >> 8);
                target[2] = (byte)value;
                break;
            case 4:
                BinaryPrimitives.WriteInt32BigEndian(target, value);
                break;
        }

        _pos += bytesCount;
    }
    public void Write(ReadOnlySpan<byte> buffer)
    {
        buffer.CopyTo(Data[_pos..]);
        _pos += buffer.Length;
    }
    public void Reset() => _pos = 0;
}