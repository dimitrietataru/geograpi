using Ace.Geograpi.Domain.ImportExport.Dtos;
using Ace.Geograpi.Domain.Models;
using Ace.Geograpi.Domain.Models.Root;
using Ace.Geograpi.Domain.QueryFilters;
using Ace.Geograpi.Domain.Services;
using Ace.Geograpi.Web.Controllers;
using CatNip.Presentation.Test.XUnit.Controllers;

namespace Ace.Geograpi.Web.Tests.Controllers;

public sealed class RegionControllerTests
    : AceControllerTests<
        RegionController,
        IRegionService,
        RegionModel,
        int,
        RegionRootModel,
        RegionQueryFilter,
        RegionExchangeDto>
{
    private readonly RegionController regionController;
    private readonly Mock<IRegionService> regionServiceMock;

    public RegionControllerTests()
    {
        regionServiceMock = new Mock<IRegionService>();

        regionController = new RegionController(regionServiceMock.Object);
    }

    protected sealed override RegionController Controller => regionController;
    protected sealed override Mock<IRegionService> ServiceMock => regionServiceMock;
}
