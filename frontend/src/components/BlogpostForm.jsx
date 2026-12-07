import { useState } from "react";

export default function BlogpostForm({
  initialValues = {},
  onSave,
  busy = false
}) {
  const [titel, setTitel] = useState(initialValues.titel ?? "");
  const [inhoud, setInhoud] = useState(initialValues.inhoud ?? "");
  const [error, setError] = useState("");

  async function handleSubmit(event) {
    event.preventDefault();

    if (!titel.trim() || !inhoud.trim()) {
      setError("Vul alle verplichte velden in.");
      return;
    }

    setError("");

    try {
      await onSave({
        titel: titel.trim(),
        inhoud: inhoud.trim(),
        publicatiedatum:
          initialValues.publicatiedatum ?? new Date().toISOString()
      });
    } catch (err) {
      setError(err.message);
    }
  }

  return (
    <form className="portfolio-form" onSubmit={handleSubmit}>
      <div>
        <label htmlFor="blog-titel">Titel</label>
        <input
          id="blog-titel"
          value={titel}
          onChange={(e) => setTitel(e.target.value)}
          required
        />
      </div>

      <div>
        <label htmlFor="blog-inhoud">Inhoud</label>
        <textarea
          id="blog-inhoud"
          value={inhoud}
          onChange={(e) => setInhoud(e.target.value)}
          required
        />
      </div>

      <button type="submit" disabled={busy}>
        {busy ? "Bezig..." : "Blogpost opslaan"}
      </button>

      {error && <p role="alert">{error}</p>}
    </form>
  );
}
