using NTon.TLB;

namespace NTon.Base.TLB.HashMaps;

public interface IHashMapAugNode<TKey, TValue, TExtra> : ITLBSchema
    where TKey : IDeserializableTLBSchema<TKey>
    where TValue : IDeserializableTLBSchema<TValue>
    where TExtra : IDeserializableTLBSchema<TExtra>;