using Microsoft.AspNetCore.Mvc;
using Maza.API.Catalog.Contracts;
using Maza.API.Catalog.Services;

namespace Maza.API.Controllers.v1;

[ApiController]
[Route("api/v1/assistant")]
public sealed class AssistantController(CatalogAssistantService assistantService) : ControllerBase
{
    [HttpPost("suggest")]
    [ProducesResponseType(typeof(AssistantSuggestResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<AssistantSuggestResponse>> Suggest(
        [FromBody] AssistantSuggestRequest request,
        CancellationToken cancellationToken)
        => Ok(await assistantService.SuggestAsync(request, cancellationToken));
}
