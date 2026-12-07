using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Transactions;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/ComputePhase</remarks>
public readonly record struct ComputePhase
{
    /// <inheritdoc cref="TWM.ExitCode"/>
    [JsonPropertyName("exit_code")]
    public int? ExitCode { get; init; }

    [JsonPropertyName("exit_code_description")]
    public string? ExitCodeDescription { get; init; }

    /// <inheritdoc cref="TrComputePhaseVm.GasFees"/>
    [JsonPropertyName("gas_fees")]
    public Grams? GasFees { get; init; }

    /// <inheritdoc cref="TrComputePhaseVm.GasUsed"/>
    [JsonPropertyName("gas_used")]
    public Grams? GasUsed { get; init; }

    /// <inheritdoc cref="TonApiComputeSkipReason"/>
    [JsonPropertyName("skip_reason")]
    public TonApiComputeSkipReason? SkipReason { get; init; }

    /// <inheritdoc cref="TrComputePhaseSkipped"/>
    [JsonPropertyName("skipped")]
    public bool Skipped { get; init; }

    /// <inheritdoc cref="TrComputePhaseVm.Success"/>
    [JsonPropertyName("success")]
    public bool? Success { get; init; }

    /// <inheritdoc cref="TrComputePhaseVm.VmSteps"/>
    [JsonPropertyName("vm_steps")]
    public uint? VmSteps { get; init; }
}