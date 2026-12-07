using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// An account seqno.
/// </summary>
/// <remarks>Schema name: #/components/schemas/Seqno</remarks>
internal readonly struct AccountSeqno
{
    [JsonPropertyName("seqno")]
    public uint SeqNo { get; init; }
}