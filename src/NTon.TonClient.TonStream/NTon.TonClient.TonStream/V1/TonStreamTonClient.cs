using NTon.Base.TLB.Config;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Shard;
using NTon.Base.TLB.Stack;
using NTon.TLB;
using NTon.TLB.Cells.Bag;
using NTon.TonClient.DataStreams;
using NTon.TonClient.TonStream.V1.DataStreams;
using NTon.TonNode.TL;

namespace NTon.TonClient.TonStream.V1;

public partial class TonStreamClient
{
    public async Task<IBlockIdExt> GetLatestMasterchainInfo(CancellationToken cancellationToken = default)
    {
        return await _restClient.GetJsonAsync<TonNodeBlockIdExt>(
        "blocks/getMasterchainInfo",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);
    }
    public async Task<IBlockIdExt> GetMasterchainInfo(uint seqNo, CancellationToken cancellationToken = default)
    {
        return await _restClient.GetJsonAsync<TonNodeBlockIdExt>(
            $"blocks/getMasterchainInfo?seqno={seqNo}",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);
    }
    public Task<ShardAccount> GetShardAccount(IAddress address, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
    public Task<VmStack> RunSmcMethod(IAddress address, string method, VmStack? @params = null,
        CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
    public Task<Message> SendMessage(Message message, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
    public async Task<IBlockchainConfig> GetConfigAll(CancellationToken cancellationToken = default)
    {
        BoC boc = await _restClient.GetJsonAsync<BoC>(
        "config/getAll/boc",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return boc.Load<BlockchainConfig>();
    }
    public async Task<T> GetConfigParam<T>(CancellationToken cancellationToken = default)
        where T : IConfigParam, IDeserializableTLBSchema<T>
    {
        BoC boc = await _restClient.GetJsonAsync<BoC>(
            $"config/getParam/boc?param={T.Key}",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return boc.Load<T>();
    }
    public IAccountStream GetAccountStream(IAddress address) => new TonStreamAccountStream(this, address);
    public IMempoolStream GetMempoolStream()
    {
        throw new NotImplementedException();
    }
}