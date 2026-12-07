import { useEffect, useState } from "react";

export default function DailyQuote() {
  const [quote, setQuote] = useState(null);
  const [status, setStatus] = useState("Laden...");

  useEffect(() => {
    const controller = new AbortController();

    async function loadQuote() {
      try {
        const response = await fetch("https://dummyjson.com/quotes/random", {
          signal: controller.signal
        });
        if (!response.ok) throw new Error("Het citaat kon niet worden geladen.");
        const data = await response.json();
        if (typeof data.quote !== "string" || typeof data.author !== "string") {
          throw new Error("Ongeldig citaat.");
        }
        if (!controller.signal.aborted) {
          setQuote(data);
          setStatus("");
        }
      } catch {
        if (!controller.signal.aborted) {
          setStatus("Het citaat kon niet worden geladen.");
        }
      }
    }

    loadQuote();
    return () => controller.abort();
  }, []);

  return (
    <section className="daily-quote" aria-labelledby="quote-heading">
      <h2 id="quote-heading">Citaat van de dag</h2>
      <p role="status">{status}</p>
      {quote && (
        <>
          <blockquote>“{quote.quote}”</blockquote>
          <p className="quote-author">— {quote.author}</p>
        </>
      )}
    </section>
  );
}
