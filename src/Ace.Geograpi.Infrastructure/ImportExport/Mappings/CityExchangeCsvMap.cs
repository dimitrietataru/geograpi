using Ace.Geograpi.Domain.ImportExport.Dtos;
using CatNip.Infrastructure.ImportExport.Mappings;

namespace Ace.Geograpi.Infrastructure.ImportExport.Mappings;

internal sealed class CityExchangeCsvMap : AceCsvMap<CityExchangeDto>
{
    public CityExchangeCsvMap()
        : base()
    {
        Map(c => c.CountryCode).Name("Country");

        Map(c => c.Code).Name("Code");

        Map(c => c.Name).Name("Name");
        Map(c => c.NameLocal).Name("Local Name");

        Map(c => c.Population).Name("Population");

        Map(c => c.GoogleId).Name("Google Id");
        Map(c => c.PointLat).Name("PointLat");
        Map(c => c.PointLng).Name("PointLng");

        Map(c => c.IsCapital).Convert(args => !string.IsNullOrWhiteSpace(args.Row.GetField("Capital")));
        Map(c => c.IsCapitalAlt).Convert(args => !string.IsNullOrWhiteSpace(args.Row.GetField("CapitalAlt")));
        Map(c => c.IsRegionCapital).Convert(args => !string.IsNullOrWhiteSpace(args.Row.GetField("RegionCapital")));
    }
}
