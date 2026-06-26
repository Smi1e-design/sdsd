import { Link } from "react-router-dom";
import { useTranslation } from "react-i18next";
import { AssistantChat } from "../../components/AssistantChat";
import { FilterPanel } from "../../components/FilterPanel";
import { MapView } from "../../components/MapView";
import { ThemeToggle } from "../../components/ThemeToggle";
import { VenueCard } from "../../components/VenueCard";
import { useGetMetaQuery, useGetVenuesQuery } from "../../lib/api";

export function HomePage() {
  const { t } = useTranslation();
  const { data } = useGetVenuesQuery();
  const { data: meta } = useGetMetaQuery();
  const featuredVenues = data?.items.slice(0, 6) ?? [];

  return (
    <main className="min-h-screen bg-[linear-gradient(180deg,#071018_0%,#0d1822_42%,#131e28_42%,#0b1219_100%)] text-white">
      <section className="mx-auto max-w-7xl px-6 py-8">
        <header className="flex items-center justify-between">
          <div>
            <p className="font-display text-2xl">Maza</p>
            <p className="text-sm text-white/55">Restaurant discovery, map, menus, and assistant</p>
          </div>
          <ThemeToggle />
        </header>

        <div className="grid gap-8 py-14 lg:grid-cols-[1.1fr_0.9fr]">
          <div className="rounded-[42px] border border-white/10 bg-[radial-gradient(circle_at_top_left,rgba(215,154,43,0.24),transparent_24%),linear-gradient(180deg,rgba(255,255,255,0.06),rgba(255,255,255,0.02))] p-8 backdrop-blur">
            <p className="mb-3 text-xs uppercase tracking-[0.4em] text-saffron">Kuda Poyti?</p>
            <h1 className="max-w-3xl font-display text-5xl md:text-7xl">{t("heroTitle")}</h1>
            <p className="mt-5 max-w-2xl text-lg text-white/72">{t("heroSubtitle")}</p>
            <div className="mt-8 flex flex-wrap gap-4">
              <Link className="rounded-full bg-saffron px-6 py-3 font-semibold text-night" to="/search">
                {t("searchCta")}
              </Link>
              <Link className="rounded-full border border-white/10 px-6 py-3 text-white" to="/map">
                Open map
              </Link>
            </div>
            <div className="mt-10 grid gap-4 md:grid-cols-3">
              <div className="rounded-3xl border border-white/10 bg-white/5 p-4">
                <p className="text-sm text-white/50">Categories</p>
                <p className="mt-2 font-display text-3xl">{meta?.categories.length ?? 0}</p>
              </div>
              <div className="rounded-3xl border border-white/10 bg-white/5 p-4">
                <p className="text-sm text-white/50">Restaurants</p>
                <p className="mt-2 font-display text-3xl">{data?.total ?? featuredVenues.length}</p>
              </div>
              <div className="rounded-3xl border border-white/10 bg-white/5 p-4">
                <p className="text-sm text-white/50">Map markers</p>
                <p className="mt-2 font-display text-3xl">Live</p>
              </div>
            </div>
          </div>
          <AssistantChat />
        </div>

        <div className="grid gap-6 pb-10 lg:grid-cols-[0.92fr_1.08fr]">
          <FilterPanel />
          <MapView />
        </div>

        <section className="pb-16">
          <div className="mb-6 flex items-end justify-between gap-4">
            <div>
              <p className="text-xs uppercase tracking-[0.25em] text-saffron">Featured now</p>
              <h2 className="font-display text-4xl">Menus, prices, and stronger visual hierarchy</h2>
            </div>
            <Link className="rounded-full border border-white/10 px-5 py-3 text-sm font-medium text-white/85" to="/search">
              View all restaurants
            </Link>
          </div>
          <div className="grid gap-6 md:grid-cols-2 xl:grid-cols-3">
            {featuredVenues.map((venue) => (
              <VenueCard key={venue.id} venue={venue} />
            ))}
          </div>
        </section>
      </section>
    </main>
  );
}
