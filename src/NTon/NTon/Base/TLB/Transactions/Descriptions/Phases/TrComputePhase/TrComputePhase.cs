using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Json;

namespace NTon.Base.TLB.Transactions;

/// <summary>
/// Contains information about compute phase of a transaction execution.
/// <para>
/// In this phase, TVM is executing the contract (see below) and the result of the contract execution is an aggregation of
/// exit_code, actions (serialized list of actions), gas_details, new_storage and some others.
/// </para>
/// </summary>
/// <seealso href="https://docs.ton.org/learn/tvm-instructions/tvm-overview#transactions-and-phases"/>
[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(TrComputePhaseSkipped), "tr_phase_compute_skipped")]
[JsonDerivedType(typeof(TrComputePhaseVm), "tr_phase_compute_vm")]
public abstract record TrComputePhase : TLBSchema, IDeserializableTLBSchema<TrComputePhase>
{
    /// <inheritdoc/>
    internal TrComputePhase() { }

    /// <inheritdoc/>
    internal TrComputePhase(ref CellSlice slice) : base(ref slice) { }
    public static TrComputePhase Deserialize(ref CellSlice slice)
    {
        return slice.LoadBit() switch
        {
            TrComputePhaseSkipped.OpCode => new TrComputePhaseSkipped(ref slice),
            TrComputePhaseVm.OpCode => new TrComputePhaseVm(ref slice)
        };
    }
}