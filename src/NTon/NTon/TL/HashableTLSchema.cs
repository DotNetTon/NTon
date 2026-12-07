namespace NTon.TL;

public abstract record HashableTLSchema<TSelf, TFor> : TLSchema<TSelf>
    where TSelf : HashableTLSchema<TSelf, TFor>, ISlimSerializableTLSchema<TSelf, TFor>
{
    public static Hash GetHash(TFor instance)
    {
        Span<byte> buffer = stackalloc byte[TSelf.PayloadSize];
        TLWriter writer = new(buffer);

        TSelf.Serialize(instance, ref writer);
        writer.EndWrite();

        return Hash.FromSha256Hash(buffer);
    }
}