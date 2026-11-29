using Ace.Geograpi.Domain.Symbols;
using Ace.Geograpi.Infrastructure.Data.Configurations.Symbols;
using Ace.Geograpi.Infrastructure.Data.Entities;
using CatNip.Infrastructure.Data.Configurations;

namespace Ace.Geograpi.Infrastructure.Data.Configurations;

internal sealed class CityConfiguration : AceEntityConfiguration<CityEntity, int>
{
    public static CityConfiguration Instance => new();

    protected sealed override string TableName => TableNames.City;
    protected sealed override string? TableSchema => TableSchemas.Default;

    protected sealed override void ConfigureKeys(EntityTypeBuilder<CityEntity> builder)
    {
        base.ConfigureKeys(builder);

        builder
            .Property(c => c.CountryId)
            .IsRequired();
    }

    protected sealed override void ConfigureRelationships(EntityTypeBuilder<CityEntity> builder)
    {
        base.ConfigureRelationships(builder);

        builder
            .HasOne(c => c.Country)
            .WithMany(c => c.Cities)
            .HasForeignKey(c => c.CountryId);
    }

    protected sealed override void ConfigureColumns(EntityTypeBuilder<CityEntity> builder)
    {
        base.ConfigureColumns(builder);

        builder
            .Property(c => c.Code)
            .IsRequired()
            .HasMaxLength(Constraints.CityCodeMaxLength);

        builder
            .Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(Constraints.CityNameMaxLength);

        builder
            .Property(c => c.NameLocal)
            .IsRequired()
            .HasMaxLength(Constraints.CityNameLocalMaxLength)
            .HasDefaultValue(string.Empty);

        builder
            .Property(c => c.Population)
            .IsRequired()
            .HasDefaultValue(0);

        builder
            .Property(c => c.GoogleId)
            .IsRequired()
            .HasMaxLength(Constraints.CityGoogleIdMaxLength)
            .HasDefaultValue(string.Empty);

        builder
            .Property(c => c.PointLat)
            .IsRequired()
            .HasPrecision(11, 8)
            .HasDefaultValue(0);

        builder
            .Property(c => c.PointLng)
            .IsRequired()
            .HasPrecision(11, 8)
            .HasDefaultValue(0);

        builder
            .Property(c => c.Type)
            .IsRequired()
            .HasDefaultValue(CityTypes.None);
    }

    protected sealed override void ConfigureIndexes(EntityTypeBuilder<CityEntity> builder)
    {
        base.ConfigureIndexes(builder);

        builder
            .HasIndex(c => c.Code)
            .IsUnique()
            .HasDatabaseName("IX_Cities_Code");
    }
}
