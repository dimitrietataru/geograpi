using Ace.Geograpi.Domain.Symbols;
using CatNip.Domain.Models;

namespace Ace.Geograpi.Domain.Models;

public sealed class PlaceModel : AceModel<int>
{
    public int CountryId { get; set; }

    /// <summary>
    /// Place code.
    /// </summary>
    /// <remarks>Example: <i>8GQ79G5V+X3</i></remarks>
    public string Code { get; set; } = default!;

    /// <summary>
    /// Place name.
    /// </summary>
    /// <remarks>Example: <i>King Mihai I Park</i></remarks>
    public string Name { get; set; } = default!;

    /// <summary>
    /// Place display name.
    /// </summary>
    /// <remarks>Example: <i>"King Mihai I" Park</i></remarks>
    public string NameDisplay { get; set; } = default!;

    /// <summary>
    /// Place address.
    /// </summary>
    /// <remarks>Example: <i>Aleea Peleșului 2, 106100 Sinaia, Romania</i></remarks>
    public string Address { get; set; } = default!;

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
    /// Place altitude.
    /// </summary>
    public decimal Altitude { get; set; }

    /// <summary>
    /// Place rating.
    /// </summary>
    public decimal Rating { get; set; }

    /// <summary>
    /// Place ratings (count).
    /// </summary>
    public int RatingCount { get; set; }

    /// <summary>
    /// Place Global rating (0 - 100).
    /// </summary>
    public decimal GlobalRating { get; set; }

    /// <summary>
    /// Place Local rating (0 - 100).
    /// </summary>
    public decimal LocalRating { get; set; }

    /// <summary>
    /// Place type.
    /// </summary>
    /// <remarks>Example: <i>1</i> (Culture)</remarks>
    public PlaceTypes Type { get; set; }

    /// <summary>
    /// Place category.
    /// </summary>
    /// <remarks>Example: <i>101</i> (Castle)</remarks>
    public PlaceCategories Category { get; set; }

    /// <summary>
    /// Place feature.
    /// </summary>
    /// <remarks>Example: <i>1</i> (Landmark)</remarks>
    public PlaceFeature Feature { get; set; }
}
