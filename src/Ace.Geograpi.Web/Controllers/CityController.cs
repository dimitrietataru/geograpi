using Ace.Geograpi.Domain.ImportExport.Dtos;
using Ace.Geograpi.Domain.Models;
using Ace.Geograpi.Domain.Models.Root;
using Ace.Geograpi.Domain.QueryFilters;
using Ace.Geograpi.Domain.Services;
using CatNip.Domain.Query;
using CatNip.Domain.Query.Sorting.Symbols;
using CatNip.Presentation.Controllers;
using CatNip.Presentation.Symbols;

namespace Ace.Geograpi.Web.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/cities")]
[Produces("application/json")]
public sealed class CityController : AceController<ICityService, CityModel, int, CityRootModel, CityQueryFilter, CityExchangeDto>
{
    public CityController(ICityService service)
        : base(service)
    {
    }

    [HttpGet]
    [ProducesResponseType<QueryResponse<CityRootModel>>((int)HttpStatusCode.OK)]
    public sealed override async Task<IActionResult> GetAll(
        [FromQuery] int? page,
        [FromQuery] int? size,
        [FromQuery] string? sortBy,
        [FromQuery] SortDirection? sortDirection,
        [FromQuery] CityQueryFilter filter,
        CancellationToken cancellation)
    {
        return await base.GetAll(page, size, sortBy, sortDirection, filter, cancellation);
    }

    [HttpGet]
    [Route(DefaultRoutes.Count)]
    [ProducesResponseType<int>((int)HttpStatusCode.OK)]
    public sealed override async Task<IActionResult> Count(
        [FromQuery] CityQueryFilter filter, CancellationToken cancellation)
    {
        return await base.Count(filter, cancellation);
    }

    [HttpGet]
    [Route("{id}")]
    [ProducesResponseType<CityModel>((int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.NotFound)]
    public sealed override async Task<IActionResult> GetById(
        [FromRoute] int id, CancellationToken cancellation)
    {
        return await base.GetById(id, cancellation);
    }

    [HttpPost]
    [ProducesResponseType<CityModel>((int)HttpStatusCode.Created)]
    public sealed override async Task<IActionResult> Create(
        [FromBody] CityModel model, CancellationToken cancellation)
    {
        return await base.Create(model, cancellation);
    }

    [HttpPut]
    [Route("{id}")]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    [ProducesResponseType((int)HttpStatusCode.NotFound)]
    public sealed override async Task<IActionResult> Update(
        [FromRoute] int id, [FromBody] CityModel model, CancellationToken cancellation)
    {
        return await base.Update(id, model, cancellation);
    }

    [HttpDelete]
    [Route("{id}")]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    [ProducesResponseType((int)HttpStatusCode.NotFound)]
    public sealed override async Task<IActionResult> Delete(
        [FromRoute] int id, CancellationToken cancellation)
    {
        return await base.Delete(id, cancellation);
    }

    [HttpPost]
    [Route(DefaultRoutes.ImportCsv)]
    [ProducesResponseType((int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    public sealed override async Task<IActionResult> ImportCsv(
        [FromForm] IFormFile file, CancellationToken cancellation)
    {
        return await base.ImportCsv(file, cancellation);
    }

    [HttpPost]
    [Route(DefaultRoutes.ImportExcel)]
    [ProducesResponseType((int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    public sealed override async Task<IActionResult> ImportExcel(
        [FromForm] IFormFile file, CancellationToken cancellation)
    {
        return await base.ImportExcel(file, cancellation);
    }
}
