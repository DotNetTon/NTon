using NTon.TL;

namespace NTon.Adnl.DHT.TL;

/// <summary>
/// Provides a TL structure that defines the rule for updating the DHT value.
/// </summary>
public interface IDhtUpdateRule : IDeserializableTLSchema
{
    static bool ITLSchema.IsBoxed => true;
    bool CheckValue(ref DhtValue value);
    bool UpdateValue(DhtValue existValue, ref DhtValue newValue);
    static IDeserializableTLSchema IDeserializableTLSchema.Deserialize(ref TLReader reader)
    {
        uint opCode = reader.ReadUInt32();

        if (opCode == DhtUpdateRuleAnybody.OpCode)
            return DhtUpdateRuleAnybody.Instance;

        if (opCode == DhtUpdateRuleOverlayNodes.OpCode)
            return DhtUpdateRuleOverlayNodes.Instance;

        if (opCode == DhtUpdateRuleSignature.OpCode)
            return DhtUpdateRuleSignature.Instance;

        throw TLSchemaExtensions.OpCodeInvalidException(
            [
                DhtUpdateRuleAnybody.OpCode,
                DhtUpdateRuleOverlayNodes.OpCode,
                DhtUpdateRuleSignature.OpCode
            ],
            opCode,
            ref reader
        );
    }
}