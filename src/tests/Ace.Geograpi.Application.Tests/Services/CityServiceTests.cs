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

public sealed class CityServiceTests
    : AceServiceTests<
        CityService,
        ICityRepository,
        CityModel,
        int,
        CityRootModel,
        CityQueryFilter,
        CityExchangeDto>
{
    private readonly CityService cityService;
    private readonly Mock<ICityRepository> cityRepositoryMock;
    private readonly Mock<ICsvConverter> csvConverter;
    private readonly Mock<IExcelConverter> excelConverter;

    public CityServiceTests()
    {
        cityRepositoryMock = new Mock<ICityRepository>();
        csvConverter = new Mock<ICsvConverter>();
        excelConverter = new Mock<IExcelConverter>();

        cityService = new CityService(
            cityRepositoryMock.Object,
            csvConverter.Object,
            excelConverter.Object);
    }

    protected sealed override CityService Service => cityService;
    protected sealed override Mock<ICityRepository> RepositoryMock => cityRepositoryMock;
    protected sealed override Mock<ICsvConverter> CsvConverterMock => csvConverter;
    protected sealed override Mock<IExcelConverter> ExcelConverterMock => excelConverter;
}
