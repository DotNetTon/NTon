using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Json;

namespace NTon.Base.TLB.MessageQueue;

[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(MsgEnvelopeV1), "msg_envelope")]
[JsonDerivedType(typeof(MsgEnvelopeV2), "msg_envelope_v2")]
public abstract record MsgEnvelope : TLBSchema, IDeserializableTLBSchema<MsgEnvelope>
{
    /// <inheritdoc/>
    internal MsgEnvelope() { }

    /// <inheritdoc/>
    internal MsgEnvelope(ref CellSlice slice) : base(ref slice) { }
    public static MsgEnvelope Deserialize(ref CellSlice slice)
    {
        byte opCode = slice.LoadUInt8(4);

        return opCode switch
        {
            MsgEnvelopeV1.OpCode => new MsgEnvelopeV1(ref slice),
            MsgEnvelopeV2.OpCode => new MsgEnvelopeV2(ref slice),
            _ => throw OpCodeTLBSchemaExtensions.OpCodeInvalidException(
                [
                    MsgEnvelopeV1.OpCode,
                    MsgEnvelopeV2.OpCode
                ],
                opCode,
                ref slice
            )
        };
    }
}