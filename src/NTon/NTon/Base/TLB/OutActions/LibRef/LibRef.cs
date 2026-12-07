using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Json;

namespace NTon.Base.TLB.OutActions;

[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(LibraryHash), "libref_hash")]
[JsonDerivedType(typeof(LibraryRef), "libref_ref")]
public abstract record LibRef : TLBSchema, IDeserializableTLBSchema<LibRef>
{
    /// <inheritdoc/>
    internal LibRef() { }

    /// <inheritdoc/>
    internal LibRef(ref CellSlice slice) : base(ref slice) { }
    public static LibRef Deserialize(ref CellSlice slice)
    {
        bool opCode = slice.LoadBit();

        return opCode switch
        {
            LibraryHash.OpCode => new LibraryHash(ref slice),
            LibraryRef.OpCode => new LibraryRef(ref slice)
        };
    }
}