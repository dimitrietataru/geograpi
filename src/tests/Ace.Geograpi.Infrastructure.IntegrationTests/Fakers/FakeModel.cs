using Ace.CSharp.DataFaker;
using Ace.Geograpi.Domain.Models;
using Ace.Geograpi.Domain.Symbols;
using Ace.Geograpi.Domain.Symbols.Data;
using Ace.Geograpi.Infrastructure.IntegrationTests.Fakers.Extensions;

namespace Ace.Geograpi.Infrastructure.IntegrationTests.Fakers;

internal sealed class FakeModel : AbstractDataFaker<FakeModel>
{
    private Faker<ContinentModel> FakeContinentModel =>
        new Faker<ContinentModel>(locale: LocaleCode)
            .ConfigureCrudModelId()
            .ConfigureAceModel()
            .RuleFor(
                continent => continent.Code,
                f => f.PickRandom(
                    ContinentCode.Africa,
                    ContinentCode.Antarctica,
                    ContinentCode.Asia,
                    ContinentCode.Europe,
                    ContinentCode.Oceania,
                    ContinentCode.NorthAmerica,
                    ContinentCode.SouthAmerica))
            .RuleFor(
                continent => continent.Name,
                f => f.PickRandom(
                    ContinentName.Africa,
                    ContinentName.Antarctica,
                    ContinentName.Asia,
                    ContinentName.Europe,
                    ContinentName.Oceania,
                    ContinentName.NorthAmerica,
                    ContinentName.SouthAmerica))
            .RuleFor(
                continent => continent.GoogleId,
                f => f.Random.String2(length: 32))
            .RuleFor(
                continent => continent.BoundaryN,
                f => f.Random.Decimal(min: -90, max: 90))
            .RuleFor(
                continent => continent.BoundaryS,
                f => f.Random.Decimal(min: -90, max: 90))
            .RuleFor(
                continent => continent.BoundaryE,
                f => f.Random.Decimal(min: -180, max: 180))
            .RuleFor(
                continent => continent.BoundaryW,
                f => f.Random.Decimal(min: -180, max: 180))
            .RuleFor(
                continent => continent.CenterLat,
                f => f.Random.Decimal(min: -90, max: 90))
            .RuleFor(
                continent => continent.CenterLng,
                f => f.Random.Decimal(min: -180, max: 180))
            .RuleFor(
                continent => continent.Countries,
                _ => FakeCountryModel.GenerateBetween(1, 3))
            .StrictMode(ensureRulesForAllProperties: false);

    private Faker<CountryModel> FakeCountryModel =>
        new Faker<CountryModel>(locale: LocaleCode)
            .ConfigureCrudModelId()
            .ConfigureAceModel()
            .RuleFor(
                country => country.ContinentId,
                f => f.Random.Int(min: 1))
            .RuleFor(
                country => country.Code,
                f => f.Random.String2(length: 2))
            .RuleFor(
                country => country.CodeA3,
                f => f.Random.String2(length: 3))
            .RuleFor(
                country => country.Name,
                f => f.Random.String2(length: 10))
            .RuleFor(
                country => country.NameOfficial,
                f => f.Random.String2(length: 20))
            .RuleFor(
                country => country.Area,
                f => Math.Round(f.Random.Double(min: 1, max: 1_000_000), 2))
            .RuleFor(
                country => country.Population,
                f => f.Random.Int(min: 10_000, max: 1_000_000_000))
            .RuleFor(
                country => country.GoogleId,
                f => f.Random.String2(length: 32))
            .RuleFor(
                country => country.BoundaryN,
                f => f.Random.Decimal(min: -90, max: 90))
            .RuleFor(
                country => country.BoundaryS,
                f => f.Random.Decimal(min: -90, max: 90))
            .RuleFor(
                country => country.BoundaryE,
                f => f.Random.Decimal(min: -180, max: 180))
            .RuleFor(
                country => country.BoundaryW,
                f => f.Random.Decimal(min: -180, max: 180))
            .RuleFor(
                country => country.CenterLat,
                f => f.Random.Decimal(min: -90, max: 90))
            .RuleFor(
                country => country.CenterLng,
                f => f.Random.Decimal(min: -180, max: 180))
            .StrictMode(ensureRulesForAllProperties: false);

