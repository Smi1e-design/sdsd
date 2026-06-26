using Microsoft.AspNetCore.Mvc;
using Maza.API.Catalog.Contracts;
using Maza.API.Catalog.Services;

namespace Maza.API.Controllers.v1;

[ApiController]
[Route("api/v1/admin/insights")]
public sealed class CatalogInsightsController(CatalogAdminInsightsService insightsService) : ControllerBase
{
    [HttpGet("dashboard")]
    [ProducesResponseType(typeof(CatalogDashboardResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<CatalogDashboardResponse>> Dashboard(CancellationToken cancellationToken)
        => Ok(await insightsService.GetDashboardAsync(cancellationToken));

    [HttpGet("review-queue")]
    [ProducesResponseType(typeof(CatalogReviewQueueResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<CatalogReviewQueueResponse>> ReviewQueue(CancellationToken cancellationToken)
        => Ok(await insightsService.GetReviewQueueAsync(cancellationToken));

    [HttpGet("operations")]
    [ProducesResponseType(typeof(IReadOnlyCollection<CatalogOperationSnapshot>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<CatalogOperationSnapshot>>> Operations(
        [FromQuery] int limit = 20,
        CancellationToken cancellationToken = default)
        => Ok(await insightsService.GetOperationsAsync(limit, cancellationToken));

    [HttpPost("restaurants/{restaurantId:guid}/draft-menu")]
    [ProducesResponseType(typeof(GenerateDraftMenuResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<GenerateDraftMenuResponse>> GenerateDraftMenu(
        Guid restaurantId,
        [FromBody] GenerateDraftMenuRequest request,
        CancellationToken cancellationToken)
        => Ok(await insightsService.GenerateDraftMenuAsync(restaurantId, request, cancellationToken));
}
