using NTon.Base.TLB;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;
using NTon.Base.TLB.TokenData;
using NTon.TLB;
using NativeUInt256 = MissingValues.UInt256;

namespace NTon.NFT.TLB;

/// <summary>
/// A NFT item data.
/// </summary>
public record NftItemData : VmStackSchema, IDeserializableVmStackSchema<NftItemData>
{
    public bool Inited { get; init; }

    /// <summary>
    /// The numerical index of this NFT in the collection, usually serial number of deployment.
    /// </summary>
    public NativeUInt256 Index { get; init; }

    /// <summary>
    /// The address of the smart contract of the collection to which this NFT belongs.
    /// </summary>
    public MsgAddress CollectionAddress { get; init; } = MsgAddress.None;

    /// <summary>
    /// The address of the current owner of this NFT.
    /// </summary>
    public MsgAddress? OwnerAddress { get; init; }

    /// <summary>
    /// If NFT has collection - individual NFT content in any format.
    /// <para>If NFT has no collection - NFT content in the format that complies with <see cref="TokenMetadata"/>.</para>
    /// </summary>
    public ITLBSchema? Content { get; init; }

    /// <inheritdoc/>
    public NftItemData() { }

    /// <inheritdoc/>
    public NftItemData(ref VmStackReader reader) : base(ref reader)
    {
        Inited = reader.LoadBool();
        Index = reader.LoadInteger<NativeUInt256>();
        CollectionAddress = reader.LoadTLBSchema<MsgAddress>();
        OwnerAddress = reader.LoadMaybe<MsgAddress>();
        Content = reader.LoadMaybe<Any>();
    }
    public override void Serialize(ref VmStackWriter writer)
    {
        writer.StoreBool(Inited);
        writer.StoreInteger(Index);
        writer.StoreCellSlice(CollectionAddress);
        writer.StoreCellSlice(OwnerAddress);
        writer.StoreCell(Content);
    }
    public static NftItemData Deserialize(ref VmStackReader reader) => new(ref reader);
}