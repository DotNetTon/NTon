using NTon.Base.TLB.Stack;
using NTon.TLB.Cells;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Request params for API method <see cref="BlockchainApiInterface.ExecGetMethod"/>.
/// </summary>
public readonly record struct ExecGetMethodRequest
{
    /// <summary>
    /// The account address.
    /// </summary>
    public IAddress Address { get; init; }

    /// <summary>
    /// The contract GET method name.
    /// </summary>
    public string MethodName { get; init; }

    /// <summary>
    /// The method arguments.
    /// </summary>
    public IEnumerable<string>? Args { get; init; }

    /// <summary>
    /// The method arguments are presented as a stack.
    /// <para>When this parameter is specified, the arguments will be serialized to string and set to the parameter <see cref="Args"/>.</para>
    /// </summary>
    public IVmStackValueCollection? ArgsStack
    {
        get;
        init
        {
            field = value;

            if (value is not null)
            {
                string[] args = new string[value.Count];
                int i = args.Length - 1;

                foreach (IVmStackValue item in value)
                {
                    args[i--] = item switch
                    {
                        VmValueNull => string.Empty,
                        VmValueTinyInt valueTinyInt => $"0x{valueTinyInt.Value.ToHex()}",
                        VmValueInt valueInt => $"0x{valueInt.Value.ToHex()}",
                        VmValueNan => string.Empty,
                        VmValueCell valueCell => EncodeCell(valueCell.Cell),
                        VmValueCellSlice valueCellSlice => EncodeCell(valueCellSlice.GetSliceAsCell()),
                        VmValueCellBuilder valueCellBuilder => EncodeCell(valueCellBuilder.Cell),
                        _ => throw new NotImplementedException(
                            $"Unhandled stack value with type {item.GetType().Name}."
                        )
                    };
                }

                Args = args.AsReadOnly();
            }
            else
            {
                Args = null;
            }
        }
    }
    public UriQueryParams GetData()
    {
        UriQueryParams data = new(1);

        if (Args is not null)
        {
            foreach (string arg in Args)
                data.Add("args", arg);
        }

        return data;
    }
    private static string EncodeCell(Cell cell) => cell.ToBoC().ToString(BytesEncoding.Hex);
}