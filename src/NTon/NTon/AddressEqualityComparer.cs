namespace NTon;

public class AddressEqualityComparer : EqualityComparer<IAddress?>
{
    public static AddressEqualityComparer Instance { get; } = new();
    public override bool Equals(IAddress? x, IAddress? y)
    {
        if (x is not null)
            return y is not null && x.AddressEquals(y);

        return y is null;
    }
    public override int GetHashCode(IAddress obj) => (int)obj.Workchain ^ obj.Address.GetHashCode();
}