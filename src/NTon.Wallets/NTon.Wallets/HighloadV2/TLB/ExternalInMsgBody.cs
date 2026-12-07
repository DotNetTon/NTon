using System.Diagnostics.CodeAnalysis;
using NTon.Crypto.Ed25519;
using NTon.TLB;

namespace NTon.Wallets.HighloadV2.TLB;

[TLBSchema("msg_body$_ {n:#} signature:bits512 ^(MsgInner) = ExternalInMsgBody")]
public record ExternalInMsgBody : TLBSchema, IDeserializableTLBSchema<ExternalInMsgBody>
{
    public Ed25519Signature Signature { get; protected set; } = Ed25519Signature.Empty;
    public required MsgInner MsgInner { get; init; }

    /// <inheritdoc/>
    public ExternalInMsgBody() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public ExternalInMsgBody(ref CellSlice slice) : base(ref slice)
    {
        Signature = new(ref slice);
        MsgInner = new(ref slice);
    }
    public override int GetPayloadSize() => Ed25519Signature.BitsSize + MsgInner.GetPayloadSize();
    public ExternalInMsgBody Sign(Ed25519KeyPair keys)
    {
        Signature = keys.Sign(MsgInner.GetHash().AsSpan());

        return this;
    }
    public bool Verify(ReadOnlySpan<byte> publicKey) => Signature.Verify(MsgInner.GetHash().AsSpan(), publicKey);
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreSchema(Signature);
        builder.StoreSchema(MsgInner);
    }
    public static ExternalInMsgBody Deserialize(ref CellSlice slice) => new(ref slice);
}