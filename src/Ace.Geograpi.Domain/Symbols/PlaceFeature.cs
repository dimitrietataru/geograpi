namespace Ace.Geograpi.Domain.Symbols;

[Flags]
public enum PlaceFeature
{
    None = 0,
    Landmark = 1 << 0,
    Unesco = 1 << 1,
    Peak = 1 << 2,
    NationalPark = 1 << 3
}
