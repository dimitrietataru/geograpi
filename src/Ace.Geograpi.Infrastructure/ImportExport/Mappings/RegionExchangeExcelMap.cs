using Ace.Geograpi.Domain.ImportExport.Dtos;
using CatNip.Infrastructure.ImportExport.Mappings;

namespace Ace.Geograpi.Infrastructure.ImportExport.Mappings;

internal sealed class RegionExchangeExcelMap : AceExcelMap<RegionExchangeDto>
{
    internal static RegionExchangeExcelMap Instance => new();

    public sealed override RegionExchangeDto Map(IXLRow row, IReadOnlyDictionary<string, int> headers)
    {
        return new()
        {
            RowNumber = row.RowNumber(),
            CountryCode = row.Cell(headers["Country"]).GetString().Trim(),
            CapitalCityCode = row.Cell(headers["Capital"]).GetString().Trim(),
            Code = row.Cell(headers["Code"]).GetString().Trim(),
            CodeShort = row.Cell(headers["Short Code"]).GetString().Trim(),
            Name = row.Cell(headers["Name"]).GetString().Trim(),
            NameLocal = row.Cell(headers["Local Name"]).GetString().Trim(),
            NameLong = row.Cell(headers["Long Name"]).GetString().Trim(),
            Area = row.Cell(headers["Area"]).GetValue<double>(),
            Population = row.Cell(headers["Population"]).GetValue<int>(),
            GoogleId = row.Cell(headers["Google Id"]).GetString().Trim(),
            PointLat = row.Cell(headers["PointLat"]).GetValue<decimal>(),
            PointLng = row.Cell(headers["PointLng"]).GetValue<decimal>()
        };
    }
}
