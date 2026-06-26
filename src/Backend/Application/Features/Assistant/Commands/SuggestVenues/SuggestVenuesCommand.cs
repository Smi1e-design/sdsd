using MediatR;
using Maza.Application.Abstractions.Search;
using Maza.Application.Common.Models;

namespace Maza.Application.Features.Assistant.Commands.SuggestVenues;

public sealed record SuggestVenuesCommand(AssistantSuggestRequest Request) : IRequest<AssistantSuggestResponse>;

public sealed class SuggestVenuesCommandHandler(IVenueSearchService searchService)
    : IRequestHandler<SuggestVenuesCommand, AssistantSuggestResponse>
{
    public async Task<AssistantSuggestResponse> Handle(SuggestVenuesCommand request, CancellationToken cancellationToken)
    {
        var searchFilter = new VenueSearchFilter(
            Query: request.Request.Query,
            PriceFrom: null,
            PriceTo: request.Request.Budget,
            RatingFrom: 4.0m,
            Latitude: request.Request.Latitude,
            Longitude: request.Request.Longitude,
            DistanceKm: 10,
            DistrictId: null,
            CuisineIds: null,
            CategoryIds: null,
            FeatureIds: null,
            DishIds: null,
            HalalOnly: null,
            OpenNow: true,
            PaymentOnline: null,
            SupportsRamadanMode: null,
            SortBy: "rating",
            Page: 1,
            PageSize: 3);

        var results = await searchService.SearchAsync(searchFilter, cancellationToken);
        var recommendations = results.Items
            .Select((item, index) => new AssistantRecommendationDto(
                item.Id,
                item.Name,
                $"High-confidence recommendation #{index + 1} based on search filters and venue score.",
                100 - index * 10))
            .ToArray();

        return new AssistantSuggestResponse(
            Intent: "venue_recommendation",
            ExtractedFilters: new[] { request.Request.Query, "open_now", "rank_by_rating" },
            Recommendations: recommendations);
    }
}

