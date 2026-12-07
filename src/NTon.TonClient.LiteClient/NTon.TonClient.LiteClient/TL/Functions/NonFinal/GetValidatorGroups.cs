using NTon.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.nonfinal.getValidatorGroups " +
    "mode:# " +
    "wc:mode.0?int " +
    "shard:mode.0?long " +
    "= liteServer.nonfinal.ValidatorGroups"
)]
public record GetValidatorGroups : TLSchema<GetValidatorGroups>, ILiteServerRequest<ValidatorGroups>
{
    public ValidatorGroupsMode Mode { get; init; }
    public int? Workchain { get; init; }
    public ulong? Shard { get; init; }

    /// <inheritdoc/>
    public GetValidatorGroups() { }

    /// <inheritdoc/>
    public GetValidatorGroups(ref TLReader reader)
    {
        Mode = (ValidatorGroupsMode)reader.ReadUInt32();

        if ((Mode & ValidatorGroupsMode.ByShard) != 0)
        {
            Workchain = reader.ReadInt32();
            Shard = reader.ReadUInt64();
        }
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + ((Mode & ValidatorGroupsMode.ByShard) != 0 ? 12 : 0) + 4;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write((uint)Mode);

        if ((Mode & ValidatorGroupsMode.ByShard) != 0)
        {
            if (!Workchain.HasValue)
                throw new TLWriterException($"Need to pass the parament {nameof(Workchain)}.", ref writer);

            if (!Shard.HasValue)
                throw new TLWriterException($"Need to pass the parament {nameof(Shard)}.", ref writer);

            writer.Write(Workchain.Value);
            writer.Write(Shard.Value);
        }
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new GetValidatorGroups(ref reader);
}