import { useGetVenuesQuery } from "../../lib/api";
import { RestaurantMap } from "../../components/RestaurantMap";
import { VenueCard } from "../../components/VenueCard";

export function MapPage() {
  const { data } = useGetVenuesQuery();
  const venues = data?.items ?? [];

  return (
    <main className="min-h-screen bg-[linear-gradient(180deg,#060c12_0%,#0a131c_100%)] text-white">
      <section className="mx-auto max-w-7xl px-6 py-10">
        <div className="mb-8">
          <p className="text-xs uppercase tracking-[0.25em] text-saffron">Map</p>
          <h1 className="mt-3 font-display text-5xl">Working restaurant map with clickable markers</h1>
          <p className="mt-4 max-w-3xl text-white/65">
            Markers open restaurant details, the browser can place the user on the map when permission is granted, and the fallback stays clean when it is denied.
          </p>
        </div>

        <RestaurantMap restaurants={venues} heightClassName="h-[560px]" />

        <div className="mt-8 grid gap-6 md:grid-cols-2 xl:grid-cols-3">
          {venues.slice(0, 6).map((venue) => (
            <VenueCard key={venue.id} venue={venue} />
          ))}
        </div>
      </section>
    </main>
  );
}

