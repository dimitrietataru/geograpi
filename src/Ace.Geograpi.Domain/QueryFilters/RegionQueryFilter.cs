using CatNip.Domain.Query;

namespace Ace.Geograpi.Domain.QueryFilters;

public sealed class RegionQueryFilter : QueryFilter<int>
{
    public string? Code { get; set; }
    public string? Name { get; set; }
    public ICollection<int> CountryIds { get; set; } = [];
}
