using Ace.Geograpi.Domain.Symbols;
using CatNip.Domain.ImportExport.Csv;
using CatNip.Domain.ImportExport.Excel;

namespace Ace.Geograpi.Domain.ImportExport.Dtos;

[DebuggerDisplay("({RowNumber}. {Code}) {Name}")]
public sealed class CityExchangeDto : ICsvMappable, IExcelMappable
{
    public int RowNumber { get; set; }

    public string CountryCode { get; set; } = default!;

    public string Code { get; set; } = default!;

    public string Name { get; set; } = default!;
    public string NameLocal { get; set; } = default!;

    public int Population { get; set; }

    public string GoogleId { get; set; } = default!;
    public decimal PointLat { get; set; }
    public decimal PointLng { get; set; }

    public bool IsCapital { get; set; }
    public bool IsCapitalAlt { get; set; }
    public bool IsRegionCapital { get; set; }

    public CityTypes DetermineType()
    {
        return (IsCapital ? CityTypes.Capital : CityTypes.None)
            | (IsCapitalAlt ? CityTypes.CapitalAlt : CityTypes.None)
            | (IsRegionCapital ? CityTypes.RegionCapital : CityTypes.None);
    }
}
