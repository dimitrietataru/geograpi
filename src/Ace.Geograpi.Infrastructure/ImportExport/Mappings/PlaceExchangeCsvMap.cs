using Ace.Geograpi.Domain.Extensions;
using Ace.Geograpi.Domain.ImportExport.Dtos;
using CatNip.Infrastructure.ImportExport.Mappings;

namespace Ace.Geograpi.Infrastructure.ImportExport.Mappings;

internal sealed class PlaceExchangeCsvMap : AceCsvMap<PlaceExchangeDto>
{
    public PlaceExchangeCsvMap()
        : base()
    {
        Map(p => p.CountryCode).Name("Country");

        Map(p => p.Code).Name("Code");

        Map(p => p.Name).Name("Name");
        Map(p => p.NameDisplay).Name("Display Name");
        Map(p => p.Address).Name("Address");

        Map(p => p.GoogleId).Name("GoogleId");
        Map(p => p.PointLat).Name("PointLat");
        Map(p => p.PointLng).Name("PointLng");
        Map(p => p.Altitude).Name("Altitude");

        Map(p => p.Rating).Name("Rating");
        Map(p => p.RatingCount).Name("RatingCount");
        Map(p => p.GlobalRating).Name("GlobalRating");
        Map(p => p.LocalRating).Name("LocalRating");

        Map(p => p.IsCulture).Convert(args => !string.IsNullOrWhiteSpace(args.Row.GetField("Culture")));
        Map(p => p.IsNature).Convert(args => !string.IsNullOrWhiteSpace(args.Row.GetField("Nature")));
        Map(p => p.IsUrban).Convert(args => !string.IsNullOrWhiteSpace(args.Row.GetField("Urban")));
        Map(p => p.IsLeisure).Convert(args => !string.IsNullOrWhiteSpace(args.Row.GetField("Leisure")));
        Map(p => p.Category).Convert(args => args.Row.GetField("Category").ToCategory());
        Map(p => p.IsLandmark).Convert(args => !string.IsNullOrWhiteSpace(args.Row.GetField("Landmark")));
        Map(p => p.IsUnesco).Convert(args => !string.IsNullOrWhiteSpace(args.Row.GetField("Unesco")));
        Map(p => p.IsNationalPark).Convert(args => !string.IsNullOrWhiteSpace(args.Row.GetField("NP")));
        Map(p => p.IsPeak).Convert(args => !string.IsNullOrWhiteSpace(args.Row.GetField("Peak")));
    }
}
