using System.Text.Json.Serialization;

namespace NTon.Base.TL.Keys;

public interface IPkCipherKey : IPrivateKey
{
    [JsonPropertyName("key")]
    Hash Key { get; init; }
    ReadOnlySpan<byte> AsSpan();
}