using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using NTon.TLB;
using NativeUInt128 = System.UInt128;
using NativeInt128 = System.Int128;
using NativeUInt256 = MissingValues.UInt256;
using NativeInt256 = MissingValues.Int256;

namespace NTon.Base.TLB.Currency;

/// <summary>
/// Represents an object that contains an amount of TONs.
/// </summary>
[CoinsJsonConverter<Grams>]
[TLBSchema("nanograms$_ amount:(VarUInteger 16) = Grams")]
public class Grams :
    Coins,
    IDeserializableTLBSchema<Grams>,
    IParsableTonInteger<Grams, NativeUInt128>,
    IParsableCoins<Grams>
{
    /// <summary>
    /// The value that represents zero TON.
    /// </summary>
    public new static Grams Zero { get; } = new(NativeUInt128.Zero);

    /// <summary>
    /// The value that represents 1 TON.
    /// </summary>
    public new static Grams One { get; } = new((NativeUInt128)DefaultOneCoin);

    /// <summary>
    /// The value that represents 1 nano TON.
    /// </summary>
    public new static Grams OneNano { get; } = new(NativeUInt128.One);

    /// <summary>
    /// The value that represents the maximum TONs that can be converted to nano TONs.
    /// </summary>
    public static decimal MaxValueDecimal { get; } = decimal.MaxValue / DefaultOneCoin;

    /// <inheritdoc cref="ICoins.Decimals" path="/summary"/>
    /// <exception cref="NotSupportedException"/>
    public override int Decimals
    {
        get => _decimals;
        set => throw new NotSupportedException($"{nameof(Grams)} class has a fixed number of decimals.");
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Grams"/> class from zero value.
    /// </summary>
    public Grams() { }

    /// <summary>
    /// Initializes a new instance of the <see cref="Grams"/> class from a nano TONs value.
    /// </summary>
    /// <param name="value">The value in nano TONs.</param>
    public Grams(NativeUInt128 value) : base(value) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="Grams"/> class from a TONs value.
    /// </summary>
    /// <param name="value">The value in TONs.</param>
    /// <inheritdoc cref="decimal.Round(decimal, int)" path="/exception"/>
    private Grams(decimal value)
    {
        Value = (NativeUInt128)decimal.Round(value * _oneCoin, DefaultDecimals);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Grams"/> class from data from the <see cref="CellSlice"/>.
    /// </summary>
    /// <param name="slice">The cell slice.</param>
    /// <inheritdoc path="/exception"/>
    public Grams(ref CellSlice slice) : base(ref slice) { }
    static Grams IDeserializableTLBSchema<Grams>.Deserialize(ref CellSlice slice) => new(ref slice);
    public new static Grams FromCoins(decimal value)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(value);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(value, MaxValueDecimal);

        return new(value);
    }
    public static bool TryFromCoins(decimal value, [NotNullWhen(true)] out Grams? grams)
    {
        if (value > 0 && value <= MaxValueDecimal)
        {
            grams = new(value);

            return true;
        }

        grams = null;

        return false;
    }
    public static implicit operator Grams(byte value) => new((NativeUInt128)value);
    public static implicit operator Grams(sbyte value) => new((NativeUInt128)value);
    public static implicit operator Grams(short value) => new((NativeUInt128)value);
    public static implicit operator Grams(ushort value) => new((NativeUInt128)value);
    public static implicit operator Grams(int value) => new((NativeUInt128)value);
    public static implicit operator Grams(uint value) => new((NativeUInt128)value);
    public static implicit operator Grams(long value) => new((NativeUInt128)value);
    public static implicit operator Grams(ulong value) => new((NativeUInt128)value);
    public static implicit operator Grams(NativeInt128 value) => new((NativeUInt128)value);
    public static implicit operator Grams(NativeInt256 value) => new((NativeUInt128)value);
    public static implicit operator Grams(NativeUInt256 value) => new((NativeUInt128)value);
    public static implicit operator Grams(BigInteger value) => new((NativeUInt128)value);
    public static implicit operator Grams(NativeUInt128 value) => new(value);
    public static explicit operator NativeUInt128(Grams value) => value.Value;
}