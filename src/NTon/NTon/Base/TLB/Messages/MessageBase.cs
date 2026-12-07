using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Json;

namespace NTon.Base.TLB.Messages;

/// <summary>
/// Represents a TON blockchain message.
/// </summary>
/// <typeparam name="TMsgInfo">The type of <see cref="IMessageInfo{TMsgInfo}">message info</see>.</typeparam>
/// <inheritdoc cref="IMessage"/>
[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(Message), "message")]
[JsonDerivedType(typeof(MessageRelaxed), "message_relaxed")]
public abstract record MessageBase<TMsgInfo> : TLBSchema, IMessage
    where TMsgInfo : IMessageInfo<TMsgInfo>
{
    /// <inheritdoc cref="IMessage.Info"/>
    [JsonPropertyName("info")]
    public required TMsgInfo Info { get; init; }
    IMessageInfo IMessage.Info => Info;

    [JsonPropertyName("init")]
    public StateInit? Init { get; init; }

    [JsonConverter(typeof(MessageAnyJsonConverter))]
    [JsonPropertyName("body")]
    public ITLBSchema Body { get; init; } = Any.Empty;

    private static readonly TLBDeserializer<StateInit> LoadDelegate = (ref x) => x.LoadEitherRef<StateInit>(out _);
    private static readonly TLBSerializer<StateInit> StoreDelegate = (ref x, value) => x.StoreEitherRefSchema(value);

    /// <inheritdoc/>
    protected MessageBase() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    protected MessageBase(ref CellSlice slice) : base(ref slice)
    {
        Info = slice.Load<TMsgInfo>();
        Init = slice.LoadMaybe(LoadDelegate);
        Body = slice.LoadEitherRef<Any>(out _);
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreSchema(Info);
        builder.StoreMaybe(Init, StoreDelegate);
        builder.StoreEitherRefSchema(Body);
    }
    public abstract ulong GetCreatedLt();
}