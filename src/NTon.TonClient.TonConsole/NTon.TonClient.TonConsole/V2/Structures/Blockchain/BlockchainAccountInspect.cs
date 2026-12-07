using System.Text.Json.Serialization;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A blockchain account inspect.
/// </summary>
/// <remarks>Schema name: #/components/schemas/BlockchainAccountInspect</remarks>
public readonly record struct BlockchainAccountInspect
{
    /// <summary>
    /// The <see cref="TLB.Cells.Bag.BoC">BoC</see> with <see cref="Base.TLB.Messages.StateInit.Code"/>.
    /// </summary>
    [BytesJsonConverter<ByteArray>(BytesEncoding.Hex)]
    [JsonPropertyName("code")]
    public ByteArray Code { get; init; }

    [BytesJsonConverter<Hash>(BytesEncoding.Hex)]
    [JsonPropertyName("code_hash")]
    public Hash CodeHash { get; init; }

    [JsonPropertyName("compiler")]
    public CodeCompiler Compiler { get; init; }

    [JsonPropertyName("disassembled_code")]
    public string? DisassembledCode { get; init; }

    [JsonPropertyName("methods")]
    public IReadOnlyList<TonApiMethod> Methods { get; init; }

    [JsonPropertyName("source")]
    public Source? Source { get; init; }
}