using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Json;

namespace NTon.Base.TLB.MessageQueue;

[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(MsgImportExt), "msg_import_ext")]
[JsonDerivedType(typeof(MsgImportDeferredFin), "msg_import_deferred_fin")]
[JsonDerivedType(typeof(MsgImportDeferredTr), "msg_import_deferred_tr")]
[JsonDerivedType(typeof(MsgImportIhr), "msg_import_ihr")]
[JsonDerivedType(typeof(MsgImportImm), "msg_import_imm")]
[JsonDerivedType(typeof(MsgImportFin), "msg_import_fin")]
[JsonDerivedType(typeof(MsgImportTr), "msg_import_tr")]
[JsonDerivedType(typeof(MsgDiscardFin), "msg_discard_fin")]
[JsonDerivedType(typeof(MsgDiscardTr), "msg_discard_tr")]
public abstract record InMsg : TLBSchema, IDeserializableTLBSchema<InMsg>
{
    /// <inheritdoc/>
    internal InMsg() { }

    /// <inheritdoc/>
    internal InMsg(ref CellSlice slice) : base(ref slice) { }
    public static InMsg Deserialize(ref CellSlice slice)
    {
        byte opCode = slice.LoadUInt8(3);

        return opCode switch
        {
            MsgImportExt.OpCode => new MsgImportExt(ref slice),
            0b001 => slice.LoadUInt8(2) == 0
                ? new MsgImportDeferredFin(ref slice)
                : new MsgImportDeferredTr(ref slice),
            MsgImportIhr.OpCode => new MsgImportIhr(ref slice),
            MsgImportImm.OpCode => new MsgImportImm(ref slice),
            MsgImportFin.OpCode => new MsgImportFin(ref slice),
            MsgImportTr.OpCode => new MsgImportTr(ref slice),
            MsgDiscardFin.OpCode => new MsgDiscardFin(ref slice),
            MsgDiscardTr.OpCode => new MsgDiscardTr(ref slice),
            _ => throw OpCodeTLBSchemaExtensions.OpCodeInvalidException(
                [
                    MsgImportExt.OpCode,
                    MsgImportDeferredFin.OpCode,
                    MsgImportDeferredTr.OpCode,
                    MsgImportIhr.OpCode,
                    MsgImportImm.OpCode,
                    MsgImportFin.OpCode,
                    MsgImportTr.OpCode,
                    MsgDiscardFin.OpCode,
                    MsgDiscardTr.OpCode
                ],
                opCode,
                ref slice
            )
        };
    }
}