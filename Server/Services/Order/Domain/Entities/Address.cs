namespace Order_main.Order.Domain;

public sealed class Address : IEquatable<Address>
{
    private Address()
    {
    }

    public Address(string city, string street, string postOffice)
    {
        City = RequireText(city, nameof(city));
        Street = RequireText(street, nameof(street));
        PostOffice = RequireText(postOffice, nameof(postOffice));
    }

    public string City { get; private set; } = string.Empty;
    public string Street { get; private set; } = string.Empty;
    public string PostOffice { get; private set; } = string.Empty;

    public bool Equals(Address? other) => other is not null
        && City == other.City
        && Street == other.Street
        && PostOffice == other.PostOffice;

    public override bool Equals(object? obj) => obj is Address other && Equals(other);

    public override int GetHashCode() => HashCode.Combine(City, Street, PostOffice);

    private static string RequireText(string value, string parameterName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, parameterName);
        return value.Trim();
    }
}
