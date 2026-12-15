using Ace.Geograpi.Domain.Models;
using Ace.Geograpi.Infrastructure.Data.Entities;
using Ace.Geograpi.Infrastructure.IntegrationTests.Fakers;
using Ace.Geograpi.Infrastructure.Mappers;
using Ace.Geograpi.Infrastructure.Mappers.Base;

namespace Ace.Geograpi.Infrastructure.IntegrationTests.Mappers;

public sealed class PlaceMappingProfileTests
    : BaseTwoWayProfileTests<PlaceMappingProfile, PlaceEntity, PlaceModel>
{
    private readonly FakeEntity fakeEntity = new();
    private readonly FakeModel fakeModel = new();

    protected sealed override Func<PlaceEntity> Left => fakeEntity.Of<PlaceEntity>;
    protected sealed override Func<PlaceModel> Right => fakeModel.Of<PlaceModel>;

    protected sealed override Action<PlaceEntity, PlaceModel>? LeftToRightAssertions =>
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
            model.Rating.Should().Be(entity.Rating);
            model.RatingCount.Should().Be(entity.RatingCount);
            model.GlobalRating.Should().Be(entity.GlobalRating);
            model.LocalRating.Should().Be(entity.LocalRating);
            model.Type.Should().Be(entity.Type);
            model.Category.Should().Be(entity.Category);
            model.Feature.Should().Be(entity.Feature);

            model.CreatedAt.Should().Be(entity.CreatedAt);
            model.CreatedBy.Should().Be(entity.CreatedBy);
            model.UpdatedAt.Should().Be(entity.UpdatedAt);
            model.UpdatedBy.Should().Be(entity.UpdatedBy);
            model.IsDeleted.Should().Be(entity.IsDeleted);
            model.DeletedAt.Should().Be(entity.DeletedAt);
            model.DeletedBy.Should().Be(entity.DeletedBy);
        };

    protected sealed override Action<PlaceModel, PlaceEntity>? RightToLeftAssertions =>
        (model, entity) =>
        {
            entity.Id.Should().Be(default, because: "Id is ignored.");
            entity.CountryId.Should().Be(model.CountryId);
            entity.Code.Should().Be(model.Code);
            entity.Name.Should().Be(model.Name);
            entity.NameDisplay.Should().Be(model.NameDisplay);
            entity.Address.Should().Be(model.Address);
            entity.GoogleId.Should().Be(model.GoogleId);
            entity.PointLat.Should().Be(model.PointLat);
            entity.PointLng.Should().Be(model.PointLng);
            entity.Altitude.Should().Be(model.Altitude);
            entity.Rating.Should().Be(model.Rating);
            entity.RatingCount.Should().Be(model.RatingCount);
            entity.GlobalRating.Should().Be(model.GlobalRating);
            entity.LocalRating.Should().Be(model.LocalRating);
            entity.Type.Should().Be(model.Type);
            entity.Category.Should().Be(model.Category);
            entity.Feature.Should().Be(model.Feature);
            entity.Country.Should().BeNull(because: "Country is not mapped.");

            entity.CreatedAt.Should().BeNull();
            entity.CreatedBy.Should().Be(default);
            entity.UpdatedAt.Should().BeNull();
            entity.UpdatedBy.Should().Be(default);
            entity.IsDeleted.Should().BeFalse();
            entity.DeletedAt.Should().BeNull();
            entity.DeletedBy.Should().Be(default);
        };

    protected sealed override IEnumerable<Type> RelatedMappingProfiles =>
        [typeof(CrudMappingProfile), typeof(AceMappingProfile)];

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
    public sealed override void GivenMapFromRightToLeftWhenSourceIsNullThenHandlesGracefully()
    {
        base.GivenMapFromRightToLeftWhenSourceIsNullThenHandlesGracefully();
    }

    [Fact]
    public sealed override void GivenMapFromRightToLeftWhenSourceIsNotNullThenMapsData()
    {
        base.GivenMapFromRightToLeftWhenSourceIsNotNullThenMapsData();
    }
}
