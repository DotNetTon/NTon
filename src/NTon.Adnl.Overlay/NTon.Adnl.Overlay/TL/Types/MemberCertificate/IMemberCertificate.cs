using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

public interface IMemberCertificate : IDeserializableTLSchema
{
    static bool ITLSchema.IsBoxed => true;
    static IDeserializableTLSchema IDeserializableTLSchema.Deserialize(ref TLReader reader)
    {
        uint opCode = reader.ReadUInt32();

        if (opCode == EmptyMemberCertificate.OpCode)
            return EmptyMemberCertificate.Instance;

        if (opCode == MemberCertificate.OpCode)
            return new MemberCertificate(ref reader);

        throw TLSchemaExtensions.OpCodeInvalidException(
            [
                EmptyMemberCertificate.OpCode,
                MemberCertificate.OpCode
            ],
            opCode,
            ref reader
        );
    }
}