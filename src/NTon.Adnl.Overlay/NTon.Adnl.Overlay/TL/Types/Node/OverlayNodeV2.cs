using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TL.Keys;
using NTon.Crypto.Ed25519;
using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

[TLSchema("overlay.nodeV2 " +
    "id:PublicKey " +
    "overlay:int256 " +
    "flags:int " +
    "version:int " +
    "signature:bytes " +
    "certificate:overlay.MemberCertificate " +
    "= overlay.NodeV2"
)]
public record OverlayNodeV2 : TLSchema<OverlayNodeV2>, IDeserializableTLSchema, IOverlayNode
{
    [JsonPropertyName("id")]
    public required IPublicKey Id { get; init; }

    [JsonPropertyName("overlay")]
    public Hash Overlay { get; init; } = Hash.Zero;

    [JsonPropertyName("flags")]
    public int Flags { get; init; }

    [JsonPropertyName("version")]
    public int Version { get; init; }

    [JsonPropertyName("signature")]
    public Ed25519Signature Signature { get => _signature; init => _signature = value; }

    [JsonPropertyName("certificate")]
    public required IMemberCertificate Certificate { get; init; }

    private Ed25519Signature _signature = Ed25519Signature.Empty;

    /// <inheritdoc/>
    public OverlayNodeV2() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public OverlayNodeV2(OverlayNodeV1 overlayNodeV1, int flags, IMemberCertificate certificate)
    {
        Id = overlayNodeV1.Id;
        Overlay = overlayNodeV1.Overlay;
        Flags = flags;
        Version = overlayNodeV1.Version;
        Certificate = certificate;
    }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public OverlayNodeV2(ref TLReader reader)
    {
        Id = reader.ReadSchema<IPublicKey>();
        Overlay = new(ref reader);
        Flags = reader.ReadInt32();
        Version = reader.ReadInt32();
        Signature = new(ref reader);
        Certificate = reader.ReadSchema<IMemberCertificate>();
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            Id.GetPayloadSize(true) +
            Overlay.GetPayloadSize(false) +
            Signature.GetPayloadSize(false) +
            Certificate.GetPayloadSize(true) +
            8;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, true);
        writer.WriteSchema(Overlay, false);
        writer.Write(Flags);
        writer.Write(Version);
        writer.WriteSchema(Signature, false);
        writer.WriteSchema(Certificate, true);
    }
    public void Sign(Ed25519KeyPair keyPair)
    {
        Span<byte> buffer = stackalloc byte[NodeToSignEx.PayloadSize];
        TLWriter writer = new(buffer);

        NodeToSignEx.Serialize(this, ref writer);
        _signature = keyPair.Sign(buffer);
    }
    public bool VerifySign()
    {
        if (Id is not PubED25519 pubEd25519)
        {
            throw new Ed25519Exception(
                $"The property '{nameof(Id)}' of a schema '{GetType().Name}' has type {Id.GetType().Name}. " +
                $"Should be assigned by '{nameof(IPubCipherKey)}'."
            );
        }

        Span<byte> buffer = stackalloc byte[NodeToSignEx.PayloadSize];
        TLWriter writer = new(buffer);

        NodeToSignEx.Serialize(this, ref writer);

        return Ed25519KeyPair.VerifySign(pubEd25519.PublicPoint, buffer, Signature);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new OverlayNodeV2(ref reader);
}