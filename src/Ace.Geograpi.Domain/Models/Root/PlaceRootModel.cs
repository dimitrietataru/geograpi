using Ace.Geograpi.Domain.Symbols;
using CatNip.Domain.Models;

namespace Ace.Geograpi.Domain.Models.Root;

public sealed class PlaceRootModel : CrudModel<int>
{
    public int CountryId { get; set; }

    public string Code { get; set; } = default!;

    public string Name { get; set; } = default!;
    public string NameDisplay { get; set; } = default!;
    public string Address { get; set; } = default!;

    public string GoogleId { get; set; } = default!;
    public decimal PointLat { get; set; }
    public decimal PointLng { get; set; }
    public decimal Altitude { get; set; }

    public decimal GlobalRating { get; set; }
    public decimal LocalRating { get; set; }

    public PlaceTypes Type { get; set; }
    public PlaceCategories Category { get; set; }
    public PlaceFeature Feature { get; set; }
}
