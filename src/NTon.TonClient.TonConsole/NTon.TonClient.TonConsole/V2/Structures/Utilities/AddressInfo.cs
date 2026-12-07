using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// The all forms and info of an address.
/// </summary>
public readonly record struct AddressInfo
{
    [JsonPropertyName("raw_form")]
    public string RawForm { get; init; }

    [JsonPropertyName("bounceable")]
    public Base64Form Bounceable { get; init; }

    [JsonPropertyName("non_bounceable")]
    public Base64Form NonBounceable { get; init; }

    [JsonPropertyName("given_type")]
    public string GivenType { get; init; }

    [JsonPropertyName("test_only")]
    public bool TestOnly { get; init; }
    public readonly record struct Base64Form
    {
        [JsonPropertyName("b64")]
        public string Base64 { get; init; }

        [JsonPropertyName("b64url")]
        public string Base64Url { get; init; }
    }
}