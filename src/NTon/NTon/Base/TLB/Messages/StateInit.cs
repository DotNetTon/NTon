using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Base.TLB.Messages;

/// <summary>
/// StateInit serves to delivery initial data to contract and used in contract deployment.
/// </summary>
/// <seealso href="https://docs.ton.org/develop/data-formats/msg-tlb#stateinit-tl-b"/>
[TLBSchema("_ " +
    "fixed_prefix_length:(Maybe (## 5)) " +
    "special:(Maybe TickTock) " +
    "code:(Maybe ^Cell) " +
    "data:(Maybe ^Cell) " +
    "library:(Maybe ^Cell) " +
    "= StateInit"
)]
[TLBSchema("_ " +
    "fixed_prefix_length:(Maybe (## 5)) " +
    "special:(Maybe TickTock) " +
    "code:(Maybe ^Cell) " +
    "data:(Maybe ^Cell) " +
    "library:(HashmapE 256 SimpleLib) " +
    "= StateInitWithLibs"
)]
public record StateInit : TLBSchema, IDeserializableTLBSchema<StateInit>
{
    /// <summary>
    /// Parameter for the highload contracts, defines behavior of splitting into multiple instances in different shards.
    /// Currently, StateInit used without it.
    /// </summary>
    [JsonPropertyName("fixed_prefix_length")]
    public byte? FixedPrefixLength { get; init; }

    /// <summary>
    /// Used for invoking smart contracts in every new block of the blockchain.
    /// Available only in the masterchain.
    /// Regular user's contracts used without it.
    /// </summary>
    [JsonPropertyName("special")]
    public TickTock? Special { get; init; }

    /// <summary>
    /// Contract's serialized code.
    /// </summary>
    [JsonPropertyName("code")]
    public Cell? Code { get; init; }

    /// <summary>
    /// Contract initial data.
    /// </summary>
    [JsonPropertyName("data")]
    public Cell? Data { get; init; }

    /// <summary>
    /// Currently used StateInit without libs.
    /// </summary>
    [JsonPropertyName("library")]
    public StateInitLibraries Library { get; init; } = StateInitLibraries.Empty;

    private static readonly TLBDeserializer<byte> LoadDelegate = (ref x) => x.LoadUInt8(5);
    private static readonly TLBSerializer<byte> StoreDelegate = (ref x, value) => x.StoreUInt8(value, 5);

    /// <inheritdoc/>
    public StateInit() { }

    /// <inheritdoc/>
    public StateInit(ref CellSlice slice) : base(ref slice)
    {
        FixedPrefixLength = slice.LoadMaybeValue(LoadDelegate);
        Special = slice.LoadMaybe<TickTock>();
        Code = slice.LoadMaybeRef();
        Data = slice.LoadMaybeRef();
        Library = slice.Load<StateInitLibraries>();
    }
    public override int GetPayloadSize()
        => 5 + (FixedPrefixLength.HasValue ? 5 : 0) + (Special?.GetPayloadSize() ?? 0);
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreMaybeValue(FixedPrefixLength, StoreDelegate);
        builder.StoreMaybe(Special);
        builder.StoreMaybeRef(Code);
        builder.StoreMaybeRef(Data);
        builder.StoreSchema(Library);
    }

    /// <summary>
    /// Calculates the address of a smart contract based on its <see cref="StateInit">state init</see>.
    /// </summary>
    /// <param name="workchain">Workchain where a smart contract of destination address placed.</param>
    /// <returns>The address of a smart contract.</returns>
    public Address CalculateAddress(Workchain workchain = Workchain.Basechain) => new(GetHash(), workchain);
    public static StateInit Deserialize(ref CellSlice slice) => new(ref slice);
}