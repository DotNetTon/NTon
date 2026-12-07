using NTon.TLB;

namespace NTon.Base.TLB.Config;

/// <summary>
/// This parameter is the address of the transaction fee collector.
/// </summary>
/// <remarks>
/// If this parameter is missing (for the time being), transaction fees are directed to the elector smart contract (parameter 1).
/// </remarks>
/// <seealso href="https://docs.ton.org/foundations/config#param-3-fee-collector-address"/>
[AddressJsonConverter<FeeCollectorAddress>]
[TLBSchema("_ fee_collector_addr:bits256 = ConfigParam 3")]
public record FeeCollectorAddress : Address, IConfigParam, IDeserializableTLBSchema<FeeCollectorAddress>
{
    public static int Key => 3;

    /// <inheritdoc/>
    public FeeCollectorAddress() { }

    /// <inheritdoc cref="Address(Hash, Workchain)"/>
    public FeeCollectorAddress(Hash hash) : base(hash, Workchain.Masterchain) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="ConfigAddress"/> class from data from the <see cref="CellSlice"/>.
    /// <para>Will be load 32 bytes (<see cref="Hash"/>).</para>
    /// </summary>
    /// <inheritdoc/>
    public FeeCollectorAddress(ref CellSlice slice) : base(new Hash(ref slice), Workchain.Masterchain) { }
    public override int GetPayloadSize() => Hash.BitsSize;
    public override void Serialize(ref CellBuilder builder) => builder.StoreSchema(Hash);
    public new static FeeCollectorAddress Deserialize(ref CellSlice slice) => new(ref slice);
}