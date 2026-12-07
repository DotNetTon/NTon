using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.VarInteger;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Base.TLB.Transactions;

/// <summary>
/// If there is no reason to skip the computing phase, TVM is invoked and the results of the computation are logged.
/// </summary>
[TLBSchema("tr_phase_compute_vm$1 " +
    "success:Bool " +
    "msg_state_used:Bool " +
    "account_activated:Bool " +
    "gas_fees:Grams " +
    "^[ " +
    "gas_used:(VarUInteger 7) " +
    "gas_limit:(VarUInteger 7) " +
    "gas_credit:(Maybe (VarUInteger 3)) " +
    "mode:int8 " +
    "exit_code:int32 " +
    "exit_arg:(Maybe int32) " +
    "vm_steps:uint32 " +
    "vm_init_state_hash:bits256 " +
    "vm_final_state_hash:bits256 " +
    "] " +
    " = TrComputePhase"
)]
public record TrComputePhaseVm : TrComputePhase
{
    internal const bool OpCode = true;

    /// <summary>
    /// The flag is set if and only if <see cref="ExitCode"/> is either
    /// <see cref="TWM.ExitCode.StandardSuccessful"/> or <see cref="TWM.ExitCode.AlternativeSuccessful"/>.
    /// </summary>
    [JsonPropertyName("success")]
    public bool Success { get; init; }

    /// <summary>
    /// Reflects whether the <see cref="StateInit"/> passed in the message has been used.
    /// </summary>
    [JsonPropertyName("msg_state_used")]
    public bool MsgStateUsed { get; init; }

    /// <summary>
    /// Reflects whether this has resulted in the activation of a previously frozen, uninitialized or non-existent account.
    /// </summary>
    [JsonPropertyName("account_activated")]
    public bool AccountActivated { get; init; }

    /// <summary>
    /// Reflects the total gas fees collected by the validators for executing this transaction.
    /// It must be equal to the product of gas_used and gas_price from the current block header.
    /// </summary>
    [JsonPropertyName("gas_fees")]
    public Grams GasFees { get; init; } = Grams.Zero;

    [JsonPropertyName("gas_used")]
    public VarUInt7 GasUsed { get; init; } = VarUInt7.Zero;

    /// <summary>
    /// Reflects the gas limit for this instance of TVM.
    /// It equals the lesser of either the Grams credited in the credit phase from the value of the inbound message
    /// divided by the current gas price, or the global per-transaction gas limit.
    /// </summary>
    [JsonPropertyName("gas_limit")]
    public VarUInt7 GasLimit { get; init; } = VarUInt7.Zero;

    /// <summary>
    /// The parameter may be non-zero only for external inbound messages.
    /// It is the lesser of either the amount of gas that can be paid from the account balance or the maximum gas credit.
    /// </summary>
    [JsonPropertyName("gas_credit")]
    public VarUInt3? GasCredit { get; init; }

    [JsonPropertyName("mode")]
    public sbyte Mode { get; init; }

    /// <summary>
    /// Represents the status value returned by TVM.
    /// </summary>
    [JsonPropertyName("exit_code")]
    public TWM.ExitCode ExitCode { get; init; }

    /// <summary>
    /// Represents the status value returned by TVM.
    /// </summary>
    [JsonPropertyName("exit_arg")]
    public int? ExitArg { get; init; }

    /// <summary>
    /// The total number of steps performed by TVM (usually equal to two plus the number of instructions executed, including implicit RETs).
    /// <para>
    /// Notice that this record does not represent a change in the state of the account,
    /// because the transaction may still be aborted during the action phase.
    /// In that case, the new persistent data indirectly referenced by <see cref="VmFinalStateHash"/> will be discarded.
    /// </para>
    /// </summary>
    [JsonPropertyName("vm_steps")]
    public uint VmSteps { get; init; }

    /// <summary>
    /// Represents the hash of the original state of TVM.
    /// </summary>
    [JsonPropertyName("vm_init_state_hash")]
    public Hash VmInitStateHash { get; init; } = Hash.Zero;

    /// <summary>
    /// Represents the hash of the resulting state of TVM.
    /// </summary>
    [JsonPropertyName("vm_final_state_hash")]
    public Hash VmFinalStateHash { get; init; } = Hash.Zero;

    private static readonly TLBDeserializer<int> LoadDelegate = (ref x) => x.LoadInt32();
    private static readonly TLBSerializer<int> StoreDelegate = (ref x, value) => x.StoreInt32(value);

    /// <inheritdoc/>
    public TrComputePhaseVm() { }

    /// <inheritdoc/>
    internal TrComputePhaseVm(ref CellSlice slice) : base(ref slice)
    {
        Success = slice.LoadBit();
        MsgStateUsed = slice.LoadBit();
        AccountActivated = slice.LoadBit();
        GasFees = new(ref slice);

        CellSlice innerSlice = slice.LoadRef().BeginParse();

        GasUsed = new(ref innerSlice);
        GasLimit = new(ref innerSlice);
        GasCredit = innerSlice.LoadMaybe<VarUInt3>();
        Mode = innerSlice.LoadInt8();
        ExitCode = (TWM.ExitCode)innerSlice.LoadInt32();
        ExitArg = innerSlice.LoadMaybeValue(LoadDelegate);
        VmSteps = innerSlice.LoadUInt32();
        VmInitStateHash = new(ref innerSlice);
        VmFinalStateHash = new(ref innerSlice);

        innerSlice.EndParse();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreBit(OpCode);
        builder.StoreBit(Success);
        builder.StoreBit(MsgStateUsed);
        builder.StoreBit(AccountActivated);
        builder.StoreSchema(GasFees);

        CellBuilder innerBuilder = Cell.BeginCell();
        innerBuilder.StoreSchema(GasUsed);
        innerBuilder.StoreSchema(GasLimit);
        innerBuilder.StoreMaybe(GasCredit);
        innerBuilder.StoreInt8(Mode);
        innerBuilder.StoreInt32((int)ExitCode);
        innerBuilder.StoreMaybeValue(ExitArg, StoreDelegate);
        innerBuilder.StoreUInt32(VmSteps);
        innerBuilder.StoreSchema(VmInitStateHash);
        innerBuilder.StoreSchema(VmFinalStateHash);

        builder.StoreRef(innerBuilder.EndCell());
    }
}