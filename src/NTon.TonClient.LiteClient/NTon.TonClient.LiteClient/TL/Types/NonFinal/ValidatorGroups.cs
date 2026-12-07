using System.Diagnostics.CodeAnalysis;
using NTon.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.nonfinal.validatorGroups " +
    "groups:(vector liteServer.nonfinal.validatorGroupInfo) " +
    "= liteServer.nonfinal.ValidatorGroups"
)]
public record ValidatorGroups : TLSchema<ValidatorGroups>, ILiteServerResponse
{
    public required IReadOnlyList<ValidatorGroupInfo> Groups { get; init; }

    /// <inheritdoc/>
    public ValidatorGroups() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public ValidatorGroups(ref TLReader reader)
    {
        Groups = reader.ReadSchemas<ValidatorGroupInfo>().AsReadOnly();
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + ITLSchema.GetPayloadSize(Groups, false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchemas(Groups, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new ValidatorGroups(ref reader);
}