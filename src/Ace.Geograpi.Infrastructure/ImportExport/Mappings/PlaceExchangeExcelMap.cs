using Ace.Geograpi.Domain.Extensions;
using Ace.Geograpi.Domain.ImportExport.Dtos;
using CatNip.Infrastructure.ImportExport.Mappings;

namespace Ace.Geograpi.Infrastructure.ImportExport.Mappings;

internal sealed class PlaceExchangeExcelMap : AceExcelMap<PlaceExchangeDto>
{
    internal static PlaceExchangeExcelMap Instance => new();

    public sealed override PlaceExchangeDto Map(IXLRow row, IReadOnlyDictionary<string, int> headers)
    {
        return new()
        {
            RowNumber = row.RowNumber(),
            CountryCode = row.Cell(headers["Country"]).GetString().Trim(),
            Code = row.Cell(headers["Code"]).GetString().Trim(),
            Name = row.Cell(headers["Name"]).GetString().Trim(),
            NameDisplay = row.Cell(headers["Display Name"]).GetString().Trim(),
            Address = row.Cell(headers["Address"]).GetString().Trim(),
            GoogleId = row.Cell(headers["GoogleId"]).GetString().Trim(),
            PointLat = row.Cell(headers["PointLat"]).GetValue<decimal>(),
            PointLng = row.Cell(headers["PointLng"]).GetValue<decimal>(),
            Altitude = row.Cell(headers["Altitude"]).GetValue<decimal>(),
            Rating = row.Cell(headers["Rating"]).GetValue<decimal>(),
            RatingCount = row.Cell(headers["RatingCount"]).GetValue<int>(),
            GlobalRating = row.Cell(headers["GlobalRating"]).GetValue<decimal>(),
            LocalRating = row.Cell(headers["LocalRating"]).GetValue<decimal>(),
            IsCulture = !string.IsNullOrWhiteSpace(row.Cell(headers["Culture"]).GetString().Trim()),
            IsNature = !string.IsNullOrWhiteSpace(row.Cell(headers["Nature"]).GetString().Trim()),
            IsUrban = !string.IsNullOrWhiteSpace(row.Cell(headers["Urban"]).GetString().Trim()),
            IsLeisure = !string.IsNullOrWhiteSpace(row.Cell(headers["Leisure"]).GetString().Trim()),
            Category = row.Cell(headers["Category"]).GetString().Trim().ToCategory(),
            IsLandmark = !string.IsNullOrWhiteSpace(row.Cell(headers["Landmark"]).GetString().Trim()),
            IsUnesco = !string.IsNullOrWhiteSpace(row.Cell(headers["Unesco"]).GetString().Trim()),
            IsNationalPark = !string.IsNullOrWhiteSpace(row.Cell(headers["NP"]).GetString().Trim()),
            IsPeak = !string.IsNullOrWhiteSpace(row.Cell(headers["Peak"]).GetString().Trim()),
        };
    }
}
