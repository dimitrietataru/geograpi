using Ace.Geograpi.Domain.Symbols;
using CatNip.Domain.Query;

namespace Ace.Geograpi.Domain.QueryFilters;

public sealed class CityQueryFilter : QueryFilter<int>
{
    public string? Code { get; set; }
    public string? Name { get; set; }
    public CityTypes Type { get; set; }
    public ICollection<int> CountryIds { get; set; } = [];
}
