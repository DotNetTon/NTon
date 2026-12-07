using NTon.TLB;

namespace NTon.Base.TLB.HashMaps;

public interface IHashMap : ITLBSchema
{
    HmKey KeyInfo { get; }
    bool IsReadOnly { get; }
    int Count { get; }
    void Deserialize(ref CellSlice slice);
}