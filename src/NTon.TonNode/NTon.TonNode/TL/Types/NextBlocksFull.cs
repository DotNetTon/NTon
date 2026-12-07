using System.Diagnostics.CodeAnalysis;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.nextBlocksFull blocks:(vector tonNode.DataFull) = tonNode.NextBlocksFull")]
public record NextBlocksFull : TLSchema<NextBlocksFull>, IDeserializableTLSchema
{
    public required IReadOnlyList<IDataFull> Blocks { get; init; }

    /// <inheritdoc/>
    public NextBlocksFull() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public NextBlocksFull(ref TLReader reader) => Blocks = reader.ReadSchemas<IDataFull>();
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + ITLSchema.GetPayloadSize(Blocks, true);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchemas(Blocks, true);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new NextBlocksFull(ref reader);
}