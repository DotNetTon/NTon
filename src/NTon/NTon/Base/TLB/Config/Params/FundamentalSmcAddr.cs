using System.Text.Json.Serialization;
using NTon.Base.TLB.HashMaps;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

/// <summary>
/// This parameter represents the configuration of smart contract addresses from which no fees are charged
/// for either gas or storage, and where tick-tok transactions can be created.
/// The list usually includes governance contracts.
/// Only addresses in the masterchain can be present in this list.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/config#param-31-fee-exempt-contracts"/>
[TLBSchema("_ fundamental_smc_addr:(HashmapE 256 True) = ConfigParam 31")]
public record FundamentalSmcAddr : TLBSchema, IConfigParam, IDeserializableTLBSchema<FundamentalSmcAddr>
{
    public static int Key => 31;

    [JsonPropertyName("fundamental_smc_addr")]
    public IReadOnlyList<Address> Addresses { get; }

    private readonly HashMapE<Hash, Unit> _addressesHashMap = new(Hash.BitsSize);

    /// <inheritdoc/>
    public FundamentalSmcAddr() => Addresses = [];

    /// <summary>
    /// Initializes a new instance of a TL-B schema with specified parameters.
    /// </summary>
    /// <param name="addresses">The list of the suspended addresses.</param>
    public FundamentalSmcAddr(IReadOnlyList<Address> addresses)
    {
        Address[] values = new Address[addresses.Count];

        for (int i = 0; i < values.Length; i++)
        {
            Address address = addresses[i];

            if (_addressesHashMap.TryAdd(address.Hash, Unit.Instance))
            {
                _addressesHashMap.Clear();

                throw new ArgumentException(
                    $"The address list should be unique. Address '{address.Hash}' is duplicated.",
                    nameof(addresses)
                );
            }

            values[i] = address;
        }

        Addresses = values.AsReadOnly();
    }

    /// <inheritdoc/>
    public FundamentalSmcAddr(ref CellSlice slice) : base(ref slice)
    {
        _addressesHashMap.Deserialize(ref slice);

        Address[] values = new Address[_addressesHashMap.Count];
        int i = 0;

        foreach (Hash hash in _addressesHashMap.Keys)
            values[i++] = new(hash, Workchain.Masterchain);

        Addresses = values.AsReadOnly();
    }
    public override void Serialize(ref CellBuilder builder) => builder.StoreSchema(_addressesHashMap);
    public static FundamentalSmcAddr Deserialize(ref CellSlice slice) => new(ref slice);
}