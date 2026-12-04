using Ace.Geograpi.Domain.Models;
using Ace.Geograpi.Infrastructure.Data.Entities;

namespace Ace.Geograpi.Infrastructure.Mappers;

public sealed class RegionMappingProfile : TwoWayProfile<RegionEntity, RegionModel>
{
    public sealed override void ConfigureLeftToRightMapping()
    {
        CreateMap<RegionEntity, RegionModel>()
            .IgnoreAllPropertiesWithAnInaccessibleSetter()
            .ForMember(
                model => model.CountryId,
                options => options.MapFrom(entity => entity.CountryId))
            .ForMember(
                model => model.CapitalCityId,
                options => options.MapFrom(entity => entity.CapitalCityId))
            .ForMember(
                model => model.Code,
                options => options.MapFrom(entity => entity.Code))
            .ForMember(
                model => model.CodeShort,
                options => options.MapFrom(entity => entity.CodeShort))
            .ForMember(
                model => model.Name,
                options => options.MapFrom(entity => entity.Name))
            .ForMember(
                model => model.NameLocal,
                options => options.MapFrom(entity => entity.NameLocal))
            .ForMember(
                model => model.NameLong,
                options => options.MapFrom(entity => entity.NameLong))
            .ForMember(
                model => model.Area,
                options => options.MapFrom(entity => entity.Area))
            .ForMember(
                model => model.Population,
                options => options.MapFrom(entity => entity.Population))
            .ForMember(
                model => model.GoogleId,
                options => options.MapFrom(entity => entity.GoogleId))
            .ForMember(
                model => model.PointLat,
                options => options.MapFrom(entity => entity.PointLat))
            .ForMember(
                model => model.PointLng,
                options => options.MapFrom(entity => entity.PointLng));
    }

    public sealed override void ConfigureRightToLeftMapping()
    {
        CreateMap<RegionModel, RegionEntity>()
            .IgnoreAllPropertiesWithAnInaccessibleSetter()
            .ForMember(
                entity => entity.CountryId,
                options => options.MapFrom(model => model.CountryId))
            .ForMember(
                entity => entity.CapitalCityId,
                options => options.MapFrom(model => model.CapitalCityId))
            .ForMember(
                entity => entity.Code,
                options => options.MapFrom(model => model.Code))
            .ForMember(
                entity => entity.CodeShort,
                options => options.MapFrom(model => model.CodeShort))
            .ForMember(
                entity => entity.Name,
                options => options.MapFrom(model => model.Name))
            .ForMember(
                entity => entity.NameLocal,
                options => options.MapFrom(model => model.NameLocal))
            .ForMember(
                entity => entity.NameLong,
                options => options.MapFrom(model => model.NameLong))
            .ForMember(
                entity => entity.Area,
                options => options.MapFrom(model => model.Area))
            .ForMember(
                entity => entity.Population,
                options => options.MapFrom(model => model.Population))
            .ForMember(
                entity => entity.GoogleId,
                options => options.MapFrom(model => model.GoogleId))
            .ForMember(
                entity => entity.PointLat,
                options => options.MapFrom(model => model.PointLat))
            .ForMember(
                entity => entity.PointLng,
                options => options.MapFrom(model => model.PointLng))
            .ForMember(
                entity => entity.Country,
                options => options.Ignore())
            .ForMember(
                entity => entity.CapitalCity,
                options => options.Ignore());
    }
}
