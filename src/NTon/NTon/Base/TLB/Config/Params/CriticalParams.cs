using System.Text.Json.Serialization;
using NTon.Base.TLB.HashMaps;
using NTon.TLB;
using TLBInt32 = NTon.Base.TLB.Integers.Int32;

namespace NTon.Base.TLB.Config;

/// <summary>
/// This parameter represents a list (binary tree) of critical TON parameters,
/// the change of which significantly affects the network, so more voting rounds are held.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/config#param-10-critical-params"/>
[TLBSchema("_ critical_params:(Hashmap 32 True) = ConfigParam 10")]
public record CriticalParams : TLBSchema, IConfigParam, IDeserializableTLBSchema<CriticalParams>
{
    public static int Key => 10;

    [JsonPropertyName("critical_params")]
    public IReadOnlyList<int> Params { get; }

    private readonly HashMap<TLBInt32, Unit> _paramsHashMap = new(TLBInt32.BitsCount);

    /// <inheritdoc/>
    public CriticalParams() => Params = [];

    /// <summary>
    /// Initializes a new instance of a TL-B schema with specified parameters.
    /// </summary>
    /// <param name="params">The list of the identifiers of critical parameters.</param>
    public CriticalParams(IReadOnlyList<int> @params)
    {
        int[] values = new int[@params.Count];

        for (int i = 0; i < values.Length; i++)
        {
            int param = @params[i];

            if (_paramsHashMap.TryAdd(param, Unit.Instance))
            {
                _paramsHashMap.Clear();

                throw new ArgumentException(
                    $"The values list should be unique. Parameter '{param}' is duplicated.",
                    nameof(@params)
                );
            }

            values[i] = param;
        }

        Params = values.AsReadOnly();
    }

    /// <inheritdoc/>
    public CriticalParams(ref CellSlice slice) : base(ref slice)
    {
        _paramsHashMap.Deserialize(ref slice);

        int[] values = new int[_paramsHashMap.Count];
        int i = 0;

        foreach (TLBInt32 value in _paramsHashMap.Keys)
            values[i++] = value.Value;

        Params = values.AsReadOnly();
    }
    public bool ParamExist(int param) => _paramsHashMap.ContainsKey(param);
    public override void Serialize(ref CellBuilder builder) => builder.StoreSchema(_paramsHashMap);
    public static CriticalParams Deserialize(ref CellSlice slice) => new(ref slice);
}