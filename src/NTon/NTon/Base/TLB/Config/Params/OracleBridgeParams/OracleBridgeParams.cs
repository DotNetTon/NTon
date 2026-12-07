using System.Text.Json.Serialization;
using NTon.Base.TLB.HashMaps;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

[TLBSchema("oracle_bridge_params#_ " +
    "bridge_address:bits256 " +
    "oracle_mutlisig_address:bits256 " +
    "oracles:(HashmapE 256 uint256) " +
    "external_chain_address:bits256 = OracleBridgeParams"
)]
public record OracleBridgeParams : TLBSchema, IDeserializableTLBSchema<OracleBridgeParams>
{
    /// <summary>
    /// the bridge contract address that accepts TON to issue wrapped Toncoin in other networks.
    /// </summary>
    [JsonPropertyName("bridge_address")]
    public Address BridgeAddress { get; init; } = Address.Zero;

    /// <summary>
    /// The bridge management wallet address.
    /// A multisig wallet is a type of digital wallet that requires signatures from multiple parties to authorize a transaction.
    /// It is often used to increase security.
    /// The oracles act as the parties.
    /// </summary>
    [JsonPropertyName("oracle_mutlisig_address")]
    public Address OracleMutlisigAddress { get; init; } = Address.Zero;

    /// <summary>
    /// List of oracles in the form of a tree id->address.
    /// </summary>
    [JsonPropertyName("oracles")]
    public HashMapE<Hash, Hash> Oracles { get; } = new(Hash.BitsSize);

    /// <summary>
    /// This is the bridge contract address in the corresponding external blockchain.
    /// </summary>
    [JsonPropertyName("external_chain_address")]
    public Hash ExternalChainAddress { get; init; } = Hash.Zero;

    /// <inheritdoc/>
    public OracleBridgeParams() { }

    /// <inheritdoc/>
    public OracleBridgeParams(ref CellSlice slice) : base(ref slice)
    {
        BridgeAddress = new(new Hash(ref slice), Workchain.Masterchain);
        OracleMutlisigAddress = new(new Hash(ref slice), Workchain.Masterchain);
        Oracles.Deserialize(ref slice);
        ExternalChainAddress = new(ref slice);
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreSchema(BridgeAddress.Hash);
        builder.StoreSchema(OracleMutlisigAddress.Hash);
        builder.StoreSchema(Oracles);
        builder.StoreSchema(ExternalChainAddress);
    }
    public static OracleBridgeParams Deserialize(ref CellSlice slice) => new(ref slice);
}