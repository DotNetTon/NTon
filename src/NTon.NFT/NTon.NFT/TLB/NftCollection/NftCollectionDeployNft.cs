using NTon.Base.TLB;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.NFT.TLB;

[TLBSchema("NftCollectionDeployNft")]
public record NftCollectionDeployNft : TLBSchema, IDeserializableTLBSchema<NftCollectionDeployNft>, IQuerySchema
{
    internal const uint OpCode = 0x00000001;
    public ulong QueryId { get; init; }

    /// <summary>
    /// The numerical index of this NFT in the collection, usually serial number of deployment.
    /// </summary>
    public ulong Index { get; init; }

    /// <summary>
    /// The amount of TON's that will be sent to the new <see cref="NftItem">NFT item smart contract</see>.
    /// </summary>
    public Grams ForwardAmount { get; init; } = Grams.Zero;

    /// <summary>
    /// The input data (e.g. <see cref="NftTransfer"/>) that will be sent to the new <see cref="NftItem">NFT item smart contract</see>.
    /// </summary>
    public ITLBSchema NftContent { get; init; } = Any.Empty;

    /// <inheritdoc/>
    public NftCollectionDeployNft() { }

    /// <inheritdoc/>
    public NftCollectionDeployNft(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt32(), ref slice);

        QueryId = slice.LoadUInt64();
        Index = slice.LoadUInt64();
        ForwardAmount = new(ref slice);
        NftContent = slice.LoadRef<Any>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt32(OpCode);
        builder.StoreUInt64(QueryId);
        builder.StoreUInt64(Index);
        builder.StoreSchema(ForwardAmount);
        builder.StoreRefSchema(NftContent);
    }
    public static NftCollectionDeployNft Deserialize(ref CellSlice slice) => new(ref slice);
}