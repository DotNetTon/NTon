using NTon.TLB.Cells;

namespace NTon.TLB;

/// <summary>
/// The deserializing TLB schema context.
/// </summary>
public class CellSliceContext
{
    private readonly Dictionary<Type, Dictionary<Cell, ITLBSchema>> _cache = new(16);
    public T GetOrAddSchema<T>(Cell cell)
        where T : IDeserializableTLBSchema<T>
    {
        Type type = typeof(T);

        if (!_cache.TryGetValue(type, out Dictionary<Cell, ITLBSchema>? typeCache))
        {
            typeCache = new();
            _cache.Add(type, typeCache);
        }

        if (typeCache.TryGetValue(cell, out ITLBSchema? cachedSchema))
            return (T)cachedSchema;

        T instance = T.Deserialize(cell, this);
        typeCache.Add(cell, instance);

        return instance;
    }
}