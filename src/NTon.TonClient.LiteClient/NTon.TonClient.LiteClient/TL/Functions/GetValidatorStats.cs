using System.Diagnostics.CodeAnalysis;
using NTon.TL;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema(0x091A58BC, "liteServer.getValidatorStats#091a58bc " +
    "mode:# " +
    "id:tonNode.blockIdExt " +
    "limit:int " +
    "start_after:mode.0?int256 " +
    "modified_after:mode.2?int " +
    "= liteServer.ValidatorStats"
)]
public record GetValidatorStats : TLSchema<GetValidatorStats>, ILiteServerRequest<ValidatorStats>
{
    public ValidatorStatsMode Mode { get; init; }
    public required TonNodeBlockIdExt Id { get; init; }
    public int Limit { get; init; }
    public Hash? StartAfter { get; init; }
    public int? ModifiedAfter { get; init; }

    /// <inheritdoc/>
    public GetValidatorStats() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public GetValidatorStats(ref TLReader reader)
    {
        Mode = (ValidatorStatsMode)reader.ReadUInt32();
        Id = new(ref reader);
        Limit = reader.ReadInt32();

        if ((Mode & ValidatorStatsMode.StartAfter) != 0)
            StartAfter = new(ref reader);

        if ((Mode & ValidatorStatsMode.ModifiedAfter) != 0)
            ModifiedAfter = reader.ReadInt32();
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            8 +
            Id.GetPayloadSize(false) +
            ((Mode & ValidatorStatsMode.StartAfter) != 0 ? StartAfter!.GetPayloadSize(false) : 0) +
            ((Mode & ValidatorStatsMode.ModifiedAfter) != 0 ? 4 : 0);
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write((uint)Mode);
        writer.WriteSchema(Id, false);
        writer.Write(Limit);

        if ((Mode & ValidatorStatsMode.StartAfter) != 0)
        {
            if (StartAfter == null)
                throw new TLWriterException($"Need to pass the parament {nameof(StartAfter)}.", ref writer);

            StartAfter.Serialize(ref writer, false);
        }

        if ((Mode & ValidatorStatsMode.ModifiedAfter) != 0)
        {
            if (!ModifiedAfter.HasValue)
                throw new TLWriterException($"Need to pass the parament {nameof(ModifiedAfter)}.", ref writer);

            writer.Write(ModifiedAfter.Value);
        }
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new GetValidatorStats(ref reader);
}