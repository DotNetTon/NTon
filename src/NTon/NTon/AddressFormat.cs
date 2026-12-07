namespace NTon;

/// <summary>
/// The format of a <see cref="IAddress">smart contract address</see>.
/// </summary>
public enum AddressFormat
{
    /// <summary>
    /// The raw format (0:1234...).
    /// </summary>
    /// <seealso href="https://docs.ton.org/learn/overviews/addresses#raw-address"/>
    Raw,

    /// <summary>
    /// The user-friendly format (EQB...).
    /// </summary>
    /// <seealso href="https://docs.ton.org/learn/overviews/addresses#user-friendly-address"/>
    Friendly
}