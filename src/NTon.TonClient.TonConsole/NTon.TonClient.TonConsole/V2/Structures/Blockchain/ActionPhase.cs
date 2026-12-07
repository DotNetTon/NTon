using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Transactions;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/ActionPhase</remarks>
public readonly record struct ActionPhase
{
    /// <inheritdoc cref="TrActionPhase.TotalFwdFees"/>
    [JsonPropertyName("fwd_fees")]
    public Grams FwdFees { get; init; }

    /// <inheritdoc cref="TrActionPhase.ResultCode"/>
    [JsonPropertyName("result_code")]
    public int ResultCode { get; init; }

    [JsonPropertyName("result_code_description")]
    public string? ResultCodeDescription { get; init; }

    /// <inheritdoc cref="TrActionPhase.SkippedActions"/>
    [JsonPropertyName("skipped_actions")]
    public int SkippedActions { get; init; }

    /// <inheritdoc cref="TrActionPhase.Success"/>
    [JsonPropertyName("success")]
    public bool Success { get; init; }

    /// <inheritdoc cref="TrActionPhase.TotalActions"/>
    [JsonPropertyName("total_actions")]
    public int TotalActions { get; init; }

    /// <inheritdoc cref="TrActionPhase.TotalActionFees"/>
    [JsonPropertyName("total_fees")]
    public Grams TotalFees { get; init; }
}