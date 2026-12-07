using System.Text.Json;
using System.Text.Json.Serialization;
using NTon.TonClient.JsonRpc;

namespace NTon.Tests.Json;

public class JsonRpcIdTest
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    [Theory]
    [MemberData(nameof(NullValues))]
    public void NullValue(JsonRpcId id)
    {
        Assert.False(id.HasValue);
        Assert.Null(id.StringValue);
        Assert.Null(id.NumberValue);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(long.MaxValue)]
    [InlineData(long.MinValue)]
    public void IntValue(long value)
    {
        JsonRpcId id = new(value);

        Assert.True(id.HasValue);
        Assert.Null(id.StringValue);
        Assert.NotNull(id.NumberValue);
        Assert.Equal(value, id.NumberValue.Value);
    }

    [Theory]
    [InlineData("1")]
    public void StringValue(string value)
    {
        JsonRpcId id = new(value);

        Assert.True(id.HasValue);
        Assert.NotNull(id.StringValue);
        Assert.Null(id.NumberValue);
        Assert.Equal(value, id.StringValue);
    }

    [Fact]
    public void Equality()
    {
        JsonRpcId nullValue = default;
        JsonRpcId nullValueCopy = default;

        JsonRpcId numberValue1 = new(1);
        JsonRpcId numberValue2 = new(2);
        JsonRpcId numberValue1Copy = new(1);
        JsonRpcId numberValue2Copy = new(2);

        JsonRpcId stringValue1 = new("1");
        JsonRpcId stringValue2 = new("2");
        JsonRpcId stringValue1Copy = new("1");
        JsonRpcId stringValue2Copy = new("2");
        HashSet<JsonRpcId> values = [];

        Assert.Equal(nullValue, nullValueCopy);
        Assert.NotEqual(numberValue1, nullValue);
        Assert.NotEqual(stringValue1, nullValue);
        Assert.True(values.Add(nullValue));
        Assert.False(values.Add(nullValueCopy));

        Assert.Equal(numberValue1, numberValue1Copy);
        Assert.NotEqual(numberValue1, numberValue2);
        Assert.NotEqual(numberValue1, stringValue1);
        Assert.True(values.Add(numberValue1));
        Assert.True(values.Add(numberValue2));
        Assert.False(values.Add(numberValue1Copy));
        Assert.False(values.Add(numberValue2Copy));

        Assert.Equal(stringValue1, stringValue1Copy);
        Assert.NotEqual(stringValue1, stringValue2);
        Assert.NotEqual(stringValue1, numberValue1);
        Assert.True(values.Add(stringValue1));
        Assert.True(values.Add(stringValue2));
        Assert.False(values.Add(stringValue1Copy));
        Assert.False(values.Add(stringValue2Copy));
    }

    [Theory]
    [MemberData(nameof(NullValues))]
    public void JsonSerializeNullValue(JsonRpcId id)
    {
        JsonRpcMessage message = new JsonRpcMessage
        {
            JsonRpc = JsonRpcMessage.Version,
            Id = id
        };

        Assert.Equal("{\"jsonrpc\":\"2.0\"}", JsonSerializer.Serialize(message, SerializerOptions));
    }

    [Fact]
    public void JsonDeserializeNullValue()
    {
        Assert.Equal(
            JsonRpcId.Null,
            JsonSerializer.Deserialize<JsonRpcMessage>("{\"jsonrpc\":\"2.0\"}").Id
        );
        Assert.Equal(
            JsonRpcId.Null,
            JsonSerializer.Deserialize<JsonRpcMessage>("{\"jsonrpc\":\"2.0\",\"id\":null}").Id
        );
    }

    [Theory]
    [InlineData(0)]
    [InlineData(long.MaxValue)]
    [InlineData(long.MinValue)]
    public void JsonIntValue(long value)
    {
        JsonRpcMessage message = new JsonRpcMessage
        {
            JsonRpc = JsonRpcMessage.Version,
            Id = new(value)
        };
        string json = JsonSerializer.Serialize(message, SerializerOptions);

        Assert.Equal($"{{\"jsonrpc\":\"2.0\",\"id\":{value}}}", json);
        Assert.Equal(
            message.Id,
            JsonSerializer.Deserialize<JsonRpcMessage>(json).Id
        );
    }

    [Theory]
    [InlineData("1")]
    [InlineData("abc")]
    [InlineData("1-abc")]
    public void JsonStringValue(string value)
    {
        JsonRpcMessage message = new JsonRpcMessage
        {
            JsonRpc = JsonRpcMessage.Version,
            Id = new(value)
        };
        string json = JsonSerializer.Serialize(message, SerializerOptions);

        Assert.Equal($"{{\"jsonrpc\":\"2.0\",\"id\":\"{value}\"}}", json);
        Assert.Equal(
            message.Id,
            JsonSerializer.Deserialize<JsonRpcMessage>(json).Id
        );
    }

    [Theory]
    [InlineData("1.0")]
    [InlineData("1.234")]
    public void JsonFractionalNumber(string number)
    {
        string json = $"{{\"jsonrpc\":\"2.0\",\"id\":{number}}}";

        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<JsonRpcMessage>(json));
    }
    public static IEnumerable<object?[]> NullValues()
    {
        yield return [default(JsonRpcId)];
        yield return [new JsonRpcId()];
        yield return [JsonRpcId.Null];
    }
}