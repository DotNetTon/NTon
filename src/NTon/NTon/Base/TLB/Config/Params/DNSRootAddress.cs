using NTon.TLB;

namespace NTon.Base.TLB.Config;

/// <summary>
/// This parameter is the address of the root DNS contract of the TON network.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/config#param-4-root-dns-address"/>
[AddressJsonConverter<DNSRootAddress>]
[TLBSchema("_ dns_root_addr:bits256 = ConfigParam 4")]
public record DNSRootAddress : Address, IConfigParam, IDeserializableTLBSchema<DNSRootAddress>
{
    public static int Key => 4;

    /// <inheritdoc/>
    public DNSRootAddress() { }

    /// <inheritdoc cref="Address(Hash, Workchain)"/>
    public DNSRootAddress(Hash hash) : base(hash, Workchain.Masterchain) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="ConfigAddress"/> class from data from the <see cref="CellSlice"/>.
    /// <para>Will be load 32 bytes (<see cref="Hash"/>).</para>
    /// </summary>
    /// <inheritdoc/>
    public DNSRootAddress(ref CellSlice slice) : base(new Hash(ref slice), Workchain.Masterchain) { }
    public override int GetPayloadSize() => Hash.BitsSize;
    public override void Serialize(ref CellBuilder builder) => builder.StoreSchema(Hash);
    public new static DNSRootAddress Deserialize(ref CellSlice slice) => new(ref slice);
}