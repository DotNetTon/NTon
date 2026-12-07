using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.Config;
using NTon.Base.TLB.HashMaps;
using NTon.TLB;

namespace NTon.TonNode.Validator.TLB;

public record ConfigContractData : TLBSchema, IDeserializableTLBSchema<ConfigContractData>
{
    public required BlockchainConfig Config { get; init; }
    public uint SeqNo { get; init; }
    public Hash PublicKey { get; init; } = Hash.Zero;
    public HashMapE<Hash, ConfigProposalStatus> Proposals { get; } = new(Hash.BitsSize);

    /// <inheritdoc/>
    public ConfigContractData() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public ConfigContractData(ref CellSlice slice) : base(ref slice)
    {
        Config = slice.LoadRef<BlockchainConfig>();
        SeqNo = slice.LoadUInt32();
        PublicKey = new(ref slice);
        Proposals.Deserialize(ref slice);
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreRefSchema(Config);
        builder.StoreUInt32(SeqNo);
        builder.StoreSchema(PublicKey);
        builder.StoreSchema(Proposals);
    }
    public static ConfigContractData Deserialize(ref CellSlice slice) => new(ref slice);
}