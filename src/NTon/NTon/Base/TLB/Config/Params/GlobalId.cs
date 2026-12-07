using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

[TLBSchema("_ global_id:int32 = ConfigParam 19")]
public record GlobalId : TLBSchema, IConfigParam, IDeserializableTLBSchema<GlobalId>
{
    public static int Key => 19;

    [JsonPropertyName("global_id")]
    public int Value { get; init; }

    /// <inheritdoc/>
    public GlobalId() { }

    /// <inheritdoc/>
    public GlobalId(ref CellSlice slice) : base(ref slice) => Value = slice.LoadInt32();
    public override int GetPayloadSize() => 32;
    public override void Serialize(ref CellBuilder builder) => builder.StoreInt32(Value);
    public static GlobalId Deserialize(ref CellSlice slice) => new(ref slice);
}