import { useState } from "react";
import { register } from "../api/auth.js";

export default function RegisterPage() {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [message, setMessage] = useState("");
  const [busy, setBusy] = useState(false);

  async function handleSubmit(event) {
    event.preventDefault();

    setBusy(true);
    setMessage("");

    try {
      await register(email, password);

      setMessage("Registreren gelukt! Je kunt nu inloggen.");
      setPassword("");
    } catch {
      setMessage("Registreren mislukt. Controleer je gegevens.");
    } finally {
      setBusy(false);
    }
  }

  return (
    <section>
      <h1>Registreren</h1>

      <form className="portfolio-form" onSubmit={handleSubmit}>
        <div>
          <label htmlFor="register-email">E-mailadres</label>
          <input
            id="register-email"
            type="email"
            value={email}
            onChange={(event) => setEmail(event.target.value)}
            required
          />
        </div>

        <div>
          <label htmlFor="register-password">Wachtwoord</label>
          <input
            id="register-password"
            type="password"
            value={password}
            onChange={(event) => setPassword(event.target.value)}
            minLength={6}
            required
          />
        </div>

        <button type="submit" disabled={busy}>
          {busy ? "Bezig..." : "Registreren"}
        </button>
      </form>

      {message && <p role="status">{message}</p>}
    </section>
  );
}
