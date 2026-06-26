using Microsoft.AspNetCore.Mvc;
using Maza.API.Catalog.Contracts;
using Maza.API.Catalog.Services;

namespace Maza.API.Controllers.v1;

[ApiController]
[Route("api/v1/import")]
public sealed class CatalogImportController(CatalogImportService importService) : ControllerBase
{
    [HttpPost("restaurants/json")]
    [ProducesResponseType(typeof(ImportResultResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ImportResultResponse>> ImportRestaurantsJson(
        [FromBody] ImportRestaurantsJsonRequest request,
        CancellationToken cancellationToken)
        => Ok(await importService.ImportRestaurantsFromJsonAsync(request, cancellationToken));

    [HttpPost("menu/parse")]
    [ProducesResponseType(typeof(ParseMenuDocumentResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ParseMenuDocumentResponse>> ParseMenu(
        [FromBody] ParseMenuDocumentRequest request,
        CancellationToken cancellationToken)
        => Ok(await importService.ParseMenuDocumentAsync(request, cancellationToken));
}
