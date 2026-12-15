using Ace.Geograpi.Infrastructure.Data;

namespace Ace.Geograpi.Web.IntegrationTests;

public sealed class WebIntegrationTestFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer dbContainer = new PostgreSqlBuilder("postgres:18.7")
        .WithDatabase("geograpi")
        .WithUsername("postgres")
        .WithPassword("postgres")
        .Build();

    public async ValueTask InitializeAsync()
    {
        await dbContainer.StartAsync();
    }

    public sealed override async ValueTask DisposeAsync()
    {
        await dbContainer.StopAsync();

        await base.DisposeAsync();
    }

    protected sealed override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(
            services =>
            {
                var descriptor = services
                    .SingleOrDefault(s => s.ServiceType == typeof(DbContextOptions<GeograpiDbContext>));

                if (descriptor is not null)
                {
                    services.Remove(descriptor);
                }

                services.AddDbContext<GeograpiDbContext>(options =>
                {
                    options
                        .UseNpgsql(
                            dbContainer.GetConnectionString(),
                            npgsqlOptions => npgsqlOptions.MigrationsAssembly("Ace.Geograpi.Infrastructure"))
                        .UseSnakeCaseNamingConvention();
                });
            });
    }
}
