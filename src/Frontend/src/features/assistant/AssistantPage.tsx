import { AssistantChat } from "../../components/AssistantChat";

export function AssistantPage() {
  return (
    <main className="min-h-screen bg-[linear-gradient(180deg,#071018_0%,#0d1822_100%)] px-6 py-10 text-white">
      <section className="mx-auto max-w-5xl">
        <div className="mb-8">
          <p className="text-xs uppercase tracking-[0.25em] text-saffron">Assistant</p>
          <h1 className="mt-3 font-display text-5xl">More accurate, useful, and stable restaurant guidance</h1>
          <p className="mt-4 max-w-3xl text-white/65">
            The assistant now uses a deterministic local ranking layer with better fallbacks instead of unstable generic responses.
          </p>
        </div>
        <AssistantChat />
      </section>
    </main>
  );
}

