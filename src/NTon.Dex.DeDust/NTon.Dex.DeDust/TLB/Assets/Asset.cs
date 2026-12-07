using NTon.TLB;

namespace NTon.Dex.DeDust.TLB;

/// <summary>
/// Serves as an abstraction over specific asset types.
/// </summary>
public abstract record Asset : TLBSchema, IAddress, IDeserializableTLBSchema<Asset>
{
    public static NativeAsset Native => NativeAsset.Instance;
    public Workchain Workchain { get; init; }
    public Hash Address { get; init; } = Hash.Zero;

    /// <inheritdoc/>
    public Asset() { }

    /// <summary>
    /// Initializes a new instance of a TL-B schema from an address of asset.
    /// </summary>
    /// <param name="address">The address of the asset.</param>
    public Asset(IAddress address)
    {
        Workchain = address.Workchain;
        Address = address.Address;
    }
    public bool AddressEquals(IAddress? other)
    {
        return
            other is not null &&
            other.Workchain == Workchain &&
            other.Address.Equals(Address);
    }
    public static JettonAsset Jetton(IAddress address) => new(address);
    public static Asset Deserialize(ref CellSlice slice)
    {
        byte opCode = slice.LoadUInt8(4);

        return opCode switch
        {
            NativeAsset.OpCode => Native,
            JettonAsset.OpCode => new JettonAsset(ref slice),
            _ => throw OpCodeTLBSchemaExtensions.OpCodeInvalidException(
                [
                    NativeAsset.OpCode,
                    JettonAsset.OpCode
                ],
                opCode,
                ref slice
            )
        };
    }
}