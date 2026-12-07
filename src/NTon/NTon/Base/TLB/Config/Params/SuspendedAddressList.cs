using System.Text.Json.Serialization;
using NTon.Base.TLB.HashMaps;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

/// <summary>
/// This parameter defines the list of suspended addresses, which cannot be initialized until suspended_until.
/// It only applies to yet uninitiated accounts.
/// This is a measure for stabilizing the tokenomics (limiting early miners).
/// If not set - there are no limitations.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/config#param-44-suspended-addresses"/>
[TLBSchema("_ SuspendedAddressList = ConfigParam 44")]
[TLBSchema("suspended_address_list#00 addresses:(HashmapE 288 Unit) suspended_until:uint32 = SuspendedAddressList")]
public record SuspendedAddressList : TLBSchema, IConfigParam, IDeserializableTLBSchema<SuspendedAddressList>
{
    private const int KeySize = 288;
    internal const byte OpCode = 0x00;
    public static int Key => 44;

    [JsonPropertyName("addresses")]
    public IReadOnlyList<Address> Addresses { get; }

    [JsonPropertyName("suspended_until")]
    public uint SuspendedUntil { get; init; }

    private readonly HashMapE<Address, Unit> _addressesHashMap = new(KeySize);

    /// <inheritdoc/>
    public SuspendedAddressList() => Addresses = [];

    /// <summary>
    /// Initializes a new instance of a TL-B schema with specified parameters.
    /// </summary>
    /// <param name="addresses">The list of the suspended addresses.</param>
    public SuspendedAddressList(IReadOnlyList<Address> addresses)
    {
        Address[] values = new Address[addresses.Count];

        for (int i = 0; i < values.Length; i++)
        {
            Address address = addresses[i];

            if (_addressesHashMap.TryAdd(address, Unit.Instance))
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
    public SuspendedAddressList(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt8(), ref slice);

        _addressesHashMap.Deserialize(ref slice);

        Address[] values = new Address[_addressesHashMap.Count];
        int i = 0;

        foreach (Address address in _addressesHashMap.Keys)
            values[i++] = address;

        Addresses = values.AsReadOnly();
        SuspendedUntil = slice.LoadUInt32();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreSchema(_addressesHashMap);
        builder.StoreUInt32(SuspendedUntil);
    }
    public static SuspendedAddressList Deserialize(ref CellSlice slice) => new(ref slice);
}