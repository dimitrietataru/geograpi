using Ace.Geograpi.Domain.Models.Root;
using Ace.Geograpi.Infrastructure.Data.Entities;

namespace Ace.Geograpi.Infrastructure.Mappers.Root;

public sealed class PlaceRootMappingProfile : OneWayProfile<PlaceEntity, PlaceRootModel>
{
    public sealed override void ConfigureLeftToRightMapping()
    {
        CreateMap<PlaceEntity, PlaceRootModel>()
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
                model => model.NameDisplay,
                options => options.MapFrom(entity => entity.NameDisplay))
            .ForMember(
                model => model.Address,
                options => options.MapFrom(entity => entity.Address))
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
                model => model.Altitude,
                options => options.MapFrom(entity => entity.Altitude))
            .ForMember(
                model => model.GlobalRating,
                options => options.MapFrom(entity => entity.GlobalRating))
            .ForMember(
                model => model.LocalRating,
                options => options.MapFrom(entity => entity.LocalRating))
            .ForMember(
                model => model.Type,
                options => options.MapFrom(entity => entity.Type))
            .ForMember(
                model => model.Category,
                options => options.MapFrom(entity => entity.Category))
            .ForMember(
                model => model.Feature,
                options => options.MapFrom(entity => entity.Feature));
    }
}
