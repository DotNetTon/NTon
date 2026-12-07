using System.Diagnostics.CodeAnalysis;
using NTon.TLB;
using NTon.Utils;
using NativeInt256 = MissingValues.Int256;

namespace NTon.Base.TLB.Stack;

/// <summary>
/// A stack value that stores a big signed number with <see cref="NativeInt256"/> type.
/// </summary>
[TLBSchema("vm_stk_int#0201_ value:int257 = VmStackValue")]
public record VmValueInt : TLBSchema, IVmStackValueInteger
{
    internal const byte OpCode = 0x02;
    object IVmStackValueInteger.Value => Value;

    /// <inheritdoc cref="IVmStackValueInteger.Value"/>
    public NativeInt256 Value
    {
        get
        {
            _value ??= _hash!.ToInt256();

            return _value.Value;
        }
    }

    /// <summary>
    /// The value of this stack value that represented as a <see cref="Hash"/> object.
    /// </summary>
    public Hash ValueAsHash
    {
        get
        {
            _hash ??= new(_value!.Value);

            return _hash;
        }
    }
    public bool IsNegative { get; }

    private NativeInt256? _value;
    private Hash? _hash;

    /// <summary>
    /// Initializes a new instance of the <see cref="VmValueInt"/> class with zero <see cref="Value"/>.
    /// </summary>
    public VmValueInt() { }

    /// <summary>
    /// Initializes a new instance of the <see cref="VmValueInt"/> class with specified <see cref="NativeInt256"/> value.
    /// </summary>
    /// <param name="value"><inheritdoc cref="Value" path="/summary"/></param>
    public VmValueInt(NativeInt256 value)
    {
        IsNegative = NativeInt256.IsNegative(value);
        _value = value;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="VmValueInt"/> class with specified <see cref="Hash"/> value.
    /// </summary>
    /// <param name="value"><inheritdoc cref="ValueAsHash" path="/summary"/></param>
    public VmValueInt(Hash value, bool isNegative = false)
    {
        IsNegative = isNegative;
        _hash = value;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="VmValueInt"/> class from data from the <see cref="CellSlice"/>.
    /// </summary>
    /// <param name="slice">The cell slice.</param>
    /// <inheritdoc cref="CellSlice.Load" path="/exception"/>
    internal VmValueInt(ref CellSlice slice)
    {
        IsNegative = slice.LoadBit();
        _hash = new(ref slice);
    }
    public override int GetPayloadSize() => 272;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreUInt8((byte)IsNegative.ToInt());
        builder.StoreInt256(Value);
    }

    /// <inheritdoc cref="VmValueTinyInt.TryFromValueInt(VmValueInt, out VmValueTinyInt?)"/>
    public bool TryToTinyInt([NotNullWhen(true)] out VmValueTinyInt? tinyInt)
        => VmValueTinyInt.TryFromValueInt(this, out tinyInt);
}