using NTon.TLB;

namespace NTon.Base.TLB.Stack;

public static class VmStackSchemaExtensions
{
    extension(IVmStackSchema schema)
    {
        public VmStack ToVmStack()
        {
            VmStackWriter writer = VmStack.BeginStack();
            schema.Serialize(ref writer);

            return writer.EndStack();
        }
        public VmValueTuple ToVmStackTuple()
        {
            VmStackWriter writer = VmValueTuple.BeginTuple();
            schema.Serialize(ref writer);

            return writer.EndTuple();
        }
    }
    extension(ITLBSchema schema)
    {
        public VmStackWriter AsValueCell()
        {
            VmStackWriter writer = new();
            writer.StoreCell(schema);

            return writer;
        }
        public VmStackWriter AsValueCellSlice()
        {
            VmStackWriter writer = new();
            writer.StoreCellSlice(schema);

            return writer;
        }
        public VmStackWriter AsValueCellBuilder()
        {
            VmStackWriter writer = new();
            writer.StoreCellBuilder(schema);

            return writer;
        }
    }
}