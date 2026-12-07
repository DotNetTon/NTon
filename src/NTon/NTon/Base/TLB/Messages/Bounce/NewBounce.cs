using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Base.TLB.Messages;

[TLBSchema(0xFFFFFFFE, "new_bounce_body#fffffffe " +
    "original_body:^Cell " +
    "original_info:^NewBounceOriginalInfo " +
    "bounced_by_phase:uint8 " +
    "exit_code:int32 " +
    "compute_phase:(Maybe NewBounceComputePhaseInfo) " +
    "= NewBounceBody"
)]
public record NewBounce : OpCodeTLBSchema<NewBounce>, IDeserializableTLBSchema<NewBounce>
{
    [JsonPropertyName("original_body")]
    public Cell OriginalBody { get; init; } = Cell.Empty;

    [JsonPropertyName("original_info")]
    public required NewBounceOriginalInfo OriginalInfo { get; init; }

    [JsonPropertyName("bounced_by_phase")]
    public byte BouncedByPhase { get; init; }

    [JsonPropertyName("exit_code")]
    public int ExitCode { get; init; }

    [JsonPropertyName("compute_phase")]
    public NewBounceComputePhaseInfo? ComputePhase { get; init; }

    /// <inheritdoc/>
    public NewBounce() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public NewBounce(ref CellSlice slice) : base(ref slice)
    {
        OriginalBody = slice.LoadRef();
        OriginalInfo = slice.LoadRef<NewBounceOriginalInfo>();
        BouncedByPhase = slice.LoadUInt8();
        ExitCode = slice.LoadInt32();
        ComputePhase = slice.LoadMaybe<NewBounceComputePhaseInfo>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreRef(OriginalBody);
        builder.StoreRefSchema(OriginalInfo);
        builder.StoreUInt8(BouncedByPhase);
        builder.StoreInt32(ExitCode);
        builder.StoreMaybe(ComputePhase);
    }
    public static NewBounce Deserialize(ref CellSlice slice) => new(ref slice);
}