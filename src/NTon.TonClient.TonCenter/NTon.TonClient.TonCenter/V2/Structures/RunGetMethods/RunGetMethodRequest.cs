using System.Text.Json.Serialization;
using NTon.Base.TLB.Stack;

namespace NTon.TonClient.TonCenter.V2;

/// <summary>
/// Request params to run GET method of a smart contract.
/// </summary>
public readonly record struct RunGetMethodRequest
{
    /// <summary>
    /// The account address.
    /// </summary>
    [AddressJsonConverter<IAddress>(AddressFormat.Friendly)]
    [JsonPropertyName("address")]
    public required IAddress Address { get; init; }

    /// <summary>
    /// The contract GET method name.
    /// </summary>
    [JsonPropertyName("method")]
    public required string MethodName { get; init; }

    /// <summary>
    /// The method arguments.
    /// </summary>
    [JsonPropertyName("stack")]
    public IEnumerable<ITvmStackRecord> Stack { get; init; }

    /// <summary>
    /// The method arguments are presented as a stack.
    /// <para>When this parameter is specified, the arguments will be serialized to string and set to the parameter <see cref="Stack"/>.</para>
    /// </summary>
    [JsonIgnore]
    public IVmStackValueCollection? VmStack
    {
        get;
        init
        {
            field = value;

            if (value is not null)
            {
                ITvmStackRecord[] args = new ITvmStackRecord[value.Count];
                int i = args.Length - 1;

                foreach (IVmStackValue item in value)
                    args[i--] = ITvmStackRecord.CreateFromVmStackValue(item);

                Stack = args.AsReadOnly();
            }
            else
            {
                Stack = [];
            }
        }
    }

    /// <summary>
    /// Sequence number of masterchain block at which moment the Get Method is to be executed.
    /// </summary>
    [JsonPropertyName("seqno")]
    public int? SeqNo { get; init; }
}