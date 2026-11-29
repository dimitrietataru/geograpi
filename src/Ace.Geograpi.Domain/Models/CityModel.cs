using Ace.Geograpi.Domain.Symbols;
using CatNip.Domain.Models;

namespace Ace.Geograpi.Domain.Models;

public sealed class CityModel : AceModel<int>
{
    public int CountryId { get; set; }

    /// <summary>
    /// UN/LOCODE.
    /// </summary>
    /// <remarks>Example: Rome is <i>ITROM</i></remarks>
    public string Code { get; set; } = default!;

    /// <summary>
    /// City name (EN).
    /// </summary>
    /// <remarks>Example: <i>Rome</i></remarks>
    public string Name { get; set; } = default!;

    /// <summary>
    /// City local name.
    /// </summary>
    /// <remarks>Example: <i>Roma</i></remarks>
    public string NameLocal { get; set; } = default!;

    /// <summary>
    /// City population.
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

    /// <summary>
    /// City type.
    /// </summary>
    /// <remarks>Example: <i>5</i> (Capital,RegionCapital)</remarks>
    public CityTypes Type { get; set; }
}
