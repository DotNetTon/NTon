using System.Text.Json.Serialization;
using NTon.Base.TLB.Stack;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A method execution result.
/// </summary>
/// <remarks>Schema name: #/components/schemas/MethodExecutionResult</remarks>
public readonly record struct MethodExecutionResult
{
    [JsonPropertyName("decoded")]
    public IReadOnlyDictionary<string, object>? Decoded { get; init; }

    [JsonPropertyName("exit_code")]
    public int ExitCode { get; init; }

    [JsonPropertyName("stack")]
    public IReadOnlyList<TvmStackRecord> Stack { get; init; }

    [JsonPropertyName("success")]
    public bool Success { get; init; }
    public VmStack AsStack() => new(ParseStackValues(Stack));
    private static IVmStackValue[] ParseStackValues(IReadOnlyList<TvmStackRecord> values)
    {
        IVmStackValue[] stack = new IVmStackValue[values.Count];

        for (int i = values.Count - 1, q = 0; i >= 0; i--, q++)
        {
            TvmStackRecord record = values[q];
            IVmStackValue value = record.Type switch
            {
                TvmStackRecordType.Cell => new VmValueCell(record.Cell!.RootCells[0]),
                TvmStackRecordType.Num => IVmStackValueInteger.CreateStackValue(record.Num!.Value),
                TvmStackRecordType.Null => VmValueNull.Instance,
                TvmStackRecordType.Nan => VmValueNan.Instance,
                TvmStackRecordType.Tuple => new VmValueTuple(ParseStackValues(record.Tuple!)),
                _ => throw new NotImplementedException($"Unknow stack record type {record.Type}."),
            };

            stack[i] = value;
        }

        return stack;
    }
}