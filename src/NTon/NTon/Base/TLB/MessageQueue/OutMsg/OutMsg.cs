using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Json;

namespace NTon.Base.TLB.MessageQueue;

[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(MsgExportExt), "msg_export_ext")]
[JsonDerivedType(typeof(MsgExportNew), "msg_export_new")]
[JsonDerivedType(typeof(MsgExportImm), "msg_export_imm")]
[JsonDerivedType(typeof(MsgExportTr), "msg_export_tr")]
[JsonDerivedType(typeof(MsgExportDeqImm), "msg_export_deq_imm")]
[JsonDerivedType(typeof(MsgExportDeq), "msg_export_deq")]
[JsonDerivedType(typeof(MsgExportDeqShort), "msg_export_deq_short")]
[JsonDerivedType(typeof(MsgExportTrReq), "msg_export_tr_req")]
[JsonDerivedType(typeof(MsgExportNewDeffered), "msg_export_new_defer")]
[JsonDerivedType(typeof(MsgExportDeferredTr), "msg_export_deferred_tr")]
public abstract record OutMsg : TLBSchema, IDeserializableTLBSchema<OutMsg>
{
    /// <inheritdoc/>
    internal OutMsg() { }

    /// <inheritdoc/>
    internal OutMsg(ref CellSlice slice) : base(ref slice) { }
    public static OutMsg Deserialize(ref CellSlice slice)
    {
        byte opCode = slice.LoadUInt8(3);

        return opCode switch
        {
            MsgExportExt.OpCode => new MsgExportExt(ref slice),
            MsgExportNew.OpCode => new MsgExportNew(ref slice),
            MsgExportImm.OpCode => new MsgExportImm(ref slice),
            MsgExportTr.OpCode => new MsgExportTr(ref slice),
            MsgExportDeqImm.OpCode => new MsgExportDeqImm(ref slice),
            0b110 => !slice.LoadBit() ? new MsgExportDeq(ref slice) : new MsgExportDeqShort(ref slice),
            MsgExportTrReq.OpCode => new MsgExportTrReq(ref slice),
            0b101 => slice.LoadUInt8(2) == 0
                ? new MsgExportNewDeffered(ref slice)
                : new MsgExportDeferredTr(ref slice),
            _ => throw OpCodeTLBSchemaExtensions.OpCodeInvalidException(
                [
                    MsgExportExt.OpCode,
                    MsgExportNew.OpCode,
                    MsgExportImm.OpCode,
                    MsgExportTr.OpCode,
                    MsgExportDeqImm.OpCode,
                    MsgExportDeq.OpCode,
                    MsgExportDeqShort.OpCode,
                    MsgExportTrReq.OpCode,
                    MsgExportNewDeffered.OpCode,
                    MsgExportDeferredTr.OpCode
                ],
                opCode,
                ref slice
            )
        };
    }
}