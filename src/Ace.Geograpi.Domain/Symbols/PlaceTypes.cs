using System;

namespace Ace.Geograpi.Domain.Symbols;

[Flags]
public enum PlaceTypes
{
    None = 0,
    Culture = 1 << 0,
    Nature = 1 << 1,
    Urban = 1 << 2,
    Leisure = 1 << 3
}
