using System.Text.Json;
using System.Text.Json.Serialization;
using NTon.TLB.Cells;
using NTon.TLB.Cells.Bag;
using NTon.Utils;

namespace NTon.Tests.Json;

public class BytesConverterTest
{
    private const string HexBoC = "B5EE9C72010101010002000000";
    private const string Base64BoC = "te6ccgEBAQEAAgAAAA==";

    [Fact]
    public void Hex()
    {
        BoCHex hexBoc = new() { BoC = Cell.Empty.ToBoC() };
        string json = JsonSerializer.Serialize(hexBoc);
        Assert.Equal($"{{\"boc\":\"{HexBoC}\"}}", json);
        Assert.Equal(JsonSerializer.Deserialize<BoCHex>(json), hexBoc);
    }

    [Fact]
    public void Base64()
    {
        BoCBase64 base64BoC = new() { BoC = Cell.Empty.ToBoC() };
        string json = JsonSerializer.Serialize(base64BoC);
        Assert.Equal($"{{\"boc\":\"{Base64BoC}\"}}", json);
        Assert.Equal(JsonSerializer.Deserialize<BoCBase64>(json), base64BoC);
    }

    [Fact]
    public void Null()
    {
        BoCHex hexBoc = new();
        string json = JsonSerializer.Serialize(hexBoc);
        Assert.Equal("{\"boc\":null}", json);
        Assert.Equal(JsonSerializer.Deserialize<BoCHex>(json), hexBoc);
    }

    [Fact]
    public void EmptyString()
    {
        string json = "{\"boc\":\"\"}";
        Assert.Null(JsonSerializer.Deserialize<BoCHex>(json).BoC);
    }
    private readonly struct BoCHex
    {
        [BytesJsonConverter<BoC>(BytesEncoding.Hex)]
        [JsonPropertyName("boc")]
        public BoC? BoC { get; init; }
    }
    private readonly struct BoCBase64
    {
        [JsonPropertyName("boc")]
        public BoC? BoC { get; init; }
    }
}