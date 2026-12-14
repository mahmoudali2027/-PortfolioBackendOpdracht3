// Houd de bestaande antwoorden intact; voeg cookies en CSRF centraal toe.
export async function fetchWithCsrf(url, options = {}) {
  const method = (options.method ?? "GET").toUpperCase();
  const headers = new Headers(options.headers);

  if (!["GET", "HEAD", "OPTIONS"].includes(method)) {
    const response = await fetch("/api/security/csrf", {
      credentials: "include",
      cache: "no-store"
    });
    if (!response.ok) throw new Error("Beveiligingstoken ophalen mislukt.");
    const { token } = await response.json();
    headers.set("X-CSRF-TOKEN", token);
  }

  return fetch(url, { ...options, credentials: "include", headers });
}
