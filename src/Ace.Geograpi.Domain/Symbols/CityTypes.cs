using System;

namespace Ace.Geograpi.Domain.Symbols;

[Flags]
public enum CityTypes
{
    None = 0,
    Capital = 1 << 0,
    CapitalAlt = 1 << 1,
    RegionCapital = 1 << 2
}
