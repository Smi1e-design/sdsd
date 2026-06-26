import { Link } from "react-router-dom";
import type { RestaurantModel } from "../lib/api";
import { getLivePriceRange } from "../lib/catalog";
import { formatCatalogStatus, formatPrice, formatRating } from "../lib/format";

type Props = {
  venue: RestaurantModel;
};

export function VenueCard({ venue }: Props) {
  const priceRange = getLivePriceRange(venue);

  const primaryFeatures = venue.features.length > 0
    ? venue.features
    : [
        venue.hasDelivery ? "Delivery" : null,
        venue.hasPickup ? "Pickup" : null,
        venue.dataStatus ? formatCatalogStatus(venue.dataStatus) : null
      ].filter(Boolean) as string[];

  return (
    <Link to={`/venue/${venue.slug}`} className="group block">
      <article className="overflow-hidden rounded-[30px] border border-white/10 bg-[#111a24] text-white shadow-card transition duration-300 group-hover:-translate-y-1 group-hover:shadow-[0_18px_60px_rgba(0,0,0,0.35)]">
        <div
          className="flex h-56 items-end bg-cover bg-center p-5"
          style={{ backgroundImage: `linear-gradient(180deg,rgba(9,14,20,0.05),rgba(9,14,20,0.78)), url("${venue.image}")` }}
        >
          <div className="flex w-full items-end justify-between gap-4">
            <div>
              <p className="text-xs uppercase tracking-[0.25em] text-white/65">{venue.cuisineType}</p>
              <h3 className="mt-2 font-display text-2xl">{venue.name}</h3>
              <p className="mt-1 text-sm text-white/70">{venue.venueFormat} in {venue.city}</p>
            </div>
            <div className="rounded-full bg-white/10 px-3 py-2 text-sm backdrop-blur">{formatRating(venue.rating)}</div>
          </div>
        </div>
        <div className="space-y-4 p-5">
          <div className="flex items-center justify-between gap-4 text-sm text-white/70">
            <p>{venue.district}</p>
            <p>{venue.openingHours}</p>
          </div>
          <p className="line-clamp-2 text-sm text-white/65">{venue.description}</p>
          <div className="flex flex-wrap gap-2 text-xs">
            {primaryFeatures.slice(0, 3).map((feature) => (
              <span key={feature} className="rounded-full bg-white/8 px-3 py-1 text-white/85">
                {feature}
              </span>
            ))}
          </div>
          <div className="flex items-center justify-between gap-4 border-t border-white/10 pt-4">
            <div>
              <p className="text-xs uppercase tracking-[0.2em] text-white/45">Menu pricing</p>
              <p className="mt-1 font-semibold text-saffron">
                {priceRange ? `${formatPrice(priceRange.min)} - ${formatPrice(priceRange.max)}` : "Price unavailable"}
              </p>
            </div>
            <span className="rounded-full border border-white/10 px-4 py-2 text-sm text-white/85">View menu</span>
          </div>
        </div>
      </article>
    </Link>
  );
}
