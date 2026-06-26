using Maza.Application.Common.Models;

namespace Maza.Application.Abstractions.Search;

public interface IVenueSearchService
{
    Task<PagedResult<VenueListItemDto>> SearchAsync(VenueSearchFilter filter, CancellationToken cancellationToken);
    Task<VenueDetailsDto?> GetBySlugAsync(string slug, CancellationToken cancellationToken);
}

