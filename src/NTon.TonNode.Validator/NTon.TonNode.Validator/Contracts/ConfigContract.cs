using NTon.Base.TLB.AccountInfo;
using NTon.Base.TLB.Config;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;
using NTon.TonClient;
using NTon.TonNode.Validator.TLB;
using NTon.Utils;
using NTon.Wallets;

namespace NTon.TonNode.Validator.Contracts;

public class ConfigContract : WalletManagedSmartContract
{
    /// <inheritdoc cref="WalletManagedSmartContract(ITonClient, IAddress, AccountStatus)"/>
    public ConfigContract(ITonClient client) : base(client, ConfigAddress.Default, AccountStatus.Active) { }

    /// <inheritdoc cref="WalletManagedSmartContract(IWallet, IAddress, AccountStatus)"/>
    public ConfigContract(IWallet wallet) : base(wallet, ConfigAddress.Default, AccountStatus.Active) { }
    public async Task<Message> RegisterConfigProposal<T>(
        T proposedParam,
        int duration,
        CancellationToken cancellationToken = default
    ) where T : IConfigParam
    {
        IBlockchainConfig config = await TonClient.GetConfigAll(cancellationToken).ConfigureAwait(false);
        Hash? ifHashEquals = null;

        if (config.MandatoryParams.ParamExist(T.Key))
            ifHashEquals = config.GetParam(T.Key).GetHash();

        RegisterVotingProposal votingProposal = new()
        {
            QueryId = QueryIdGenerator.GetUInt64(),
            ExpireAt = (uint)DateTimeOffset.UtcNow.AddSeconds(duration).ToUnixTimeSeconds(),
            Proposal = new()
            {
                ParamId = T.Key,
                ParamValue = proposedParam,
                IfHashEqual = ifHashEquals
            },
            IsCritical = config.CriticalParams.ParamExist(T.Key)
        };
        Grams price = await ProposalStoragePrice(
            votingProposal.IsCritical,
            duration,
            proposedParam.GetPayloadSize(),
            0,
            cancellationToken
        ).ConfigureAwait(false);

        return await Wallet.Transfer(new WalletTransfer(Address)
        {
            Amount = price + Grams.FromCoins(1.2M),
            Data = votingProposal,
            Bounce = false
        }, cancellationToken).ConfigureAwait(false);
    }
    public Task<Message> VoteForConfigProposal(
        ConfigProposalVote vote,
        CancellationToken cancellationToken = default
    )
    {
        return Wallet.Transfer(new WalletTransfer(Address)
        {
            Amount = Grams.FromCoins(0.2M),
            Data = vote,
            Bounce = false
        }, cancellationToken);
    }
    public async Task<int> SeqNo(CancellationToken cancellationToken = default)
    {
        VmStack stack = await RunGetMethod(
            "seqno",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return stack.LoadInteger<int>();
    }
    public async Task<ConfigProposalStatus> GetProposal(Hash proposalHash, CancellationToken cancellationToken = default)
    {
        VmStack stack = await RunGetMethod(
            "get_proposal",
            [new VmValueInt(proposalHash)],
            cancellationToken
        ).ConfigureAwait(false);

        return stack.Pop<VmValueTuple>().LoadVmStackSchema<ConfigProposalStatus>();
    }
    public async Task<IReadOnlyDictionary<Hash, ConfigProposalStatus>> ListProposals(CancellationToken cancellationToken = default)
    {
        VmStack stack = await RunGetMethod(
            "list_proposals",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);
        Dictionary<Hash, ConfigProposalStatus> result = [];
        VmValueTuple? list = stack.PopMaybe<VmValueTuple>();

        if (list is not null)
        {
            while (list.PopMaybe<VmValueTuple>() is { } entry)
            {
                result.Add(
                    entry.Pop<VmValueInt>().ValueAsHash,
                    entry.Pop<VmValueTuple>().LoadVmStackSchema<ConfigProposalStatus>()
                );
            }
        }

        return result.AsReadOnly();
    }
    public async Task<Grams> ProposalStoragePrice(
        bool isCritical,
        int seconds,
        int bits,
        int refs,
        CancellationToken cancellationToken = default
    )
    {
        VmStackWriter writer = VmStack.BeginStack();
        writer.StoreBool(isCritical);
        writer.StoreInteger(seconds);
        writer.StoreInteger(bits);
        writer.StoreInteger(refs);

        VmStack stack = await RunGetMethod(
            "proposal_storage_price",
            writer.EndStack(),
            cancellationToken
        ).ConfigureAwait(false);

        IVmStackValueInteger integer = stack.Peek<IVmStackValueInteger>();

        if (integer.IsNegative)
        {
            throw new ArgumentOutOfRangeException(
                nameof(seconds),
                seconds,
                "The value is less than the 'min_store_sec' value in the config parameter 11."
            );
        }

        return stack.LoadGrams();
    }
}