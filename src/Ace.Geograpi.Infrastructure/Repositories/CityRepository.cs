using Ace.Geograpi.Domain.ImportExport.Dtos;
using Ace.Geograpi.Domain.Models;
using Ace.Geograpi.Domain.Models.Root;
using Ace.Geograpi.Domain.QueryFilters;
using Ace.Geograpi.Domain.Repositories;
using Ace.Geograpi.Domain.Symbols;
using Ace.Geograpi.Infrastructure.Data;
using Ace.Geograpi.Infrastructure.Data.Entities;
using CatNip.Domain.ImportExport;
using CatNip.Domain.Query;
using CatNip.Domain.Query.Sorting;
using CatNip.Domain.Query.Sorting.Symbols;
using CatNip.Infrastructure.Repositories;

namespace Ace.Geograpi.Infrastructure.Repositories;

internal sealed class CityRepository
    : AceRepository<GeograpiDbContext, CityEntity, CityModel, int, CityRootModel, CityQueryFilter, CityExchangeDto>, ICityRepository
{
    public CityRepository(GeograpiDbContext dbContext, IMapper mapper)
        : base(dbContext, mapper)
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

    public sealed override async Task<ImportResponse> ImportAsync(
        ICollection<CityExchangeDto> records, CancellationToken cancellation = default)
    {
        var countryCodes = records.Select(c => c.CountryCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToHashSet(StringComparer.Ordinal);
        var dbCountriesByCode = await DbContext
            .Countries
            .AsNoTracking()
            .Where(c => countryCodes.Contains(c.Code))
            .OrderBy(c => c.Code)
            .ToDictionaryAsync(k => k.Code, v => v.Id, cancellation);

        var unknownCountryErrors = records
            .Where(c => !dbCountriesByCode.ContainsKey(c.CountryCode))
            .Select(c =>
                new ImportDataIntegrityError
                {
                    RowNumber = c.RowNumber,
                    ErrorMessage = $"Unknown country '{c.CountryCode}'"
                })
            .ToList();
        if (unknownCountryErrors.Count > 0)
        {
            return ImportResponse.Failure(unknownCountryErrors);
        }

        var capitalErrors = records
            .Where(c => c.IsCapital && c.IsCapitalAlt)
            .Select(c =>
                new ImportDataIntegrityError
                {
                    RowNumber = c.RowNumber,
                    ErrorMessage = $"City '{c.Code}' can't be both Capital and CapitalAlt"
                });

        var duplicateCodeErrors = records
            .GroupBy(c => c.Code, StringComparer.Ordinal)
            .Where(g => g.Count() > 1)
            .SelectMany(g => g)
            .Select(c =>
                new ImportDataIntegrityError
                {
                    RowNumber = c.RowNumber,
                    ErrorMessage = $"Duplicate city code '{c.Code}'"
                });

        var errors = capitalErrors.Concat(duplicateCodeErrors).ToList();
        if (errors.Count > 0)
        {
            return ImportResponse.Failure(errors);
        }

        var cityCodes = records.Select(c => c.Code).ToHashSet(StringComparer.Ordinal);
        var dbCities = await DbContext
            .Cities
            .AsTracking()
            .Where(c => cityCodes.Contains(c.Code))
            .ToListAsync(cancellation);

        var dbCitiesByCode = dbCities.ToDictionary(c => c.Code, StringComparer.Ordinal);
        var citiesToAdd = records.Where(c => !dbCitiesByCode.ContainsKey(c.Code)).ToList();
        var citiesToUpdate = records.Where(c => dbCitiesByCode.ContainsKey(c.Code)).ToList();

        foreach (var entryToAdd in citiesToAdd)
        {
            var city = Mapper.Map<CityEntity>(entryToAdd);
            city.CountryId = dbCountriesByCode[entryToAdd.CountryCode];
            DbContext.Cities.Add(city);
        }

        foreach (var entryToUpdate in citiesToUpdate)
        {
            var dbEntry = dbCitiesByCode[entryToUpdate.Code];

            Mapper.Map(entryToUpdate, dbEntry);
            dbEntry.CountryId = dbCountriesByCode[entryToUpdate.CountryCode];
        }

        await CommitAsync(cancellation);

        return ImportResponse.Success(records.Count, citiesToAdd.Count, citiesToUpdate.Count);
    }

    protected sealed override IQueryable<CityEntity> BuildFilteringQuery(
        IQueryable<CityEntity> query, CityQueryFilter request)
    {
        if (request.Id != default)
        {
            query = query.Where(c => c.Id == request.Id);
        }

        if (request.Ids.Any())
        {
            query = query.Where(c => request.Ids.Contains(c.Id));
        }

        if (!string.IsNullOrWhiteSpace(request.Code))
        {
            query = query.Where(c => c.Code == request.Code);
        }

        if (!string.IsNullOrWhiteSpace(request.Name))
        {
            query = query.Where(c => c.Name == request.Name);
        }

        if (request.Type != CityTypes.None)
        {
            query = query.Where(c => (c.Type & request.Type) != CityTypes.None);
        }

        if (request.CountryIds.Count > 0)
        {
            query = query.Where(c => request.CountryIds.Contains(c.CountryId));
        }

        return query;
    }

    protected sealed override IQueryable<CityEntity> BuildSortingQuery(
        IQueryable<CityEntity> query, ISortingRequest sortingRequest)
    {
        query = base.BuildSortingQuery(query, sortingRequest);

        return (sortingRequest.SortBy, sortingRequest.SortDirection) switch
        {
            ("countryId", SortDirection.Ascending) => query.OrderBy(c => c.CountryId).ThenBy(c => c.Name),
            ("countryId", SortDirection.Descending) => query.OrderByDescending(c => c.CountryId).ThenByDescending(c => c.Name),
            ("code", SortDirection.Ascending) => query.OrderBy(c => c.Code),
            ("code", SortDirection.Descending) => query.OrderByDescending(c => c.Code),
            ("name", SortDirection.Ascending) => query.OrderBy(c => c.Name),
            ("name", SortDirection.Descending) => query.OrderByDescending(c => c.Name),
            ("population", SortDirection.Ascending) => query.OrderBy(c => c.Population).ThenBy(c => c.Name),
            ("population", SortDirection.Descending) => query.OrderByDescending(c => c.Population).ThenByDescending(c => c.Name),
            _ => query
        };
    }

    protected sealed override IQueryable<CityEntity> BuildIncludeQuery(
        IQueryable<CityEntity> query)
    {
        return query.Include(c => c.Country);
    }

    protected sealed override IQueryable<CityEntity> BuildDefaultSortingQuery(
        IQueryable<CityEntity> query)
    {
        return query.OrderBy(c => c.Name);
    }
}
