using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Storage;
using NTon.TLB;

namespace NTon.Base.TLB.Transactions;

/// <summary>
/// Contains information about action phase of a transaction execution.
/// <para>
/// In this phase, actions from the compute phase are processed.
/// In particular, actions may include sending messages, updating the smart contract code, updating the libraries, etc.
/// Note that some actions may fail during processing (for instance, if we try to send message with more TON than the contract has),
/// in that case the whole transaction may revert or this action may be skipped (it depends on the mode of the actions,
/// in other words, the contract may send a send-or-revert or try-send-if-no-ignore type of message).
/// </para>
/// </summary>
/// <seealso href="https://docs.ton.org/learn/tvm-instructions/tvm-overview#transactions-and-phases"/>
[TLBSchema("tr_phase_action$_ " +
    "success:Bool " +
    "valid:Bool " +
    "no_funds:Bool " +
    "status_change:AccStatusChange " +
    "total_fwd_fees:(Maybe Grams) " +
    "total_action_fees:(Maybe Grams) " +
    "result_code:int32 " +
    "result_arg:(Maybe int32) " +
    "tot_actions:uint16 " +
    "spec_actions:uint16 " +
    "skipped_actions:uint16 " +
    "msgs_created:uint16 " +
    "action_list_hash:bits256 " +
    "tot_msg_size:StorageUsed " +
    "= TrActionPhase"
)]
public record TrActionPhase : TLBSchema, IDeserializableTLBSchema<TrActionPhase>
{
    [JsonPropertyName("success")]
    public bool Success { get; init; }

    [JsonPropertyName("valid")]
    public bool Valid { get; init; }

    [JsonPropertyName("no_funds")]
    public bool NoFunds { get; init; }

    [JsonPropertyName("status_change")]
    public AccStatusChange StatusChange { get; init; }

    [JsonPropertyName("total_fwd_fees")]
    public Grams? TotalFwdFees { get; init; }

    [JsonPropertyName("total_action_fees")]
    public Grams? TotalActionFees { get; init; }

    [JsonPropertyName("result_code")]
    public int ResultCode { get; init; }

    [JsonPropertyName("result_arg")]
    public int? ResultArg { get; init; }

    [JsonPropertyName("tot_actions")]
    public ushort TotalActions { get; init; }

    [JsonPropertyName("spec_actions")]
    public ushort SpecActions { get; init; }

    [JsonPropertyName("skipped_actions")]
    public ushort SkippedActions { get; init; }

    [JsonPropertyName("msgs_created")]
    public ushort MsgsCreated { get; init; }

    [JsonPropertyName("action_list_hash")]
    public Hash ActionListHash { get; init; } = Hash.Zero;

    [JsonPropertyName("tot_msg_size")]
    public required StorageUsed TotalMsgSize { get; init; }

    private static readonly TLBDeserializer<int> LoadDelegate = (ref x) => x.LoadInt32();
    private static readonly TLBSerializer<int> StoreDelegate = (ref x, value) => x.StoreInt32(value);

    /// <inheritdoc/>
    public TrActionPhase() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public TrActionPhase(ref CellSlice slice) : base(ref slice)
    {
        Success = slice.LoadBit();
        Valid = slice.LoadBit();
        NoFunds = slice.LoadBit();
        StatusChange = slice.LoadAccStatusChange();
        TotalFwdFees = slice.LoadMaybe<Grams>();
        TotalActionFees = slice.LoadMaybe<Grams>();
        ResultCode = slice.LoadInt32();
        ResultArg = slice.LoadMaybeValue(LoadDelegate);
        TotalActions = slice.LoadUInt16();
        SpecActions = slice.LoadUInt16();
        SkippedActions = slice.LoadUInt16();
        MsgsCreated = slice.LoadUInt16();
        ActionListHash = new(ref slice);
        TotalMsgSize = new(ref slice);
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreBit(Success);
        builder.StoreBit(Valid);
        builder.StoreBit(NoFunds);
        builder.StoreAccStatusChange(StatusChange);
        builder.StoreMaybe(TotalFwdFees);
        builder.StoreMaybe(TotalActionFees);
        builder.StoreInt32(ResultCode);
        builder.StoreMaybeValue(ResultArg, StoreDelegate);
        builder.StoreUInt16(TotalActions);
        builder.StoreUInt16(SpecActions);
        builder.StoreUInt16(SkippedActions);
        builder.StoreUInt16(MsgsCreated);
        builder.StoreSchema(ActionListHash);
        builder.StoreSchema(TotalMsgSize);
    }
    public static TrActionPhase Deserialize(ref CellSlice slice) => new(ref slice);
}