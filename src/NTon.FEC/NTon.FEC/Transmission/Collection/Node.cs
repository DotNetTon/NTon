namespace NTon.FEC;

public abstract partial class TransfersCollection<TValue, TArg>
    where TValue : IDisposable
{
    private sealed class Node(Hash key, TValue value, DateTime expireAt, Node? next)
    {
        public readonly Hash Key = key;
        public readonly int HashCode = key.GetHashCode();
        public readonly TValue Value = value;
        public readonly DateTime ExpireAt = expireAt;
        public volatile Node? Next = next;
    }
}