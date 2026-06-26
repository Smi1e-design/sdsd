using MediatR;
using Maza.Application.Abstractions.Search;
using Maza.Application.Common.Models;

namespace Maza.Application.Features.Venues.Queries.SearchVenues;

public sealed record SearchVenuesQuery(VenueSearchFilter Filter) : IRequest<PagedResult<VenueListItemDto>>;

public sealed class SearchVenuesQueryHandler(IVenueSearchService searchService)
    : IRequestHandler<SearchVenuesQuery, PagedResult<VenueListItemDto>>
{
    public Task<PagedResult<VenueListItemDto>> Handle(SearchVenuesQuery request, CancellationToken cancellationToken)
        => searchService.SearchAsync(request.Filter, cancellationToken);
}

