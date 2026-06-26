import { Link } from "react-router-dom";
import { useGetVenuesQuery } from "../lib/api";
import { RestaurantMap } from "./RestaurantMap";

export function MapView() {
  const { data } = useGetVenuesQuery();
  const restaurants = data?.items.slice(0, 8) ?? [];

  return (
    <section className="rounded-[34px] border border-white/10 bg-[linear-gradient(180deg,#111b25_0%,#0d141c_100%)] p-6 text-white shadow-card">
      <div className="mb-4 flex items-start justify-between gap-4">
        <div>
          <p className="text-xs uppercase tracking-[0.2em] text-saffron">Map</p>
          <h2 className="mt-3 font-display text-3xl">Working map with live markers</h2>
          <p className="mt-2 max-w-md text-sm text-white/65">
            Marker click opens restaurant details. If location is allowed, the map also shows the user position.
          </p>
        </div>
        <Link to="/map" className="rounded-full border border-white/10 px-4 py-2 text-sm text-white/85">
          Open full map
        </Link>
      </div>
      <RestaurantMap restaurants={restaurants} heightClassName="h-[360px]" />
    </section>
  );
}

