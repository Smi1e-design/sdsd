import { useDeferredValue, useMemo, useState } from "react";
import { Link } from "react-router-dom";
import { VenueCard } from "../../components/VenueCard";
import { getCategoryCounts } from "../../lib/catalog";
import { formatCatalogStatus, formatPrice, formatRating } from "../../lib/format";
import { useGetCatalogSnapshotQuery, useGetMetaQuery, useGetVenuesQuery } from "../../lib/api";

export function SearchPage() {
  const [query, setQuery] = useState("");
  const [selectedCuisine, setSelectedCuisine] = useState<string | null>(null);
  const [selectedCity, setSelectedCity] = useState<string | null>(null);
  const [selectedVenueType, setSelectedVenueType] = useState<string | null>(null);
  const [page, setPage] = useState(1);
  const deferredQuery = useDeferredValue(query);
  const { data: meta } = useGetMetaQuery();
  const { data: catalogData } = useGetCatalogSnapshotQuery();
  const { data } = useGetVenuesQuery({
    query: deferredQuery,
    cuisineType: selectedCuisine,
    city: selectedCity,
    venueType: selectedVenueType,
    page,
    pageSize: 24
  });

  const venues = data?.items ?? [];
  const total = data?.total ?? venues.length;
  const totalCatalogPlaces = catalogData?.total ?? total;
  const pageSize = 24;
  const totalPages = Math.max(1, Math.ceil(total / pageSize));
  const availableCategories = useMemo(
    () => getCategoryCounts(catalogData?.items ?? [], meta?.categories ?? []),
    [catalogData?.items, meta?.categories]
  );

  const resetFilters = () => {
    setQuery("");
    setSelectedCuisine(null);
    setSelectedCity(null);
    setSelectedVenueType(null);
    setPage(1);
  };

  return (
    <main className="min-h-screen bg-[linear-gradient(180deg,#091018_0%,#0f1823_100%)] text-white">
      <section className="mx-auto max-w-7xl px-6 py-10">
        <div className="rounded-[38px] border border-white/10 bg-[radial-gradient(circle_at_top_left,rgba(215,154,43,0.18),transparent_22%),linear-gradient(180deg,#121c27_0%,#0e1620_100%)] p-8 shadow-card">
          <p className="text-xs uppercase tracking-[0.25em] text-saffron">Search</p>
          <h1 className="mt-3 font-display text-5xl">Find by cuisine, menu, district, or mood</h1>
          <p className="mt-4 max-w-2xl text-white/65">
            Search runs against the live catalog API and only shows source-backed catalog data by default.
          </p>
          <div className="mt-6 flex flex-col gap-4 lg:flex-row">
            <input
              className="w-full rounded-2xl border border-white/10 bg-white/5 p-4 text-white placeholder:text-white/35"
              value={query}
              onChange={(event) => {
                setQuery(event.target.value);
                setPage(1);
              }}
              placeholder="Search by city, dish, restaurant, or format"
            />
            <Link to="/map" className="flex shrink-0 items-center justify-center rounded-2xl border border-white/10 px-5 py-4 text-sm text-white/85">
              Open map
            </Link>
          </div>
          <div className="mt-4 grid gap-3 md:grid-cols-2 xl:grid-cols-4">
            <label className="flex flex-col gap-2 text-sm text-white/65">
              <span>City</span>
              <select
                className="rounded-2xl border border-white/10 bg-white/5 p-3 text-white"
                value={selectedCity ?? ""}
                onChange={(event) => {
                  setSelectedCity(event.target.value || null);
                  setPage(1);
                }}
              >
                <option value="">All cities</option>
                {(meta?.cities ?? []).map((city) => (
                  <option key={city} value={city}>
                    {city}
                  </option>
                ))}
              </select>
            </label>
            <label className="flex flex-col gap-2 text-sm text-white/65">
              <span>Format</span>
              <select
                className="rounded-2xl border border-white/10 bg-white/5 p-3 text-white"
                value={selectedVenueType ?? ""}
                onChange={(event) => {
                  setSelectedVenueType(event.target.value || null);
                  setPage(1);
                }}
              >
                <option value="">All formats</option>
                {(meta?.venueTypes ?? []).map((venueType) => (
                  <option key={venueType} value={venueType}>
                    {venueType}
                  </option>
                ))}
              </select>
            </label>
          </div>
          <div className="mt-5 flex flex-wrap gap-3">
            <button
              className={`rounded-full border px-4 py-2 text-sm ${selectedCuisine === null ? "border-saffron bg-saffron text-night" : "border-white/10 bg-white/5 text-white/85"}`}
              onClick={() => {
                setSelectedCuisine(null);
                setPage(1);
              }}
            >
              All categories
            </button>
            {availableCategories.map((category) => (
              <button
                key={category.name}
                className={`rounded-full border px-4 py-2 text-sm ${selectedCuisine === category.name ? "border-saffron bg-saffron text-night" : "border-white/10 bg-white/5 text-white/85"}`}
                onClick={() => {
                  setSelectedCuisine(category.name);
                  setPage(1);
                }}
              >
                {category.name} ({category.count})
              </button>
            ))}
          </div>
        </div>

        <div className="mt-8 flex items-center justify-between gap-4">
          <div>
            <h2 className="font-display text-3xl">{total} food places</h2>
            <p className="text-sm text-white/55">
              Filters, map markers, menu pages, and the assistant all use the same venue catalog. Total live catalog: {totalCatalogPlaces}.
            </p>
          </div>
        </div>

        {venues.length === 0 ? (
          <div className="mt-8 rounded-[30px] border border-white/10 bg-white/5 p-8 text-white/70">
            <p>No live catalog places matched this search.</p>
            <p className="mt-2 text-sm text-white/55">Try another category, city, venue format, or reset the filters to see all real venues we currently have.</p>
            <button
              className="mt-5 rounded-full border border-white/10 px-4 py-2 text-sm text-white/85"
              onClick={resetFilters}
            >
              Reset filters
            </button>
          </div>
        ) : (
          <div className="mt-8 grid gap-6 md:grid-cols-2 xl:grid-cols-3">
            {venues.map((venue) => (
              <VenueCard key={venue.id} venue={venue} />
            ))}
          </div>
        )}

        <div className="mt-8 overflow-hidden rounded-[30px] border border-white/10 bg-white/5">
          <div className="border-b border-white/10 px-6 py-4">
            <p className="text-xs uppercase tracking-[0.2em] text-saffron">Catalog table</p>
            <h3 className="mt-2 font-display text-2xl">Quick compare by city, rating, and price</h3>
          </div>
          <div className="overflow-x-auto">
            <table className="min-w-full text-left text-sm text-white/80">
              <thead className="bg-white/5 text-white/45">
                <tr>
                  <th className="px-6 py-4 font-medium">Restaurant</th>
                  <th className="px-6 py-4 font-medium">City</th>
                  <th className="px-6 py-4 font-medium">Cuisine</th>
                  <th className="px-6 py-4 font-medium">Rating</th>
                  <th className="px-6 py-4 font-medium">Price</th>
                  <th className="px-6 py-4 font-medium">Status</th>
                </tr>
              </thead>
              <tbody>
                {venues.map((venue) => (
                  <tr key={`${venue.id}-row`} className="border-t border-white/10">
                    <td className="px-6 py-4">
                      <Link to={`/venue/${venue.slug}`} className="font-medium text-white">
                        {venue.name}
                      </Link>
                      <p className="mt-1 text-xs text-white/45">{venue.address}</p>
                    </td>
                    <td className="px-6 py-4">{venue.city}</td>
                    <td className="px-6 py-4">{venue.cuisineType}</td>
                    <td className="px-6 py-4">{formatRating(venue.rating)}</td>
                    <td className="px-6 py-4">
                      {venue.priceFrom != null && venue.priceTo != null
                        ? `${formatPrice(venue.priceFrom)} - ${formatPrice(venue.priceTo)}`
                        : "Price unavailable"}
                    </td>
                    <td className="px-6 py-4">
                      <span className="rounded-full border border-white/10 px-3 py-1 text-xs text-white/70">
                        {formatCatalogStatus(venue.dataStatus ?? "local")}
                      </span>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>

        {totalPages > 1 && (
          <div className="mt-6 flex items-center justify-between gap-4">
            <p className="text-sm text-white/55">
              Page {page} of {totalPages}
            </p>
            <div className="flex gap-3">
              <button
                className="rounded-full border border-white/10 px-4 py-2 text-sm text-white/85 disabled:cursor-not-allowed disabled:opacity-40"
                disabled={page <= 1}
                onClick={() => setPage((current) => Math.max(1, current - 1))}
              >
                Previous
              </button>
              <button
                className="rounded-full border border-white/10 px-4 py-2 text-sm text-white/85 disabled:cursor-not-allowed disabled:opacity-40"
                disabled={page >= totalPages}
                onClick={() => setPage((current) => Math.min(totalPages, current + 1))}
              >
                Next
              </button>
            </div>
          </div>
        )}
      </section>
    </main>
  );
}
