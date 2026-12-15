using Ace.Geograpi.Domain.Symbols;
using Ace.Geograpi.Infrastructure.Data.Configurations.Symbols;
using Ace.Geograpi.Infrastructure.Data.Entities;
using CatNip.Infrastructure.Data.Configurations;

namespace Ace.Geograpi.Infrastructure.Data.Configurations;

internal sealed class PlaceConfiguration : AceEntityConfiguration<PlaceEntity, int>
{
    public static PlaceConfiguration Instance => new();

    protected sealed override string TableName => TableNames.Place;
    protected sealed override string? TableSchema => TableSchemas.Default;

    protected sealed override void ConfigureKeys(EntityTypeBuilder<PlaceEntity> builder)
    {
        base.ConfigureKeys(builder);

        builder
            .Property(p => p.CountryId)
            .IsRequired();
    }

    protected sealed override void ConfigureRelationships(EntityTypeBuilder<PlaceEntity> builder)
    {
        base.ConfigureRelationships(builder);

        builder
            .HasOne(p => p.Country)
            .WithMany(c => c.Places)
            .HasForeignKey(p => p.CountryId);
    }

    protected sealed override void ConfigureColumns(EntityTypeBuilder<PlaceEntity> builder)
    {
        base.ConfigureColumns(builder);

        builder
            .Property(p => p.Code)
            .IsRequired()
            .HasMaxLength(Constraints.PlaceCodeMaxLength);

        builder
            .Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(Constraints.PlaceNameMaxLength);

        builder
            .Property(p => p.NameDisplay)
            .IsRequired()
            .HasMaxLength(Constraints.PlaceNameMaxLength);

        builder
            .Property(p => p.Address)
            .IsRequired()
            .HasMaxLength(Constraints.PlaceAddressMaxLength)
            .HasDefaultValue(string.Empty);

        builder
            .Property(p => p.GoogleId)
            .IsRequired()
            .HasMaxLength(Constraints.PlaceGoogleIdMaxLength)
            .HasDefaultValue(string.Empty);

        builder
            .Property(p => p.PointLat)
            .IsRequired()
            .HasPrecision(11, 8)
            .HasDefaultValue(0);

        builder
            .Property(p => p.PointLng)
            .IsRequired()
            .HasPrecision(11, 8)
            .HasDefaultValue(0);

        builder
            .Property(p => p.Altitude)
            .IsRequired()
            .HasPrecision(8, 2)
            .HasDefaultValue(0);

        builder
            .Property(p => p.Rating)
            .IsRequired()
            .HasPrecision(2, 1)
            .HasDefaultValue(0);

        builder
            .Property(p => p.RatingCount)
            .IsRequired()
            .HasDefaultValue(0);

        builder
            .Property(p => p.GlobalRating)
            .IsRequired()
            .HasPrecision(6, 3)
            .HasDefaultValue(0);

        builder
            .Property(p => p.LocalRating)
            .IsRequired()
            .HasPrecision(6, 3)
            .HasDefaultValue(0);

        builder
            .Property(p => p.Type)
            .IsRequired()
            .HasDefaultValue(PlaceTypes.None);

        builder
            .Property(p => p.Category)
            .IsRequired()
            .HasDefaultValue(PlaceCategories.None);

        builder
            .Property(p => p.Feature)
            .IsRequired()
            .HasDefaultValue(PlaceFeature.None);
    }

    protected sealed override void ConfigureIndexes(EntityTypeBuilder<PlaceEntity> builder)
    {
        base.ConfigureIndexes(builder);

        builder
            .HasIndex(p => p.Code)
            .IsUnique()
            .HasDatabaseName("ix_app_places_code");
    }
}
