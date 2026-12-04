using CatNip.Infrastructure.Data.Entities;

namespace Ace.Geograpi.Infrastructure.Data.Entities;

public sealed class RegionEntity : AceEntity<int>
{
    public int CountryId { get; set; }
    public int? CapitalCityId { get; set; }

    public string Code { get; set; } = default!;
    public string CodeShort { get; set; } = default!;

    public string Name { get; set; } = default!;
    public string NameLocal { get; set; } = default!;
    public string NameLong { get; set; } = default!;

    public double Area { get; set; }
    public int Population { get; set; }

    public string GoogleId { get; set; } = string.Empty;
    public decimal PointLat { get; set; }
    public decimal PointLng { get; set; }

    public CountryEntity Country { get; set; } = default!;
    public CityEntity? CapitalCity { get; set; }
}
