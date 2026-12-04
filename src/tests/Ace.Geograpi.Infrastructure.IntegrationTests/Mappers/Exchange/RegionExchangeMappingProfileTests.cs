using Ace.Geograpi.Domain.ImportExport.Dtos;
using Ace.Geograpi.Infrastructure.Data.Entities;
using Ace.Geograpi.Infrastructure.IntegrationTests.Fakers;
using Ace.Geograpi.Infrastructure.Mappers.Exchange;

namespace Ace.Geograpi.Infrastructure.IntegrationTests.Mappers.Exchange;

public sealed class RegionExchangeMappingProfileTests
    : BaseOneWayProfileTests<RegionExchangeMappingProfile, RegionExchangeDto, RegionEntity>
{
    private readonly FakeExchange fakeExchange = new();

    protected sealed override Func<RegionExchangeDto> Left => fakeExchange.Of<RegionExchangeDto>;

    protected sealed override Action<RegionExchangeDto, RegionEntity>? LeftToRightAssertions =>
        (dto, entity) =>
        {
            entity.Id.Should().Be(default);
            entity.CountryId.Should().Be(default, because: "CountryId is set on Import.");
            entity.CapitalCityId.Should().BeNull(because: "CapitalCityId is set on Import.");
            entity.Code.Should().Be(dto.Code);
            entity.CodeShort.Should().Be(dto.CodeShort);
            entity.Name.Should().Be(dto.Name);
            entity.NameLocal.Should().Be(dto.NameLocal);
            entity.NameLong.Should().Be(dto.NameLong);
            entity.Area.Should().Be(dto.Area);
            entity.Population.Should().Be(dto.Population);
            entity.GoogleId.Should().Be(dto.GoogleId);
            entity.PointLat.Should().Be(dto.PointLat);
            entity.PointLng.Should().Be(dto.PointLng);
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
