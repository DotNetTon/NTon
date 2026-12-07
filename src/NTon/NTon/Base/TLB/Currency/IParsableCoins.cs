using System.Diagnostics.CodeAnalysis;

namespace NTon.Base.TLB.Currency;

/// <summary>
/// Exposes an object that contains an amount of Coins (e.g. Jettons or TONs) and can be parsed from a decimal value.
/// </summary>
/// <typeparam name="TSelf">The type of object that implements the <see cref="ICoins"/> interface.</typeparam>
public interface IParsableCoins<TSelf> : ICoins
    where TSelf : ICoins
{
    /// <summary>
    /// Converts a user-friendly number of coins to the <see cref="ICoins"/> object.
    /// When the total number of digits is bigger than <see cref="ICoins.Decimals"/> they will be rounded the less.
    /// </summary>
    /// <param name="value">The value in coins.</param>
    /// <returns>The object <see cref="ICoins"/> with a specified amount of coins.</returns>
    /// <exception cref="ArgumentOutOfRangeException"/>
    static abstract TSelf FromCoins(decimal value);

    /// <summary>
    /// Tries to convert a user-friendly number of coins to the <see cref="ICoins"/> object.
    /// When the total number of digits is bigger than the <see cref="ICoins.Decimals"/> value, they will be rounded less.
    /// </summary>
    /// <param name="value">The value in coins.</param>
    /// <param name="coins">The object <see cref="ICoins"/> with a specified amount of coins.</param>
    /// <returns><see cref="bool">true</see> if <paramref name="value"/> is converted to an object <see cref="ICoins"/>; otherwise, <see cref="bool">false</see>.</returns>
    static abstract bool TryFromCoins(decimal value, [NotNullWhen(true)] out TSelf? coins);
}