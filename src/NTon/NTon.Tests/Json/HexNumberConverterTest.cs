using System.Numerics;
using System.Text.Json;
using System.Text.Json.Serialization;
using NTon.Json;
using NTon.Utils;

namespace NTon.Tests.Json;

public class HexNumberConverterTest
{
    [Theory]
    [InlineData(0)]
    [InlineData(int.MaxValue)]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void WithHexPrefix(int value)
    {
        AssertStruct<StructInt, int>($"0x{value.ToHex()}", value);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(int.MaxValue)]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void WithoutHexPrefix(int value)
    {
        AssertStruct<StructInt, int>(value.ToHex(), value);
    }

    [Fact]
    public void NumberOverflow()
    {
        Assert.Throws<OverflowException>(() => AssertStruct<StructInt, int>("FFFFFFFFFF", 0));
    }

    [Fact]
    public void NegativeToUnsigned()
    {
        Assert.Throws<OverflowException>(() => AssertStruct<StructUInt, uint>("-0x1", 0));
    }
    private static void AssertStruct<TStruct, TValue>(string stringValue, TValue value)
        where TStruct : IStruct<TValue>
        where TValue : INumberBase<TValue>
    {
        string json = $"{{\"Value\":\"{stringValue}\"}}";
        TStruct? @struct = JsonSerializer.Deserialize<TStruct>(json);

        Assert.NotNull(@struct);
        Assert.Equal(value, @struct.Value);
    }
    private interface IStruct<T>
        where T : INumberBase<T>
    {
        T Value { get; }
    }
    private readonly struct StructInt : IStruct<int>
    {
        [JsonConverter(typeof(HexNumberJsonConverter<int>))]
        public int Value { get; init; }
    }
    private readonly struct StructUInt : IStruct<uint>
    {
        [JsonConverter(typeof(HexNumberJsonConverter<uint>))]
        public uint Value { get; init; }
    }
}