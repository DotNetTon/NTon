using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;
using NTon.Base.TLB.TokenData;
using NativeUInt256 = MissingValues.UInt256;

namespace NTon.NFT.TLB;

/// <summary>
/// A NFT collection data.
/// </summary>
public record NftCollectionData : VmStackSchema, IDeserializableVmStackSchema<NftCollectionData>
{
    /// <summary>
    /// The numerical index of this NFT in the collection, usually serial number of deployment.
    /// </summary>
    public NativeUInt256? NextItemIndex { get; init; }

    /// <summary>
    /// NFT collection content in format that complies with standard <see href="https://github.com/ton-blockchain/TEPs/blob/master/text/0064-token-data-standard.md">TEP-64</see>.
    /// </summary>
    public required TokenMetadata Content { get; init; }

    /// <summary>
    /// The address of the current owner of this NFT.
    /// </summary>
    public required MsgAddress OwnerAddress { get; init; }

    /// <inheritdoc/>
    public NftCollectionData() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public NftCollectionData(ref VmStackReader reader) : base(ref reader)
    {
        IVmStackValue value = reader.Values.Peek();

        if (value is not VmValueTinyInt { Value: -1 })
            NextItemIndex = reader.LoadInteger<NativeUInt256>();
        else
            reader.Values.Pop();

        Content = reader.LoadTLBSchema<TokenMetadata>();
        OwnerAddress = reader.LoadTLBSchema<MsgAddress>();
    }
    public override void Serialize(ref VmStackWriter writer)
    {
        if (NextItemIndex.HasValue)
            writer.StoreInteger(NextItemIndex.Value);
        else
            writer.StoreStackValue(VmValueTinyInt.MinusOne);

        writer.StoreCell(Content);
        writer.StoreCellSlice(OwnerAddress);
    }
    public static NftCollectionData Deserialize(ref VmStackReader reader) => new(ref reader);
}