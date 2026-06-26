using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Maza.Application.Common.Models;
using Maza.Application.Features.Reviews.Commands.CreateReview;

namespace Maza.API.Controllers.v1;

[ApiController]
[Authorize]
[Route("api/v1/reviews")]
public sealed class ReviewsController(ISender sender) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    public async Task<ActionResult<Guid>> Create(
        [FromBody] ReviewDto review,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new CreateReviewCommand(review), cancellationToken);
        return CreatedAtAction(nameof(Create), new { id = result }, result);
    }
}

