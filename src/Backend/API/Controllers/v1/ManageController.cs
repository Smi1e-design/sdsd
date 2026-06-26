using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Maza.API.Controllers.v1;

[ApiController]
[Authorize(Policy = "ManageAssignedVenue")]
[Route("api/v1/manage")]
public sealed class ManageController : ControllerBase
{
    [HttpGet("capabilities")]
    public IActionResult Capabilities()
        => Ok(new
        {
            modules = new[]
            {
                "dashboard",
                "menu",
                "bookings",
                "banquet requests",
                "promotions",
                "reviews",
                "staff",
                "analytics"
            }
        });
}

