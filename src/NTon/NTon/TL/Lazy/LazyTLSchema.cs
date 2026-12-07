namespace NTon.TL.Lazy;

/// <inheritdoc/>
public class LazyTLSchema : LazyTLData<ITLSchema>
{
    /// <inheritdoc/>
    public LazyTLSchema(ref TLReader reader) : base(ref reader) { }

    /// <inheritdoc/>
    public LazyTLSchema(ITLSchema value) : base(value) => DataSize = value.GetPayloadSize(true);
    protected override ITLSchema DeserializeValue(ReadOnlySpan<byte> bytes) => TLSchemaMap.Deserialize(bytes);
    protected override void SerializeValue(ref TLWriter writer) => writer.WriteSchema(Value, true);
}

/// <inheritdoc/>
public class LazyTLSchema<T> : LazyTLData<T>
    where T : IDeserializableTLSchema
{
    /// <inheritdoc/>
    public LazyTLSchema(ref TLReader reader) : base(ref reader) { }

    /// <inheritdoc/>
    public LazyTLSchema(T value) : base(value) => DataSize = value.GetPayloadSize(true);
    protected override T DeserializeValue(ReadOnlySpan<byte> bytes) => TLSchemaMap.DeserializeSchema<T>(bytes);
    protected override void SerializeValue(ref TLWriter writer) => writer.WriteSchema(Value, true);
}