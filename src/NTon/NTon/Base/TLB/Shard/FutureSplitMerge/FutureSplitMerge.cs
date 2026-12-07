using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Json;

namespace NTon.Base.TLB.Shard;

[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(FutureNone), "fsm_none")]
[JsonDerivedType(typeof(FutureSplit), "fsm_split")]
[JsonDerivedType(typeof(FutureMerge), "fsm_merge")]
public abstract record FutureSplitMerge : TLBSchema, IDeserializableTLBSchema<FutureSplitMerge>
{
    /// <inheritdoc/>
    internal FutureSplitMerge() { }

    /// <inheritdoc/>
    internal FutureSplitMerge(ref CellSlice slice) : base(ref slice) { }
    public static FutureSplitMerge Deserialize(ref CellSlice slice)
    {
        if (!slice.LoadBit())
            return FutureNone.Instance;

        if (!slice.LoadBit())
            return new FutureSplit(ref slice);

        return new FutureMerge(ref slice);
    }
}