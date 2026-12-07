import { useState } from "react";
import { login } from "../api/auth.js";
import { useAuth } from "../auth/AuthContext.jsx";

export default function LoginPage() {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [status, setStatus] = useState("");
  const [busy, setBusy] = useState(false);

  const { refreshUser } = useAuth();

  async function handleSubmit(event) {
    event.preventDefault();

    setBusy(true);
    setStatus("");

    try {
      await login(email, password);
      await refreshUser();

      setStatus("Inloggen gelukt!");
      setPassword("");
    } catch {
      setStatus("Inloggen of gebruikersgegevens ophalen mislukt.");
    } finally {
      setBusy(false);
    }
  }

  return (
    <section>
      <h1>Inloggen</h1>

      <form className="portfolio-form" onSubmit={handleSubmit}>
        <div>
          <label htmlFor="email">E-mailadres</label>
          <input
            id="email"
            type="email"
            value={email}
            onChange={(event) => setEmail(event.target.value)}
            required
          />
        </div>

        <div>
          <label htmlFor="password">Wachtwoord</label>
          <input
            id="password"
            type="password"
            value={password}
            onChange={(event) => setPassword(event.target.value)}
            required
          />
        </div>

        <button type="submit" disabled={busy}>
          {busy ? "Bezig..." : "Inloggen"}
        </button>
      </form>

      {status && <p role="status">{status}</p>}
    </section>
  );
}
