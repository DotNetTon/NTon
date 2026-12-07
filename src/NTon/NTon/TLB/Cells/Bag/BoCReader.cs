using System.Buffers.Binary;
using NTon.Utils;

namespace NTon.TLB.Cells.Bag;

public ref struct BoCReader(ReadOnlyMemory<byte> data) : IBytesStream
{
    /// <inheritdoc cref="IBytesStream.Length"/>
    public int Length { get; } = data.Length;

    /// <inheritdoc cref="IBytesStream.Position"/>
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

    /// <inheritdoc cref="IBytesStream.AvailableLength"/>
    public readonly int AvailableLength => Length - _pos;

    /// <summary>
    /// The data.
    /// </summary>
    public ReadOnlySpan<byte> Data { get; } = data.Span;

    private int _pos;
    public byte ReadByte() => Data[_pos++];
    public short ReadInt16()
    {
        short value = BinaryPrimitives.ReadInt16BigEndian(Data[_pos..]);
        _pos += BitsHelper.BytesInShort;

        return value;
    }
    public uint ReadOpCode()
    {
        uint value = BinaryPrimitives.ReadUInt32LittleEndian(Data[_pos..]);
        _pos += BitsHelper.BytesInInt;

        return value;
    }
    public int ReadInt32(int bytesCount = BitsHelper.BytesInInt)
    {
        int pos = Position;
        int value = bytesCount switch
        {
            1 => Data[pos],
            2 => (Data[pos] << 8) | Data[pos + 1],
            3 => (Data[pos] << 16) | (Data[pos + 1] << 8) | Data[pos + 2],
            4 => BinaryPrimitives.ReadInt32BigEndian(Data.Slice(pos, 4)),
            _ => throw new ArgumentOutOfRangeException(
                nameof(bytesCount),
                bytesCount,
                $"Must be between 1 and {BitsHelper.BytesInInt}."
            )
        };

        _pos += bytesCount;

        return value;
    }
    public ReadOnlyMemory<byte> ReadBytes(int length)
    {
        ReadOnlyMemory<byte> slice = data.Slice(_pos, length);
        _pos += length;

        return slice;
    }
    public BoCReader Slice() => new(data[_pos..]);
    public void Reset() => _pos = 0;
}