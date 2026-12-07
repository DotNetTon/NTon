using System.Diagnostics.CodeAnalysis;
using NTon.Crypto.Ed25519;
using NTon.TLB;

namespace NTon.Wallets.V5.TLB;

[TLBSchema(0x7369676E, "external_signed#7369676e signed:SignedRequest = ExternalMsgBody")]
public record ExternalMsgSigned : OpCodeTLBSchema<ExternalMsgSigned>, IDeserializableTLBSchema<ExternalMsgSigned>
{
    public required SignedRequest<ExternalMsgSigned> Request { get; init; }
    public Ed25519Signature Signature { get; protected set; } = Ed25519Signature.Empty;

    /// <inheritdoc/>
    public ExternalMsgSigned() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public ExternalMsgSigned(ref CellSlice slice)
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
    public ExternalMsgSigned Sign(Ed25519KeyPair keyPair)
    {
        Signature = keyPair.Sign(Request.GetHash().AsSpan());

        return this;
    }
    public bool Verify(ReadOnlySpan<byte> publicKey) => Signature.Verify(publicKey, Request.GetHash().AsSpan());
    public static ExternalMsgSigned Deserialize(ref CellSlice slice) => new(ref slice);
}