using NTon.TLB;

namespace NTon.Base.TLB.Currency;

/// <summary>
/// Exposes an object that contains an amount of Coins (e.g. Jettons or TONs).
/// </summary>
public interface ICoins : ITLBSchema
{
    /// <summary>
    /// The amount of nano coins.
    /// </summary>
    System.UInt128 Value { get; }

    /// <summary>
    /// The number of decimals of this Coin.
    /// </summary>
    int Decimals { get; }

    /// <summary>
    /// Converts the value to a floating-point number with the number of decimals stored in the <see cref="Decimals"/> parameter.
    /// </summary>
    /// <returns>The coins in a floating-point number format.</returns>
    decimal ToCoins();

    /// <summary>
    /// Returns a string that represents the current object.
    /// </summary>
    /// <param name="format">The coin format in which the coin will be represented.</param>
    /// <returns>A string that represents the current object.</returns>
    string ToString(CoinsFormat format);
}