using System.Numerics;
using System.Text.Json.Serialization;
using NTon.TLB.Json;
using NTon.Utils;
using NativeInt256 = MissingValues.Int256;

namespace NTon.Base.TLB.Stack;

/// <summary>
/// Exposes a VM stack value that contains an integer.
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(VmValueTinyInt), "vm_stk_tinyint")]
[JsonDerivedType(typeof(VmValueInt), "vm_stk_int")]
public interface IVmStackValueInteger : IVmStackValue
{
    /// <summary>
    /// The value of this stack value.
    /// </summary>
    object Value { get; }

    /// <summary>
    /// Indicates that the <see cref="Value"/> is negative.
    /// </summary>
    bool IsNegative { get; }

    /// <summary>
    /// Creates a VM stack value that contains an integer.
    /// <para>
    /// If the integer requires 64 bits or fewer to store, a <see cref="VmValueTinyInt"/> will be created;
    /// otherwise, a <see cref="VmValueInt"/>.
    /// If the integer requires 256 bits or more to store, an exception will be thrown.
    /// </para>
    /// </summary>
    /// <typeparam name="T">The type of the integer.</typeparam>
    /// <param name="value">The integer.</param>
    /// <returns>The VM stack value that contains an integer.</returns>
    /// <exception cref="ArgumentException"/>
    public static IVmStackValueInteger CreateStackValue<T>(T value)
        where T : IBinaryInteger<T>
    {
        int bitsCount = value.GetBitsCount();

        if (bitsCount > BitsHelper.BitsInInt256)
            throw new ArgumentException("The number should contain a value less than or equal to 256 bits.", nameof(value));

        return bitsCount <= BitsHelper.BitsInLong
            ? new VmValueTinyInt(long.CreateTruncating(value))
            : new VmValueInt(NativeInt256.CreateTruncating(value));
    }
}