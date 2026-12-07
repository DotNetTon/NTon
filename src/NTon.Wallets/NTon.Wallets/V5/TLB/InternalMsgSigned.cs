using System.Diagnostics.CodeAnalysis;
using NTon.Crypto.Ed25519;
using NTon.TLB;

namespace NTon.Wallets.V5.TLB;

[TLBSchema(0x73696E74, "internal_signed#73696e74 signed:SignedRequest = InternalMsgBody")]
public record InternalMsgSigned : OpCodeTLBSchema<InternalMsgSigned>, IDeserializableTLBSchema<InternalMsgSigned>
{
    public required SignedRequest<InternalMsgSigned> Request { get; init; }
    public Ed25519Signature Signature { get; protected set; } = Ed25519Signature.Empty;

    /// <inheritdoc/>
    public InternalMsgSigned() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public InternalMsgSigned(ref CellSlice slice)
    {
        Request = new(ref slice);
        Signature = new(ref slice);
    }
    public override int GetPayloadSize() => base.GetPayloadSize() + Request.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreSchema(Request);
        builder.StoreSchema(Signature);
    }
    public InternalMsgSigned Sign(Ed25519KeyPair keys)
    {
        Signature = keys.Sign(Request.GetHash().AsSpan());

        return this;
    }
    public bool Verify(ReadOnlySpan<byte> publicKey) => Signature.Verify(Request.GetHash().AsSpan(), publicKey);
    public static InternalMsgSigned Deserialize(ref CellSlice slice) => new(ref slice);
}