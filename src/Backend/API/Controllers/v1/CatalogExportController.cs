using Microsoft.AspNetCore.Mvc;
using Maza.API.Catalog.Services;

namespace Maza.API.Controllers.v1;

[ApiController]
[Route("api/v1/export")]
public sealed class CatalogExportController(CatalogExportService exportService) : ControllerBase
{
    [HttpGet("restaurants/json")]
    public async Task<IActionResult> RestaurantsJson(CancellationToken cancellationToken)
        => File(await exportService.ExportJsonAsync(cancellationToken), "application/json", "restaurants.json");

    [HttpGet("restaurants/csv")]
    public async Task<IActionResult> RestaurantsCsv(CancellationToken cancellationToken)
        => File(await exportService.ExportCsvAsync(cancellationToken), "text/csv", "restaurants.csv");

    [HttpGet("restaurants/xlsx")]
    public async Task<IActionResult> RestaurantsXlsx(CancellationToken cancellationToken)
        => File(await exportService.ExportXlsxAsync(cancellationToken), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "restaurants.xlsx");
}
