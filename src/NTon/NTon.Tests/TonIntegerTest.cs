using System.Numerics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NTon.Tests;

public abstract class TonIntegerTest<T, TValue>
    where T : TonInteger<TValue>, IParsableTonInteger<T, TValue>
    where TValue : struct, IBinaryInteger<TValue>, IMinMaxValue<TValue>
{
    [Fact]
    public void JsonSerializationString()
    {
        T value = TValue.One;
        string stringValue = $"{{\"value\":\"{value.Value}\"}}";

        AssertJsonDeserialize(stringValue, value);

        Assert.Equal(
            stringValue,
            JsonSerializer.Serialize(new Json { Value = value })
        );
    }

    [Fact]
    public void JsonSerializationNumber()
    {
        T value = TValue.One;
        string intValue = $"{{\"value\":{value.Value}}}";

        AssertJsonDeserialize(intValue, value);
    }

    [Fact]
    public void JsonSerializationNull()
    {
        string nullValue = "{\"value\":null}";

        AssertJsonDeserialize(nullValue, null);
        Assert.Equal(
            nullValue,
            JsonSerializer.Serialize(new Json { Value = null })
        );
    }

    [Fact]
    public void MathOperations()
    {
        T a = TValue.CreateChecked(100);
        T b = TValue.CreateChecked(100);
        T c = TValue.CreateChecked(33);

        Assert.True(a > c);
        Assert.True(a == b);
        Assert.True(a >= b);
        Assert.False(a > b);

        Assert.True(c < a);
        Assert.True(b == a);
        Assert.True(b <= a);
        Assert.False(b < a);

        Assert.Equal(TValue.Zero, Assert.IsType<TValue>(b - b));
        Assert.Equal((b.Value + b.Value), Assert.IsType<TValue>(b + b));
        Assert.Equal(b.Value / c.Value, Assert.IsType<TValue>(b / c));
        Assert.Equal(b.Value * c.Value, Assert.IsType<TValue>(b * c));
        Assert.Equal(b.Value % c.Value, Assert.IsType<TValue>(b % c));
    }
    private static void AssertJsonDeserialize(string json, TValue? value)
    {
        Json obj = JsonSerializer.Deserialize<Json>(json);

        if (value is null)
        {
            Assert.Null(obj.Value);
        }
        else
        {
            Assert.NotNull(obj.Value);
            Assert.Equal(value, obj.Value.Value);
        }
    }
    private readonly struct Json
    {
        [JsonPropertyName("value")]
        public T? Value { get; init; }
    }
}