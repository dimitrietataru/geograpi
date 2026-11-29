using Ace.Geograpi.Domain.ImportExport.Dtos;
using Ace.Geograpi.Domain.Models;
using Ace.Geograpi.Domain.Models.Root;
using Ace.Geograpi.Domain.QueryFilters;
using Ace.Geograpi.Domain.Services;
using Ace.Geograpi.Web.Controllers;
using CatNip.Presentation.Test.XUnit.Controllers;

namespace Ace.Geograpi.Web.Tests.Controllers;

public sealed class CityControllerTests
    : AceControllerTests<
        CityController,
        ICityService,
        CityModel,
        int,
        CityRootModel,
        CityQueryFilter,
        CityExchangeDto>
{
    private readonly CityController cityController;
    private readonly Mock<ICityService> cityServiceMock;

    public CityControllerTests()
    {
        cityServiceMock = new Mock<ICityService>();

        cityController = new CityController(cityServiceMock.Object);
    }

    protected sealed override CityController Controller => cityController;
    protected sealed override Mock<ICityService> ServiceMock => cityServiceMock;
}
