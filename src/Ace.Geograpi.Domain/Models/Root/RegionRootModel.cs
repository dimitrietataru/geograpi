using CatNip.Domain.Models;

namespace Ace.Geograpi.Domain.Models.Root;

public sealed class RegionRootModel : CrudModel<int>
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

    public string GoogleId { get; set; } = default!;
    public decimal PointLat { get; set; }
    public decimal PointLng { get; set; }
}
