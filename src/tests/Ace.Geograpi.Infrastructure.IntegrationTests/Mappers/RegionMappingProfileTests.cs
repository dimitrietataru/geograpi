using Ace.Geograpi.Domain.Models;
using Ace.Geograpi.Infrastructure.Data.Entities;
using Ace.Geograpi.Infrastructure.IntegrationTests.Fakers;
using Ace.Geograpi.Infrastructure.Mappers;
using Ace.Geograpi.Infrastructure.Mappers.Base;

namespace Ace.Geograpi.Infrastructure.IntegrationTests.Mappers;

public sealed class RegionMappingProfileTests
    : BaseTwoWayProfileTests<RegionMappingProfile, RegionEntity, RegionModel>
{
    private readonly FakeEntity fakeEntity = new();
    private readonly FakeModel fakeModel = new();

    protected sealed override Func<RegionEntity> Left => fakeEntity.Of<RegionEntity>;
    protected sealed override Func<RegionModel> Right => fakeModel.Of<RegionModel>;

    protected sealed override Action<RegionEntity, RegionModel>? LeftToRightAssertions =>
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

            model.CreatedAt.Should().Be(entity.CreatedAt);
            model.CreatedBy.Should().Be(entity.CreatedBy);
            model.UpdatedAt.Should().Be(entity.UpdatedAt);
            model.UpdatedBy.Should().Be(entity.UpdatedBy);
            model.IsDeleted.Should().Be(entity.IsDeleted);
            model.DeletedAt.Should().Be(entity.DeletedAt);
            model.DeletedBy.Should().Be(entity.DeletedBy);
        };

    protected sealed override Action<RegionModel, RegionEntity>? RightToLeftAssertions =>
        (model, entity) =>
        {
            entity.Id.Should().Be(default, because: "Id is ignored.");
            entity.CountryId.Should().Be(model.CountryId);
            entity.CapitalCityId.Should().Be(model.CapitalCityId);
            entity.Code.Should().Be(model.Code);
            entity.CodeShort.Should().Be(model.CodeShort);
            entity.Name.Should().Be(model.Name);
            entity.NameLocal.Should().Be(model.NameLocal);
            entity.NameLong.Should().Be(model.NameLong);
            entity.Area.Should().Be(model.Area);
            entity.Population.Should().Be(model.Population);
            entity.GoogleId.Should().Be(model.GoogleId);
            entity.PointLat.Should().Be(model.PointLat);
            entity.PointLng.Should().Be(model.PointLng);
            entity.Country.Should().BeNull(because: "Country is not mapped.");
            entity.CapitalCity.Should().BeNull(because: "CapitalCity is not mapped.");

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
