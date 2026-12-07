using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Json;

namespace NTon.Base.TLB.Stack;

[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(OrdCont), "vmc_std")]
[JsonDerivedType(typeof(ArgContExt), "vmc_envelope")]
[JsonDerivedType(typeof(QuitCont), "vmc_quit")]
[JsonDerivedType(typeof(ExcQuitCont), "vmc_quit_exc")]
[JsonDerivedType(typeof(PushIntCont), "vmc_pushint")]
[JsonDerivedType(typeof(RepeatCont), "vmc_repeat")]
[JsonDerivedType(typeof(UntilCont), "vmc_until")]
[JsonDerivedType(typeof(AgainCont), "vmc_again")]
[JsonDerivedType(typeof(WhileCond), "vmc_while_cond")]
[JsonDerivedType(typeof(WhileBody), "vmc_while_body")]
public abstract record VmContinuation : TLBSchema, IDeserializableTLBSchema<VmContinuation>
{
    /// <inheritdoc/>
    internal VmContinuation() { }

    /// <inheritdoc/>
    internal VmContinuation(ref CellSlice slice) : base(ref slice) { }
    static VmContinuation IDeserializableTLBSchema<VmContinuation>.Deserialize(ref CellSlice slice)
    {
        byte value = slice.LoadUInt8(2);

        switch (value)
        {
            case OrdCont.OpCode: return new OrdCont(ref slice);
            case ArgContExt.OpCode: return new ArgContExt(ref slice);
            default:
                value = (byte)((value << 2) + slice.LoadUInt8(2));

                switch (value)
                {
                    case QuitCont.OpCode: return new QuitCont(ref slice);
                    case ExcQuitCont.OpCode: return new ExcQuitCont();
                    case PushIntCont.OpCode: return new PushIntCont(ref slice);
                    case 0b1010:
                        if (slice.LoadBit())
                            throw OpCodeTLBSchemaExtensions.OpCodeInvalidException([
                                RepeatCont.OpCode
                            ], 0b10101, ref slice);

                        return new RepeatCont(ref slice);
                    case 0b1100:
                        value = (byte)((value << 2) + slice.LoadUInt8(2));

                        return value switch
                        {
                            UntilCont.OpCode => new UntilCont(ref slice),
                            AgainCont.OpCode => new AgainCont(ref slice),
                            WhileCond.OpCode => new WhileCond(ref slice),
                            WhileBody.OpCode => new WhileBody(ref slice),
                            _ => throw OpCodeTLBSchemaExtensions.OpCodeInvalidException([
                                UntilCont.OpCode,
                                AgainCont.OpCode,
                                WhileCond.OpCode,
                                WhileBody.OpCode
                            ], value, ref slice)
                        };
                    default:
                        throw OpCodeTLBSchemaExtensions.OpCodeInvalidException([
                            QuitCont.OpCode,
                            ExcQuitCont.OpCode,
                            PushIntCont.OpCode,
                            0b1010,
                            0b1100
                        ], value, ref slice);
                }
        };
    }
}