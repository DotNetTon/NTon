using System.Text.Json.Serialization;

namespace NTon.Base.TL.Keys;

public interface IPubCipherKey : IPublicKey
{
    [JsonPropertyName("key")]
    Hash Key { get; init; }
    ReadOnlySpan<byte> AsSpan();
}