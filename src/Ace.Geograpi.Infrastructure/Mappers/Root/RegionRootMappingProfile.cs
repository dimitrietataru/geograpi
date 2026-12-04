using Ace.Geograpi.Domain.Models.Root;
using Ace.Geograpi.Infrastructure.Data.Entities;

namespace Ace.Geograpi.Infrastructure.Mappers.Root;

public sealed class RegionRootMappingProfile : OneWayProfile<RegionEntity, RegionRootModel>
{
    public sealed override void ConfigureLeftToRightMapping()
    {
        CreateMap<RegionEntity, RegionRootModel>()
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
}
