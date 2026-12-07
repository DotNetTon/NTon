using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Base.TLB.HashMaps;

[TLBSchema("ahmn_fork#_ {n:#} {X:Type} {Y:Type} " +
    "left:^(HashmapAug n X Y) " +
    "right:^(HashmapAug n X Y) " +
    "extra:Y = HashmapAugNode (n + 1) X Y"
)]
public record HashMapAugNodeFork<TKey, TValue, TExtra> : TLBSchema, IHashMapAugNode<TKey, TValue, TExtra>
    where TKey : IDeserializableTLBSchema<TKey>
    where TValue : IDeserializableTLBSchema<TValue>
    where TExtra : IDeserializableTLBSchema<TExtra>
{
    public HashMapAugBranch<TKey, TValue, TExtra>? Left { get; }
    public HashMapAugBranch<TKey, TValue, TExtra>? Right { get; }
    public TExtra? Extra { get; }
    public HashMapAugNodeFork(ref CellSlice slice, int n, ref CellBuilder keyBuilder)
    {
        HmKey keyInfo = new(n - 1);

        Left = DeserializeBranch(ref slice, ref keyBuilder, ref keyInfo, false);
        Right = DeserializeBranch(ref slice, ref keyBuilder, ref keyInfo, true);
        Extra = slice.Load<TExtra>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        throw new NotImplementedException();
    }
    private static HashMapAugBranch<TKey, TValue, TExtra>? DeserializeBranch(
        ref CellSlice slice,
        ref CellBuilder keyBuilder,
        ref HmKey keyInfo,
        bool bitValue
    )
    {
        Cell cell = slice.LoadRef();

        if (cell.IsExotic)
            return null;

        CellSlice innerSlice = cell.BeginParse(slice.Context);
        CellBuilder forkKeyBuilder = keyBuilder.Clone();

        forkKeyBuilder.StoreBit(bitValue);

        HashMapAugBranch<TKey, TValue, TExtra> branch = new(ref innerSlice, ref forkKeyBuilder, ref keyInfo);
        innerSlice.EndParse();

        return branch;
    }
}