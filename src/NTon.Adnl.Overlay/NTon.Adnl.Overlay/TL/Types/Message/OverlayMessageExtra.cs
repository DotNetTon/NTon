using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

[TLSchema("overlay.messageExtra flags:# certificate:flags.0?overlay.MemberCertificate = overlay.MessageExtra")]
public record OverlayMessageExtra : TLSchema<OverlayMessageExtra>, IDeserializableTLSchema
{
    [JsonPropertyName("flags")]
    public OverlayMessageExtraFlags Flags { get; init; }

    [JsonPropertyName("certificate")]
    public IMemberCertificate? Certificate { get; init; }

    /// <inheritdoc/>
    public OverlayMessageExtra() { }

    /// <inheritdoc/>
    public OverlayMessageExtra(ref TLReader reader)
    {
        Flags = (OverlayMessageExtraFlags)reader.ReadUInt32();

        if ((Flags & OverlayMessageExtraFlags.WithCertificate) != 0)
            Certificate = reader.ReadSchema<IMemberCertificate>();
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            ((Flags & OverlayMessageExtraFlags.WithCertificate) != 0 ? ITLSchema.GetPayloadSize(Certificate, true) : 0) +
            4;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write((uint)Flags);

        if ((Flags & OverlayMessageExtraFlags.WithCertificate) != 0)
        {
            if (Certificate == null)
                throw new ArgumentException($"Need to pass the parament {nameof(Certificate)}.");

            Certificate.Serialize(ref writer, true);
        }
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new OverlayMessageExtra(ref reader);
}