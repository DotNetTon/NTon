using NTon.TL;

namespace NTon.Adnl.DHT.TL;

/// <summary>
/// Represents a TL structure that indicates a DHT value can be updated by anybody.
/// </summary>
[TLSchema("dht.updateRule.anybody = dht.UpdateRule")]
public record DhtUpdateRuleAnybody : TLSchema<DhtUpdateRuleAnybody>, IDhtUpdateRule
{
    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static DhtUpdateRuleAnybody Instance { get; } = new();
    public bool CheckValue(ref DhtValue value) => value.Signature.IsEmpty;
    public bool UpdateValue(DhtValue existValue, ref DhtValue newValue) => true;
    public static IDeserializableTLSchema Deserialize(ref TLReader _) => Instance;
}