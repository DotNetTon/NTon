using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TL.Keys;
using NTon.Crypto.Ed25519;

namespace NTon.Adnl.Overlay.TL;

[TLSchema("overlay.node id:PublicKey overlay:int256 version:int signature:bytes = overlay.Node")]
public record OverlayNodeV1 : TLSchema<OverlayNodeV1>, IDeserializableTLSchema, IOverlayNode
{
    [JsonPropertyName("id")]
    public required IPublicKey Id { get; init; }

    [JsonPropertyName("overlay")]
    public Hash Overlay { get; init; } = Hash.Zero;

    [JsonPropertyName("version")]
    public int Version { get; init; }

    [JsonPropertyName("signature")]
    public Ed25519Signature Signature { get => _signature; init => _signature = value; }

    private Ed25519Signature _signature = Ed25519Signature.Empty;

    /// <inheritdoc/>
    public OverlayNodeV1() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public OverlayNodeV1(IPublicKey publicKey, PubOverlay overlayId, int version)
    {
        Id = publicKey;
        Overlay = overlayId.GetHash();
        Version = version;
    }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public OverlayNodeV1(ref TLReader reader)
    {
        Id = reader.ReadSchema<IPublicKey>();
        Overlay = new(ref reader);
        Version = reader.ReadInt32();
        Signature = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return base.GetPayloadSize(withOpCode) +
               Id.GetPayloadSize(true) +
               Overlay.GetPayloadSize(false) +
               Signature.GetPayloadSize(false) +
               4;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, true);
        writer.WriteSchema(Overlay, false);
        writer.Write(Version);
        writer.WriteSchema(Signature, false);
    }
    public void Sign(Ed25519KeyPair keyPair)
    {
        Span<byte> buffer = stackalloc byte[NodeToSign.PayloadSize];
        TLWriter writer = new(buffer);

        NodeToSign.Serialize(this, ref writer);
        _signature = keyPair.Sign(buffer);
    }
    public bool VerifySign()
    {
        if (Id is not PubED25519 pubEd25519)
        {
            throw new Ed25519Exception(
                $"The property '{nameof(Id)}' of a schema '{GetType().Name}' has type {Id.GetType().Name}. " +
                $"Should be assigned by '{nameof(PubED25519)}'."
            );
        }

        Span<byte> buffer = stackalloc byte[NodeToSign.PayloadSize];
        TLWriter writer = new(buffer);

        NodeToSign.Serialize(this, ref writer);

        return Ed25519KeyPair.VerifySign(pubEd25519.PublicPoint, buffer, Signature);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new OverlayNodeV1(ref reader);
}