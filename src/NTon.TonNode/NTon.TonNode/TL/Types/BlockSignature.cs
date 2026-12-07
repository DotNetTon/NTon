using System.Text.Json.Serialization;
using NTon.Adnl.TL;
using NTon.Base.TLB.Crypto;
using NTon.Crypto.Ed25519;
using NTon.TL;

namespace NTon.TonNode.TL;

/// <summary>
/// Represents a cryptographic signature TL schema containing the signer's identity and his signature.
/// </summary>
[TLSchema("tonNode.blockSignature who:int256 signature:bytes = tonNode.BlockSignature")]
public record BlockSignature : TLSchema<BlockSignature>, IDeserializableTLSchema, ICryptoSignaturePair
{
    /// <summary>
    /// The <see cref="IdShort">short ID</see> of a validator.
    /// </summary>
    [JsonPropertyName("who")]
    public Hash Who { get; init; } = Hash.Zero;

    /// <summary>
    /// The signature of a validator.
    /// </summary>
    [JsonPropertyName("signature")]
    public Ed25519Signature Signature { get; init; } = Ed25519Signature.Empty;
    Hash ICryptoSignaturePair.NodeIdShort => Who;

    /// <inheritdoc/>
    public BlockSignature() { }

    /// <inheritdoc/>
    public BlockSignature(ref TLReader reader)
    {
        Who = new(ref reader);
        Signature = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Who.GetPayloadSize(false) + Signature.GetPayloadSize(false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Who, false);
        writer.WriteSchema(Signature, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new BlockSignature(ref reader);
}