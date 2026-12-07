using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Numerics;
using NTon.Base.TLB.VarInteger;
using NTon.TLB;
using NativeUInt128 = System.UInt128;
using NativeInt128 = System.Int128;
using NativeUInt256 = MissingValues.UInt256;
using NativeInt256 = MissingValues.Int256;

namespace NTon.Base.TLB.Currency;

/// <summary>
/// Represents an object that contains an amount of Coins (e.g. Jettons or TONs).
/// </summary>
[CoinsJsonConverter<Coins>]
[TLBSchema("_ grams:Grams = Coins")]
public class Coins :
    VarUInt16,
    IDeserializableTLBSchema<Coins>,
    IParsableTonInteger<Coins, NativeUInt128>,
    IParsableCoins<Coins>,
    IEquatable<Coins>
{
    /// <summary>
    /// The number of nano coins representing 1 unit of Coin with the default number of decimal places.
    /// </summary>
    protected const decimal DefaultOneCoin = 1000000000;

    /// <summary>
    /// This value represents the Coin's default number of decimals.
    /// </summary>
    public const int DefaultDecimals = 9;

    /// <summary>
    /// This value represents the Coin's maximum number of decimals.
    /// </summary>
    public const int MaxDecimals = 15;

    /// <summary>
    /// The value that represents zero Coins.
    /// </summary>
    public new static Coins Zero { get; } = new(NativeUInt128.Zero);

    /// <summary>
    /// The value that represents 1 Coin.
    /// </summary>
    public static Coins One { get; } = new((NativeUInt128)DefaultOneCoin);

    /// <summary>
    /// The value that represents 1 nano Coin.
    /// </summary>
    public static Coins OneNano { get; } = new(NativeUInt128.One);

    /// <inheritdoc cref="ICoins.Decimals"/>
    /// <exception cref="ArgumentOutOfRangeException"/>
    public virtual int Decimals
    {
        get => _decimals;
        set
        {
            if (value is < 0 or > MaxDecimals)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(Decimals),
                    value,
                    $"The value must be between 0 and {MaxDecimals}."
                );
            }

            if (_decimals != value)
            {
                _decimals = value;
                _oneCoin = Pow10Decimal(ref value);
            }
        }
    }

    protected int _decimals = DefaultDecimals;
    protected decimal _oneCoin = DefaultOneCoin;

    /// <summary>
    /// Initializes a new instance of the <see cref="Coins"/> class from zero value.
    /// </summary>
    public Coins() { }

    /// <summary>
    /// Initializes a new instance of the <see cref="Coins"/> class from a nano coins value with <see cref="DefaultDecimals">default decimals</see>.
    /// </summary>
    /// <param name="value">The value in nano coins.</param>
    /// <inheritdoc path="/exception"/>
    public Coins(NativeUInt128 value) : base(value) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="Coins"/> class from a nano coins value with a specified number of decimals.
    /// </summary>
    /// <param name="value">The value in nano coins.</param>
    /// <param name="decimals">The number of decimals of coins.</param>
    /// <inheritdoc path="/exception"/>
    /// <inheritdoc cref="Decimals" path="/exception"/>
    public Coins(NativeUInt128 value, int decimals) : base(value) => Decimals = decimals;

    /// <summary>
    /// Initializes a new instance of the <see cref="Coins"/> class from data from the <see cref="CellSlice"/>.
    /// </summary>
    /// <inheritdoc path="/exception"/>
    public Coins(ref CellSlice slice) : base(ref slice) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="Coins"/> class from data from the <see cref="CellSlice"/>.
    /// </summary>
    /// <param name="slice">The cell slice.</param>
    /// <param name="decimals">The number of decimals of coins.</param>
    /// <inheritdoc cref="VarUInt16(ref CellSlice)" path="/exception"/>
    /// <inheritdoc cref="Decimals" path="/exception"/>
    public Coins(ref CellSlice slice, int decimals = DefaultDecimals) : base(ref slice) => Decimals = decimals;

    /// <summary>
    /// Initializes a new instance of the <see cref="Coins"/> class from a Coins value with a specified number of decimals.
    /// </summary>
    /// <param name="value">The value in Coins.</param>
    /// <param name="decimals">The number of decimals of coins.</param>
    /// <inheritdoc cref="Math.Round(decimal, int)" path="/exception"/>
    private Coins(decimal value, int decimals)
    {
        Decimals = decimals;
        Value = (NativeUInt128)decimal.Round(value * _oneCoin, decimals);
    }
    static Coins IDeserializableTLBSchema<Coins>.Deserialize(ref CellSlice slice) => new(ref slice);
    public static Coins FromCoins(decimal value) => FromCoins(value, DefaultDecimals);

    /// <inheritdoc cref="FromCoins(decimal)"/>
    /// <param name="decimals">The number of decimals of coins.</param>
    public static Coins FromCoins(decimal value, int decimals)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(value);

        return new(value, decimals);
    }
    public static bool TryFromCoins(decimal value, [NotNullWhen(true)] out Coins? coins)
        => TryFromCoins(value, out coins, DefaultDecimals);

    /// <inheritdoc cref="TryFromCoins(decimal, out Coins?)"/>
    /// <param name="decimals">The number of decimals of coins.</param>
    public static bool TryFromCoins(decimal value, [NotNullWhen(true)] out Coins? coins, int decimals)
    {
        if (
            decimals is >= 0 and <= MaxDecimals &&
            value is >= 0 and <= decimal.MaxValue / DefaultOneCoin
        )
        {
            NativeUInt128 nanoCoins = (NativeUInt128)decimal.Round(value * DefaultOneCoin, decimals);

            if (nanoCoins <= MaxValue)
            {
                coins = new(nanoCoins, decimals);

                return true;
            }
        }

        coins = null;

        return false;
    }
    public decimal ToCoins() => Math.Round((decimal)Value / _oneCoin, Decimals);
    public override int GetHashCode() => Value.GetHashCode() ^ Decimals.GetHashCode();
    public virtual bool Equals(Coins? other) => other is not null && other.Value == Value && other.Decimals == Decimals;
    public override bool Equals(object? obj) => Equals(obj as Coins);
    public string ToString(CoinsFormat format)
    {
        return format switch
        {
            CoinsFormat.Nano => base.ToString(),
            CoinsFormat.Coin => ToCoins().ToString(CultureInfo.InvariantCulture),
            _ => throw new NotSupportedException(format.ToString())
        };
    }

    /// <summary>
    /// Converts this object to <see cref="Grams"/>, if it's a <see cref="Coins"/> instance.
    /// <para>If this object has a <see cref="Decimals"/> that is not <see cref="DefaultDecimals"/>,
    /// an exception will be thrown.</para>
    /// </summary>
    /// <returns>The new <see cref="Grams"/> object.</returns>
    /// <exception cref="InvalidOperationException"/>
    public Grams ToGrams()
    {
        if (this is Grams grams)
            return grams;

        if (Decimals != DefaultDecimals)
        {
            throw new InvalidOperationException(
                $"To convert to {nameof(Grams)}, this object must have {DefaultDecimals} decimals."
            );
        }

        return new(Value);
    }
    private static decimal Pow10Decimal(ref int decimals)
    {
        decimal result = 1M;
        decimal baseValue = 10M;

        while (decimals > 0)
        {
            if ((decimals & 1) == 1)
                result *= baseValue;

            baseValue *= baseValue;
            decimals >>= 1;
        }

        return result;
    }
    public static implicit operator Coins(byte value) => new(value);
    public static implicit operator Coins(sbyte value) => new((NativeUInt128)value);
    public static implicit operator Coins(short value) => new((NativeUInt128)value);
    public static implicit operator Coins(ushort value) => new(value);
    public static implicit operator Coins(int value) => new((NativeUInt128)value);
    public static implicit operator Coins(uint value) => new(value);
    public static implicit operator Coins(long value) => new((NativeUInt128)value);
    public static implicit operator Coins(ulong value) => new(value);
    public static implicit operator Coins(NativeInt128 value) => new((NativeUInt128)value);
    public static implicit operator Coins(NativeInt256 value) => new((NativeUInt128)value);
    public static implicit operator Coins(NativeUInt256 value) => new((NativeUInt128)value);
    public static implicit operator Coins(BigInteger value) => new((NativeUInt128)value);
    public static implicit operator Coins(NativeUInt128 value) => new(value);
    public static explicit operator NativeUInt128(Coins value) => value.Value;
}