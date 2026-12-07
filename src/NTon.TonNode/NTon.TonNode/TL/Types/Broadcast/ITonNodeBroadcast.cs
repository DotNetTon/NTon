using NTon.TL;

namespace NTon.TonNode.TL;

public interface ITonNodeBroadcast : IDeserializableTLSchema
{
    static bool ITLSchema.IsBoxed => true;
    static IDeserializableTLSchema IDeserializableTLSchema.Deserialize(ref TLReader reader)
    {
        uint opCode = reader.ReadUInt32();

        if (opCode == BlockBroadcast.OpCode)
            return new BlockBroadcast(ref reader);

        if (opCode == BlockBroadcastCompressed.OpCode)
            return new BlockBroadcastCompressed(ref reader);

        if (opCode == BlockBroadcastCompressedV2.OpCode)
            return new BlockBroadcastCompressedV2(ref reader);

        if (opCode == NewBlockCandidateBroadcast.OpCode)
            return new NewBlockCandidateBroadcast(ref reader);

        if (opCode == NewBlockCandidateBroadcastCompressed.OpCode)
            return new NewBlockCandidateBroadcastCompressed(ref reader);

        if (opCode == NewBlockCandidateBroadcastCompressedV2.OpCode)
            return new NewBlockCandidateBroadcastCompressedV2(ref reader);

        if (opCode == ExternalMessageBroadcast.OpCode)
            return new ExternalMessageBroadcast(ref reader);

        if (opCode == NewShardBlockBroadcast.OpCode)
            return new NewShardBlockBroadcast(ref reader);

        if (opCode == OutMsgQueueProofBroadcast.OpCode)
            return new OutMsgQueueProofBroadcast(ref reader);

        throw TLSchemaExtensions.OpCodeInvalidException(
            [
                BlockBroadcast.OpCode,
                BlockBroadcastCompressed.OpCode,
                BlockBroadcastCompressedV2.OpCode,
                NewBlockCandidateBroadcast.OpCode,
                NewBlockCandidateBroadcastCompressed.OpCode,
                NewBlockCandidateBroadcastCompressedV2.OpCode,
                ExternalMessageBroadcast.OpCode,
                NewShardBlockBroadcast.OpCode,
                OutMsgQueueProofBroadcast.OpCode
            ],
            opCode,
            ref reader
        );
    }
}