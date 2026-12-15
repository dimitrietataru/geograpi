using Ace.Geograpi.Domain.ImportExport.Dtos;
using Ace.Geograpi.Infrastructure.Data.Entities;

namespace Ace.Geograpi.Infrastructure.Mappers.Exchange;

public sealed class PlaceExchangeMappingProfile : OneWayProfile<PlaceExchangeDto, PlaceEntity>
{
    public sealed override void ConfigureLeftToRightMapping()
    {
        CreateMap<PlaceExchangeDto, PlaceEntity>()
            .IgnoreAllPropertiesWithAnInaccessibleSetter()
            .ForMember(
                entity => entity.Id,
                options => options.Ignore())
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
                options => options.MapFrom(model => Math.Round(model.GlobalRating, 3, MidpointRounding.AwayFromZero)))
            .ForMember(
                entity => entity.LocalRating,
                options => options.MapFrom(model => Math.Round(model.LocalRating, 3, MidpointRounding.AwayFromZero)))
            .ForMember(
                entity => entity.Type,
                options => options.MapFrom(model => model.DetermineType()))
            .ForMember(
                entity => entity.Category,
                options => options.MapFrom(model => model.Category))
            .ForMember(
                entity => entity.Feature,
                options => options.MapFrom(model => model.DetermineFeature()))
            .ForMember(
                entity => entity.Country,
                options => options.Ignore());
    }
}
