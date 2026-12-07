using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Json;

namespace NTon.Base.TLB.MessageQueue;

[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(IntermediateAddressRegular), "interm_addr_regular")]
[JsonDerivedType(typeof(IntermediateAddressSimple), "interm_addr_simple")]
[JsonDerivedType(typeof(IntermediateAddressExt), "interm_addr_ext")]
public abstract record IntermediateAddress : TLBSchema, IDeserializableTLBSchema<IntermediateAddress>
{
    /// <inheritdoc/>
    internal IntermediateAddress() { }

    /// <inheritdoc/>
    internal IntermediateAddress(ref CellSlice slice) : base(ref slice) { }
    public static IntermediateAddress Deserialize(ref CellSlice slice)
    {
        if (!slice.LoadBit())
            return new IntermediateAddressRegular(ref slice);

        if (!slice.LoadBit())
            return new IntermediateAddressSimple(ref slice);

        return new IntermediateAddressExt(ref slice);
    }
}