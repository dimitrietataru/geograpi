using Ace.Geograpi.Domain.Symbols;
using CatNip.Infrastructure.Data.Entities;

namespace Ace.Geograpi.Infrastructure.Data.Entities;

public sealed class PlaceEntity : AceEntity<int>
{
    public int CountryId { get; set; }

    public string Code { get; set; } = default!;

    public string Name { get; set; } = default!;
    public string NameDisplay { get; set; } = default!;
    public string Address { get; set; } = string.Empty;

    public string GoogleId { get; set; } = string.Empty;
    public decimal PointLat { get; set; }
    public decimal PointLng { get; set; }
    public decimal Altitude { get; set; }

    public decimal Rating { get; set; }
    public int RatingCount { get; set; }
    public decimal GlobalRating { get; set; }
    public decimal LocalRating { get; set; }

    public PlaceTypes Type { get; set; }
    public PlaceCategories Category { get; set; }
    public PlaceFeature Feature { get; set; }

    public CountryEntity Country { get; set; } = default!;
}
