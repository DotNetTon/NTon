namespace NTon.Base.TLB.Currency;

/// <summary>
/// The coin format in which the <see cref="Coins">coin</see> will be represented.
/// </summary>
public enum CoinsFormat
{
    /// <summary>
    /// Nano value format. It will be an integer (<see cref="Coins.Value"/> parameter).
    /// </summary>
    Nano,

    /// <summary>
    /// Decimal format. It will be floating-point number with the number of decimals stored in the <see cref="Coins.Decimals"/> parameter.
    /// </summary>
    Coin
}