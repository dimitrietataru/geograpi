using Ace.Geograpi.Domain.Models;
using Ace.Geograpi.Infrastructure.Data.Entities;

namespace Ace.Geograpi.Infrastructure.Mappers;

public sealed class CityMappingProfile : TwoWayProfile<CityEntity, CityModel>
{
    public sealed override void ConfigureLeftToRightMapping()
    {
        CreateMap<CityEntity, CityModel>()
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

    public sealed override void ConfigureRightToLeftMapping()
    {
        CreateMap<CityModel, CityEntity>()
            .IgnoreAllPropertiesWithAnInaccessibleSetter()
            .ForMember(
                entity => entity.CountryId,
                options => options.MapFrom(model => model.CountryId))
            .ForMember(
                entity => entity.Code,
                options => options.MapFrom(model => model.Code))
            .ForMember(
                entity => entity.Name,
                options => options.MapFrom(model => model.Name))
            .ForMember(
                entity => entity.NameLocal,
                options => options.MapFrom(model => model.NameLocal))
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
                entity => entity.Type,
                options => options.MapFrom(model => model.Type))
            .ForMember(
                entity => entity.Country,
                options => options.Ignore());
    }
}
