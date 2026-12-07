namespace NTon.TonNode;

public class TonNodeClientComparer : IComparer<ITonNodeClient>
{
    public static TonNodeClientComparer Instance { get; } = new();
    public int Compare(ITonNodeClient? x, ITonNodeClient? y)
    {
        if (ReferenceEquals(x, y))
            return 0;

        if (y is null)
            return 1;

        if (x is null)
            return -1;

        bool xIsBad = IsBadClient(x);
        bool yIsBad = IsBadClient(y);

        if (xIsBad && !yIsBad)
            return 1;

        if (!xIsBad && yIsBad)
            return -1;

        return x.ResponseLatency.CompareTo(y.ResponseLatency);
    }
    private static bool IsBadClient(ITonNodeClient client)
    {
        return
            client is { CompletedResponsesCount: 0, ResponseLatency.TotalMilliseconds: 0 } &&
            (
                client.CanceledResponsesCount > 0 || client.InvalidResponsesCount > 0
            );
    }
}