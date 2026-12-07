using System.Text.Json.Serialization;
using NTon.Base.TL.Keys;
using NTon.TLB;

namespace NTon.Base.TLB.Crypto;

[TLBSchema(0x8E81278A, "ed25519_pubkey#8e81278a pubkey:bits256 = SigPubKey")]
public record SigPubKey : OpCodeTLBSchema<SigPubKey>, IDeserializableTLBSchema<SigPubKey>
{
    [JsonPropertyName("pubkey")]
    public Hash PubKey { get; init; } = Hash.Zero;

    [JsonIgnore]
    public PubED25519 Ed25519Key => field ??= new() { Key = PubKey };

    /// <inheritdoc/>
    public SigPubKey() { }

    /// <inheritdoc/>
    public SigPubKey(ref CellSlice slice) : base(ref slice) => PubKey = new(ref slice);
    public override int GetPayloadSize() => 288;
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreSchema(PubKey);
    }
    public static SigPubKey Deserialize(ref CellSlice slice) => new(ref slice);
}