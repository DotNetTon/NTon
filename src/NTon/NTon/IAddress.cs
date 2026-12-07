namespace NTon;

/// <summary>
/// Exposes an address of a smart contract.
/// </summary>
/// <seealso href="https://docs.ton.org/blockchain-basics/primitives/addresses/overview"/>
[AddressJsonConverter<IAddress>]
public interface IAddress
{
    /// <summary>
    /// The workchain where smart contract of destination address placed.
    /// </summary>
    Workchain Workchain { get; init; }

    /// <summary>
    /// Smart contract account ID number.
    /// </summary>
    Hash Address { get; init; }

    /// <summary>
    /// Indicates whether the current address is equals to another address.
    /// </summary>
    /// <param name="other">An address to compare with this address.</param>
    /// <returns><see cref="bool">true</see> if the current address is equals to the <paramref name="other">other</paramref> parameter; otherwise, <see cref="bool">false</see>.</returns>
    public bool AddressEquals(IAddress? other);
}