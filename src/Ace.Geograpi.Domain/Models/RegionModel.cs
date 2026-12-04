using CatNip.Domain.Models;

namespace Ace.Geograpi.Domain.Models;

public sealed class RegionModel : AceModel<int>
{
    public int CountryId { get; set; }
    public int? CapitalCityId { get; set; }

    /// <summary>
    /// Region code (ISO 3166-2).
    /// </summary>
    /// <remarks>Example: <i>RO-BV</i></remarks>
    public string Code { get; set; } = default!;

    /// <summary>
    /// Region short code.
    /// </summary>
    /// <remarks>Example: <i>BV</i></remarks>
    public string CodeShort { get; set; } = default!;

    /// <summary>
    /// Region name.
    /// </summary>
    /// <remarks>Example: <i>Brasov</i></remarks>
    public string Name { get; set; } = default!;

    /// <summary>
    /// Region local name.
    /// </summary>
    /// <remarks>Example: <i>Brașov</i></remarks>
    public string NameLocal { get; set; } = default!;

    /// <summary>
    /// Region long name.
    /// </summary>
    /// <remarks>Example: <i>Brasov County</i></remarks>
    public string NameLong { get; set; } = default!;

    /// <summary>
    /// Region area.
    /// </summary>
    public double Area { get; set; }

    /// <summary>
    /// Region population.
    /// </summary>
    public int Population { get; set; }

    /// <summary>
    /// Google Place Id.
    /// </summary>
    public string GoogleId { get; set; } = default!;

    /// <summary>
    /// Point Latitude.
    /// </summary>
    public decimal PointLat { get; set; }

    /// <summary>
    /// Point Longitude.
    /// </summary>
    public decimal PointLng { get; set; }
}
