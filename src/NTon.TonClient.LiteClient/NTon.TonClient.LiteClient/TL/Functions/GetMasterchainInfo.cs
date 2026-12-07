using NTon.TL;

namespace NTon.TonClient.LiteClient.TL;

/// <summary>
/// The masterchain information request.
/// </summary>
[TLSchema("liteServer.getMasterchainInfo = liteServer.MasterchainInfo")]
public record GetMasterchainInfo : TLSchema<GetMasterchainInfo>, ILiteServerRequest<MasterchainInfo>
{
    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static GetMasterchainInfo Instance { get; } = new();
    public static IDeserializableTLSchema Deserialize(ref TLReader _) => Instance;
}