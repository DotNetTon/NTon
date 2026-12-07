using NTon.Base.TLB.Config;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.TonClient.TonCenter.V2;

public partial class TonCenterClient
{
    /// <summary>
    /// Get blockchain <see cref="IConfigParam">configuration parameter</see>.
    /// </summary>
    /// <param name="request"><inheritdoc cref="GetConfigParamRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains a cell.</returns>
    /// <seealso href="https://toncenter.com/api/v2/#/configuration/getConfigParam_get"/>
    public async Task<Cell> GetConfigParam(
        GetConfigParamRequest request,
        CancellationToken cancellationToken = default
    )
    {
        ConfigInfo configInfo = await _restClient.GetJsonAsync<ConfigInfo>(
            request.GetData().ToUrlParams("getConfigParam"),
            cancellationToken: cancellationToken
        );

        return configInfo.Config.Cell ?? throw new TonCenterException(
            $"The config parameter with ID '{request.ConfigId}' does not exist in the blockchain config."
        );
    }

    /// <summary>
    /// Get all blockchain <see cref="BlockchainConfig">configuration parameters</see>.
    /// </summary>
    /// <param name="seqNo">Seqno of a masterchain block. If not specified, latest blockchain state will be used.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains a cell.</returns>
    /// <seealso href="https://toncenter.com/api/v2/#/configuration/getConfigAll_get"/>
    public async Task<Cell> GetConfigAll(uint? seqNo = null, CancellationToken cancellationToken = default)
    {
        string url = "getConfigAll";

        if (seqNo.HasValue)
            url += $"?seqno={seqNo}";

        ConfigInfo configInfo = await _restClient.GetJsonAsync<ConfigInfo>(
            url,
            cancellationToken: cancellationToken
        );

        return configInfo.Config.Cell;
    }
    public async Task<IBlockchainConfig> GetConfigAll(CancellationToken cancellationToken = default)
    {
        ConfigInfo configInfo = await _restClient.GetJsonAsync<ConfigInfo>(
            "getConfigAll",
            cancellationToken: cancellationToken
        );

        return configInfo.Config.Cell.Load<BlockchainConfig>();
    }
    public async Task<T> GetConfigParam<T>(CancellationToken cancellationToken = default)
        where T : IConfigParam, IDeserializableTLBSchema<T>
    {
        Cell cell = await GetConfigParam(new GetConfigParamRequest
        {
            ConfigId = T.Key
        }, cancellationToken);

        return cell.Load<T>();
    }
}