using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Base.TLB.BinaryTree;

[TLBSchema("bt_leaf$0 {X:Type} leaf:X = BinTree X")]
[TLBSchema("bt_fork$1 {X:Type} left:^(BinTree X) right:^(BinTree X) = BinTree X")]
public class BinTree<T> : List<T>, IDeserializableTLBSchema<BinTree<T>>
    where T : IDeserializableTLBSchema<T>
{
    public BinTree() { }
    public BinTree(int capacity) : base(capacity) { }
    public BinTree(IEnumerable<T> values) : base(values) { }
    public BinTree(ref CellSlice slice) => InternalDeserialize(ref slice);
    public int GetPayloadSize() => -1;
    public void Serialize(ref CellBuilder builder)
    {
        switch (Count)
        {
            case 0:
                throw new InvalidOperationException($"Cannot serialize empty '{GetType().Name}'.");
            case 1:
                SerializeLeaf(ref builder, this[0]);
                break;
            case 2:
            {
                CellBuilder leftBuilder = Cell.BeginCell();
                CellBuilder rightBuilder = Cell.BeginCell();

                SerializeLeaf(ref leftBuilder, this[0]);
                SerializeLeaf(ref rightBuilder, this[1]);
                SerializeFork(ref builder, ref leftBuilder, ref rightBuilder);
                break;
            }
            default:
            {
                CellBuilder tailBuilder = builder;
                builder = Cell.BeginCell();

                for (int i = 0; i < Count; i++)
                {
                    CellBuilder innerBuilder = Cell.BeginCell();

                    if (i + 2 <= Count)
                    {
                        CellBuilder leftBuilder = Cell.BeginCell();
                        CellBuilder rightBuilder = Cell.BeginCell();

                        SerializeLeaf(ref leftBuilder, this[i++]);
                        SerializeLeaf(ref rightBuilder, this[i]);
                        SerializeFork(ref innerBuilder, ref leftBuilder, ref rightBuilder);
                    }
                    else
                    {
                        SerializeLeaf(ref innerBuilder, this[i]);
                    }

                    builder.StoreRef(innerBuilder.EndCell());

                    if (builder.RefIndex != 2)
                        continue;

                    builder.StoreBit(true);

                    if (i + 1 < Count)
                    {
                        Cell innerCell = builder.EndCell();

                        builder = Cell.BeginCell();
                        builder.StoreRef(innerCell);
                    }
                }

                tailBuilder.StoreBuilder(ref builder);
                break;
            }
        }
    }
    public Cell ToCell(bool useSourceCell = true) => Cell.FromSchema(this);
    public Hash GetHash(bool useSourceCell = true) => ToCell(useSourceCell).GetHash();
    private static void SerializeFork(ref CellBuilder builder, ref CellBuilder left, ref CellBuilder right)
    {
        builder.StoreBit(true);
        builder.StoreRef(left.EndCell());
        builder.StoreRef(right.EndCell());
    }
    private static void SerializeLeaf(ref CellBuilder builder, T value)
    {
        builder.StoreBit(false);
        builder.StoreSchema(value);
    }
    public static BinTree<T> Deserialize(ref CellSlice slice) => new(ref slice);
    private void InternalDeserialize(Cell cell)
    {
        if (!cell.IsExotic)
        {
            CellSlice slice = cell.BeginParse();
            InternalDeserialize(ref slice);
            slice.EndParse();
        }
    }
    private void InternalDeserialize(ref CellSlice slice)
    {
        if (slice.LoadBit())
        {
            InternalDeserialize(slice.LoadRef());
            InternalDeserialize(slice.LoadRef());
        }
        else
        {
            Add(slice.Load<T>());
        }
    }
}