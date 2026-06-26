using MediatR;
using Maza.Application.Abstractions.Auth;
using Maza.Application.Abstractions.Persistence;
using Maza.Application.Common.Models;
using Maza.Domain.Entities;

namespace Maza.Application.Features.Reviews.Commands.CreateReview;

public sealed record CreateReviewCommand(ReviewDto Review) : IRequest<Guid>;

public sealed class CreateReviewCommandHandler(
    ICurrentUserService currentUserService,
    IMazaDbContext dbContext)
    : IRequestHandler<CreateReviewCommand, Guid>
{
    public async Task<Guid> Handle(CreateReviewCommand request, CancellationToken cancellationToken)
    {
        if (!currentUserService.IsAuthenticated || currentUserService.UserId is null)
        {
            throw new UnauthorizedAccessException("Authentication is required to create a review.");
        }

        var review = new Review
        {
            VenueId = request.Review.VenueId,
            UserId = currentUserService.UserId.Value,
            Title = request.Review.Title,
            Text = request.Review.Text,
            FoodRating = request.Review.FoodRating,
            ServiceRating = request.Review.ServiceRating,
            AtmosphereRating = request.Review.AtmosphereRating,
            PriceRating = request.Review.PriceRating,
            CleanlinessRating = request.Review.CleanlinessRating
        };

        await dbContext.Reviews.AddAsync(review, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return review.Id;
    }
}

