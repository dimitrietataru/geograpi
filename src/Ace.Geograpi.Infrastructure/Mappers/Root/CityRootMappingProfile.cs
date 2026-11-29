using Ace.Geograpi.Domain.Models.Root;
using Ace.Geograpi.Infrastructure.Data.Entities;

namespace Ace.Geograpi.Infrastructure.Mappers.Root;

public sealed class CityRootMappingProfile : OneWayProfile<CityEntity, CityRootModel>
{
    public sealed override void ConfigureLeftToRightMapping()
    {
        CreateMap<CityEntity, CityRootModel>()
            .IgnoreAllPropertiesWithAnInaccessibleSetter()
            .ForMember(
                model => model.CountryId,
                options => options.MapFrom(entity => entity.CountryId))
            .ForMember(
                model => model.Code,
                options => options.MapFrom(entity => entity.Code))
            .ForMember(
                model => model.Name,
                options => options.MapFrom(entity => entity.Name))
            .ForMember(
                model => model.NameLocal,
                options => options.MapFrom(entity => entity.NameLocal))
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
                options => options.MapFrom(entity => entity.PointLng))
            .ForMember(
                model => model.Type,
                options => options.MapFrom(entity => entity.Type));
    }
}
