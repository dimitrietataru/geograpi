using Ace.Geograpi.Application.Services;
using Ace.Geograpi.Domain.ImportExport.Dtos;
using Ace.Geograpi.Domain.Models;
using Ace.Geograpi.Domain.Models.Root;
using Ace.Geograpi.Domain.QueryFilters;
using Ace.Geograpi.Domain.Repositories;
using CatNip.Application.Test.XUnit.Services;
using CatNip.Domain.ImportExport.Csv;
using CatNip.Domain.ImportExport.Excel;

namespace Ace.Geograpi.Application.Tests.Services;

public sealed class PlaceServiceTests
    : AceServiceTests<
        PlaceService,
        IPlaceRepository,
        PlaceModel,
        int,
        PlaceRootModel,
        PlaceQueryFilter,
        PlaceExchangeDto>
{
    private readonly PlaceService placeService;
    private readonly Mock<IPlaceRepository> placeRepositoryMock;
    private readonly Mock<ICsvConverter> csvConverter;
    private readonly Mock<IExcelConverter> excelConverter;

    public PlaceServiceTests()
    {
        placeRepositoryMock = new Mock<IPlaceRepository>();
        csvConverter = new Mock<ICsvConverter>();
        excelConverter = new Mock<IExcelConverter>();

        placeService = new PlaceService(
            placeRepositoryMock.Object,
            csvConverter.Object,
            excelConverter.Object);
    }

    protected sealed override PlaceService Service => placeService;
    protected sealed override Mock<IPlaceRepository> RepositoryMock => placeRepositoryMock;
    protected sealed override Mock<ICsvConverter> CsvConverterMock => csvConverter;
    protected sealed override Mock<IExcelConverter> ExcelConverterMock => excelConverter;
}
