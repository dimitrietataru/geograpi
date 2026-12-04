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

public sealed class RegionServiceTests
    : AceServiceTests<
        RegionService,
        IRegionRepository,
        RegionModel,
        int,
        RegionRootModel,
        RegionQueryFilter,
        RegionExchangeDto>
{
    private readonly RegionService regionService;
    private readonly Mock<IRegionRepository> regionRepositoryMock;
    private readonly Mock<ICsvConverter> csvConverter;
    private readonly Mock<IExcelConverter> excelConverter;

    public RegionServiceTests()
    {
        regionRepositoryMock = new Mock<IRegionRepository>();
        csvConverter = new Mock<ICsvConverter>();
        excelConverter = new Mock<IExcelConverter>();

        regionService = new RegionService(
            regionRepositoryMock.Object,
            csvConverter.Object,
            excelConverter.Object);
    }

    protected sealed override RegionService Service => regionService;
    protected sealed override Mock<IRegionRepository> RepositoryMock => regionRepositoryMock;
    protected sealed override Mock<ICsvConverter> CsvConverterMock => csvConverter;
    protected sealed override Mock<IExcelConverter> ExcelConverterMock => excelConverter;
}
