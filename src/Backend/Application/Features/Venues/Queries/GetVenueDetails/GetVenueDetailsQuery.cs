using MediatR;
using Maza.Application.Abstractions.Search;
using Maza.Application.Common.Models;

namespace Maza.Application.Features.Venues.Queries.GetVenueDetails;

public sealed record GetVenueDetailsQuery(string Slug) : IRequest<VenueDetailsDto?>;

public sealed class GetVenueDetailsQueryHandler(IVenueSearchService searchService)
    : IRequestHandler<GetVenueDetailsQuery, VenueDetailsDto?>
{
    public Task<VenueDetailsDto?> Handle(GetVenueDetailsQuery request, CancellationToken cancellationToken)
        => searchService.GetBySlugAsync(request.Slug, cancellationToken);
}

