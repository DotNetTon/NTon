using NTon.TLB;

namespace NTon.Base.TLB.HashMaps;

public interface IHashMapNode<TKey, TValue> : ITLBSchema
    where TKey : IDeserializableTLBSchema<TKey>
    where TValue : IDeserializableTLBSchema<TValue>;