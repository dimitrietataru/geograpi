using Ace.Geograpi.Domain.ImportExport.Dtos;
using Ace.Geograpi.Domain.Models;
using Ace.Geograpi.Domain.Models.Root;
using Ace.Geograpi.Domain.QueryFilters;
using Ace.Geograpi.Domain.Repositories;
using Ace.Geograpi.Infrastructure.Data;
using Ace.Geograpi.Infrastructure.Data.Entities;
using CatNip.Domain.ImportExport;
using CatNip.Domain.Query;
using CatNip.Domain.Query.Sorting;
using CatNip.Domain.Query.Sorting.Symbols;
using CatNip.Infrastructure.Repositories;
using DocumentFormat.OpenXml.Vml.Office;

namespace Ace.Geograpi.Infrastructure.Repositories;

internal sealed class RegionRepository
    : AceRepository<GeograpiDbContext, RegionEntity, RegionModel, int, RegionRootModel, RegionQueryFilter, RegionExchangeDto>, IRegionRepository
{
    public RegionRepository(GeograpiDbContext dbContext, IMapper mapper)
        : base(dbContext, mapper)
    {
    }

    public sealed override async Task<QueryResponse<RegionRootModel>> GetAsync(
        QueryRequest<RegionQueryFilter> request, CancellationToken cancellation = default)
    {
        var result = await base.GetAsync(request, cancellation);

        return result;
    }

    public sealed override async Task<int> CountAsync(
        RegionQueryFilter filter, CancellationToken cancellation = default)
    {
        int count = await base.CountAsync(filter, cancellation);

        return count;
    }

    public sealed override async Task<bool> ExistsAsync(
        RegionQueryFilter filter, CancellationToken cancellation = default)
    {
        bool exists = await base.ExistsAsync(filter, cancellation);

        return exists;
    }

    public sealed override async Task<RegionModel> GetByIdAsync(
        int id, CancellationToken cancellation = default)
    {
        var region = await base.GetByIdAsync(id, cancellation);

        return region;
    }

    public sealed override async Task<bool> ExistsAsync(
        int id, CancellationToken cancellation = default)
    {
        bool exists = await base.ExistsAsync(id, cancellation);

        return exists;
    }

    public sealed override async Task<IEnumerable<RegionModel>> GetAllAsync(
        CancellationToken cancellation = default)
    {
        var regions = await base.GetAllAsync(cancellation);

        return regions;
    }

    public sealed override async Task<int> CountAsync(
        CancellationToken cancellation = default)
    {
        int count = await base.CountAsync(cancellation);

        return count;
    }

    public sealed override async Task<RegionModel> CreateAsync(
        RegionModel model, CancellationToken cancellation = default)
    {
        var region = await base.CreateAsync(model, cancellation);

        return region;
    }

    public sealed override async Task UpdateAsync(
        int id, RegionModel model, CancellationToken cancellation = default)
    {
        await base.UpdateAsync(id, model, cancellation);
    }

    public sealed override async Task DeleteAsync(
        int id, CancellationToken cancellation = default)
    {
        await base.DeleteAsync(id, cancellation);
    }

    public sealed override async Task<ImportResponse> ImportAsync(
        ICollection<RegionExchangeDto> records, CancellationToken cancellation = default)
    {
        var countryCodes = records.Select(r => r.CountryCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToHashSet(StringComparer.Ordinal);
        var dbCountriesByCode = await DbContext
            .Countries
            .AsNoTracking()
            .Where(c => countryCodes.Contains(c.Code))
            .OrderBy(c => c.Code)
            .ToDictionaryAsync(k => k.Code, v => v.Id, cancellation);

        var unknownCountryErrors = records
            .Where(r => !dbCountriesByCode.ContainsKey(r.CountryCode))
            .Select(r =>
                new ImportDataIntegrityError
                {
                    RowNumber = r.RowNumber,
                    ErrorMessage = $"Unknown country '{r.CountryCode}'"
                })
            .ToList();
        if (unknownCountryErrors.Count > 0)
        {
            return ImportResponse.Failure(unknownCountryErrors);
        }

        var capitalCityCodes = records.Select(r => r.CapitalCityCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToHashSet(StringComparer.Ordinal);
        var dbCitiesByCode = await DbContext
            .Cities
            .AsNoTracking()
            .Where(c => capitalCityCodes.Contains(c.Code))
            .OrderBy(c => c.Code)
            .ToDictionaryAsync(k => k.Code, v => v.Id, cancellation);

        var unknownCapitalCityErrors = records
            .Where(r => !string.IsNullOrWhiteSpace(r.CapitalCityCode) && !dbCitiesByCode.ContainsKey(r.CapitalCityCode))
            .Select(r =>
                new ImportDataIntegrityError
                {
                    RowNumber = r.RowNumber,
                    ErrorMessage = $"Unknown capital city '{r.CapitalCityCode}'"
                });

        var duplicateCodeErrors = records
            .GroupBy(r => r.Code, StringComparer.Ordinal)
            .Where(g => g.Count() > 1)
            .SelectMany(g => g)
            .Select(r =>
                new ImportDataIntegrityError
                {
                    RowNumber = r.RowNumber,
                    ErrorMessage = $"Duplicate region code '{r.Code}'"
                });

        var errors = unknownCapitalCityErrors.Concat(duplicateCodeErrors).ToList();
        if (errors.Count > 0)
        {
            return ImportResponse.Failure(errors);
        }

        var regionCodes = records.Select(r => r.Code).ToHashSet(StringComparer.Ordinal);
        var dbRegions = await DbContext
            .Regions
            .AsTracking()
            .Where(r => regionCodes.Contains(r.Code))
            .ToListAsync(cancellation);

        var dbRegionsByCode = dbRegions.ToDictionary(r => r.Code, StringComparer.Ordinal);
        var regionsToAdd = records.Where(r => !dbRegionsByCode.ContainsKey(r.Code)).ToList();
        var regionsToUpdate = records.Where(r => dbRegionsByCode.ContainsKey(r.Code)).ToList();

        foreach (var entryToAdd in regionsToAdd)
        {
            var region = Mapper.Map<RegionEntity>(entryToAdd);
            region.CountryId = dbCountriesByCode[entryToAdd.CountryCode];
            region.CapitalCityId = string.IsNullOrWhiteSpace(entryToAdd.CapitalCityCode) ? null : dbCitiesByCode[entryToAdd.CapitalCityCode];
            DbContext.Regions.Add(region);
        }

        foreach (var entryToUpdate in regionsToUpdate)
        {
            var dbEntry = dbRegionsByCode[entryToUpdate.Code];

            Mapper.Map(entryToUpdate, dbEntry);
            dbEntry.CountryId = dbCountriesByCode[entryToUpdate.CountryCode];
            dbEntry.CapitalCityId = string.IsNullOrWhiteSpace(entryToUpdate.CapitalCityCode) ? null : dbCitiesByCode[entryToUpdate.CapitalCityCode];
        }

        await CommitAsync(cancellation);

        return ImportResponse.Success(records.Count, regionsToAdd.Count, regionsToUpdate.Count);
    }

    protected sealed override IQueryable<RegionEntity> BuildFilteringQuery(
        IQueryable<RegionEntity> query, RegionQueryFilter request)
    {
        if (request.Id != default)
        {
            query = query.Where(r => r.Id == request.Id);
        }

        if (request.Ids.Any())
        {
            query = query.Where(r => request.Ids.Contains(r.Id));
        }

        if (!string.IsNullOrWhiteSpace(request.Code))
        {
            query = query.Where(r => r.Code == request.Code);
        }

        if (!string.IsNullOrWhiteSpace(request.Name))
        {
            query = query.Where(r => r.Name == request.Name);
        }

        if (request.CountryIds.Count > 0)
        {
            query = query.Where(r => request.CountryIds.Contains(r.CountryId));
        }

        return query;
    }

    protected sealed override IQueryable<RegionEntity> BuildSortingQuery(
        IQueryable<RegionEntity> query, ISortingRequest sortingRequest)
    {
        query = base.BuildSortingQuery(query, sortingRequest);

        return (sortingRequest.SortBy, sortingRequest.SortDirection) switch
        {
            ("countryId", SortDirection.Ascending) => query.OrderBy(r => r.CountryId).ThenBy(r => r.Name),
            ("countryId", SortDirection.Descending) => query.OrderByDescending(r => r.CountryId).ThenByDescending(r => r.Name),
            ("code", SortDirection.Ascending) => query.OrderBy(r => r.Code),
            ("code", SortDirection.Descending) => query.OrderByDescending(r => r.Code),
            ("name", SortDirection.Ascending) => query.OrderBy(r => r.Name),
            ("name", SortDirection.Descending) => query.OrderByDescending(r => r.Name),
            ("area", SortDirection.Ascending) => query.OrderBy(r => r.Area).ThenBy(r => r.Name),
            ("area", SortDirection.Descending) => query.OrderByDescending(r => r.Area).ThenByDescending(r => r.Name),
            ("population", SortDirection.Ascending) => query.OrderBy(r => r.Population).ThenBy(r => r.Name),
            ("population", SortDirection.Descending) => query.OrderByDescending(r => r.Population).ThenByDescending(r => r.Name),
            _ => query
        };
    }

    protected sealed override IQueryable<RegionEntity> BuildIncludeQuery(
        IQueryable<RegionEntity> query)
    {
        return query.Include(r => r.Country).Include(r => r.CapitalCity);
    }

    protected sealed override IQueryable<RegionEntity> BuildDefaultSortingQuery(
        IQueryable<RegionEntity> query)
    {
        return query.OrderBy(r => r.Name);
    }
}
