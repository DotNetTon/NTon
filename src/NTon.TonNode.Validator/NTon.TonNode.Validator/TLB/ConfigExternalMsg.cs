using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB;
using NTon.Crypto.Ed25519;
using NTon.TLB;

namespace NTon.TonNode.Validator.TLB;

public record ConfigExternalMsg : TLBSchema
{
    public Ed25519Signature Signature { get; init; } = Ed25519Signature.Empty;
    public required ITLBSchema Data { get; init; }

    /// <inheritdoc/>
    public ConfigExternalMsg() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public ConfigExternalMsg(ref CellSlice slice) : base(ref slice)
    {
        Signature = new(ref slice);
        Data = slice.Load<Any>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreSchema(Signature);
        builder.StoreSchema(Data);
    }
}