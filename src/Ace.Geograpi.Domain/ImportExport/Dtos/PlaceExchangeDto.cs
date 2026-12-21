using Ace.Geograpi.Domain.Symbols;
using CatNip.Domain.ImportExport.Csv;
using CatNip.Domain.ImportExport.Excel;

namespace Ace.Geograpi.Domain.ImportExport.Dtos;

[DebuggerDisplay("({RowNumber}. {Code}) {Name}")]
public sealed class PlaceExchangeDto : ICsvMappable, IExcelMappable
{
    public int RowNumber { get; set; }

    public string CountryCode { get; set; } = default!;

    public string Code { get; set; } = default!;

    public string Name { get; set; } = default!;
    public string NameDisplay { get; set; } = default!;
    public string Address { get; set; } = default!;

    public string GoogleId { get; set; } = default!;
    public decimal PointLat { get; set; }
    public decimal PointLng { get; set; }
    public decimal Altitude { get; set; }

    public decimal Rating { get; set; }
    public int RatingCount { get; set; }
    public decimal GlobalRating { get; set; }
    public decimal LocalRating { get; set; }

    public bool IsCulture { get; set; }
    public bool IsNature { get; set; }
    public bool IsUrban { get; set; }
    public bool IsLeisure { get; set; }

    public PlaceCategories Category { get; set; }

    public bool IsLandmark { get; set; }
    public bool IsUnesco { get; set; }
    public bool IsPeak { get; set; }
    public bool IsNationalPark { get; set; }

    public PlaceTypes DetermineType()
    {
        return (IsCulture ? PlaceTypes.Culture : PlaceTypes.None)
            | (IsNature ? PlaceTypes.Nature : PlaceTypes.None)
            | (IsUrban ? PlaceTypes.Urban : PlaceTypes.None)
            | (IsLeisure ? PlaceTypes.Leisure : PlaceTypes.None);
    }

    public PlaceFeature DetermineFeature()
    {
        return (IsLandmark ? PlaceFeature.Landmark : PlaceFeature.None)
            | (IsUnesco ? PlaceFeature.Unesco : PlaceFeature.None)
            | (IsPeak ? PlaceFeature.Peak : PlaceFeature.None)
            | (IsNationalPark ? PlaceFeature.NationalPark : PlaceFeature.None);
    }
}
