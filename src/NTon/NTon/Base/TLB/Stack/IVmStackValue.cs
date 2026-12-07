using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Json;

namespace NTon.Base.TLB.Stack;

/// <summary>
/// Exposes a TON Virtual Machine (TVM) stack value.
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(VmValueNull), "vm_stk_null")]
[JsonDerivedType(typeof(VmValueTinyInt), "vm_stk_tinyint")]
[JsonDerivedType(typeof(VmValueInt), "vm_stk_int")]
[JsonDerivedType(typeof(VmValueCell), "vm_stk_cell")]
[JsonDerivedType(typeof(VmValueCellSlice), "vm_stk_slice")]
[JsonDerivedType(typeof(VmValueCellBuilder), "vm_stk_builder")]
[JsonDerivedType(typeof(VmValueContinuation), "vm_stk_cont")]
[JsonDerivedType(typeof(VmValueTuple), "vm_stk_tuple")]
public interface IVmStackValue : IDeserializableTLBSchema<IVmStackValue>
{
    static IVmStackValue IDeserializableTLBSchema<IVmStackValue>.Deserialize(ref CellSlice slice)
    {
        byte firstByte = slice.LoadUInt8();
        IVmStackValue value = firstByte switch
        {
            VmValueNull.OpCode => VmValueNull.Instance,
            VmValueTinyInt.OpCode => new VmValueTinyInt(ref slice),
            VmValueInt.OpCode => DetectSubType2(ref slice),
            VmValueCell.OpCode => new VmValueCell(ref slice),
            VmValueCellSlice.OpCode => new VmValueCellSlice(ref slice),
            VmValueCellBuilder.OpCode => new VmValueCellBuilder(ref slice),
            VmValueContinuation.OpCode => new VmValueContinuation(ref slice),
            VmValueTuple.OpCode => new VmValueTuple(ref slice),
            _ => throw new CellSliceException($"Unknow {nameof(IVmStackValue)} opcode '{firstByte}'.", ref slice),
        };

        return value;
    }
    private static IVmStackValue DetectSubType2(ref CellSlice slice)
    {
        byte secondByte = slice.LoadUInt8(7);

        return secondByte switch
        {
            0 => new VmValueInt(ref slice),
            _ => slice.LoadBit()
                ? VmValueNan.Instance
                : throw new CellSliceException($"Unknow {nameof(IVmStackValue)} opcode '02{secondByte}'.", ref slice)
        };
    }
}