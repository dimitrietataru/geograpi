using Ace.Geograpi.Domain.Models;
using Ace.Geograpi.Infrastructure.Data.Entities;

namespace Ace.Geograpi.Infrastructure.Mappers;

public sealed class PlaceMappingProfile : TwoWayProfile<PlaceEntity, PlaceModel>
{
    public sealed override void ConfigureLeftToRightMapping()
    {
        CreateMap<PlaceEntity, PlaceModel>()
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
                model => model.Rating,
                options => options.MapFrom(entity => entity.Rating))
            .ForMember(
                model => model.RatingCount,
                options => options.MapFrom(entity => entity.RatingCount))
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

    public sealed override void ConfigureRightToLeftMapping()
    {
        CreateMap<PlaceModel, PlaceEntity>()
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
                entity => entity.NameDisplay,
                options => options.MapFrom(model => model.NameDisplay))
            .ForMember(
                entity => entity.Address,
                options => options.MapFrom(model => model.Address))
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
                entity => entity.Altitude,
                options => options.MapFrom(model => model.Altitude))
            .ForMember(
                entity => entity.Rating,
                options => options.MapFrom(model => model.Rating))
            .ForMember(
                entity => entity.RatingCount,
                options => options.MapFrom(model => model.RatingCount))
            .ForMember(
                entity => entity.GlobalRating,
                options => options.MapFrom(model => model.GlobalRating))
            .ForMember(
                entity => entity.LocalRating,
                options => options.MapFrom(model => model.LocalRating))
            .ForMember(
                entity => entity.Type,
                options => options.MapFrom(model => model.Type))
            .ForMember(
                entity => entity.Category,
                options => options.MapFrom(model => model.Category))
            .ForMember(
                entity => entity.Feature,
                options => options.MapFrom(model => model.Feature))
            .ForMember(
                entity => entity.Country,
                options => options.Ignore());
    }
}
