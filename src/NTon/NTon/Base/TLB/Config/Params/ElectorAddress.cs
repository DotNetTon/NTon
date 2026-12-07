using NTon.TLB;

namespace NTon.Base.TLB.Config;

/// <summary>
/// This parameter is the address of the Elector smart contract, responsible for appointing validators,
/// distributing rewards, and voting on changes to blockchain parameters.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/config#param-1-elector-address"/>
[AddressJsonConverter<ElectorAddress>]
[TLBSchema("_ elector_addr:bits256 = ConfigParam 1")]
public record ElectorAddress : Address, IConfigParam, IDeserializableTLBSchema<ElectorAddress>
{
    public static ElectorAddress Default { get; } =
        new(Hash.FromHex("3333333333333333333333333333333333333333333333333333333333333333"));
    public static int Key => 1;

    /// <inheritdoc/>
    public ElectorAddress() { }

    /// <inheritdoc cref="Address(Hash, Workchain)"/>
    public ElectorAddress(Hash hash) : base(hash, Workchain.Masterchain) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="ConfigAddress"/> class from data from the <see cref="CellSlice"/>.
    /// <para>Will be load 32 bytes (<see cref="Hash"/>).</para>
    /// </summary>
    /// <inheritdoc/>
    public ElectorAddress(ref CellSlice slice) : base(new Hash(ref slice), Workchain.Masterchain) { }
    public override int GetPayloadSize() => Hash.BitsSize;
    public override void Serialize(ref CellBuilder builder) => builder.StoreSchema(Hash);
    public new static ElectorAddress Deserialize(ref CellSlice slice) => new(ref slice);
}