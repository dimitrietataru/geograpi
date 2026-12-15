using Ace.Geograpi.Domain.Models.Root;
using Ace.Geograpi.Infrastructure.Data.Entities;
using Ace.Geograpi.Infrastructure.IntegrationTests.Fakers;
using Ace.Geograpi.Infrastructure.Mappers.Base;
using Ace.Geograpi.Infrastructure.Mappers.Root;

namespace Ace.Geograpi.Infrastructure.IntegrationTests.Mappers.Root;

public sealed class PlaceRootMappingProfileTests
    : BaseOneWayProfileTests<PlaceRootMappingProfile, PlaceEntity, PlaceRootModel>
{
    private readonly FakeEntity fakeEntity = new();

    protected sealed override Func<PlaceEntity> Left => fakeEntity.Of<PlaceEntity>;

    protected sealed override Action<PlaceEntity, PlaceRootModel>? LeftToRightAssertions =>
        (entity, model) =>
        {
            model.Id.Should().Be(entity.Id);
            model.CountryId.Should().Be(entity.CountryId);
            model.Code.Should().Be(entity.Code);
            model.Name.Should().Be(entity.Name);
            model.NameDisplay.Should().Be(entity.NameDisplay);
            model.Address.Should().Be(entity.Address);
            model.GoogleId.Should().Be(entity.GoogleId);
            model.PointLat.Should().Be(entity.PointLat);
            model.PointLng.Should().Be(entity.PointLng);
            model.Altitude.Should().Be(entity.Altitude);
            model.GlobalRating.Should().Be(entity.GlobalRating);
            model.LocalRating.Should().Be(entity.LocalRating);
            model.Type.Should().Be(entity.Type);
            model.Category.Should().Be(entity.Category);
            model.Feature.Should().Be(entity.Feature);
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
