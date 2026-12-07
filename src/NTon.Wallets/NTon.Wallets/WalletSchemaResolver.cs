using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB;
using NTon.Base.TLB.Messages;
using NTon.TLB;
using NTon.Utils;

namespace NTon.Wallets;

public static class WalletSchemaResolver
{
    private const int V3MinLength = 608;
    private const int V4MinLength = 616;
    private const int HighloadV2R2Length = 609;
    private const int HighloadV3R1Length = 512;
    public static bool TryResolve(Message message, [NotNullWhen(true)] out ITLBSchema? schema)
    {
        if (message.Info is ExtInMsgInfo)
        {
            Any any = (Any)message.Body;

            return TryResolve(any, out schema);
        }

        schema = null;

        return false;
    }
    public static bool TryResolve(Any any, [NotNullWhen(true)] out ITLBSchema? schema)
    {
        int bitsCount = any.SourceCell.BitsCount;
        int refsCount = any.SourceCell.Refs.Count;

        if (bitsCount == V3MinLength + refsCount * BitsHelper.BitsInByte && TryLoad<V3.TLB.ExternalInMsgBody>(any, out schema))
            return true;

        if (bitsCount >= V4MinLength && TryLoad<V4.TLB.ExternalInMsgBody>(any, out schema))
            return true;

        if (bitsCount == HighloadV2R2Length && refsCount == 1 && TryLoad<HighloadV2.TLB.ExternalInMsgBody>(any, out schema))
            return true;

        if (bitsCount == HighloadV3R1Length && refsCount == 1 && TryLoad<HighloadV3.TLB.ExternalInMsgBody>(any, out schema))
            return true;

        schema = null;

        return false;
    }
    private static bool TryLoad<T>(Any any, [NotNullWhen(true)] out ITLBSchema? schema)
        where T : IDeserializableTLBSchema<T>
    {
        try
        {
            schema = any.CastTo<T>();

            return true;
        }
        catch { }

        schema = null;

        return false;
    }
}