using Ace.Geograpi.Domain.Symbols;
using CatNip.Infrastructure.Data.Entities;

namespace Ace.Geograpi.Infrastructure.Data.Entities;

public sealed class CityEntity : AceEntity<int>
{
    public int CountryId { get; set; }

    public string Code { get; set; } = default!;

    public string Name { get; set; } = default!;
    public string NameLocal { get; set; } = default!;

    public int Population { get; set; }

    public string GoogleId { get; set; } = string.Empty;
    public decimal PointLat { get; set; }
    public decimal PointLng { get; set; }

    public CityTypes Type { get; set; }

    public CountryEntity Country { get; set; } = default!;
}
