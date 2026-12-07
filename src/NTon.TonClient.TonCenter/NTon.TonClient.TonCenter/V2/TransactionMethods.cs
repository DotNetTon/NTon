using NTon.TonClient.DataStreams;

namespace NTon.TonClient.TonCenter.V2;

public partial class TonCenterClient
{
    public IMempoolStream GetMempoolStream()
        => throw new NotSupportedException("TonCenter doesn't support data streams.");
}