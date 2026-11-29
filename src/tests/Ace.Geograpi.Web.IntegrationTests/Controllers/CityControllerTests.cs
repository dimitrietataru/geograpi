using Ace.Geograpi.Domain.Models;
using Ace.Geograpi.Domain.Models.Root;
using Ace.Geograpi.Domain.QueryFilters;
using CatNip.Presentation.IntegrationTest.XUnit.Controllers;

namespace Ace.Geograpi.Web.IntegrationTests.Controllers;

public sealed class CityControllerTests
    : AceControllerIntegrationTests<CityModel, int, CityRootModel, CityQueryFilter>,
    IClassFixture<WebIntegrationTestFactory>
{
    private readonly HttpClient geograpiClient;

    public CityControllerTests(WebIntegrationTestFactory webAppFactory)
    {
        geograpiClient = webAppFactory.CreateClient();
    }

    protected sealed override HttpClient HttpClient => geograpiClient;
    protected sealed override string Endpoint => "api/v1/cities";
}
