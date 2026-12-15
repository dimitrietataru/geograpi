using CatNip.Infrastructure.Data.Entities;

namespace Ace.Geograpi.Infrastructure.Data.Entities;

public sealed class CountryEntity : AceEntity<int>
{
    public int ContinentId { get; set; }

    public string Code { get; set; } = default!;
    public string CodeA3 { get; set; } = default!;

    public string Name { get; set; } = default!;
    public string NameOfficial { get; set; } = default!;

    public double Area { get; set; }
    public int Population { get; set; }

    public string GoogleId { get; set; } = string.Empty;

    public decimal BoundaryN { get; set; }
    public decimal BoundaryS { get; set; }
    public decimal BoundaryE { get; set; }
    public decimal BoundaryW { get; set; }

    public decimal CenterLat { get; set; }
    public decimal CenterLng { get; set; }

    public ContinentEntity Continent { get; set; } = default!;
    public IEnumerable<CityEntity> Cities { get; set; } = new HashSet<CityEntity>();
    public IEnumerable<RegionEntity> Regions { get; set; } = new HashSet<RegionEntity>();
    public IEnumerable<PlaceEntity> Places { get; set; } = new HashSet<PlaceEntity>();
}
