using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

/// <summary>
/// Exposes an overlay certificate for shard nodes that grants (by validator)
/// permissions to create and send overlay broadcasts.
/// </summary>
public interface IOverlayCertificate : IDeserializableTLSchema
{
    static bool ITLSchema.IsBoxed => true;
    static IDeserializableTLSchema IDeserializableTLSchema.Deserialize(ref TLReader reader)
    {
        uint opCode = reader.ReadUInt32();

        if (opCode == OverlayEmptyCertificate.OpCode)
            return OverlayEmptyCertificate.Instance;

        if (opCode == OverlayCertificateV1.OpCode)
            return new OverlayCertificateV1(ref reader);

        if (opCode == OverlayCertificateV2.OpCode)
            return new OverlayCertificateV2(ref reader);

        throw TLSchemaExtensions.OpCodeInvalidException(
            [
                OverlayEmptyCertificate.OpCode,
                OverlayCertificateV1.OpCode,
                OverlayCertificateV2.OpCode
            ],
            opCode,
            ref reader
        );
    }
}