using System.Buffers.Binary;
using System.Text;
using NTon.TL.Bool;
using NTon.Utils;

namespace NTon.TL;

/// <summary>
/// A reader for <see cref="ITLSchema">TL schemas</see>.
/// </summary>
/// <param name="data">The TL reader data.</param>
public ref struct TLReader(ReadOnlySpan<byte> data) : IBytesStream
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
    /// The TL reader data.
    /// </summary>
    public ReadOnlySpan<byte> Data { get; } = data;

    private int _pos;
    public int ReadInt24() => Data[_pos++] | (Data[_pos++] << 8) | (Data[_pos++] << 16);
    public int ReadInt32()
    {
        int value = BinaryPrimitives.ReadInt32LittleEndian(Data[_pos..]);
        _pos += BitsHelper.BytesInInt;

        return value;
    }
    public uint ReadUInt32()
    {
        uint value = BinaryPrimitives.ReadUInt32LittleEndian(Data[_pos..]);
        _pos += BitsHelper.BytesInInt;

        return value;
    }
    public long ReadInt64()
    {
        long value = BinaryPrimitives.ReadInt64LittleEndian(Data[_pos..]);
        _pos += BitsHelper.BytesInLong;

        return value;
    }
    public ulong ReadUInt64()
    {
        ulong value = BinaryPrimitives.ReadUInt64LittleEndian(Data[_pos..]);
        _pos += BitsHelper.BytesInLong;

        return value;
    }
    public double ReadDouble()
    {
        double value = BinaryPrimitives.ReadDoubleLittleEndian(Data[_pos..]);
        _pos += BitsHelper.BytesInLong;

        return value;
    }
    public Int128 ReadInt128()
    {
        Int128 value = BinaryPrimitives.ReadInt128LittleEndian(Data[_pos..]);
        _pos += BitsHelper.BytesInInt128;

        return value;
    }
    public UInt128 ReadUInt128()
    {
        UInt128 value = BinaryPrimitives.ReadUInt128LittleEndian(Data[_pos..]);
        _pos += BitsHelper.BytesInInt128;

        return value;
    }
    public byte ReadByte() => Data[_pos++];
    public bool ReadBool()
    {
        IDeserializableTLSchema schema = TLSchemaMap.Deserialize(ref this);

        return schema switch
        {
            True => true,
            False => false,
            _ => throw new TLReaderException(
                $"Excepted value of type '{nameof(True)}' or '{nameof(False)}'. " +
                $"Actual is '{schema.GetType().Name}'",
                ref this
            )
        };
    }

    /// <summary>
    /// Reads a byte array.
    /// </summary>
    /// <returns>The segment of a byte array.</returns>
    /// <inheritdoc cref="ReadOnlySpan{T}.Slice(int, int)" path="/exception"/>
    public ReadOnlySpan<byte> ReadBytes(int length)
    {
        ReadOnlySpan<byte> slice = Data.Slice(_pos, length);
        _pos += length;

        return slice;
    }

    /// <summary>
    /// Reads <see cref="TLArray"/>.
    /// </summary>
    /// <returns>The read <see cref="TLArray"/>.</returns>
    public ReadOnlySpan<byte> ReadTLArray()
    {
        int length = ReadByte();
        short headerLength = TLArray.SmallArraySizeLength;

        if (length == TLArray.MaxSmallArraySize)
        {
            length = ReadInt24();
            headerLength = TLArray.BigArraySizeLength;
        }

        ReadOnlySpan<byte> bytes = ReadBytes(length);
        _pos += TLArray.GetPadding(headerLength + length);

        return bytes;
    }

    /// <summary>
    /// Reads string from the <see cref="TLArray"/>.
    /// </summary>
    /// <returns>The read string.</returns>
    public string ReadString(Encoding encoding) => encoding.GetString(ReadTLArray());

    /// <summary>
    /// Deserializes the specified TL schema.
    /// </summary>
    /// <remarks>
    /// If the specified type of the TL schema is not <see cref="IDeserializableTLSchema.IsBoxed">boxed</see>,
    /// an opcode will be read and compared with the <see cref="T.OpCode">expected opcode</see>.
    /// If they're not equal, an exception will be thrown.
    /// </remarks>
    /// <typeparam name="T">The type of the TL schema.</typeparam>
    /// <returns>The deserialized schema.</returns>
    /// <inheritdoc cref="IDeserializableTLSchema.Deserialize(ref TLReader)" path="/exception"/>
    public T ReadSchema<T>()
        where T : IDeserializableTLSchema
    {
        if (!T.IsBoxed)
        {
            uint opCode = ReadUInt32();

            if (opCode != T.OpCode)
                throw TLSchemaExtensions.OpCodeInvalidException(T.OpCode, opCode, ref this);
        }

        return (T)T.Deserialize(ref this);
    }

    /// <summary>
    /// Reads the number of schemas in TL vector (schema list).
    /// </summary>
    /// <returns>The number of schemas.</returns>
    /// <exception cref="TLReaderException"/>
    public int ReadVectorSize()
    {
        int size = ReadInt32();

        if (size < 0)
            throw new TLReaderException($"Incorrect total number of schemas ({size}) read.", ref this);

        return size;
    }

    /// <summary>
    /// Deserializes the specified TL schema list.
    /// </summary>
    /// <remarks>
    /// <u>Need to specify only the class type.</u>
    /// </remarks>
    /// <typeparam name="T">The type of the TL schema.</typeparam>
    /// <returns>The deserialized schema list.</returns>
    /// <inheritdoc cref="IDeserializableTLSchema.Deserialize(ref TLReader)" path="/exception"/>
    public T[] ReadSchemas<T>()
        where T : IDeserializableTLSchema
    {
        int size = ReadVectorSize();
        T[] list = new T[size];

        for (int i = 0; i < size; i++)
            list[i] = (T)T.Deserialize(ref this);

        return list;
    }

    /// <summary>
    /// Checks that the entire <see cref="Data">buffer</see> was read fully.
    /// </summary>
    /// <exception cref="TLReaderException"/>
    public void EndRead()
    {
        if (AvailableLength != 0)
        {
            throw new TLReaderException(
                $"The buffer was not read fully. {_pos} bytes of {Length} were read.",
                ref this
            );
        }
    }
    public void Reset() => _pos = 0;
}