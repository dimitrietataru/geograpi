using Ace.Geograpi.Domain.ImportExport.Dtos;
using Ace.Geograpi.Domain.Models;
using Ace.Geograpi.Domain.Models.Root;
using Ace.Geograpi.Domain.QueryFilters;
using Ace.Geograpi.Domain.Repositories;
using Ace.Geograpi.Domain.Services;
using CatNip.Application.Services;
using CatNip.Domain.ImportExport;
using CatNip.Domain.ImportExport.Csv;
using CatNip.Domain.ImportExport.Excel;
using CatNip.Domain.Query;

namespace Ace.Geograpi.Application.Services;

public sealed class CityService
    : AceService<ICityRepository, CityModel, int, CityRootModel, CityQueryFilter, CityExchangeDto>, ICityService
{
    public CityService(ICityRepository repository, ICsvConverter csvConverter, IExcelConverter excelConverter)
        : base(repository, csvConverter, excelConverter)
    {
    }

    public sealed override async Task<QueryResponse<CityRootModel>> GetAsync(
        QueryRequest<CityQueryFilter> request, CancellationToken cancellation = default)
    {
        var result = await base.GetAsync(request, cancellation);

        return result;
    }

    public sealed override async Task<int> CountAsync(
        CityQueryFilter filter, CancellationToken cancellation = default)
    {
        int count = await base.CountAsync(filter, cancellation);

        return count;
    }

    public sealed override async Task<bool> ExistsAsync(
        CityQueryFilter filter, CancellationToken cancellation = default)
    {
        bool exists = await base.ExistsAsync(filter, cancellation);

        return exists;
    }

    public sealed override async Task<CityModel> GetByIdAsync(
        int id, CancellationToken cancellation = default)
    {
        var city = await base.GetByIdAsync(id, cancellation);

        return city;
    }

    public sealed override async Task<bool> ExistsAsync(
        int id, CancellationToken cancellation = default)
    {
        bool exists = await base.ExistsAsync(id, cancellation);

        return exists;
    }

    public sealed override async Task<IEnumerable<CityModel>> GetAllAsync(
        CancellationToken cancellation = default)
    {
        var cities = await base.GetAllAsync(cancellation);

        return cities;
    }

    public sealed override async Task<int> CountAsync(
        CancellationToken cancellation = default)
    {
        int count = await base.CountAsync(cancellation);

        return count;
    }

    public sealed override async Task<CityModel> CreateAsync(
        CityModel model, CancellationToken cancellation = default)
    {
        var city = await base.CreateAsync(model, cancellation);

        return city;
    }

    public sealed override async Task UpdateAsync(
        int id, CityModel model, CancellationToken cancellation = default)
    {
        await base.UpdateAsync(id, model, cancellation);
    }

    public sealed override async Task DeleteAsync(
        int id, CancellationToken cancellation = default)
    {
        await base.DeleteAsync(id, cancellation);
    }

    public sealed override async Task<ImportResponse> ImportCsvAsync(
        ImportRequest request, CancellationToken cancellation = default)
    {
        return await base.ImportCsvAsync(request, cancellation);
    }

    public sealed override async Task<ImportResponse> ImportExcelAsync(
        ImportRequest request, CancellationToken cancellation = default)
    {
        return await base.ImportExcelAsync(request, cancellation);
    }
}
