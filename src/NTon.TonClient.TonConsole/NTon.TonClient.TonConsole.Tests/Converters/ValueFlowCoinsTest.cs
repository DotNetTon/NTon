using System.Text.Json;
using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.TonClient.TonConsole.V2;

namespace NTon.TonClient.TonConsole.Tests.Converters;

public class ValueFlowCoinsTest
{
    [Fact]
    public void Positive()
    {
        AssertStruct("\"1234567890\"", 1234567890, false);
        AssertStruct(ushort.MaxValue.ToString(), ushort.MaxValue, false);
        AssertStruct(uint.MaxValue.ToString(), uint.MaxValue, false);
        AssertStruct(long.MaxValue.ToString(), long.MaxValue, false);
        AssertStruct(ulong.MaxValue.ToString(), ulong.MaxValue, false);
        AssertStruct(Coins.MaxValue.ToString(), Coins.MaxValue, false);
    }
    [Fact]
    public void Negative()
    {
        AssertStruct("\"-1234567890\"", 1234567890, true);
        AssertStruct($"-{short.MaxValue}", (UInt128)short.MaxValue, true);
        AssertStruct($"-{int.MaxValue}", (UInt128)int.MaxValue, true);
        AssertStruct($"-{long.MaxValue}", (UInt128)long.MaxValue, true);
        AssertStruct($"-{Coins.MaxValue}", Coins.MaxValue, true);
    }
    private static void AssertStruct(string stringValue, UInt128 value, bool isNegative)
    {
        string json = $"{{\"Amount\":{stringValue}}}";
        Struct @struct = JsonSerializer.Deserialize<Struct>(json);
        Assert.Equal(new ValueFlowAmount<Coins>
        {
            IsNegative = isNegative,
            Value = new Coins(value)
        }, @struct.Amount);
    }
    private readonly struct Struct
    {
        [JsonConverter(typeof(ValueFlowCoinsConverter<Coins>))]
        public ValueFlowAmount<Coins> Amount { get; init; }
    }
}