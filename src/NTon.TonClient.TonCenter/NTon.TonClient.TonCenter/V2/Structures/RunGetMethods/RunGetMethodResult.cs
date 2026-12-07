using System.Text.Json.Serialization;
using NTon.Base.TLB.Stack;
using NTon.TonNode.TL;

namespace NTon.TonClient.TonCenter.V2;

public readonly record struct RunGetMethodResult
{
    [JsonPropertyName("gas_used")]
    public uint GasUsed { get; init; }

    [JsonPropertyName("exit_code")]
    public int ExitCode { get; init; }

    [JsonPropertyName("stack")]
    public IReadOnlyList<ITvmStackRecord> Stack { get; init; }

    [JsonPropertyName("block_id")]
    public TonNodeBlockIdExt BlockId { get; init; }

    [JsonPropertyName("last_transaction_id")]
    public TransactionIdent LastTransactionId { get; init; }
    public VmStack AsStack() => new(ParseStackValues(Stack));
    private static IVmStackValue[] ParseStackValues(IReadOnlyList<ITvmStackRecord> values)
    {
        IVmStackValue[] stack = new IVmStackValue[values.Count];

        for (int i = values.Count - 1, q = 0; i >= 0; i--, q++)
            stack[i] = values[q].ToVmStackValue();

        return stack;
    }
}