using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Json;

namespace NTon.Base.TLB.Shard;

/// <summary>
/// The structure containing either information about the shard, or, in case if this shard is splitted,
/// information about left and right splitted parts.
/// </summary>
/// <seealso href="https://docs.ton.org/v3/documentation/data-formats/tlb/block-layout#shardstate"/>
[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(ShardStateUnsplit), "shard_state")]
[JsonDerivedType(typeof(ShardStateSplit), "split_state")]
[TLBSchema("_ ShardStateUnsplit = ShardState")]
public interface IShardState : IOpCodeTLBSchema, IDeserializableTLBSchema<IShardState>
{
    static IShardState IDeserializableTLBSchema<IShardState>.Deserialize(ref CellSlice slice)
    {
        uint opCode = slice.PreloadUInt32();

        if (opCode == ShardStateUnsplit.OpCode)
            return new ShardStateUnsplit(ref slice);

        if (opCode == ShardStateSplit.OpCode)
            return new ShardStateSplit(ref slice);

        throw OpCodeTLBSchemaExtensions.OpCodeInvalidException([
            ShardStateUnsplit.OpCode,
            ShardStateSplit.OpCode,
        ], opCode, ref slice);
    }
}