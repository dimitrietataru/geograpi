using Ace.Geograpi.Domain.Symbols;
using Ace.Geograpi.Infrastructure.Data.Configurations.Symbols;
using Ace.Geograpi.Infrastructure.Data.Entities;
using CatNip.Infrastructure.Data.Configurations;

namespace Ace.Geograpi.Infrastructure.Data.Configurations;

internal sealed class RegionConfiguration : AceEntityConfiguration<RegionEntity, int>
{
    public static RegionConfiguration Instance => new();

    protected sealed override string TableName => TableNames.Region;
    protected sealed override string? TableSchema => TableSchemas.Default;

    protected sealed override void ConfigureKeys(EntityTypeBuilder<RegionEntity> builder)
    {
        base.ConfigureKeys(builder);

        builder
            .Property(r => r.CountryId)
            .IsRequired();

        builder
            .Property(r => r.CapitalCityId)
            .IsRequired(false);
    }

    protected sealed override void ConfigureRelationships(EntityTypeBuilder<RegionEntity> builder)
    {
        base.ConfigureRelationships(builder);

        builder
            .HasOne(r => r.Country)
            .WithMany(c => c.Regions)
            .HasForeignKey(r => r.CountryId);

        builder
            .HasOne(r => r.CapitalCity)
            .WithMany()
            .HasForeignKey(r => r.CapitalCityId)
            .OnDelete(DeleteBehavior.SetNull);
    }

    protected sealed override void ConfigureColumns(EntityTypeBuilder<RegionEntity> builder)
    {
        base.ConfigureColumns(builder);

        builder
            .Property(r => r.Code)
            .IsRequired()
            .HasMaxLength(Constraints.RegionCodeMaxLength);

        builder
            .Property(r => r.CodeShort)
            .IsRequired()
            .HasMaxLength(Constraints.RegionCodeMaxLength);

        builder
            .Property(r => r.Name)
            .IsRequired()
            .HasMaxLength(Constraints.RegionNameMaxLength);

        builder
            .Property(r => r.NameLocal)
            .IsRequired()
            .HasMaxLength(Constraints.RegionNameMaxLength);

        builder
            .Property(r => r.NameLong)
            .IsRequired()
            .HasMaxLength(Constraints.RegionNameMaxLength);

        builder
            .Property(r => r.Area)
            .IsRequired()
            .HasPrecision(10, 2)
            .HasDefaultValue(0);

        builder
            .Property(r => r.Population)
            .IsRequired()
            .HasDefaultValue(0);

        builder
            .Property(r => r.GoogleId)
            .IsRequired()
            .HasMaxLength(Constraints.RegionGoogleIdMaxLength)
            .HasDefaultValue(string.Empty);

        builder
            .Property(r => r.PointLat)
            .IsRequired()
            .HasPrecision(11, 8)
            .HasDefaultValue(0);

        builder
            .Property(r => r.PointLng)
            .IsRequired()
            .HasPrecision(11, 8)
            .HasDefaultValue(0);
    }

    protected sealed override void ConfigureIndexes(EntityTypeBuilder<RegionEntity> builder)
    {
        base.ConfigureIndexes(builder);

        builder
            .HasIndex(r => r.Code)
            .IsUnique()
            .HasDatabaseName("ix_app_regions_code");
    }
}
