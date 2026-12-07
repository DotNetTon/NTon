namespace NTon.TL;

public interface ISlimSerializableTLSchema<TSelf, in TFor> : ITLSchema
    where TSelf : ISlimSerializableTLSchema<TSelf, TFor>
{
    static abstract int PayloadSize { get; }
    static abstract void Serialize(TFor instance, ref TLWriter writer);
}