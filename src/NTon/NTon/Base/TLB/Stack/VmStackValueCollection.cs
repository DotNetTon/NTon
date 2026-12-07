using System.Numerics;
using System.Text;
using NTon.Base.TLB.Currency;
using NTon.TLB;

namespace NTon.Base.TLB.Stack;

/// <summary>
/// Represents a variable size last-in-first-out (LIFO) collection of instances of the <see cref="IVmStackValue"/>.
/// </summary>
public class VmStackValueCollection : Stack<IVmStackValue>, IVmStackValueCollection
{
    /// <inheritdoc/>
    public VmStackValueCollection() { }

    /// <inheritdoc/>
    public VmStackValueCollection(int capacity) : base(capacity) { }

    /// <inheritdoc/>
    public VmStackValueCollection(IEnumerable<IVmStackValue> values) : base(values) { }
    public void Add(IVmStackValue item) => Push(item);
    public T Peek<T>()
        where T : IVmStackValue
    {
        IVmStackValue value = Peek();

        return value is not T requestedValue
            ? throw VmStackReaderException.UnexpectedVmStackValue<T>(value)
            : requestedValue;
    }
    public T? PeekMaybe<T>()
        where T : IVmStackValue
    {
        IVmStackValue value = Peek();

        return value switch
        {
            VmValueNull => default,
            T requestedValue => requestedValue,
            _ => throw VmStackReaderException.UnexpectedVmStackValue<T>(value)
        };
    }
    public T Pop<T>()
        where T : IVmStackValue
    {
        IVmStackValue value = Pop();

        return value is not T requestedValue
            ? throw VmStackReaderException.UnexpectedVmStackValue<T>(value)
            : requestedValue;
    }
    public T? PopMaybe<T>()
        where T : IVmStackValue
    {
        IVmStackValue value = Pop();

        return value switch
        {
            VmValueNull => default,
            T requestedValue => requestedValue,
            _ => throw VmStackReaderException.UnexpectedVmStackValue<T>(value)
        };
    }
    public VmStackReader BeginParse() => new(this);
    public T LoadVmStackSchema<T>()
        where T : IDeserializableVmStackSchema<T>
    {
        VmStackReader reader = BeginParse();
        T instance = T.Deserialize(ref reader);
        reader.EndParse();

        return instance;
    }
    public T LoadTLBSchema<T>()
        where T : IDeserializableTLBSchema<T>
    {
        VmStackReader reader = BeginParse();
        T instance = reader.LoadTLBSchema<T>();
        reader.EndParse();

        return instance;
    }
    public string LoadString(Encoding encoding)
    {
        VmStackReader reader = BeginParse();
        string value = reader.LoadString(encoding);
        reader.EndParse();

        return value;
    }
    public T LoadInteger<T>()
        where T : INumberBase<T>
    {
        VmStackReader reader = BeginParse();
        T value = reader.LoadInteger<T>();
        reader.EndParse();

        return value;
    }
    public Hash LoadHash()
    {
        VmStackReader reader = BeginParse();
        Hash value = reader.LoadHash();
        reader.EndParse();

        return value;
    }
    public bool LoadBool()
    {
        VmStackReader reader = BeginParse();
        bool value = reader.LoadBool();
        reader.EndParse();

        return value;
    }
    public Coins LoadCoins()
    {
        VmStackReader reader = BeginParse();
        Coins value = reader.LoadCoins();
        reader.EndParse();

        return value;
    }
    public Grams LoadGrams()
    {
        VmStackReader reader = BeginParse();
        Grams value = reader.LoadGrams();
        reader.EndParse();

        return value;
    }

    /// <inheritdoc cref="IVmStackValueCollection.CloneReverse"/>
    public VmStackValueCollection CloneReverse() => [.. this];
    IVmStackValueCollection IVmStackValueCollection.CloneReverse() => CloneReverse();
}