using NTon.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.accountId workchain:int id:int256 = liteServer.AccountId")]
public record AccountId : TLSchema<AccountId>, IDeserializableTLSchema, IAddress
{
    public Workchain Workchain { get; init; }
    public Hash Address { get; init; } = Hash.Zero;

    /// <inheritdoc/>
    public AccountId() { }

    /// <inheritdoc/>
    public AccountId(IAddress address)
    {
        Workchain = address.Workchain;
        Address = address.Address;
    }

    /// <inheritdoc/>
    public AccountId(ref TLReader reader)
    {
        Workchain = (Workchain)reader.ReadInt32();
        Address = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Address.GetPayloadSize(false) + 4;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write((int)Workchain);
        writer.WriteSchema(Address, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new AccountId(ref reader);
    public bool AddressEquals(IAddress? other)
    {
        return
            other is not null &&
            other.Workchain == Workchain &&
            other.Address.Equals(Address);
    }
}