using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.HashMaps;
using NTon.Base.TLB.Messages;
using NTon.TLB;
using TLBUInt16 = NTon.Base.TLB.Integers.UInt16;

namespace NTon.Wallets.HighloadV2.TLB;

public record MsgInner : TLBSchema, IDeserializableTLBSchema<MsgInner>
{
    public uint SubWalletId { get; init; }
    public ulong QueryId { get; init; }
    public required QueriesDict Queries { get; init; }

    /// <inheritdoc/>
    public MsgInner() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public MsgInner(ref CellSlice slice) : base(ref slice)
    {
        SubWalletId = slice.LoadUInt32();
        QueryId = slice.LoadUInt64();
        Queries = new(ref slice);
    }
    public override int GetPayloadSize() => 97;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt32(SubWalletId);
        builder.StoreUInt64(QueryId);
        builder.StoreSchema(Queries);
    }
    public static MsgInner Deserialize(ref CellSlice slice) => new(ref slice);
    public class QueriesDict : HashMapE<TLBUInt16, Query>
    {
        /// <inheritdoc/>
        public QueriesDict() : base(TLBUInt16.BitsCount) { }

        /// <inheritdoc/>
        public QueriesDict(int capacity) : base(TLBUInt16.BitsCount, capacity) { }

        /// <inheritdoc/>
        public QueriesDict(ICollection<KeyValuePair<TLBUInt16, Query>> values)
            : base(values, TLBUInt16.BitsCount) { }

        /// <inheritdoc/>
        public QueriesDict(ref CellSlice slice) : base(ref slice, TLBUInt16.BitsCount) { }
    }
    public record Query : TLBSchema, IDeserializableTLBSchema<Query>
    {
        public MessageMode Mode { get; init; }
        public required MessageRelaxed Message { get; init; }

        /// <inheritdoc/>
        public Query() { }

        /// <inheritdoc/>
        [SetsRequiredMembers]
        public Query(ref CellSlice slice)
        {
            Mode = (MessageMode)slice.LoadUInt8();
            Message = slice.LoadRef<MessageRelaxed>();
        }
        public override int GetPayloadSize() => 8;
        public override void Serialize(ref CellBuilder builder)
        {
            builder.StoreUInt8((byte)Mode);
            builder.StoreRefSchema(Message);
        }
        static Query IDeserializableTLBSchema<Query>.Deserialize(ref CellSlice slice) => new(ref slice);
    }
}