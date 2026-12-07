using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Json;

namespace NTon.Base.TLB.Storage;

[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(StorageExtraNone), "storage_extra_none")]
[JsonDerivedType(typeof(StorageExtraInfo), "storage_extra_info")]
public abstract record StorageExtra : TLBSchema, IDeserializableTLBSchema<StorageExtra>
{
    /// <inheritdoc cref="StorageExtraNone"/>
    public static StorageExtraNone None => StorageExtraNone.Instance;

    /// <inheritdoc/>
    internal StorageExtra() { }

    /// <inheritdoc/>
    internal StorageExtra(ref CellSlice slice) : base(ref slice) { }
    public static StorageExtra Deserialize(ref CellSlice slice)
    {
        byte opCode = slice.LoadUInt8(3);

        return opCode switch
        {
            0 => None,
            1 => new StorageExtraInfo(ref slice),
            _ => throw new CellSliceException($"Unknow {nameof(StorageExtra)} with opcode '{opCode}'.", ref slice)
        };
    }
}