using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Maza.API.Catalog.Persistence;

namespace Maza.API.Controllers.v1;

[ApiController]
[Route("api/v1/admin")]
public sealed class AdminController(CatalogDbContext catalogDb) : ControllerBase
{
    [HttpGet("overview")]
    public async Task<IActionResult> Overview(CancellationToken cancellationToken)
        => Ok(new
        {
            totalRestaurants = await catalogDb.Restaurants.CountAsync(cancellationToken),
            totalMenuItems = await catalogDb.MenuItems.CountAsync(cancellationToken),
            needsManualReview = await catalogDb.Restaurants.CountAsync(x => x.DataStatus == "needs_manual_review", cancellationToken),
            citiesCovered = await catalogDb.Restaurants.Select(x => x.City).Distinct().CountAsync(cancellationToken),
            modules = new[] { "catalog", "menu", "imports", "exports", "manual review" }
        });
}
