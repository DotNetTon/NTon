using NTon.Adnl.DHT.TL;
using NTon.TL;

namespace NTon.Adnl.DHT.Tests;

[TLSchema("dht.updateRule.mock = dht.UpdateRule")]
public record DhtUpdateRuleMock : TLSchema<DhtUpdateRuleMock>, IDeserializableTLSchema, IDhtUpdateRule
{
    public bool OnCheckValue { get; set; }
    public bool OnUpdateValue { get; set; }
    public int CheckValueCounter => Interlocked.Exchange(ref _checkValueCounter, 0);
    public int UpdateValueCounter => Interlocked.Exchange(ref _updateValueCounter, 0);

    private int _checkValueCounter;
    private int _updateValueCounter;
    public static DhtUpdateRuleMock Instance { get; } = new();
    public bool CheckValue(ref DhtValue value)
    {
        _checkValueCounter++;

        return OnCheckValue;
    }
    public bool UpdateValue(DhtValue existValue, ref DhtValue newValue)
    {
        _updateValueCounter++;

        return OnUpdateValue;
    }
    public void VerifyNoOtherCalls()
    {
        Assert.Equal(0, CheckValueCounter);
        Assert.Equal(0, UpdateValueCounter);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader _) => Instance;
}