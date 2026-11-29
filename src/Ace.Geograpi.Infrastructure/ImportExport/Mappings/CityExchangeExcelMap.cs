using Ace.Geograpi.Domain.ImportExport.Dtos;
using CatNip.Infrastructure.ImportExport.Mappings;

namespace Ace.Geograpi.Infrastructure.ImportExport.Mappings;

internal sealed class CityExchangeExcelMap : AceExcelMap<CityExchangeDto>
{
    internal static CityExchangeExcelMap Instance => new();

    public sealed override CityExchangeDto Map(IXLRow row, IReadOnlyDictionary<string, int> headers)
    {
        return new()
        {
            RowNumber = row.RowNumber(),
            CountryCode = row.Cell(headers["Country"]).GetString().Trim(),
            Code = row.Cell(headers["Code"]).GetString().Trim(),
            Name = row.Cell(headers["Name"]).GetString().Trim(),
            NameLocal = row.Cell(headers["Local Name"]).GetString().Trim(),
            Population = row.Cell(headers["Population"]).GetValue<int>(),
            GoogleId = row.Cell(headers["Google Id"]).GetString().Trim(),
            PointLat = row.Cell(headers["PointLat"]).GetValue<decimal>(),
            PointLng = row.Cell(headers["PointLng"]).GetValue<decimal>(),
            IsCapital = !string.IsNullOrWhiteSpace(row.Cell(headers["Capital"]).GetString().Trim()),
            IsCapitalAlt = !string.IsNullOrWhiteSpace(row.Cell(headers["CapitalAlt"]).GetString().Trim()),
            IsRegionCapital = !string.IsNullOrWhiteSpace(row.Cell(headers["RegionCapital"]).GetString().Trim())
        };
    }
}
