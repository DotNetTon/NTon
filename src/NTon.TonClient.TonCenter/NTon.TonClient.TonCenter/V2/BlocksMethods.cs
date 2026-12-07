using NTon.TonNode.TL;

namespace NTon.TonClient.TonCenter.V2;

public partial class TonCenterClient
{
    /// <summary>
    /// Get up-to-date masterchain state.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains an up-to-date masterchain state.</returns>
    /// <seealso href="https://toncenter.com/api/v2/#/blocks/getMasterchainInfo_get"/>
    public Task<TonCenterMasterchainInfo> GetMasterchainInfo(CancellationToken cancellationToken = default)
    {
        return _restClient.GetJsonAsync<TonCenterMasterchainInfo>(
            "getMasterchainInfo",
            cancellationToken: cancellationToken
        );
    }

    /// <summary>
    /// Get signatures of validators for masterchain block.
    /// </summary>
    /// <param name="seqNo">The masterchain block seqno.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains a masterchain block signatures.</returns>
    /// <seealso href="https://toncenter.com/api/v2/#/blocks/getMasterchainBlockSignatures_get"/>
    public Task<TonCenterBlockSignatures> GetMasterchainBlockSignatures(
        uint seqNo,
        CancellationToken cancellationToken = default
    )
    {
        return _restClient.GetJsonAsync<TonCenterBlockSignatures>(
            $"getMasterchainBlockSignatures?seqno={seqNo}",
            cancellationToken: cancellationToken
        );
    }

    /// <summary>
    /// Get a seqno of the block (key block) that was confirmed by consensus.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains a seqno.</returns>
    /// <seealso href="https://toncenter.com/api/v2/#/blocks/getConsensusBlock_get"/>
    public async Task<uint> GetConsensusBlock(CancellationToken cancellationToken = default)
    {
        ConsensusBlock consensusBlock = await _restClient.GetJsonAsync<ConsensusBlock>(
            "getConsensusBlock",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return consensusBlock.SeqNo;
    }

    /// <summary>
    /// Get shards information by given masterchain block seqno.
    /// </summary>
    /// <param name="seqNo">The masterchain block seqno.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains shard blocks.</returns>
    /// <seealso href="https://toncenter.com/api/v2/#/blocks/getShards_get"/>
    public async Task<IReadOnlyList<TonNodeBlockIdExt>> GetShards(
        uint seqNo,
        CancellationToken cancellationToken = default
    )
    {
        Shards shards = await _restClient.GetJsonAsync<Shards>(
            $"getShards?seqno={seqNo}",
            cancellationToken: cancellationToken
        );

        return shards.Ids;
    }
    public async Task<IBlockIdExt> GetLatestMasterchainInfo(CancellationToken cancellationToken = default)
    {
        TonCenterMasterchainInfo mcInfo = await GetMasterchainInfo(cancellationToken).ConfigureAwait(false);

        return mcInfo.Last;
    }
    public Task<IBlockIdExt> GetMasterchainInfo(uint seqNo, CancellationToken cancellationToken = default)
        => throw new NotImplementedException();
}