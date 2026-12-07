using NTon.TLB;

namespace NTon.Base.TLB.Config;

/// <summary>
/// This parameter is the address of a special smart contract that stores the blockchain's configuration.
/// The configuration is stored in the contract to simplify its loading and modification during validator voting.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/config#param-0-config-address"/>
[AddressJsonConverter<ConfigAddress>]
[TLBSchema("_ config_addr:bits256 = ConfigParam 0")]
public record ConfigAddress : Address, IConfigParam, IDeserializableTLBSchema<ConfigAddress>
{
    public static ConfigAddress Default { get; } =
        new(Hash.FromHex("5555555555555555555555555555555555555555555555555555555555555555"));
    public static int Key => 0;

    /// <inheritdoc/>
    public ConfigAddress() { }

    /// <inheritdoc cref="Address(Hash, Workchain)"/>
    public ConfigAddress(Hash hash) : base(hash, Workchain.Masterchain) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="ConfigAddress"/> class from data from the <see cref="CellSlice"/>.
    /// <para>Will be load 32 bytes (<see cref="Hash"/>).</para>
    /// </summary>
    /// <inheritdoc/>
    public ConfigAddress(ref CellSlice slice) : base(new Hash(ref slice), Workchain.Masterchain) { }
    public override int GetPayloadSize() => Hash.BitsSize;
    public override void Serialize(ref CellBuilder builder) => builder.StoreSchema(Hash);
    public new static ConfigAddress Deserialize(ref CellSlice slice) => new(ref slice);
}