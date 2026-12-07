using System.Text.Json.Serialization;
using NTon.Crypto.Ed25519;
using NTon.TLB.Cells.Bag;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

public readonly record struct TonApiBlockProof
{
    [JsonPropertyName("complete")]
    public bool Complete { get; init; }

    [JsonPropertyName("from")]
    public TonApiBlockIdExt From { get; init; }

    [JsonPropertyName("to")]
    public TonApiBlockIdExt To { get; init; }

    [JsonPropertyName("steps")]
    public IReadOnlyList<Step> Steps { get; init; }
    public readonly record struct Step
    {
        [JsonPropertyName("lite_server_block_link_back")]
        public BlockLinkBack BlockLinkBack { get; init; }

        [JsonPropertyName("lite_server_block_link_forward")]
        public BlockLinkForward BlockLinkForward { get; init; }
    }
    public readonly record struct BlockLinkBack
    {
        [JsonPropertyName("to_key_block")]
        public bool ToKeyBlock { get; init; }

        [JsonPropertyName("from")]
        public TonApiBlockIdExt From { get; init; }

        [JsonPropertyName("to")]
        public TonApiBlockIdExt To { get; init; }

        [BytesJsonConverter<BoC>(BytesEncoding.Hex)]
        [JsonPropertyName("dest_proof")]
        public BoC DestProof { get; init; }

        [BytesJsonConverter<BoC>(BytesEncoding.Hex)]
        [JsonPropertyName("proof")]
        public BoC Proof { get; init; }

        [BytesJsonConverter<BoC>(BytesEncoding.Hex)]
        [JsonPropertyName("state_proof")]
        public BoC StateProof { get; init; }
    }
    public readonly record struct BlockLinkForward
    {
        [JsonPropertyName("to_key_block")]
        public bool ToKeyBlock { get; init; }

        [JsonPropertyName("from")]
        public TonApiBlockIdExt From { get; init; }

        [JsonPropertyName("to")]
        public TonApiBlockIdExt To { get; init; }

        [BytesJsonConverter<BoC>(BytesEncoding.Hex)]
        [JsonPropertyName("dest_proof")]
        public BoC DestProof { get; init; }

        [BytesJsonConverter<BoC>(BytesEncoding.Hex)]
        [JsonPropertyName("config_proof")]
        public BoC ConfigProof { get; init; }

        [JsonPropertyName("signatures")]
        public SignatureSet Signatures { get; init; }
    }
    public readonly record struct SignatureSet
    {
        [JsonPropertyName("validator_set_hash")]
        public uint ValidatorSetHash { get; init; }

        [JsonPropertyName("catchain_seqno")]
        public uint CatchainSeqNo { get; init; }

        [JsonPropertyName("signatures")]
        public IReadOnlyList<ValidatorSignature> Signatures { get; init; }
    }
    public readonly record struct ValidatorSignature
    {
        [BytesJsonConverter<Hash>(BytesEncoding.Hex)]
        [JsonPropertyName("node_id_short")]
        public Hash NodeIdShort { get; init; }

        [BytesJsonConverter<Ed25519Signature>(BytesEncoding.Hex)]
        [JsonPropertyName("signature")]
        public Ed25519Signature Signature { get; init; }
    }
}