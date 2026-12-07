using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Json;

namespace NTon.Base.TLB.Messages;

/// <summary>
/// Represents a list of parameters, that defines how <see cref="Message"/> will be delivered in TON blockchain.
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(IntMsgInfo), "int_msg_info")]
[JsonDerivedType(typeof(ExtInMsgInfo), "ext_in_msg_info")]
[JsonDerivedType(typeof(ExtOutMsgInfo), "ext_out_msg_info")]
public abstract record CommonMsgInfo : TLBSchema, IMessageInfo<CommonMsgInfo>
{
    /// <inheritdoc/>
    internal CommonMsgInfo() { }

    /// <inheritdoc/>
    internal CommonMsgInfo(ref CellSlice slice) : base(ref slice) { }
    public static CommonMsgInfo Deserialize(ref CellSlice slice)
    {
        if (!slice.LoadBit())
            return new IntMsgInfo(ref slice);

        if (!slice.LoadBit())
            return new ExtInMsgInfo(ref slice);

        return new ExtOutMsgInfo(ref slice);
    }
}