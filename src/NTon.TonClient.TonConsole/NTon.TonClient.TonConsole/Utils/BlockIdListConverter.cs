using System.Text.Json.Serialization;
using NTon.Json;
using NTon.TonNode.TL;

namespace NTon.TonClient.TonConsole;

public class BlockIdListConverter : ListJsonConverter<TonNodeBlockId>
{
    protected override JsonConverter<TonNodeBlockId> ItemConverter { get; } = new BlockIdConverter();
}