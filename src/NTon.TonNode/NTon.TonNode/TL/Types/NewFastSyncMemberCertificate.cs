using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Adnl.Overlay.TL;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.newFastSyncMemberCertificate " +
    "adnl_id:int256 " +
    "certificate:overlay.MemberCertificate " +
    "= tonNode.NewFastSyncMemberCertificate"
)]
public record NewFastSyncMemberCertificate : TLSchema<NewFastSyncMemberCertificate>, IDeserializableTLSchema
{
    [JsonPropertyName("adnl_id")]
    public Hash AdnlId { get; init; } = Hash.Zero;

    [JsonPropertyName("certificate")]
    public required IMemberCertificate Certificate { get; init; }

    /// <inheritdoc/>
    public NewFastSyncMemberCertificate() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public NewFastSyncMemberCertificate(ref TLReader reader)
    {
        AdnlId = new(ref reader);
        Certificate = reader.ReadSchema<IMemberCertificate>();
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + AdnlId.GetPayloadSize(false) + Certificate.GetPayloadSize(true);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(AdnlId, false);
        writer.WriteSchema(Certificate, true);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader)
        => new NewFastSyncMemberCertificate(ref reader);
}