using NTon.TL;

namespace NTon.TonNode.TL;

public static class TLReaderExtensions
{
    public static TValue[] ReadSchemasUnique<TValue, TKey>(ref this TLReader reader, Func<TValue, TKey> selector)
        where TValue : IDeserializableTLSchema
        where TKey : notnull
    {
        int size = reader.ReadVectorSize();
        TValue[] list = new TValue[size];

        for (int i = 0; i < size; i++)
        {
            TValue instance = (TValue)TValue.Deserialize(ref reader);
            TKey uniqueKey = selector(instance);

            for (int q = i - 1; q >= 0; q--)
            {
                if (uniqueKey.Equals(selector(list[q])))
                    throw new TLReaderException($"Found duplicate '{uniqueKey}' in unique list.", ref reader);
            }

            list[i] = instance;
        }

        return list;
    }
}