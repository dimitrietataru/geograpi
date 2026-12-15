using Ace.Geograpi.Domain.Symbols;
using CatNip.Domain.Query;

namespace Ace.Geograpi.Domain.QueryFilters;

public sealed class PlaceQueryFilter : QueryFilter<int>
{
    public string? Code { get; set; }
    public PlaceTypes Type { get; set; }
    public PlaceCategories Category { get; set; }
    public PlaceFeature Feature { get; set; }
    public ICollection<int> CountryIds { get; set; } = [];

    public decimal? North { get; set; }
    public decimal? South { get; set; }
    public decimal? West { get; set; }
    public decimal? East { get; set; }
}
