using Ace.Geograpi.Domain.Symbols;
using CatNip.Domain.Models;

namespace Ace.Geograpi.Domain.Models.Root;

public sealed class CityRootModel : CrudModel<int>
{
    public int CountryId { get; set; }

    public string Code { get; set; } = default!;

    public string Name { get; set; } = default!;
    public string NameLocal { get; set; } = default!;

    public int Population { get; set; }

    public string GoogleId { get; set; } = default!;
    public decimal PointLat { get; set; }
    public decimal PointLng { get; set; }

    public CityTypes Type { get; set; }
}
