using NTon.Base.TLB.Stack;
using NTon.TLB;

namespace NTon.Wallets.V4;

public record PluginAddress :
    Address,
    IDeserializableTLBSchema<PluginAddress>,
    IDeserializableVmStackSchema<PluginAddress>
{
    /// <inheritdoc/>
    public PluginAddress() { }

    /// <inheritdoc/>
    public PluginAddress(IAddress address) : base(address) { }

    /// <inheritdoc/>
    public PluginAddress(Hash hash, Workchain workchain = Workchain.Basechain) : base(hash, workchain) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="Address"/> class from data from the <see cref="CellSlice"/>.
    /// <para>Will be load 1 byte of integer (<see cref="NTon.Workchain"/>) and 32 bytes (<see cref="Hash"/>).</para>
    /// </summary>
    /// <inheritdoc/>
    public PluginAddress(ref CellSlice slice)
    {
        Workchain = (Workchain)slice.LoadInt8();
        Hash = new(ref slice);
    }
    public PluginAddress(ref VmStackReader reader)
    {
        Workchain = (Workchain)reader.LoadInteger<int>();
        Hash = reader.LoadHash();
    }
    public override int GetPayloadSize() => 274;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreInt8((sbyte)Workchain);
        builder.StoreSchema(Hash);
    }
    public void Serialize(ref VmStackWriter writer)
    {
        writer.StoreInteger((int)Workchain);
        writer.StoreHash(Hash);
    }
    public new static PluginAddress Deserialize(ref CellSlice slice) => new(ref slice);
    public static PluginAddress Deserialize(ref VmStackReader reader) => new(ref reader);
}