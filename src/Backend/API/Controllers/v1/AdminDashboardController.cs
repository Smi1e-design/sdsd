using Microsoft.AspNetCore.Mvc;
using Maza.API.Catalog.Services;

namespace Maza.API.Controllers.v1;

[ApiController]
[Route("api/admin")]
public sealed class AdminDashboardController(CatalogAdminInsightsService insightsService) : ControllerBase
{
    [HttpGet("dashboard")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDashboard(CancellationToken cancellationToken)
        => Ok(await insightsService.GetAdminDashboardAsync(cancellationToken));
}
