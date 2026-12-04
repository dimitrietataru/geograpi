using CatNip.Domain.ImportExport.Csv;
using CatNip.Domain.ImportExport.Excel;

namespace Ace.Geograpi.Domain.ImportExport.Dtos;

[DebuggerDisplay("({RowNumber}. {Code}) {Name}")]
public sealed class RegionExchangeDto : ICsvMappable, IExcelMappable
{
    public int RowNumber { get; set; }

    public string CountryCode { get; set; } = default!;
    public string CapitalCityCode { get; set; } = default!;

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
