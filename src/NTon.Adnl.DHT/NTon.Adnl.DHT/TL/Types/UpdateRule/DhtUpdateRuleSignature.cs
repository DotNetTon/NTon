using NTon.TL;

namespace NTon.Adnl.DHT.TL;

/// <summary>
/// Represents a TL structure that indicates a DHT value can be updated by public key owner.
/// </summary>
[TLSchema("dht.updateRule.signature = dht.UpdateRule")]
public record DhtUpdateRuleSignature : TLSchema<DhtUpdateRuleSignature>, IDhtUpdateRule
{
    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static DhtUpdateRuleSignature Instance { get; } = new();
    public bool CheckValue(ref DhtValue value)
    {
        if (!value.Id.Equals(value.KeyDescription.Id))
            return false;

        if (value.Signature.IsEmpty || value.KeyDescription.Signature.IsEmpty)
            return false;

        return value.VerifySign() && value.KeyDescription.VerifySign();
    }
    public bool UpdateValue(DhtValue existValue, ref DhtValue newValue)
    {
        if (newValue.TTL > existValue.TTL)
            return true;

        if (newValue.TTL < existValue.TTL)
            return false;

        return !newValue.Data.Equals(existValue.Data);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader _) => Instance;
}