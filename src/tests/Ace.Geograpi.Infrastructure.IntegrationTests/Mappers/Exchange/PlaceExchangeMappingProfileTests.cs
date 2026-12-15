using Ace.Geograpi.Domain.ImportExport.Dtos;
using Ace.Geograpi.Infrastructure.Data.Entities;
using Ace.Geograpi.Infrastructure.IntegrationTests.Fakers;
using Ace.Geograpi.Infrastructure.Mappers.Exchange;

namespace Ace.Geograpi.Infrastructure.IntegrationTests.Mappers.Exchange;

public sealed class PlaceExchangeMappingProfileTests
    : BaseOneWayProfileTests<PlaceExchangeMappingProfile, PlaceExchangeDto, PlaceEntity>
{
    private readonly FakeExchange fakeExchange = new();

    protected sealed override Func<PlaceExchangeDto> Left => fakeExchange.Of<PlaceExchangeDto>;

    protected sealed override Action<PlaceExchangeDto, PlaceEntity>? LeftToRightAssertions =>
        (dto, entity) =>
        {
            entity.Id.Should().Be(default);
            entity.CountryId.Should().Be(default, because: "CountryId is set on Import.");
            entity.Code.Should().Be(dto.Code);
            entity.Name.Should().Be(dto.Name);
            entity.NameDisplay.Should().Be(dto.NameDisplay);
            entity.Address.Should().Be(dto.Address);
            entity.GoogleId.Should().Be(dto.GoogleId);
            entity.PointLat.Should().Be(dto.PointLat);
            entity.PointLng.Should().Be(dto.PointLng);
            entity.Altitude.Should().Be(dto.Altitude);
            entity.Rating.Should().Be(dto.Rating);
            entity.RatingCount.Should().Be(dto.RatingCount);
            entity.GlobalRating.Should().Be(Math.Round(dto.GlobalRating, 3, MidpointRounding.AwayFromZero), because: "GlobalRating is rounded to 3 decimals.");
            entity.LocalRating.Should().Be(Math.Round(dto.LocalRating, 3, MidpointRounding.AwayFromZero), because: "LocalRating is rounded to 3 decimals.");
            entity.Type.Should().Be(dto.DetermineType());
            entity.Category.Should().Be(dto.Category);
            entity.Feature.Should().Be(dto.DetermineFeature());
            entity.Country.Should().BeNull(because: "Country is not mapped.");
        };

    protected sealed override IEnumerable<Type> RelatedMappingProfiles => [];

    [Fact]
    public sealed override void GivenMapFromLeftToRightWhenSourceIsNullThenHandlesGracefully()
    {
        base.GivenMapFromLeftToRightWhenSourceIsNullThenHandlesGracefully();
    }

    [Fact]
    public sealed override void GivenMapFromLeftToRightWhenSourceIsNotNullThenMapsData()
    {
        base.GivenMapFromLeftToRightWhenSourceIsNotNullThenMapsData();
    }

    [Fact]
    public sealed override void GivenMapFromRightToLeftWhenMappingIsNotConfiguredThenThrowsException()
    {
        base.GivenMapFromRightToLeftWhenMappingIsNotConfiguredThenThrowsException();
    }
}
