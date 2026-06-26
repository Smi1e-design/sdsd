using Microsoft.EntityFrameworkCore;
using Maza.Application.Abstractions.Search;
using Maza.Application.Common.Models;
using Maza.Infrastructure.Persistence;

namespace Maza.Infrastructure.Services;

public sealed class VenueSearchService(MazaDbContext dbContext) : IVenueSearchService
{
    public async Task<PagedResult<VenueListItemDto>> SearchAsync(VenueSearchFilter filter, CancellationToken cancellationToken)
    {
        var query = dbContext.Venues
            .AsNoTracking()
            .Where(x => !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(filter.Query))
        {
            var text = filter.Query.Trim().ToLowerInvariant();
            query = query.Where(x => x.Name.ToLower().Contains(text) || x.Description.ToLower().Contains(text));
        }

        if (filter.PriceFrom.HasValue)
        {
            query = query.Where(x => x.PriceLevelMin >= filter.PriceFrom.Value);
        }

        if (filter.PriceTo.HasValue)
        {
            query = query.Where(x => x.PriceLevelMax <= filter.PriceTo.Value);
        }

        if (filter.RatingFrom.HasValue)
        {
            query = query.Where(x => x.AverageRating >= filter.RatingFrom.Value);
        }

        if (filter.HalalOnly == true)
        {
            query = query.Where(x => x.HalalCertified);
        }

        if (filter.SupportsRamadanMode == true)
        {
            query = query.Where(x => x.SupportsRamadanMode);
        }

        query = filter.SortBy switch
        {
            "price" => query.OrderBy(x => x.PriceLevelMin),
            "newest" => query.OrderByDescending(x => x.CreatedAtUtc),
            "popularity" => query.OrderByDescending(x => x.FavoriteCount),
            _ => query.OrderByDescending(x => x.AverageRating)
        };

        var totalCount = await query.LongCountAsync(cancellationToken);

        var items = await query
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(x => new VenueListItemDto(
                x.Id,
                x.Slug,
                x.Name,
                x.Category.NameRu,
                x.District.NameRu,
                x.AverageRating,
                x.PriceLevelMin,
                x.PriceLevelMax,
                x.HalalCertified,
                x.HasPrayerRoom,
                null,
                x.Media.OrderBy(m => m.SortOrder).Select(m => m.Url).FirstOrDefault() ?? string.Empty))
            .ToArrayAsync(cancellationToken);

        return new PagedResult<VenueListItemDto>(items, filter.Page, filter.PageSize, totalCount);
    }

    public async Task<VenueDetailsDto?> GetBySlugAsync(string slug, CancellationToken cancellationToken)
    {
        return await dbContext.Venues
            .AsNoTracking()
            .Where(x => x.Slug == slug)
            .Select(x => new VenueDetailsDto(
                x.Id,
                x.Slug,
                x.Name,
                x.Description,
                $"{x.Address.City}, {x.Address.District}, {x.Address.Street} {x.Address.Building}",
                x.AverageRating,
                x.HonestyScore,
                x.ReviewCount,
                x.HalalCertified,
                x.HasPrayerRoom,
                x.SupportsRamadanMode,
                x.Features.Select(f => f.Feature.NameRu).ToArray(),
                x.Media.OrderBy(m => m.SortOrder).Select(m => m.Url).ToArray(),
                x.MenuCategories
                    .OrderBy(c => c.SortOrder)
                    .Select(c => new MenuCategoryDto(
                        c.Name,
                        c.Items.Select(i => new MenuItemDto(
                            i.Id,
                            i.Name,
                            i.Description,
                            i.Price,
                            i.Currency,
                            i.PhotoUrl)).ToArray()))
                    .ToArray()))
            .FirstOrDefaultAsync(cancellationToken);
    }
}

