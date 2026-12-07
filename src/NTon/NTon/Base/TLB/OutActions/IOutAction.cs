using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Json;

namespace NTon.Base.TLB.OutActions;

[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(ActionSendMsg), "action_send_msg")]
[JsonDerivedType(typeof(ActionSetCode), "action_set_code")]
[JsonDerivedType(typeof(ActionReserveCurrency), "action_reserve_currency")]
[JsonDerivedType(typeof(ActionChangeLibrary), "action_change_library")]
public interface IOutAction : IDeserializableTLBSchema<IOutAction>
{
    static IOutAction IDeserializableTLBSchema<IOutAction>.Deserialize(ref CellSlice slice)
    {
        uint opCode = slice.LoadUInt32();

        if (opCode == ActionSendMsg.OpCode)
            return new ActionSendMsg(ref slice);

        if (opCode == ActionSetCode.OpCode)
            return new ActionSetCode(ref slice);

        if (opCode == ActionReserveCurrency.OpCode)
            return new ActionReserveCurrency(ref slice);

        if (opCode == ActionChangeLibrary.OpCode)
            return new ActionChangeLibrary(ref slice);

        throw OpCodeTLBSchemaExtensions.OpCodeInvalidException(
            [
                ActionSendMsg.OpCode,
                ActionSetCode.OpCode,
                ActionReserveCurrency.OpCode,
                ActionChangeLibrary.OpCode
            ],
            opCode,
            ref slice
        );
    }
}