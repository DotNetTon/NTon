using NTon.TLB;

namespace NTon.Base.TLB.Config;

/// <summary>
/// This parameter represents the address of the System,
/// on behalf of which new TONs are minted and sent as rewards for validating the blockchain.
/// </summary>
/// <remarks>
/// If parameter 2 is missing, parameter 0 is used instead — newly minted Gram come from the configuration smart contract.
/// </remarks>
/// <seealso href="https://docs.ton.org/foundations/config#param-2-ton-minting-address"/>
[AddressJsonConverter<MinterAddress>]
[TLBSchema("_ minter_addr:bits256 = ConfigParam 2")]
public record MinterAddress : Address, IConfigParam, IDeserializableTLBSchema<MinterAddress>
{
    public static int Key => 2;

    /// <inheritdoc/>
    public MinterAddress() { }

    /// <inheritdoc cref="Address(Hash, Workchain)"/>
    public MinterAddress(Hash hash) : base(hash, Workchain.Masterchain) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="ConfigAddress"/> class from data from the <see cref="CellSlice"/>.
    /// <para>Will be load 32 bytes (<see cref="Hash"/>).</para>
    /// </summary>
    /// <inheritdoc/>
    public MinterAddress(ref CellSlice slice) : base(new Hash(ref slice), Workchain.Masterchain) { }
    public override int GetPayloadSize() => Hash.BitsSize;
    public override void Serialize(ref CellBuilder builder) => builder.StoreSchema(Hash);
    public new static MinterAddress Deserialize(ref CellSlice slice) => new(ref slice);
}