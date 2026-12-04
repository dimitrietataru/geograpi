using Ace.Geograpi.Domain.Models.Root;
using Ace.Geograpi.Infrastructure.Data.Entities;
using Ace.Geograpi.Infrastructure.IntegrationTests.Fakers;
using Ace.Geograpi.Infrastructure.Mappers.Base;
using Ace.Geograpi.Infrastructure.Mappers.Root;

namespace Ace.Geograpi.Infrastructure.IntegrationTests.Mappers.Root;

public sealed class RegionRootMappingProfileTests
    : BaseOneWayProfileTests<RegionRootMappingProfile, RegionEntity, RegionRootModel>
{
    private readonly FakeEntity fakeEntity = new();

    protected sealed override Func<RegionEntity> Left => fakeEntity.Of<RegionEntity>;

    protected sealed override Action<RegionEntity, RegionRootModel>? LeftToRightAssertions =>
        (entity, model) =>
        {
            model.Id.Should().Be(entity.Id);
            model.CountryId.Should().Be(entity.CountryId);
            model.CapitalCityId.Should().Be(entity.CapitalCityId);
            model.Code.Should().Be(entity.Code);
            model.CodeShort.Should().Be(entity.CodeShort);
            model.Name.Should().Be(entity.Name);
            model.NameLocal.Should().Be(entity.NameLocal);
            model.NameLong.Should().Be(entity.NameLong);
            model.Area.Should().Be(entity.Area);
            model.Population.Should().Be(entity.Population);
            model.GoogleId.Should().Be(entity.GoogleId);
            model.PointLat.Should().Be(entity.PointLat);
            model.PointLng.Should().Be(entity.PointLng);
        };

    protected sealed override IEnumerable<Type> RelatedMappingProfiles =>
        [typeof(CrudMappingProfile)];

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
}
