namespace Maza.Domain.ValueObjects;

public sealed record Address(
    string Country,
    string City,
    string District,
    string Street,
    string Building,
    string? Landmark,
    string? PostalCode);

public sealed record GeoPoint(double Latitude, double Longitude);
