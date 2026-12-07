namespace NTon.TonClient.TonCenter;

public interface ITonCenterClient : ITonClient
{
    /// <summary>
    /// The version of the TON Center API.
    /// </summary>
    static abstract int Version { get; }
}