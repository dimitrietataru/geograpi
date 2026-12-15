namespace Ace.Geograpi.Domain.Symbols;

public static class Constraints
{
    public const int ContinentCodeMaxLength = 2;
    public const int ContinentNameMaxLength = 100;
    public const int ContinentGoogleIdMaxLength = 100;

    public const int CountryCodeMaxLength = 2;
    public const int CountryCodeA3MaxLength = 3;
    public const int CountryNameMaxLength = 100;
    public const int CountryNameOfficialMaxLength = 100;
    public const int CountryGoogleIdMaxLength = 100;

    public const int CityCodeMaxLength = 5;
    public const int CityNameMaxLength = 200;
    public const int CityNameLocalMaxLength = 200;
    public const int CityGoogleIdMaxLength = 100;

    public const int RegionCodeMaxLength = 10;
    public const int RegionNameMaxLength = 200;
    public const int RegionGoogleIdMaxLength = 100;

    public const int PlaceCodeMaxLength = 16;
    public const int PlaceNameMaxLength = 200;
    public const int PlaceAddressMaxLength = 200;
    public const int PlaceGoogleIdMaxLength = 100;
}
