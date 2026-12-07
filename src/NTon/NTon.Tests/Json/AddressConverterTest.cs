using System.Text.Json;
using System.Text.Json.Serialization;

namespace NTon.Tests.Json;

public class AddressConverterTest
{
    private const string StringHash = "4BDBFDE5322CB2C14D7B83EA2BF0DEEFF610E63C2A6DB7304F1368AC176193CE";
    private static readonly Memory<byte> Hash = Convert.FromHexString(StringHash);

    [Fact]
    public void Raw()
    {
        RawAddress rawAddress = new() { Address = Address.FromString($"-1:{StringHash}") };
        string json = JsonSerializer.Serialize(rawAddress);
        Assert.Equal($"{{\"address\":\"-1:{StringHash}\"}}", json);
        Assert.Equal(JsonSerializer.Deserialize<RawAddress>(json), rawAddress);
    }

    [Fact]
    public void Base64()
    {
        FriendlyAddress friendlyAddress = new() { Address = Address.FromString($"-1:{StringHash}") };
        string json = JsonSerializer.Serialize(friendlyAddress);
        Assert.Equal($"{{\"address\":\"Ef9L2_3lMiyywU17g-or8N7v9hDmPCpttzBPE2isF2GTzm3w\"}}", json);
        Assert.Equal(JsonSerializer.Deserialize<FriendlyAddress>(json), friendlyAddress);
    }

    [Fact]
    public void Null()
    {
        RawAddress rawAddress = new();
        string json = JsonSerializer.Serialize(rawAddress);
        Assert.Equal("{\"address\":null}", json);
        Assert.Equal(JsonSerializer.Deserialize<RawAddress>(json), rawAddress);
    }

    [Fact]
    public void EmptyString()
    {
        string json = "{\"address\":\"\"}";
        Assert.Null(JsonSerializer.Deserialize<RawAddress>(json).Address);
    }
    private readonly struct RawAddress
    {
        [JsonPropertyName("address")]
        public Address? Address { get; init; }
    }
    private readonly struct FriendlyAddress
    {
        [AddressJsonConverter<Address>(AddressFormat.Friendly)]
        [JsonPropertyName("address")]
        public Address? Address { get; init; }
    }
}