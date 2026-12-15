using Ace.Geograpi.Domain.ImportExport.Dtos;
using Ace.Geograpi.Domain.Models;
using Ace.Geograpi.Domain.Models.Root;
using Ace.Geograpi.Domain.QueryFilters;
using Ace.Geograpi.Domain.Services;
using Ace.Geograpi.Web.Controllers;
using CatNip.Presentation.Test.XUnit.Controllers;

namespace Ace.Geograpi.Web.Tests.Controllers;

public sealed class PlaceControllerTests
    : AceControllerTests<
        PlaceController,
        IPlaceService,
        PlaceModel,
        int,
        PlaceRootModel,
        PlaceQueryFilter,
        PlaceExchangeDto>
{
    private readonly PlaceController placeController;
    private readonly Mock<IPlaceService> placeServiceMock;

    public PlaceControllerTests()
    {
        placeServiceMock = new Mock<IPlaceService>();

        placeController = new PlaceController(placeServiceMock.Object);
    }

    protected sealed override PlaceController Controller => placeController;
    protected sealed override Mock<IPlaceService> ServiceMock => placeServiceMock;
}
