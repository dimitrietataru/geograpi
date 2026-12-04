using Ace.Geograpi.Domain.ImportExport.Dtos;
using Ace.Geograpi.Infrastructure.Data.Entities;

namespace Ace.Geograpi.Infrastructure.Mappers.Exchange;

public sealed class RegionExchangeMappingProfile : OneWayProfile<RegionExchangeDto, RegionEntity>
{
    public sealed override void ConfigureLeftToRightMapping()
    {
        CreateMap<RegionExchangeDto, RegionEntity>()
            .IgnoreAllPropertiesWithAnInaccessibleSetter()
            .ForMember(
                entity => entity.Id,
                options => options.Ignore())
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
