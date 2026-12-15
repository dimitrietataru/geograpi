using Ace.Geograpi.Domain.Models;
using Ace.Geograpi.Domain.Models.Root;
using Ace.Geograpi.Domain.QueryFilters;
using CatNip.Presentation.IntegrationTest.XUnit.Controllers;

namespace Ace.Geograpi.Web.IntegrationTests.Controllers;

public sealed class PlaceControllerTests
    : AceControllerIntegrationTests<PlaceModel, int, PlaceRootModel, PlaceQueryFilter>,
    IClassFixture<WebIntegrationTestFactory>
{
    private readonly HttpClient geograpiClient;

    public PlaceControllerTests(WebIntegrationTestFactory webAppFactory)
    {
        geograpiClient = webAppFactory.CreateClient();
    }

    protected sealed override HttpClient HttpClient => geograpiClient;
    protected sealed override string Endpoint => "api/v1/places";

#pragma warning disable xUnit1004 // Test methods should not be skipped
    [Fact(Skip = "Disabled")]
#pragma warning restore xUnit1004 // Test methods should not be skipped
    public sealed override async Task GivenGetAllWhenDataExistsThenReturnsData()
    {
        await base.GivenGetAllWhenDataExistsThenReturnsData();
    }
}
