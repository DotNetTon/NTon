using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.FEC.TL;

/// <summary>
/// Exposes a TL schema describing the FEC protocol and transmission information.
/// </summary>
public interface IFecType : IDeserializableTLSchema
{
    /// <summary>
    /// The default symbol size of a FEC protocol in TON blockchain.
    /// </summary>
    public const int DefaultSymbolSize = 768;
    static bool ITLSchema.IsBoxed => true;

    /// <summary>
    /// The FEC protocol factory.
    /// </summary>
    [JsonIgnore]
    IFecProtocol FecProtocol { get; }

    /// <summary>
    /// The transfer length.
    /// </summary>
    [JsonPropertyName("data_size")]
    int DataSize { get; }

    /// <summary>
    /// The symbol size.
    /// </summary>
    [JsonPropertyName("symbol_size")]
    int SymbolSize { get; }

    /// <summary>
    /// The number of symbols.
    /// </summary>
    [JsonPropertyName("symbols_count")]
    int SymbolsCount { get; }
    static IDeserializableTLSchema IDeserializableTLSchema.Deserialize(ref TLReader reader)
    {
        uint opCode = reader.ReadUInt32();

        if (opCode == FecOnline.OpCode)
            return new FecOnline(ref reader);

        if (opCode == FecRaptorQ.OpCode)
            return new FecRaptorQ(ref reader);

        if (opCode == FecRoundRobin.OpCode)
            return new FecRoundRobin(ref reader);

        throw TLSchemaExtensions.OpCodeInvalidException(
            [
                FecOnline.OpCode,
                FecRaptorQ.OpCode,
                FecRoundRobin.OpCode
            ],
            opCode,
            ref reader
        );
    }
}