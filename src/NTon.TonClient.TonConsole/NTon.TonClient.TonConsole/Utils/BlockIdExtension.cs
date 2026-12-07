using NTon.TonNode.TL;
using NTon.Utils;

namespace NTon.TonClient.TonConsole;

public static class BlockIdExtension
{
    public const string Separator = ",";
    public const string EscapedSeparator = "%2c";
    public static string ToApiId(this IBlockId blockId, bool escape = false)
    {
        string s = GetSeparator(escape);

        return $"({blockId.Workchain}{s}{blockId.Shard.ToHex()}{s}{blockId.SeqNo})";
    }
    public static string ToApiId(this IBlockIdExt blockIdExt, bool escape = false)
    {
        string s = GetSeparator(escape);

        return $"({blockIdExt.Workchain}{s}{blockIdExt.Shard.ToHex()}{s}{blockIdExt.SeqNo}{s}{blockIdExt.RootHash}{s}{blockIdExt.FileHash})";
    }
    private static string GetSeparator(bool escape)
        => escape ? EscapedSeparator : Separator;
}