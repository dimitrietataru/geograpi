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
using DocumentFormat.OpenXml.Bibliography;

namespace Ace.Geograpi.Infrastructure.Repositories;

internal sealed class PlaceRepository
    : AceRepository<GeograpiDbContext, PlaceEntity, PlaceModel, int, PlaceRootModel, PlaceQueryFilter, PlaceExchangeDto>, IPlaceRepository
{
    public PlaceRepository(GeograpiDbContext dbContext, IMapper mapper)
        : base(dbContext, mapper)
    {
    }

    public sealed override async Task<QueryResponse<PlaceRootModel>> GetAsync(
        QueryRequest<PlaceQueryFilter> request, CancellationToken cancellation = default)
    {
        var result = await base.GetAsync(request, cancellation);

        return result;
    }

    public sealed override async Task<int> CountAsync(
        PlaceQueryFilter filter, CancellationToken cancellation = default)
    {
        int count = await base.CountAsync(filter, cancellation);

        return count;
    }

    public sealed override async Task<bool> ExistsAsync(
        PlaceQueryFilter filter, CancellationToken cancellation = default)
    {
        bool exists = await base.ExistsAsync(filter, cancellation);

        return exists;
    }

    public sealed override async Task<PlaceModel> GetByIdAsync(
        int id, CancellationToken cancellation = default)
    {
        var place = await base.GetByIdAsync(id, cancellation);

        return place;
    }

    public sealed override async Task<bool> ExistsAsync(
        int id, CancellationToken cancellation = default)
    {
        bool exists = await base.ExistsAsync(id, cancellation);

        return exists;
    }

    public sealed override async Task<IEnumerable<PlaceModel>> GetAllAsync(
        CancellationToken cancellation = default)
    {
        var places = await base.GetAllAsync(cancellation);

        return places;
    }

    public sealed override async Task<int> CountAsync(
        CancellationToken cancellation = default)
    {
        int count = await base.CountAsync(cancellation);

        return count;
    }

    public sealed override async Task<PlaceModel> CreateAsync(
        PlaceModel model, CancellationToken cancellation = default)
    {
        var place = await base.CreateAsync(model, cancellation);

        return place;
    }

    public sealed override async Task UpdateAsync(
        int id, PlaceModel model, CancellationToken cancellation = default)
    {
        await base.UpdateAsync(id, model, cancellation);
    }

    public sealed override async Task DeleteAsync(
        int id, CancellationToken cancellation = default)
    {
        await base.DeleteAsync(id, cancellation);
    }

    public sealed override async Task<ImportResponse> ImportAsync(
        ICollection<PlaceExchangeDto> records, CancellationToken cancellation = default)
    {
        var countryCodes = records.Select(p => p.CountryCode).Where(code => !string.IsNullOrWhiteSpace(code)).ToHashSet(StringComparer.Ordinal);
        var dbCountriesByCode = await DbContext
            .Countries
            .AsNoTracking()
            .Where(c => countryCodes.Contains(c.Code))
            .OrderBy(c => c.Code)
            .ToDictionaryAsync(k => k.Code, v => v.Id, cancellation);

        var unknownCountryErrors = records
            .Where(p => !dbCountriesByCode.ContainsKey(p.CountryCode))
            .Select(p =>
                new ImportDataIntegrityError
                {
                    RowNumber = p.RowNumber,
                    ErrorMessage = $"Unknown country '{p.CountryCode}'"
                })
            .ToList();
        if (unknownCountryErrors.Count > 0)
        {
            return ImportResponse.Failure(unknownCountryErrors);
        }

        var duplicateCodeErrors = records
            .GroupBy(p => p.Code, StringComparer.Ordinal)
            .Where(g => g.Count() > 1)
            .SelectMany(g => g)
            .Select(p =>
                new ImportDataIntegrityError
                {
                    RowNumber = p.RowNumber,
                    ErrorMessage = $"Duplicate place code '{p.Code}'"
                })
            .ToList();
        if (duplicateCodeErrors.Count > 0)
        {
            return ImportResponse.Failure(duplicateCodeErrors);
        }

        var placeCodes = records.Select(p => p.Code).ToHashSet(StringComparer.Ordinal);
        var dbPlaces = await DbContext
            .Places
            .AsTracking()
            .Where(p => placeCodes.Contains(p.Code))
            .ToListAsync(cancellation);

        var dbPlacesByCode = dbPlaces.ToDictionary(p => p.Code, StringComparer.Ordinal);
        var placesToAdd = records.Where(p => !dbPlacesByCode.ContainsKey(p.Code)).ToList();
        var placesToUpdate = records.Where(p => dbPlacesByCode.ContainsKey(p.Code)).ToList();

        foreach (var entryToAdd in placesToAdd)
        {
            var place = Mapper.Map<PlaceEntity>(entryToAdd);
            place.CountryId = dbCountriesByCode[entryToAdd.CountryCode];
            DbContext.Places.Add(place);
        }

        foreach (var entryToUpdate in placesToUpdate)
        {
            var dbEntry = dbPlacesByCode[entryToUpdate.Code];

            Mapper.Map(entryToUpdate, dbEntry);
            dbEntry.CountryId = dbCountriesByCode[entryToUpdate.CountryCode];
        }

        await CommitAsync(cancellation);

        return ImportResponse.Success(records.Count, placesToAdd.Count, placesToUpdate.Count);
    }

    protected sealed override IQueryable<PlaceEntity> BuildFilteringQuery(
        IQueryable<PlaceEntity> query, PlaceQueryFilter request)
    {
        if (request.Id != default)
        {
            query = query.Where(p => p.Id == request.Id);
        }

        if (request.Ids.Any())
        {
            query = query.Where(p => request.Ids.Contains(p.Id));
        }

        if (!string.IsNullOrWhiteSpace(request.Code))
        {
            query = query.Where(p => p.Code == request.Code);
        }

        if (request.Type != PlaceTypes.None)
        {
            query = query.Where(p => (p.Type & request.Type) != PlaceTypes.None);
        }

        if (request.Category != PlaceCategories.None)
        {
            query = query.Where(p => p.Category == request.Category);
        }

        if (request.Feature != PlaceFeature.None)
        {
            query = query.Where(p => (p.Feature & request.Feature) != PlaceFeature.None);
        }

        if (request.CountryIds.Count > 0)
        {
            query = query.Where(p => request.CountryIds.Contains(p.CountryId));
        }

        if (request.North.HasValue && request.South.HasValue && request.West.HasValue && request.East.HasValue)
        {
            decimal north = request.North.Value;
            decimal south = request.South.Value;
            decimal west = request.West.Value;
            decimal east = request.East.Value;

            query = query.Where(p => p.PointLat <= north && p.PointLat >= south);

            if (west <= east)
            {
                query = query.Where(p => p.PointLng >= west && p.PointLng <= east);
            }
            else
            {
                query = query.Where(p => p.PointLng >= west || p.PointLng <= east);
            }
        }

        return query;
    }

    protected sealed override IQueryable<PlaceEntity> BuildSortingQuery(
        IQueryable<PlaceEntity> query, ISortingRequest sortingRequest)
    {
        query = base.BuildSortingQuery(query, sortingRequest);

        return (sortingRequest.SortBy, sortingRequest.SortDirection) switch
        {
            ("countryId", SortDirection.Ascending) => query.OrderBy(p => p.CountryId).ThenBy(p => p.Name),
            ("countryId", SortDirection.Descending) => query.OrderByDescending(p => p.CountryId).ThenByDescending(p => p.Name),
            ("code", SortDirection.Ascending) => query.OrderBy(p => p.Code),
            ("code", SortDirection.Descending) => query.OrderByDescending(p => p.Code),
            ("name", SortDirection.Ascending) => query.OrderBy(p => p.Name),
            ("name", SortDirection.Descending) => query.OrderByDescending(p => p.Name),
            ("globalRating", SortDirection.Ascending) => query.OrderBy(p => p.GlobalRating).ThenBy(p => p.Name),
            ("globalRating", SortDirection.Descending) => query.OrderByDescending(p => p.GlobalRating).ThenByDescending(p => p.Name),
            ("localRating", SortDirection.Ascending) => query.OrderBy(p => p.LocalRating).ThenBy(p => p.Name),
            ("localRating", SortDirection.Descending) => query.OrderByDescending(p => p.LocalRating).ThenByDescending(p => p.Name),
            _ => query
        };
    }

    protected sealed override IQueryable<PlaceEntity> BuildIncludeQuery(
        IQueryable<PlaceEntity> query)
    {
        return query.Include(p => p.Country);
    }

    protected sealed override IQueryable<PlaceEntity> BuildDefaultSortingQuery(
        IQueryable<PlaceEntity> query)
    {
        return query.OrderBy(p => p.Name);
    }
}
