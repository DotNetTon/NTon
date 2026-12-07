using NTon.Base.TLB.Messages;
using NTon.TLB;

namespace NTon.NFT.TLB;

/// <summary>
/// Exposes a NFT royalty params.
/// </summary>
/// <seealso href="https://github.com/ton-blockchain/TEPs/blob/master/text/0066-nft-royalty-standard.md"/>
public interface INftRoyaltyParams : ITLBSchema
{
    ushort Numerator { get; }
    ushort Denominator { get; }

    /// <summary>
    /// The address to send royalty.
    /// </summary>
    MsgAddress Destination { get; }
}