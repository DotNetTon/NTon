using System.Buffers.Binary;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using NTon.Utils;

namespace NTon.TLB.Cells.Bag;

public ref struct CompressedBoCReader(Span<byte> data)
{
    public Span<byte> Data { get; } = data;

    /// <inheritdoc cref="BitsCounter.BitIndex"/>
    public readonly int BitIndex => _bitsCounter.BitIndex;

    /// <inheritdoc cref="BitsCounter.BitNumber"/>
    public readonly int BitNumber => _bitsCounter.BitNumber;

    /// <inheritdoc cref="BitsCounter.BitsAvailable"/>
    public readonly int BitsAvailable => _bitsCounter.BitsAvailable;

    /// <inheritdoc cref="BitsCounter.BitsUsed"/>
    public readonly int BitsUsed => _bitsCounter.BitsUsed;

    /// <inheritdoc cref="BitsCounter.BitsAreShifted"/>
    public readonly bool BitsAreShifted => _bitsCounter.BitsAreShifted;

    private BitsCounter _bitsCounter = BitsCounter.FromBytes(data.Length);
    public bool ReadBit()
    {
        int value = Data[_bitsCounter.ByteIndex] & BitsHelper.GetReadBitMask(_bitsCounter.BitNumber);
        _bitsCounter.IncrBit(1);

        return value != 0;
    }
    public void SkipBits(int bitsCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(bitsCount);

        if (bitsCount > 0)
            _bitsCounter.IncrBit(bitsCount);
    }
    public byte ReadByte() => Data[_bitsCounter.IncrByte()];
    public int ReadInt32()
        => BinaryPrimitives.ReadInt32BigEndian(Data[_bitsCounter.IncrByte(BitsHelper.BytesInInt)..]);
    public int ReadInt32(int bitsCount)
        => InternalLoadNumber<int>(bitsCount);
    public uint ReadUInt32(int bitsCount)
        => InternalLoadNumber<uint>(bitsCount);

    /// <summary>
    /// Loads the specified number of bits and converts it to a byte array.
    /// </summary>
    /// <param name="destination">The buffer to receive the bits.</param>
    /// <param name="bitsCount">The number of bits to load.</param>
    /// <exception cref="ArgumentOutOfRangeException"/>
    /// <exception cref="CellSliceException"/>
    public void LoadBitsAsBytesTo(scoped Span<byte> destination, int bitsCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(bitsCount);

        if (destination.Length == 0)
            throw new ArgumentException($"The buffer is too small. The size must be at least 1 byte.", nameof(destination));

        ByteArrayInfo arrayInfo = new(bitsCount);

        if (destination.Length < arrayInfo.BytesCount)
            throw new ArgumentException($"The buffer is too small. The size must be at least {arrayInfo.BytesCount} bytes.", nameof(destination));

        InternalLoadBitsAsBytesTo(destination, arrayInfo);
    }
    public void Slice(int bitsCount)
    {
        _bitsCounter.IncrBit(bitsCount);
    }
    private T InternalLoadNumber<T>(int bitsCount)
        where T : IBinaryInteger<T>
    {
        int maxBitsCount = IntegerExtension<T>.BitsCount;

        if (bitsCount < 1 || bitsCount > maxBitsCount)
            throw new ArgumentOutOfRangeException(nameof(bitsCount), bitsCount, $"Must be between 1 and {maxBitsCount}.");

        Span<byte> buffer = stackalloc byte[IntegerExtension<T>.BytesCount];
        InternalLoadBitsAsBytesTo(buffer, new(bitsCount));

        if (BitConverter.IsLittleEndian)
            buffer.Reverse();

        ref byte sourceRef = ref MemoryMarshal.GetReference(buffer);
        T value = Unsafe.ReadUnaligned<T>(ref sourceRef);

        if (bitsCount != maxBitsCount)
            value >>= maxBitsCount - bitsCount;

        return value;
    }
    private void InternalLoadBitsAsBytesTo(scoped Span<byte> buffer, ByteArrayInfo info)
    {
        int needRead = info.TotalBitsCount;
        bool bitsAreShifted = _bitsCounter.BitsAreShifted;
        int unusedBits = bitsAreShifted ? _bitsCounter.BitNumber : _bitsCounter.BitIndex;
        int bitsLeft = needRead - unusedBits;
        int leftShift = BitsHelper.BitsInByte - unusedBits;
        int length = Math.DivRem(bitsLeft, BitsHelper.BitsInByte, out int chunk);
        int i = 0, q = 0;
        bool oneMoreLeft = false;

        if (unusedBits > 0 && bitsLeft > 0)
        {
            length++;
            i = 1;
            oneMoreLeft = true;
        }

        if (bitsLeft == 0 || chunk != 0)
            length++;

        while (needRead > 0)
        {
            int byteIndex = _bitsCounter.ByteIndex + i;
            byte value;

            if (oneMoreLeft)
            {
                value = (byte)(Data[byteIndex - 1] << leftShift);

                if (i < length)
                    value += (byte)(Data[byteIndex] >> _bitsCounter.BitNumber);
            }
            else
            {
                value = Data[byteIndex];

                if (bitsAreShifted)
                    value <<= leftShift;
            }

            if (needRead < BitsHelper.BitsInByte)
            {
                value &= (byte)(0xFF << BitsHelper.BitsInByte - needRead);
                buffer[q] = value;

                break;
            }

            if (i++ < length)
                buffer[q++] = value;

            needRead -= BitsHelper.BitsInByte;
        }

        _bitsCounter.IncrBit(info.TotalBitsCount);
    }
}