    private Faker<CityModel> FakeCityModel =>
        new Faker<CityModel>(locale: LocaleCode)
            .ConfigureCrudModelId()
            .ConfigureAceModel()
            .RuleFor(
                city => city.CountryId,
                f => f.Random.Int(min: 1))
            .RuleFor(
                city => city.Code,
                f => f.Random.String2(length: 5))
            .RuleFor(
                city => city.Name,
                f => f.Random.String2(length: 10))
            .RuleFor(
                city => city.NameLocal,
                f => f.Random.String2(length: 10))
            .RuleFor(
                city => city.Population,
                f => f.Random.Int(min: 1_000, max: 40_000_000))
            .RuleFor(
                city => city.GoogleId,
                f => f.Random.String2(length: 32))
            .RuleFor(
                city => city.PointLat,
                f => f.Random.Decimal(min: -90, max: 90))
            .RuleFor(
                city => city.PointLng,
                f => f.Random.Decimal(min: -180, max: 180))
            .RuleFor(
                city => city.Type,
                f => f.PickRandom(
                    CityTypes.None,
                    CityTypes.Capital,
                    CityTypes.CapitalAlt,
                    CityTypes.RegionCapital,
                    CityTypes.Capital | CityTypes.RegionCapital,
                    CityTypes.CapitalAlt | CityTypes.RegionCapital))
            .StrictMode(ensureRulesForAllProperties: false);

    private Faker<RegionModel> FakeRegionModel =>
        new Faker<RegionModel>(locale: LocaleCode)
            .ConfigureCrudModelId()
            .ConfigureAceModel()
            .RuleFor(
                region => region.CountryId,
                f => f.Random.Int(min: 1))
            .RuleFor(
                region => region.CapitalCityId,
                f => f.Random.Bool(weight: 0.9F) ? f.Random.Int(min: 1) : null)
            .RuleFor(
                region => region.Code,
                f => f.Random.String2(length: 5))
            .RuleFor(
                region => region.CodeShort,
                f => f.Random.String2(length: 2))
            .RuleFor(
                region => region.Name,
                f => f.Random.String2(length: 10))
            .RuleFor(
                region => region.NameLocal,
                f => f.Random.String2(length: 10))
            .RuleFor(
                region => region.NameLong,
                f => f.Random.String2(length: 20))
            .RuleFor(
                region => region.Area,
                f => Math.Round(f.Random.Double(min: 1, max: 100_000), 2))
            .RuleFor(
                region => region.Population,
                f => f.Random.Int(min: 1_000, max: 40_000_000))
            .RuleFor(
                region => region.GoogleId,
                f => f.Random.String2(length: 32))
            .RuleFor(
                region => region.PointLat,
                f => f.Random.Decimal(min: -90, max: 90))
            .RuleFor(
                region => region.PointLng,
                f => f.Random.Decimal(min: -180, max: 180))
            .StrictMode(ensureRulesForAllProperties: false);

    private Faker<PlaceModel> FakePlaceModel =>
        new Faker<PlaceModel>(locale: LocaleCode)
            .ConfigureCrudModelId()
            .ConfigureAceModel()
            .RuleFor(
                place => place.CountryId,
                f => f.Random.Int(min: 1))
            .RuleFor(
                place => place.Code,
                f => f.Random.String2(length: 12))
            .RuleFor(
                place => place.Name,
                f => f.Random.String2(length: 10))
            .RuleFor(
                place => place.NameDisplay,
                f => f.Random.String2(length: 20))
            .RuleFor(
                place => place.Address,
                f => f.Random.String2(length: 30))
            .RuleFor(
                place => place.GoogleId,
                f => f.Random.String2(length: 32))
            .RuleFor(
                place => place.PointLat,
                f => f.Random.Decimal(min: -90, max: 90))
            .RuleFor(
                place => place.PointLng,
                f => f.Random.Decimal(min: -180, max: 180))
            .RuleFor(
                place => place.Altitude,
                f => Math.Round(f.Random.Decimal(min: -500, max: 8_000), 2))
            .RuleFor(
                place => place.Rating,
                f => Math.Round(f.Random.Decimal(min: 3, max: 5), 1))
            .RuleFor(
                place => place.RatingCount,
                f => f.Random.Int(min: 0, max: 1_000_000))
            .RuleFor(
                place => place.GlobalRating,
                f => Math.Round(f.Random.Decimal(min: 0, max: 100), 3))
            .RuleFor(
                place => place.LocalRating,
                f => Math.Round(f.Random.Decimal(min: 0, max: 100), 3))
            .RuleFor(
                place => place.Type,
                f => f.PickRandom<PlaceTypes>())
            .RuleFor(
                place => place.Category,
                f => f.PickRandom<PlaceCategories>())
            .RuleFor(
                place => place.Feature,
                f => f.PickRandom<PlaceFeature>())
            .StrictMode(ensureRulesForAllProperties: false);
}
