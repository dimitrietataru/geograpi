using Ace.Geograpi.Domain.ImportExport.Dtos;
using Ace.Geograpi.Infrastructure.Data.Entities;
using Ace.Geograpi.Infrastructure.IntegrationTests.Fakers;
using Ace.Geograpi.Infrastructure.Mappers.Exchange;

namespace Ace.Geograpi.Infrastructure.IntegrationTests.Mappers.Exchange;

public sealed class CityExchangeMappingProfileTests
    : BaseOneWayProfileTests<CityExchangeMappingProfile, CityExchangeDto, CityEntity>
{
    private readonly FakeExchange fakeExchange = new();

    protected sealed override Func<CityExchangeDto> Left => fakeExchange.Of<CityExchangeDto>;

    protected sealed override Action<CityExchangeDto, CityEntity>? LeftToRightAssertions =>
        (dto, entity) =>
        {
            entity.Id.Should().Be(default);
            entity.CountryId.Should().Be(default, because: "CountryId is set by the repository.");
            entity.Code.Should().Be(dto.Code);
            entity.Name.Should().Be(dto.Name);
            entity.NameLocal.Should().Be(dto.NameLocal);
            entity.Population.Should().Be(dto.Population);
            entity.GoogleId.Should().Be(dto.GoogleId);
            entity.PointLat.Should().Be(dto.PointLat);
            entity.PointLng.Should().Be(dto.PointLng);
            entity.Type.Should().Be(dto.DetermineType());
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
