using System.Collections;
using System.Numerics;
using System.Text;
using NTon.Base.TLB.Currency;
using NTon.TLB;
using NTon.TLB.Cells;
using NativeUInt128 = System.UInt128;

namespace NTon.Base.TLB.Stack;

/// <summary>
/// Represents stack value collection reader.
/// </summary>
/// <param name="values"><inheritdoc cref="Values" path="/summary"/></param>
public readonly ref struct VmStackReader(IVmStackValueCollection values)
{
    /// <summary>
    /// The stack value collection for read.
    /// </summary>
    public IVmStackValueCollection Values { get; } = values;

    /// <summary>
    /// Loads an integer from a stack value.
    /// <para>
    /// If the next value from a stack is of type <see cref="VmValueTinyInt"/> or <see cref="VmValueInt"/>,
    /// the integer created from this stack value will be returned; otherwise, an exception will be thrown.
    /// </para>
    /// </summary>
    /// <returns>The integer value.</returns>
    /// <inheritdoc cref="IVmStackValueCollection.Pop{T}()" path="/exception"/>
    /// <inheritdoc cref="INumberBase{T}.CreateChecked{TOther}(TOther)" path="/exception"/>
    /// <exception cref="VmStackReaderException"/>
    public T LoadInteger<T>()
        where T : INumberBase<T>
    {
        IVmStackValue value = Values.Pop();

        return value switch
        {
            VmValueTinyInt valueTinyInt => T.CreateChecked(valueTinyInt.Value),
            VmValueInt valueInt => T.CreateChecked(valueInt.Value),
            _ => throw new VmStackReaderException(
                $"Can't load '{typeof(T).Name}' value because a stack value is {value.GetType().Name}. " +
                $"{nameof(VmValueTinyInt)} or {nameof(VmValueInt)} excepted."
            )
        };
    }

    /// <summary>
    /// Loads a hash from a stack value.
    /// <para>
    /// If the next value from a stack is of type <see cref="VmValueInt"/>,
    /// the hash created from this stack value will be returned; otherwise, an exception will be thrown.
    /// </para>
    /// </summary>
    /// <returns>The hash.</returns>
    /// <inheritdoc cref="IVmStackValueCollection.Pop{T}()" path="/exception"/>
    public Hash LoadHash()
    {
        IVmStackValue value = Values.Pop();

        return value switch
        {
            VmValueTinyInt valueTinyInt => new Hash(valueTinyInt.Value),
            VmValueInt valueInt => valueInt.ValueAsHash,
            _ => throw new VmStackReaderException(
                $"Can't load '{nameof(Hash)}' value because a stack value is {value.GetType().Name}. " +
                $"{nameof(VmValueTinyInt)} or {nameof(VmValueInt)} excepted."
            )
        };
    }

    /// <summary>
    /// Loads a string from a stack value.
    /// <para>
    /// If the next value from a stack is of type <see cref="VmValueCell"/>, <see cref="VmValueCellSlice"/> or <see cref="VmValueCellBuilder"/>,
    /// the string created from this stack value will be returned; otherwise, an exception will be thrown.
    /// </para>
    /// </summary>
    /// <returns>The string value.</returns>
    /// <inheritdoc cref="IVmStackValueCollection.Pop{T}()" path="/exception"/>
    /// <inheritdoc cref="CellSlice.LoadString(int, Encoding)"/>
    /// <inheritdoc cref="VmValueCellSlice.GetSlice()"/>
    /// <exception cref="VmStackReaderException"/>
    public string LoadString(Encoding encoding)
    {
        IVmStackValue value = Values.Pop();

        CellSlice slice = value switch
        {
            VmValueCell valueCell => valueCell.Cell.BeginParse(),
            VmValueCellSlice valueCellSlice => valueCellSlice.GetSlice(),
            VmValueCellBuilder valueCellBuilder => valueCellBuilder.Cell.BeginParse(),
            _ => throw new VmStackReaderException(
                $"Can't load the string value because a stack value is {value.GetType().Name}. " +
                $"{nameof(VmValueCell)} or {nameof(VmValueCellSlice)} or {nameof(VmValueCellBuilder)} excepted."
            )
        };

        return slice.LoadString(slice.BitsAvailable, encoding);
    }

    /// <summary>
    /// Loads a <see cref="Coins"/> object from a stack value.
    /// <para>
    /// If the next value from a stack is of type <see cref="VmValueTinyInt"/> or <see cref="VmValueInt"/>,
    /// the <see cref="Coins"/> object created from this stack value will be returned; otherwise, an exception will be thrown.
    /// </para>
    /// </summary>
    /// <returns>The <see cref="Coins"/> object created from a stack value.</returns>
    /// <inheritdoc cref="LoadInteger{T}"/>
    public Coins LoadCoins() => new(LoadInteger<NativeUInt128>());

    /// <summary>
    /// Loads a <see cref="Grams"/> object from a stack value.
    /// <para>
    /// If the next value from a stack is of type <see cref="VmValueTinyInt"/> or <see cref="VmValueInt"/>,
    /// the <see cref="Grams"/> object created from this stack value will be returned; otherwise, an exception will be thrown.
    /// </para>
    /// </summary>
    /// <returns>The <see cref="Grams"/> object created from a stack value.</returns>
    /// <inheritdoc cref="LoadInteger{T}"/>
    public Grams LoadGrams() => new(LoadInteger<NativeUInt128>());

    /// <summary>
    /// Loads a <see cref="bool"/> value from a stack value.
    /// <para>
    /// If the next value from a stack is of type <see cref="VmValueTinyInt"/> otherwise, an exception will be thrown.
    /// </para>
    /// </summary>
    /// <returns>The loaded <see cref="bool"/> value.</returns>
    /// <inheritdoc cref="IVmStackValueCollection.Pop{T}()" path="/exception"/>
    /// <seealso href="https://docs.ton.org/v3/documentation/smart-contracts/func/docs/types#absence-of-boolean-type"/>
    public bool LoadBool() => Values.Pop<VmValueTinyInt>().Value != 0;

    /// <inheritdoc cref="LoadSchema{T}(IVmStackValue)"/>
    public T LoadTLBSchema<T>()
        where T : IDeserializableTLBSchema<T>
        => LoadSchema<T>(Values.Pop());

    /// <summary>
    /// Deserializes the specified <see cref="IDeserializableTLBSchema{T}">schema</see> from a stack value.
    /// <para>
    /// If the next value from a stack is of type <see cref="VmValueCell"/>, <see cref="VmValueCellSlice"/> or <see cref="VmValueCellBuilder"/>,
    /// the <see cref="{T}"/> object created from this stack value will be returned; otherwise, null will be returned.
    /// </para>
    /// </summary>
    /// <inheritdoc cref="LoadSchema{T}(IVmStackValue)"/>
    public T? LoadMaybe<T>()
        where T : IDeserializableTLBSchema<T>
    {
        IVmStackValue value = Values.Pop();

        return value is VmValueNull ? default : LoadSchema<T>(value);
    }

    /// <summary>
    /// Loads a <see cref="Cell">reference</see> from a stack value.
    /// <para>
    /// If the next value from a stack is of type <see cref="VmValueCell"/>,
    /// the <see cref="Cell">reference</see> from this stack value will be returned; otherwise, an exception will be thrown.
    /// </para>
    /// </summary>
    /// <returns>The <see cref="Cell">reference</see> loaded from the stack value.</returns>
    /// <inheritdoc cref="IVmStackValueCollection.Pop{T}()" path="/exception"/>
    public Cell LoadRef() => Values.Pop<VmValueCell>().Cell;

    /// <summary>
    /// Ends parsing this stack value collection.
    /// <para>If there are unloaded stack values in the <see cref="Values"/>, an exception will be thrown.</para>
    /// </summary>
    /// <exception cref="VmStackReaderException"/>
    public void EndParse()
    {
        int count = ((ICollection)Values).Count;

        if (count > 0)
            throw new VmStackReaderException($"Stack not fully parsed. {count} values left.");
    }

    /// <summary>
    /// Deserializes the specified <see cref="IDeserializableTLBSchema{T}">schema</see> from a stack value.
    /// <para>
    /// If the next value from a stack is of type <see cref="VmValueCell"/>, <see cref="VmValueCellSlice"/> or <see cref="VmValueCellBuilder"/>,
    /// the <see cref="{T}"/> object created from this stack value will be returned; otherwise, an exception will be thrown.
    /// </para>
    /// </summary>
    /// <typeparam name="T">The type to deserialize.</typeparam>
    /// <param name="value">The stack value.</param>
    /// <returns>The deserialized schema.</returns>
    /// <exception cref="VmStackReaderException"/>
    /// <inheritdoc cref="IDeserializableTLBSchema{T}.Deserialize(ref CellSlice)" path="/exception"/>
    private static T LoadSchema<T>(IVmStackValue value)
        where T : IDeserializableTLBSchema<T>
    {
        return value switch
        {
            VmValueCell valueCell => valueCell.Cell.Load<T>(),
            VmValueCellSlice valueCellSlice => valueCellSlice.LoadSchema<T>(),
            VmValueCellBuilder valueCellBuilder => valueCellBuilder.Cell.Load<T>(),
            _ => throw new VmStackReaderException(
                $"Can't load the schema '{typeof(T).FullName}' because a stack value is {value.GetType().Name}. " +
                $"{nameof(VmValueCell)} or {nameof(VmValueCellSlice)} or {nameof(VmValueCellBuilder)} excepted."
            )
        };
    }
}