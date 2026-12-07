using System.Buffers.Binary;
using System.Text;
using NTon.TL.Bool;
using NTon.Utils;

namespace NTon.TL;

public ref struct TLWriter(Span<byte> data) : IBytesStream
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
    /// The TL writer data.
    /// </summary>
    public Span<byte> Data { get; } = data;

    private int _pos;
    public void WriteInt24(int value)
    {
        Data[_pos++] = (byte)value;
        Data[_pos++] = (byte)(value >> 8);
        Data[_pos++] = (byte)(value >> 16);
    }
    public void Write(int value)
    {
        BinaryPrimitives.WriteInt32LittleEndian(Data[_pos..], value);
        _pos += BitsHelper.BytesInInt;
    }
    public void Write(uint value)
    {
        BinaryPrimitives.WriteUInt32LittleEndian(Data[_pos..], value);
        _pos += BitsHelper.BytesInInt;
    }
    public void Write(long value)
    {
        BinaryPrimitives.WriteInt64LittleEndian(Data[_pos..], value);
        _pos += BitsHelper.BytesInLong;
    }
    public void Write(ulong value)
    {
        BinaryPrimitives.WriteUInt64LittleEndian(Data[_pos..], value);
        _pos += BitsHelper.BytesInLong;
    }
    public void Write(double value)
    {
        BinaryPrimitives.WriteDoubleLittleEndian(Data[_pos..], value);
        _pos += BitsHelper.BytesInLong;
    }
    public void Write(Int128 value)
    {
        BinaryPrimitives.WriteInt128LittleEndian(Data[_pos..], value);
        _pos += BitsHelper.BytesInInt128;
    }
    public void Write(UInt128 value)
    {
        BinaryPrimitives.WriteUInt128LittleEndian(Data[_pos..], value);
        _pos += BitsHelper.BytesInInt128;
    }
    public void Write(byte value) => Data[_pos++] = value;
    public void Write(scoped ReadOnlySpan<byte> buffer)
    {
        buffer.CopyTo(Data[_pos..]);
        _pos += buffer.Length;
    }
    public void Write(scoped Span<byte> buffer)
    {
        buffer.CopyTo(Data[_pos..]);
        _pos += buffer.Length;
    }
    public Span<byte> AllocateBytes(int length)
    {
        Span<byte> slice = Data.Slice(_pos, length);
        _pos += length;

        return slice;
    }
    public void ClearBytes(int length) => AllocateBytes(length).Clear();

    /// <summary>
    /// Allocate a space in the writer data for a <see cref="TLArray"/>.
    /// </summary>
    /// <param name="length">The length of bytes.</param>
    /// <returns>Allocated space in the writer data.</returns>
    /// <exception cref="ArgumentOutOfRangeException"/>
    public Span<byte> AllocateTLArray(int length)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(length, TLArray.MaxArraySize);

        short headerLength = TLArray.SmallArraySizeLength;

        if (length < TLArray.MaxSmallArraySize)
        {
            Write((byte)length);
        }
        else
        {
            Write(TLArray.MaxSmallArraySize);
            WriteInt24(length);
            headerLength = TLArray.BigArraySizeLength;
        }

        Span<byte> bytes = AllocateBytes(length);
        ClearBytes(TLArray.GetPadding(headerLength + length));

        return bytes;
    }
    public void Write(bool value) => WriteSchema(value ? True.Instance : False.Instance, true);
    public void Write(string value, Encoding encoding)
    {
        Span<char> chars = stackalloc char[value.Length];
        Utils.StringWriter stringWriter = new(value, chars, encoding);

        stringWriter.Write(AllocateTLArray(stringWriter.BytesCount));
    }

    /// <summary>
    /// Writes the bytes to the data as a TL array.
    /// </summary>
    /// <param name="bytes">The bytes.</param>
    /// <exception cref="ArgumentException"/>
    /// <seealso href="https://docs.ton.org/develop/data-formats/tl#encoding-bytes-array"/>
    public void WriteTLArray(ReadOnlySpan<byte> bytes) => bytes.CopyTo(AllocateTLArray(bytes.Length));

    /// <summary>
    /// Creates the new writer with allocated space in this writer data.
    /// </summary>
    /// <param name="length">The length of bytes.</param>
    /// <returns>The new writer.</returns>
    public TLWriter TLArrayAsWriter(int length) => new(AllocateTLArray(length));
    public void WriteSchema(ITLSchema schema, bool withOpCode)
        => schema.Serialize(ref this, withOpCode);
    public void WriteSchemas<T>(IReadOnlyCollection<T> schemas, bool withOpCode)
        where T : ITLSchema
    {
        Write(schemas.Count);

        foreach (T schema in schemas)
            schema.Serialize(ref this, withOpCode);
    }

    /// <summary>
    /// Checks that the entire <see cref="Data">buffer</see> was filled fully.
    /// </summary>
    /// <exception cref="TLWriterException"/>
    public void EndWrite()
    {
        if (AvailableLength != 0)
        {
            throw new TLWriterException(
                $"The buffer was not filled fully. {_pos} bytes of {Length} were written.",
                ref this
            );
        }
    }
    public void Reset() => _pos = 0;
}