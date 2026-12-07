namespace NTon.FEC;

public abstract partial class TransfersCollection<TValue, TArg>
    where TValue : IDisposable
{
    private sealed class Bucket
    {
        public readonly Lock SyncRoot = new();

        private volatile Node? _head;
        public TValue? FindValue(Hash key)
        {
            Node? current = _head;
            int hashCode = key.GetHashCode();

            while (current is not null)
            {
                if (current.HashCode == hashCode && current.Key.Equals(key))
                    return current.Value;

                current = current.Next;
            }

            return default;
        }
        public void AddValue(Hash key, TValue value, DateTime expireAt)
            => _head = new(key, value, expireAt, _head);
        public TValue? RemoveValue(Hash key)
        {
            Node? prev = null;
            Node? current = _head;
            int hashCode = key.GetHashCode();

            while (current is not null)
            {
                if (current.HashCode == hashCode && current.Key.Equals(key))
                {
                    if (prev is not null)
                        prev.Next = current.Next;
                    else
                        _head = current.Next;

                    return current.Value;
                }

                prev = current;
                current = current.Next;
            }

            return default;
        }
        public int RemoveExpired(DateTime expireAt)
        {
            int removedCount = 0;
            Node? prev = null;
            Node? current = _head;

            while (current is not null)
            {
                if (current.ExpireAt < expireAt)
                {
                    removedCount++;
                    current.Value.Dispose();

                    Node? nextNotToRemove = current.Next;

                    while (nextNotToRemove is not null && nextNotToRemove.ExpireAt < expireAt)
                    {
                        removedCount++;
                        nextNotToRemove.Value.Dispose();
                        nextNotToRemove = nextNotToRemove.Next;
                    }

                    if (prev is not null)
                        prev.Next = nextNotToRemove;
                    else
                        _head = nextNotToRemove;

                    current = nextNotToRemove;
                }
                else
                {
                    prev = current;
                    current = current.Next;
                }
            }

            return removedCount;
        }
    }
}