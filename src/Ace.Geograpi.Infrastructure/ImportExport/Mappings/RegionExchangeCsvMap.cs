using Ace.Geograpi.Domain.ImportExport.Dtos;
using CatNip.Infrastructure.ImportExport.Mappings;

namespace Ace.Geograpi.Infrastructure.ImportExport.Mappings;

internal sealed class RegionExchangeCsvMap : AceCsvMap<RegionExchangeDto>
{
    public RegionExchangeCsvMap()
        : base()
    {
        Map(r => r.CountryCode).Name("Country");
        Map(r => r.CapitalCityCode).Name("Capital");

        Map(r => r.Code).Name("Code");
        Map(r => r.CodeShort).Name("Short Code");

        Map(r => r.Name).Name("Name");
        Map(r => r.NameLocal).Name("Local Name");
        Map(r => r.NameLong).Name("Long Name");

        Map(r => r.Area).Name("Area");
        Map(r => r.Population).Name("Population");

        Map(r => r.GoogleId).Name("Google Id");
        Map(r => r.PointLat).Name("PointLat");
        Map(r => r.PointLng).Name("PointLng");
    }
}
