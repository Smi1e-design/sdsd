import { useState } from "react";
import { Link } from "react-router-dom";
import { useSuggestAssistantMutation } from "../lib/api";

const promptSuggestions = [
  "Italian in Dushanbe under 80",
  "Desserts in Khujand",
  "Toykhona for a family banquet",
  "Turkish dinner near the city center"
];

export function AssistantChat() {
  const [query, setQuery] = useState("Italian in Dushanbe under 80");
  const [errorMessage, setErrorMessage] = useState<string | null>(null);
  const [suggest, { data, isLoading }] = useSuggestAssistantMutation();

  const submit = async (nextQuery?: string) => {
    const payload = (nextQuery ?? query).trim();

    if (payload.length < 3) {
      setErrorMessage("Add at least a cuisine, place, or budget so the assistant can rank useful options.");
      return;
    }

    setErrorMessage(null);
    await suggest({ query: payload });
  };

  return (
    <section className="rounded-[34px] border border-white/10 bg-[linear-gradient(180deg,#101821_0%,#152330_100%)] p-6 text-white shadow-card">
      <div className="mb-5 flex flex-wrap items-start justify-between gap-4">
        <div>
          <p className="text-xs uppercase tracking-[0.25em] text-saffron">AI assistant</p>
          <h2 className="mt-3 font-display text-3xl">Kuda Poyti?</h2>
          <p className="mt-3 max-w-xl text-sm text-white/65">
            Stable local recommendation engine with cuisine detection, district matching, budget parsing, and fallback advice.
          </p>
        </div>
        <div className="rounded-full border border-white/10 bg-white/5 px-4 py-2 text-xs text-white/70">Deterministic mode</div>
      </div>

      <textarea
        className="h-32 w-full rounded-3xl border border-white/10 bg-white/5 p-4 text-white placeholder:text-white/35"
        value={query}
        onChange={(event) => setQuery(event.target.value)}
        placeholder="Try: Turkish dinner in Dushanbe under 100"
      />

      <div className="mt-4 flex flex-wrap gap-3">
        {promptSuggestions.map((prompt) => (
          <button
            key={prompt}
            className="rounded-full border border-white/10 bg-white/5 px-4 py-2 text-sm text-white/80"
            onClick={() => {
              setQuery(prompt);
              void submit(prompt);
            }}
          >
            {prompt}
          </button>
        ))}
      </div>

      <div className="mt-5 flex flex-wrap items-center gap-4">
        <button
          className="rounded-full bg-saffron px-5 py-3 text-sm font-semibold text-night"
          onClick={() => void submit()}
        >
          {isLoading ? "Ranking options..." : "Get recommendations"}
        </button>
        {errorMessage && <p className="text-sm text-rose-300">{errorMessage}</p>}
      </div>

      {data && (
        <div className="mt-8 space-y-5">
          <div className="rounded-3xl border border-white/10 bg-white/5 p-4">
            <p className="text-sm text-white/80">{data.summary}</p>
            {data.notice && <p className="mt-2 text-sm text-white/55">{data.notice}</p>}
            {data.extractedFilters.length > 0 && (
              <div className="mt-3 flex flex-wrap gap-2">
                {data.extractedFilters.map((filter) => (
                  <span key={filter} className="rounded-full bg-white/8 px-3 py-1 text-xs text-white/80">
                    {filter}
                  </span>
                ))}
              </div>
            )}
          </div>

          <div className="grid gap-4">
            {data.recommendations.map((item, index) => (
              <div key={item.restaurantId} className="rounded-3xl border border-white/10 bg-white/5 p-5">
                <div className="flex flex-wrap items-start justify-between gap-4">
                  <div>
                    <p className="text-xs uppercase tracking-[0.2em] text-white/45">Recommendation {index + 1}</p>
                    <h3 className="mt-2 font-display text-2xl">{item.name}</h3>
                    <p className="mt-1 text-sm text-white/55">{item.cuisineType}</p>
                  </div>
                  <div className="rounded-full bg-white/10 px-3 py-2 text-sm text-white/85">{item.score}</div>
                </div>
                <p className="mt-4 text-sm text-white/70">{item.reason}</p>
                <div className="mt-4 flex flex-wrap gap-4 text-sm text-white/60">
                  <span>{item.address}</span>
                  <span>{item.priceHint}</span>
                  {item.bestMenuItem && <span>Try: {item.bestMenuItem}</span>}
                </div>
                <Link to={`/venue/${item.slug}`} className="mt-5 inline-flex rounded-full border border-white/10 px-4 py-2 text-sm text-white/85">
                  Open restaurant
                </Link>
              </div>
            ))}
          </div>
        </div>
      )}
    </section>
  );
}

