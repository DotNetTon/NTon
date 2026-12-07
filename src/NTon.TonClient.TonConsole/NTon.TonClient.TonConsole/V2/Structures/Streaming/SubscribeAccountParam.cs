using System.Text;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

public readonly record struct SubscribeAccountParam
{
    public IAddress Address { get; init; }
    public IEnumerable<string>? OpCodes { get; init; }
    public IEnumerable<uint>? UIntOpCodes
    {
        get => _uintOpCodes;
        init
        {
            _uintOpCodes = value;
            OpCodes = value?.Select(x => $"0x{x.ToHex()}");
        }
    }

    private readonly IEnumerable<uint>? _uintOpCodes;
    internal string Serialize()
    {
        StringBuilder sb = new();
        sb.Append(Address.ToFriendlyString());

        if (OpCodes is not null)
        {
            sb.Append(";operations=");
            sb.AppendJoin(',', OpCodes);
        }

        return sb.ToString();
    }
    public bool Equals(SubscribeAccountParam other)
        => Address.AddressEquals(other.Address) && EqualsOtherParams(other);
    public bool EqualsOtherParams(SubscribeAccountParam other)
    {
        if (OpCodes is not null)
            return other.OpCodes is not null && OpCodes.SequenceEqual(other.OpCodes);

        return other.OpCodes is null;
    }
    public override int GetHashCode() => Address.GetHashCode();
}