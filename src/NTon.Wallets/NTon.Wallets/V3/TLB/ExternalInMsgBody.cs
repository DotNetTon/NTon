using System.Diagnostics.CodeAnalysis;
using NTon.Crypto.Ed25519;
using NTon.TLB;

namespace NTon.Wallets.V3.TLB;

public record ExternalInMsgBody : TLBSchema, IDeserializableTLBSchema<ExternalInMsgBody>
{
    public Ed25519Signature Signature { get; protected set; } = Ed25519Signature.Empty;
    public required SimpleTransfer Data { get; init; }

    /// <inheritdoc/>
    public ExternalInMsgBody() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public ExternalInMsgBody(ref CellSlice slice) : base(ref slice)
    {
        Signature = new(ref slice);
        Data = slice.Load<SimpleTransfer>();
    }
    public override int GetPayloadSize() => Ed25519Signature.BitsSize + Data.GetPayloadSize();
    public ExternalInMsgBody Sign(Ed25519KeyPair keys)
    {
        Signature = keys.Sign(Data.GetHash().AsSpan());

        return this;
    }
    public bool Verify(ReadOnlySpan<byte> publicKey) => Signature.Verify(Data.GetHash().AsSpan(), publicKey);
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreSchema(Signature);
        builder.StoreSchema(Data);
    }
    public static ExternalInMsgBody Deserialize(ref CellSlice slice) => new(ref slice);
}