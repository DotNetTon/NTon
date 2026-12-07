using System.Diagnostics.CodeAnalysis;
using NTon.TLB;
using NativeInt256 = MissingValues.Int256;

namespace NTon.Base.TLB.Stack;

/// <summary>
/// A stack value that stores a small signed number with <see cref="long"/> type.
/// </summary>
[TLBSchema("vm_stk_tinyint#01 value:int64 = VmStackValue")]
public record VmValueTinyInt : TLBSchema, IVmStackValueInteger
{
    internal const byte OpCode = 0x01;
    object IVmStackValueInteger.Value => Value;

    /// <inheritdoc cref="IVmStackValueInteger.Value"/>
    public long Value { get; init; }
    public bool IsNegative => long.IsNegative(Value);
    public static VmValueTinyInt Zero { get; } = new();
    public static VmValueTinyInt One { get; } = new(1);
    public static VmValueTinyInt MinusOne { get; } = new(-1);

    private static readonly NativeInt256 Max = long.MaxValue;
    private static readonly NativeInt256 Min = long.MinValue;

    /// <summary>
    /// Initializes a new instance of the <see cref="VmValueTinyInt"/> class with zero <see cref="Value"/>.
    /// </summary>
    public VmValueTinyInt() { }

    /// <summary>
    /// Initializes a new instance of the <see cref="VmValueTinyInt"/> class with specified <see cref="long"/> value.
    /// </summary>
    /// <param name="value"><inheritdoc cref="Value" path="/summary"/></param>
    public VmValueTinyInt(long value) => Value = value;

    /// <summary>
    /// Initializes a new instance of the <see cref="VmValueTinyInt"/> class with specified <see cref="ulong"/> value.
    /// <para>The input <paramref name="value"/> will be converted to <see cref="long"/>.</para>
    /// </summary>
    /// <param name="value"><inheritdoc cref="Value" path="/summary"/></param>
    /// <exception cref="OverflowException"/>
    public VmValueTinyInt(ulong value) : this((long)value) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="VmValueTinyInt"/> class from data from the <see cref="CellSlice"/>.
    /// </summary>
    /// <param name="slice">The cell slice.</param>
    /// <inheritdoc cref="CellSlice.LoadInt64" path="/exception"/>
    internal VmValueTinyInt(ref CellSlice slice) => Value = slice.LoadInt64();
    public override int GetPayloadSize() => 74;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreInt64(Value);
    }

    /// <summary>
    /// Tries to convert a <see cref="VmValueInt"/> to <see cref="VmValueTinyInt"/>.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <param name="tinyInt">The new instance of a <see cref="VmValueTinyInt"/> that converted from a <paramref name="value"/>.</param>
    /// <returns><see cref="bool">true</see> if <paramref name="value"/> is converted to an object <see cref="VmValueTinyInt"/>; otherwise, <see cref="bool">false</see>.</returns>
    public static bool TryFromValueInt(VmValueInt value, [NotNullWhen(true)] out VmValueTinyInt? tinyInt)
        => TryFromValueInt(value.Value, out tinyInt);

    /// <summary>
    /// Tries to convert a <see cref="VmValueInt.Value"/> to <see cref="VmValueTinyInt"/>.
    /// </summary>
    /// <inheritdoc cref="TryFromValueInt(VmValueInt, out VmValueTinyInt?)"/>
    public static bool TryFromValueInt(NativeInt256 value, [NotNullWhen(true)] out VmValueTinyInt? tinyInt)
    {
        if (value > Max || value < Min)
        {
            tinyInt = null;

            return false;
        }

        tinyInt = new(unchecked((long)value));

        return true;
    }
}