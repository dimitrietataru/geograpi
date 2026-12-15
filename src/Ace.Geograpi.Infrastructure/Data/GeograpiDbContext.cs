using Ace.Geograpi.Infrastructure.Data.Configurations;
using Ace.Geograpi.Infrastructure.Data.Entities;

namespace Ace.Geograpi.Infrastructure.Data;

internal sealed class GeograpiDbContext : DbContext
{
    public GeograpiDbContext(DbContextOptions options)
        : base(options)
    {
    }

    public DbSet<ContinentEntity> Continents { get; set; } = default!;
    public DbSet<CountryEntity> Countries { get; set; } = default!;
    public DbSet<CityEntity> Cities { get; set; } = default!;
    public DbSet<RegionEntity> Regions { get; set; } = default!;
    public DbSet<PlaceEntity> Places { get; set; } = default!;

    protected sealed override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
    }

    protected sealed override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ////modelBuilder.ApplyConfigurationsFromAssembly(typeof(IInfrastructureMarker).Assembly);

        modelBuilder.ApplyConfiguration(ContinentConfiguration.Instance);
        modelBuilder.ApplyConfiguration(CountryConfiguration.Instance);
        modelBuilder.ApplyConfiguration(CityConfiguration.Instance);
        modelBuilder.ApplyConfiguration(RegionConfiguration.Instance);
        modelBuilder.ApplyConfiguration(PlaceConfiguration.Instance);
    }
}
