import { getCategoryCounts } from "../lib/catalog";
import { useGetCatalogSnapshotQuery, useGetMetaQuery } from "../lib/api";

export function FilterPanel() {
  const { data: meta } = useGetMetaQuery();
  const { data: venuesData } = useGetCatalogSnapshotQuery();
  const localIntentChips = ["Open now", "Toykhona", "Choykhona", "Namozxona", "Mountain trip", "Family table"];
  const visibleCategories = getCategoryCounts(venuesData?.items ?? [], meta?.categories ?? []);

  return (
    <section className="rounded-[34px] border border-white/10 bg-[linear-gradient(180deg,#131c27_0%,#10161f_100%)] p-6 text-white shadow-card">
      <p className="text-xs uppercase tracking-[0.25em] text-saffron">Categories</p>
      <h2 className="mt-3 font-display text-3xl">Clear restaurant taxonomy</h2>
      <p className="mt-3 max-w-xl text-sm text-white/65">
        Only categories with real venues are shown here, so the catalog never advertises empty segments.
      </p>
      <div className="mt-5 flex flex-wrap gap-3">
        {visibleCategories.map((category) => (
          <span key={category.name} className="rounded-full border border-white/10 bg-white/5 px-4 py-2 text-sm text-white/85">
            {category.name} ({category.count})
          </span>
        ))}
      </div>
      <div className="mt-5 flex flex-wrap gap-3">
        {localIntentChips.map((chip) => (
          <span key={chip} className="rounded-full border border-white/10 bg-white/5 px-4 py-2 text-sm text-white/60">
            {chip}
          </span>
        ))}
      </div>
    </section>
  );
}
