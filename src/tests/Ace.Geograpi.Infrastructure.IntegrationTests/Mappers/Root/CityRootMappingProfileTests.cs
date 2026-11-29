using Ace.Geograpi.Domain.Models.Root;
using Ace.Geograpi.Infrastructure.Data.Entities;
using Ace.Geograpi.Infrastructure.IntegrationTests.Fakers;
using Ace.Geograpi.Infrastructure.Mappers.Base;
using Ace.Geograpi.Infrastructure.Mappers.Root;

namespace Ace.Geograpi.Infrastructure.IntegrationTests.Mappers.Root;

public sealed class CityRootMappingProfileTests
    : BaseOneWayProfileTests<CityRootMappingProfile, CityEntity, CityRootModel>
{
    private readonly FakeEntity fakeEntity = new();

    protected sealed override Func<CityEntity> Left => fakeEntity.Of<CityEntity>;

    protected sealed override Action<CityEntity, CityRootModel>? LeftToRightAssertions =>
        (entity, model) =>
        {
            model.Id.Should().Be(entity.Id);
            model.CountryId.Should().Be(entity.CountryId);
            model.Code.Should().Be(entity.Code);
            model.Name.Should().Be(entity.Name);
            model.NameLocal.Should().Be(entity.NameLocal);
            model.Population.Should().Be(entity.Population);
            model.GoogleId.Should().Be(entity.GoogleId);
            model.PointLat.Should().Be(entity.PointLat);
            model.PointLng.Should().Be(entity.PointLng);
            model.Type.Should().Be(entity.Type);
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
