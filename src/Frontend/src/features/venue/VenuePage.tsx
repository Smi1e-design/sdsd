import { useMemo } from "react";
import { useParams } from "react-router-dom";
import { useGetVenueQuery } from "../../lib/api";
import { getLivePriceRange } from "../../lib/catalog";
import { formatCatalogStatus, formatPrice, formatRating } from "../../lib/format";

export function VenuePage() {
  const { id = "" } = useParams();
  const { data } = useGetVenueQuery(id);
  const venue = data?.venue;

  const groupedMenu = useMemo(() => {
    if (!venue) {
      return [];
    }

    return Object.entries(
      venue.menu.reduce<Record<string, typeof venue.menu>>((accumulator, item) => {
        accumulator[item.category] ??= [];
        accumulator[item.category].push(item);
        return accumulator;
      }, {})
    );
  }, [venue]);

  if (!venue) {
    return null;
  }

  const priceRange = getLivePriceRange(venue);
  const menuCategoryHints = venue.menuCategoryHints ?? [];
  const menuGroups: Array<[string, typeof venue.menu]> = groupedMenu.length > 0 ? groupedMenu : [["Menu still needs review", []]];
  const featureChips = venue.features.length > 0
    ? venue.features
    : [
        venue.hasDelivery ? "Delivery" : null,
        venue.hasPickup ? "Pickup" : null,
        venue.dataStatus ? `Status: ${formatCatalogStatus(venue.dataStatus)}` : null,
        venue.sourceQuality ? `Sources: ${formatCatalogStatus(venue.sourceQuality)}` : null
      ].filter(Boolean) as string[];

  return (
    <main className="min-h-screen bg-[linear-gradient(180deg,#0a1118_0%,#101822_100%)] text-white">
      <section className="mx-auto max-w-6xl px-6 py-10">
        <div className="grid gap-8 lg:grid-cols-[1.2fr_0.8fr]">
          <section>
            <div
              className="mb-6 flex h-80 items-end overflow-hidden rounded-[36px] bg-cover bg-center p-8"
              style={{ backgroundImage: `linear-gradient(180deg,rgba(9,14,20,0.08),rgba(9,14,20,0.82)), url("${venue.image}")` }}
            >
              <div>
                <p className="text-xs uppercase tracking-[0.25em] text-white/65">{venue.cuisineType}</p>
                <h1 className="mt-3 font-display text-5xl">{venue.name}</h1>
                <p className="mt-3 max-w-2xl text-white/75">{venue.description}</p>
              </div>
            </div>

            <div className="flex flex-wrap gap-2">
              {featureChips.map((feature) => (
                <span key={feature} className="rounded-full border border-white/10 bg-white/5 px-4 py-2 text-sm text-white/85">
                  {feature}
                </span>
              ))}
            </div>

            <div className="mt-8 rounded-[32px] border border-white/10 bg-[#101821] p-6 shadow-card">
              <div className="mb-5 flex items-end justify-between gap-4">
                <div>
                  <p className="text-xs uppercase tracking-[0.2em] text-saffron">Menu</p>
                  <h2 className="mt-2 font-display text-3xl">{venue.menu.length > 0 ? "Source-backed menu" : "Menu status and review notes"}</h2>
                </div>
                <div className="text-right">
                  <p className="text-xs uppercase tracking-[0.2em] text-white/45">Range</p>
                  <p className="mt-1 text-sm text-saffron">
                    {priceRange ? `${formatPrice(priceRange.min)} - ${formatPrice(priceRange.max)}` : "Price unavailable"}
                  </p>
                </div>
              </div>

              <div className="space-y-6">
                {menuGroups.map(([category, items]) => (
                  <div key={category}>
                    <h3 className="text-lg font-semibold text-white">{category}</h3>
                    <div className="mt-3 grid gap-3">
                      {items.length === 0 && (
                        <div className="rounded-2xl border border-dashed border-white/10 bg-white/5 p-4 text-sm text-white/55">
                          Menu items for this venue still need manual review or a source-backed import. We keep the place visible, but we do not show fake prices.
                          {menuCategoryHints.length > 0 && (
                            <div className="mt-3 flex flex-wrap gap-2">
                              {menuCategoryHints.map((hint) => (
                                <span key={hint} className="rounded-full border border-white/10 bg-white/5 px-3 py-1 text-xs text-white/70">
                                  {hint}
                                </span>
                              ))}
                            </div>
                          )}
                        </div>
                      )}
                      {items.map((item) => (
                        <div key={item.id} className="rounded-2xl border border-white/8 bg-white/5 p-4">
                          <div className="flex items-start justify-between gap-4">
                            <div>
                              <div className="flex flex-wrap items-center gap-2">
                                <p className="font-semibold text-white">{item.name}</p>
                                <span className="rounded-full bg-white/8 px-2 py-1 text-xs text-white/55">{item.category}</span>
                              </div>
                              <p className="mt-2 text-sm text-white/65">{item.description}</p>
                              {item.portionSize && <p className="mt-2 text-xs text-white/45">{item.portionSize}</p>}
                            </div>
                            <strong className="text-saffron">{item.price != null ? formatPrice(item.price) : "Needs review"}</strong>
                          </div>
                        </div>
                      ))}
                    </div>
                  </div>
                ))}
              </div>
            </div>
          </section>

          <aside className="rounded-[32px] border border-white/10 bg-[#0f1822] p-6 text-white shadow-card">
            <p className="text-sm text-white/50">Address</p>
            <p className="mt-2 text-lg">{venue.address}</p>
            {venue.phone && <p className="mt-2 text-sm text-white/55">{venue.phone}</p>}
            <div className="mt-8 grid grid-cols-2 gap-4">
              <div className="rounded-2xl bg-white/5 p-4">
                <p className="text-sm text-white/45">Rating</p>
                <p className="mt-2 font-display text-3xl">{formatRating(venue.rating)}</p>
              </div>
              <div className="rounded-2xl bg-white/5 p-4">
                <p className="text-sm text-white/45">Opening hours</p>
                <p className="mt-2 text-lg">{venue.openingHours}</p>
              </div>
              <div className="rounded-2xl bg-white/5 p-4">
                <p className="text-sm text-white/45">City</p>
                <p className="mt-2 text-lg">{venue.city}</p>
              </div>
              <div className="rounded-2xl bg-white/5 p-4">
                <p className="text-sm text-white/45">Price level</p>
                <p className="mt-2 text-lg">{priceRange ? `${formatPrice(priceRange.min)}+` : "Price unavailable"}</p>
              </div>
            </div>
          </aside>
        </div>
      </section>
    </main>
  );
}
